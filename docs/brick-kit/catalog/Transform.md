# 组件目录 · Transform

> 200 个组件，命名空间 `YamaEngine.Bricks.Transform`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkTraPositionCompact` | Position | 紧凑布局 | 76 |
| 2 | `BkTraPositionFast` | Position | 热路径优先 | 61 |
| 3 | `BkTraPositionPooled` | Position | 池化复用 | 81 |
| 4 | `BkTraPositionBatched` | Position | 批处理 | 65 |
| 5 | `BkTraPositionCached` | Position | 缓存结果 | 85 |
| 6 | `BkTraPositionStreamed` | Position | 流式加载 | 95 |
| 7 | `BkTraPositionShared` | Position | 共享配置 | 64 |
| 8 | `BkTraPositionDeterministic` | Position | 确定性 | 82 |
| 9 | `BkTraPositionIncremental` | Position | 增量更新 | 79 |
| 10 | `BkTraPositionVerified` | Position | 强校验 | 115 |
| 11 | `BkTraRotationCompact` | Rotation | 紧凑布局 | 76 |
| 12 | `BkTraRotationFast` | Rotation | 热路径优先 | 61 |
| 13 | `BkTraRotationPooled` | Rotation | 池化复用 | 81 |
| 14 | `BkTraRotationBatched` | Rotation | 批处理 | 65 |
| 15 | `BkTraRotationCached` | Rotation | 缓存结果 | 85 |
| 16 | `BkTraRotationStreamed` | Rotation | 流式加载 | 95 |
| 17 | `BkTraRotationShared` | Rotation | 共享配置 | 64 |
| 18 | `BkTraRotationDeterministic` | Rotation | 确定性 | 82 |
| 19 | `BkTraRotationIncremental` | Rotation | 增量更新 | 79 |
| 20 | `BkTraRotationVerified` | Rotation | 强校验 | 115 |
| 21 | `BkTraScaleCompact` | Scale | 紧凑布局 | 76 |
| 22 | `BkTraScaleFast` | Scale | 热路径优先 | 61 |
| 23 | `BkTraScalePooled` | Scale | 池化复用 | 81 |
| 24 | `BkTraScaleBatched` | Scale | 批处理 | 65 |
| 25 | `BkTraScaleCached` | Scale | 缓存结果 | 85 |
| 26 | `BkTraScaleStreamed` | Scale | 流式加载 | 95 |
| 27 | `BkTraScaleShared` | Scale | 共享配置 | 64 |
| 28 | `BkTraScaleDeterministic` | Scale | 确定性 | 82 |
| 29 | `BkTraScaleIncremental` | Scale | 增量更新 | 79 |
| 30 | `BkTraScaleVerified` | Scale | 强校验 | 115 |
| 31 | `BkTraPivotCompact` | Pivot | 紧凑布局 | 76 |
| 32 | `BkTraPivotFast` | Pivot | 热路径优先 | 61 |
| 33 | `BkTraPivotPooled` | Pivot | 池化复用 | 81 |
| 34 | `BkTraPivotBatched` | Pivot | 批处理 | 65 |
| 35 | `BkTraPivotCached` | Pivot | 缓存结果 | 85 |
| 36 | `BkTraPivotStreamed` | Pivot | 流式加载 | 95 |
| 37 | `BkTraPivotShared` | Pivot | 共享配置 | 64 |
| 38 | `BkTraPivotDeterministic` | Pivot | 确定性 | 82 |
| 39 | `BkTraPivotIncremental` | Pivot | 增量更新 | 79 |
| 40 | `BkTraPivotVerified` | Pivot | 强校验 | 115 |
| 41 | `BkTraAnchorCompact` | Anchor | 紧凑布局 | 76 |
| 42 | `BkTraAnchorFast` | Anchor | 热路径优先 | 61 |
| 43 | `BkTraAnchorPooled` | Anchor | 池化复用 | 81 |
| 44 | `BkTraAnchorBatched` | Anchor | 批处理 | 65 |
| 45 | `BkTraAnchorCached` | Anchor | 缓存结果 | 85 |
| 46 | `BkTraAnchorStreamed` | Anchor | 流式加载 | 95 |
| 47 | `BkTraAnchorShared` | Anchor | 共享配置 | 64 |
| 48 | `BkTraAnchorDeterministic` | Anchor | 确定性 | 82 |
| 49 | `BkTraAnchorIncremental` | Anchor | 增量更新 | 79 |
| 50 | `BkTraAnchorVerified` | Anchor | 强校验 | 115 |
| 51 | `BkTraOffsetCompact` | Offset | 紧凑布局 | 76 |
| 52 | `BkTraOffsetFast` | Offset | 热路径优先 | 61 |
| 53 | `BkTraOffsetPooled` | Offset | 池化复用 | 81 |
| 54 | `BkTraOffsetBatched` | Offset | 批处理 | 65 |
| 55 | `BkTraOffsetCached` | Offset | 缓存结果 | 85 |
| 56 | `BkTraOffsetStreamed` | Offset | 流式加载 | 95 |
| 57 | `BkTraOffsetShared` | Offset | 共享配置 | 64 |
| 58 | `BkTraOffsetDeterministic` | Offset | 确定性 | 82 |
| 59 | `BkTraOffsetIncremental` | Offset | 增量更新 | 79 |
| 60 | `BkTraOffsetVerified` | Offset | 强校验 | 115 |
| 61 | `BkTraSkewCompact` | Skew | 紧凑布局 | 76 |
| 62 | `BkTraSkewFast` | Skew | 热路径优先 | 61 |
| 63 | `BkTraSkewPooled` | Skew | 池化复用 | 81 |
| 64 | `BkTraSkewBatched` | Skew | 批处理 | 65 |
| 65 | `BkTraSkewCached` | Skew | 缓存结果 | 85 |
| 66 | `BkTraSkewStreamed` | Skew | 流式加载 | 95 |
| 67 | `BkTraSkewShared` | Skew | 共享配置 | 64 |
| 68 | `BkTraSkewDeterministic` | Skew | 确定性 | 82 |
| 69 | `BkTraSkewIncremental` | Skew | 增量更新 | 79 |
| 70 | `BkTraSkewVerified` | Skew | 强校验 | 115 |
| 71 | `BkTraShearCompact` | Shear | 紧凑布局 | 76 |
| 72 | `BkTraShearFast` | Shear | 热路径优先 | 61 |
| 73 | `BkTraShearPooled` | Shear | 池化复用 | 81 |
| 74 | `BkTraShearBatched` | Shear | 批处理 | 65 |
| 75 | `BkTraShearCached` | Shear | 缓存结果 | 85 |
| 76 | `BkTraShearStreamed` | Shear | 流式加载 | 95 |
| 77 | `BkTraShearShared` | Shear | 共享配置 | 64 |
| 78 | `BkTraShearDeterministic` | Shear | 确定性 | 82 |
| 79 | `BkTraShearIncremental` | Shear | 增量更新 | 79 |
| 80 | `BkTraShearVerified` | Shear | 强校验 | 115 |
| 81 | `BkTraDepthCompact` | Depth | 紧凑布局 | 76 |
| 82 | `BkTraDepthFast` | Depth | 热路径优先 | 61 |
| 83 | `BkTraDepthPooled` | Depth | 池化复用 | 81 |
| 84 | `BkTraDepthBatched` | Depth | 批处理 | 65 |
| 85 | `BkTraDepthCached` | Depth | 缓存结果 | 85 |
| 86 | `BkTraDepthStreamed` | Depth | 流式加载 | 95 |
| 87 | `BkTraDepthShared` | Depth | 共享配置 | 64 |
| 88 | `BkTraDepthDeterministic` | Depth | 确定性 | 82 |
| 89 | `BkTraDepthIncremental` | Depth | 增量更新 | 79 |
| 90 | `BkTraDepthVerified` | Depth | 强校验 | 115 |
| 91 | `BkTraLayerCompact` | Layer | 紧凑布局 | 76 |
| 92 | `BkTraLayerFast` | Layer | 热路径优先 | 61 |
| 93 | `BkTraLayerPooled` | Layer | 池化复用 | 81 |
| 94 | `BkTraLayerBatched` | Layer | 批处理 | 65 |
| 95 | `BkTraLayerCached` | Layer | 缓存结果 | 85 |
| 96 | `BkTraLayerStreamed` | Layer | 流式加载 | 95 |
| 97 | `BkTraLayerShared` | Layer | 共享配置 | 64 |
| 98 | `BkTraLayerDeterministic` | Layer | 确定性 | 82 |
| 99 | `BkTraLayerIncremental` | Layer | 增量更新 | 79 |
| 100 | `BkTraLayerVerified` | Layer | 强校验 | 115 |
| 101 | `BkTraSnapCompact` | Snap | 紧凑布局 | 76 |
| 102 | `BkTraSnapFast` | Snap | 热路径优先 | 61 |
| 103 | `BkTraSnapPooled` | Snap | 池化复用 | 81 |
| 104 | `BkTraSnapBatched` | Snap | 批处理 | 65 |
| 105 | `BkTraSnapCached` | Snap | 缓存结果 | 85 |
| 106 | `BkTraSnapStreamed` | Snap | 流式加载 | 95 |
| 107 | `BkTraSnapShared` | Snap | 共享配置 | 64 |
| 108 | `BkTraSnapDeterministic` | Snap | 确定性 | 82 |
| 109 | `BkTraSnapIncremental` | Snap | 增量更新 | 79 |
| 110 | `BkTraSnapVerified` | Snap | 强校验 | 115 |
| 111 | `BkTraGridCompact` | Grid | 紧凑布局 | 76 |
| 112 | `BkTraGridFast` | Grid | 热路径优先 | 61 |
| 113 | `BkTraGridPooled` | Grid | 池化复用 | 81 |
| 114 | `BkTraGridBatched` | Grid | 批处理 | 65 |
| 115 | `BkTraGridCached` | Grid | 缓存结果 | 85 |
| 116 | `BkTraGridStreamed` | Grid | 流式加载 | 95 |
| 117 | `BkTraGridShared` | Grid | 共享配置 | 64 |
| 118 | `BkTraGridDeterministic` | Grid | 确定性 | 82 |
| 119 | `BkTraGridIncremental` | Grid | 增量更新 | 79 |
| 120 | `BkTraGridVerified` | Grid | 强校验 | 115 |
| 121 | `BkTraBoundsCompact` | Bounds | 紧凑布局 | 76 |
| 122 | `BkTraBoundsFast` | Bounds | 热路径优先 | 61 |
| 123 | `BkTraBoundsPooled` | Bounds | 池化复用 | 81 |
| 124 | `BkTraBoundsBatched` | Bounds | 批处理 | 65 |
| 125 | `BkTraBoundsCached` | Bounds | 缓存结果 | 85 |
| 126 | `BkTraBoundsStreamed` | Bounds | 流式加载 | 95 |
| 127 | `BkTraBoundsShared` | Bounds | 共享配置 | 64 |
| 128 | `BkTraBoundsDeterministic` | Bounds | 确定性 | 82 |
| 129 | `BkTraBoundsIncremental` | Bounds | 增量更新 | 79 |
| 130 | `BkTraBoundsVerified` | Bounds | 强校验 | 115 |
| 131 | `BkTraExtentCompact` | Extent | 紧凑布局 | 76 |
| 132 | `BkTraExtentFast` | Extent | 热路径优先 | 61 |
| 133 | `BkTraExtentPooled` | Extent | 池化复用 | 81 |
| 134 | `BkTraExtentBatched` | Extent | 批处理 | 65 |
| 135 | `BkTraExtentCached` | Extent | 缓存结果 | 85 |
| 136 | `BkTraExtentStreamed` | Extent | 流式加载 | 95 |
| 137 | `BkTraExtentShared` | Extent | 共享配置 | 64 |
| 138 | `BkTraExtentDeterministic` | Extent | 确定性 | 82 |
| 139 | `BkTraExtentIncremental` | Extent | 增量更新 | 79 |
| 140 | `BkTraExtentVerified` | Extent | 强校验 | 115 |
| 141 | `BkTraOriginCompact` | Origin | 紧凑布局 | 76 |
| 142 | `BkTraOriginFast` | Origin | 热路径优先 | 61 |
| 143 | `BkTraOriginPooled` | Origin | 池化复用 | 81 |
| 144 | `BkTraOriginBatched` | Origin | 批处理 | 65 |
| 145 | `BkTraOriginCached` | Origin | 缓存结果 | 85 |
| 146 | `BkTraOriginStreamed` | Origin | 流式加载 | 95 |
| 147 | `BkTraOriginShared` | Origin | 共享配置 | 64 |
| 148 | `BkTraOriginDeterministic` | Origin | 确定性 | 82 |
| 149 | `BkTraOriginIncremental` | Origin | 增量更新 | 79 |
| 150 | `BkTraOriginVerified` | Origin | 强校验 | 115 |
| 151 | `BkTraTiltCompact` | Tilt | 紧凑布局 | 76 |
| 152 | `BkTraTiltFast` | Tilt | 热路径优先 | 61 |
| 153 | `BkTraTiltPooled` | Tilt | 池化复用 | 81 |
| 154 | `BkTraTiltBatched` | Tilt | 批处理 | 65 |
| 155 | `BkTraTiltCached` | Tilt | 缓存结果 | 85 |
| 156 | `BkTraTiltStreamed` | Tilt | 流式加载 | 95 |
| 157 | `BkTraTiltShared` | Tilt | 共享配置 | 64 |
| 158 | `BkTraTiltDeterministic` | Tilt | 确定性 | 82 |
| 159 | `BkTraTiltIncremental` | Tilt | 增量更新 | 79 |
| 160 | `BkTraTiltVerified` | Tilt | 强校验 | 115 |
| 161 | `BkTraTwistCompact` | Twist | 紧凑布局 | 76 |
| 162 | `BkTraTwistFast` | Twist | 热路径优先 | 61 |
| 163 | `BkTraTwistPooled` | Twist | 池化复用 | 81 |
| 164 | `BkTraTwistBatched` | Twist | 批处理 | 65 |
| 165 | `BkTraTwistCached` | Twist | 缓存结果 | 85 |
| 166 | `BkTraTwistStreamed` | Twist | 流式加载 | 95 |
| 167 | `BkTraTwistShared` | Twist | 共享配置 | 64 |
| 168 | `BkTraTwistDeterministic` | Twist | 确定性 | 82 |
| 169 | `BkTraTwistIncremental` | Twist | 增量更新 | 79 |
| 170 | `BkTraTwistVerified` | Twist | 强校验 | 115 |
| 171 | `BkTraBendCompact` | Bend | 紧凑布局 | 76 |
| 172 | `BkTraBendFast` | Bend | 热路径优先 | 61 |
| 173 | `BkTraBendPooled` | Bend | 池化复用 | 81 |
| 174 | `BkTraBendBatched` | Bend | 批处理 | 65 |
| 175 | `BkTraBendCached` | Bend | 缓存结果 | 85 |
| 176 | `BkTraBendStreamed` | Bend | 流式加载 | 95 |
| 177 | `BkTraBendShared` | Bend | 共享配置 | 64 |
| 178 | `BkTraBendDeterministic` | Bend | 确定性 | 82 |
| 179 | `BkTraBendIncremental` | Bend | 增量更新 | 79 |
| 180 | `BkTraBendVerified` | Bend | 强校验 | 115 |
| 181 | `BkTraWarpCompact` | Warp | 紧凑布局 | 76 |
| 182 | `BkTraWarpFast` | Warp | 热路径优先 | 61 |
| 183 | `BkTraWarpPooled` | Warp | 池化复用 | 81 |
| 184 | `BkTraWarpBatched` | Warp | 批处理 | 65 |
| 185 | `BkTraWarpCached` | Warp | 缓存结果 | 85 |
| 186 | `BkTraWarpStreamed` | Warp | 流式加载 | 95 |
| 187 | `BkTraWarpShared` | Warp | 共享配置 | 64 |
| 188 | `BkTraWarpDeterministic` | Warp | 确定性 | 82 |
| 189 | `BkTraWarpIncremental` | Warp | 增量更新 | 79 |
| 190 | `BkTraWarpVerified` | Warp | 强校验 | 115 |
| 191 | `BkTraFollowCompact` | Follow | 紧凑布局 | 76 |
| 192 | `BkTraFollowFast` | Follow | 热路径优先 | 61 |
| 193 | `BkTraFollowPooled` | Follow | 池化复用 | 81 |
| 194 | `BkTraFollowBatched` | Follow | 批处理 | 65 |
| 195 | `BkTraFollowCached` | Follow | 缓存结果 | 85 |
| 196 | `BkTraFollowStreamed` | Follow | 流式加载 | 95 |
| 197 | `BkTraFollowShared` | Follow | 共享配置 | 64 |
| 198 | `BkTraFollowDeterministic` | Follow | 确定性 | 82 |
| 199 | `BkTraFollowIncremental` | Follow | 增量更新 | 79 |
| 200 | `BkTraFollowVerified` | Follow | 强校验 | 115 |

## 逐组件规格

### `BkTraPositionCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251296552936397`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionCompact
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24188927656498`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272317603979632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99472428291011`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionBatched
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263975707203748`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionCached
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174154849331183`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionStreamed
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93409180229445`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionShared
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1363769808542`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65703649167098`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPositionVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Position / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92682433767455`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPositionVerified
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206580638402850`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationCompact
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217777781950882`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88580493840239`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationPooled
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134516336110608`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212560524103059`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationCached
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200100504566017`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationStreamed
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119696227221966`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183243139240881`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationDeterministic
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34524692031945`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationIncremental
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraRotationVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Rotation / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235801138180521`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraRotationVerified
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262255797380224`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleCompact
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233374142971399`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleFast
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScalePooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225318578461573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScalePooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93611018430085`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleBatched
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202449075582987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleCached
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87600651450974`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleStreamed
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33553400060276`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleShared
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67340123086927`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219174102433042`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraScaleVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Scale / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36653655754337`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraScaleVerified
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69705539433936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotCompact
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10849038364431`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36264928610791`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotPooled
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130656923415408`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197432699377440`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotCached
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278708445732501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210577413226468`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotShared
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259373884303070`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137980579311845`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotIncremental
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraPivotVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Pivot / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277010110435694`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraPivotVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`156526583241075`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorCompact
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149629951300172`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorFast
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35493338906332`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5694021005945`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorBatched
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267882672950874`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25194887382204`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorStreamed
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197399681240739`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorShared
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206716457352422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160263727133373`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorIncremental
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraAnchorVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Anchor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182731808036443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraAnchorVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247426069426450`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetCompact
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29400599273682`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94185323669775`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetPooled
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196145305669124`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21921100809979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetCached
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42727515173704`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`281297157343537`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetShared
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158841645870602`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79109870579091`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetIncremental
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOffsetVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Offset / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218749350306903`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOffsetVerified
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103720631214284`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242923137596331`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56835769516081`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26605403595134`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewBatched
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145124277617724`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewCached
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50267118799611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68555291917560`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewShared
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`118363209102075`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewDeterministic
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`231042472323778`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSkewVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Skew / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258616447086378`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSkewVerified
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201053817422369`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearCompact
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176073631457850`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23112592349653`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198594117347184`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearBatched
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145793528367754`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102882974618361`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111228668253663`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearShared
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216266257568382`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36931751121436`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearIncremental
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraShearVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Shear / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122331681262480`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraShearVerified
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92562050933776`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthCompact
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99992575071514`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56405565583757`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26817087347186`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthBatched
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67676156470450`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127096165879097`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthStreamed
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246191981761915`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthShared
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85924919505022`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthDeterministic
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172413882369434`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraDepthVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Depth / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23806542454047`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraDepthVerified
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84510233634095`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerCompact
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196610308306084`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerFast
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96213943094538`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerPooled
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132477930806393`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerBatched
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77470855994332`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerCached
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208004768000885`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerStreamed
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165740771635546`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273032057816959`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`4496741410520`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraLayerVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Layer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266563905833270`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraLayerVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134068642643485`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapCompact
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256597575175792`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapFast
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264682178581328`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapPooled
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262407580001319`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapBatched
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239530680693462`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242419234239511`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`12551281297254`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201841127075083`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapDeterministic
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247674340686551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapIncremental
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraSnapVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Snap / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188759498716529`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraSnapVerified
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78944565697628`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138936264321294`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114727542264880`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129212959235350`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridBatched
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93069319610885`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridCached
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97629952437663`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`55001090631422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridShared
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180356245760090`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144674887927213`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridIncremental
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraGridVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Grid / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194729712047625`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraGridVerified
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102520152232154`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsCompact
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258920529008936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsFast
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181859919976587`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsPooled
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79366428689089`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsBatched
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272144525692355`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsCached
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`155138580969003`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190969899166280`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsShared
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88492181443796`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsDeterministic
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141155773730509`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsIncremental
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBoundsVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bounds / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246191642368724`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBoundsVerified
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117958347233012`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265076536935982`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentFast
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138317130444521`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133699752489307`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentBatched
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199107229719646`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentCached
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27738836461107`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentStreamed
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92468302128238`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212660431090734`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202898167960148`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraExtentVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Extent / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21457955561809`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraExtentVerified
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140974548880592`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginCompact
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180126779095273`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginFast
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76502335690585`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginPooled
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84714198216235`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginBatched
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202475391832733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginCached
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123554670530983`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122582898702090`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginShared
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85421189835224`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginDeterministic
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219023290668570`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginIncremental
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraOriginVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Origin / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130310048101262`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraOriginVerified
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218395332880010`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltCompact
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273403444381929`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltFast
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277174629166148`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltPooled
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203093140311274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltBatched
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`82201174148306`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltCached
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170607851802004`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186007139057833`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltShared
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65036477196096`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltDeterministic
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276485685711110`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltIncremental
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTiltVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Tilt / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35365281224483`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTiltVerified
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192318186410262`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistCompact
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77414177937674`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistFast
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268248660066467`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistPooled
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125975862493088`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255024611175258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistCached
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188464215294460`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistStreamed
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205290471088541`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistShared
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162789995133144`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistDeterministic
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67342954739544`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistIncremental
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraTwistVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Twist / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228403124794855`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraTwistVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48407025122527`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendCompact
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36234785012718`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendFast
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256013582571664`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendPooled
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265580668276122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendBatched
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107452458392341`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendCached
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182892016304647`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendStreamed
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96081253703957`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendShared
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217835356833806`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendDeterministic
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255140752654160`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendIncremental
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraBendVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Bend / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3562558330312`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraBendVerified
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106596132804394`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpCompact
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272015008096479`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpFast
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249743416624005`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpPooled
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34373881092416`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpBatched
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236644147056872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpCached
Damping=0.1f
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225052372093414`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpStreamed
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`53371828869859`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpShared
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70951458297833`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpDeterministic
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151647144396035`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpIncremental
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
X=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraWarpVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Warp / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227543055281268`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraWarpVerified
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowCompact`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189563570040048`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowCompact
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `76/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowFast`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153637582816069`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowFast
Y=0f
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `61/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowPooled`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103070496838733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowPooled
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `81/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowBatched`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210038084756022`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowBatched
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowCached`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60805345045509`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowCached
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowStreamed`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119502130158213`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowStreamed
SnapStep=0.25f
Z=0f
Priority=0
X=0f
Roll=0f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowShared`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196525709971882`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowShared
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowDeterministic`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111450535885338`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Pitch` | `float` | `0f` | deg | -90f .. 90f | Orientation | 俯仰角 |
| `SnapStep` | `float` | `0.25f` | m | 0f .. 16f | Spatial | 网格吸附步长 |
| `Z` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Z 坐标 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Pitch`：默认值 `0f`，序列化键 `Pitch`，校验规则 范围 -90f .. 90f，分组 Orientation。
- `SnapStep`：默认值 `0.25f`，序列化键 `SnapStep`，校验规则 范围 0f .. 16f，分组 Spatial。
- `Z`：默认值 `0f`，序列化键 `Z`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowDeterministic
Scale=1f
Tag=""
Pitch=0f
SnapStep=0.25f
Z=0f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `82/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowIncremental`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180915811075990`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Y` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 Y 坐标 |
| `Scale` | `float` | `1f` | x | 0.001f .. 1000f | Spatial | 统一缩放 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Y`：默认值 `0f`，序列化键 `Y`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Scale`：默认值 `1f`，序列化键 `Scale`，校验规则 范围 0.001f .. 1000f，分组 Spatial。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowIncremental
Version=1
Yaw=0f
Damping=0.1f
Y=0f
Scale=1f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkTraFollowVerified`

- 命名空间：`YamaEngine.Bricks.Transform`
- 概念 / 变体：Follow / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`TransformBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263955656494279`（用于校验目录与实现同源）
- 登记预算：CPU ticks `115`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.69%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 更新优先级 |
| `X` | `float` | `0f` | m | -10000f .. 10000f | Spatial | 世界空间 X 坐标 |
| `Roll` | `float` | `0f` | deg | -180f .. 180f | Orientation | 翻滚角 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Yaw` | `float` | `0f` | deg | -360f .. 360f | Orientation | 偏航角 |
| `Damping` | `float` | `0.1f` | - | 0f .. 1f | Dynamics | 插值阻尼 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `X`：默认值 `0f`，序列化键 `X`，校验规则 范围 -10000f .. 10000f，分组 Spatial。
- `Roll`：默认值 `0f`，序列化键 `Roll`，校验规则 范围 -180f .. 180f，分组 Orientation。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Yaw`：默认值 `0f`，序列化键 `Yaw`，校验规则 范围 -360f .. 360f，分组 Orientation。
- `Damping`：默认值 `0.1f`，序列化键 `Damping`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkTraFollowVerified
Priority=0
X=0f
Roll=0f
Version=1
Yaw=0f
Damping=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `115/80/24`。
- 对应回归用例：`TestBrick_Transform_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

