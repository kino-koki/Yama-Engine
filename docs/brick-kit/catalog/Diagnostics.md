# 组件目录 · Diagnostics

> 200 个组件，命名空间 `YamaEngine.Bricks.Diagnostics`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkDiaCounterCompact` | Counter | 紧凑布局 | 83 |
| 2 | `BkDiaCounterFast` | Counter | 热路径优先 | 62 |
| 3 | `BkDiaCounterPooled` | Counter | 池化复用 | 89 |
| 4 | `BkDiaCounterBatched` | Counter | 批处理 | 64 |
| 5 | `BkDiaCounterCached` | Counter | 缓存结果 | 87 |
| 6 | `BkDiaCounterStreamed` | Counter | 流式加载 | 105 |
| 7 | `BkDiaCounterShared` | Counter | 共享配置 | 63 |
| 8 | `BkDiaCounterDeterministic` | Counter | 确定性 | 88 |
| 9 | `BkDiaCounterIncremental` | Counter | 增量更新 | 72 |
| 10 | `BkDiaCounterVerified` | Counter | 强校验 | 110 |
| 11 | `BkDiaTimerCompact` | Timer | 紧凑布局 | 83 |
| 12 | `BkDiaTimerFast` | Timer | 热路径优先 | 62 |
| 13 | `BkDiaTimerPooled` | Timer | 池化复用 | 89 |
| 14 | `BkDiaTimerBatched` | Timer | 批处理 | 64 |
| 15 | `BkDiaTimerCached` | Timer | 缓存结果 | 87 |
| 16 | `BkDiaTimerStreamed` | Timer | 流式加载 | 105 |
| 17 | `BkDiaTimerShared` | Timer | 共享配置 | 63 |
| 18 | `BkDiaTimerDeterministic` | Timer | 确定性 | 88 |
| 19 | `BkDiaTimerIncremental` | Timer | 增量更新 | 72 |
| 20 | `BkDiaTimerVerified` | Timer | 强校验 | 110 |
| 21 | `BkDiaMarkerCompact` | Marker | 紧凑布局 | 83 |
| 22 | `BkDiaMarkerFast` | Marker | 热路径优先 | 62 |
| 23 | `BkDiaMarkerPooled` | Marker | 池化复用 | 89 |
| 24 | `BkDiaMarkerBatched` | Marker | 批处理 | 64 |
| 25 | `BkDiaMarkerCached` | Marker | 缓存结果 | 87 |
| 26 | `BkDiaMarkerStreamed` | Marker | 流式加载 | 105 |
| 27 | `BkDiaMarkerShared` | Marker | 共享配置 | 63 |
| 28 | `BkDiaMarkerDeterministic` | Marker | 确定性 | 88 |
| 29 | `BkDiaMarkerIncremental` | Marker | 增量更新 | 72 |
| 30 | `BkDiaMarkerVerified` | Marker | 强校验 | 110 |
| 31 | `BkDiaBudgetCompact` | Budget | 紧凑布局 | 83 |
| 32 | `BkDiaBudgetFast` | Budget | 热路径优先 | 62 |
| 33 | `BkDiaBudgetPooled` | Budget | 池化复用 | 89 |
| 34 | `BkDiaBudgetBatched` | Budget | 批处理 | 64 |
| 35 | `BkDiaBudgetCached` | Budget | 缓存结果 | 87 |
| 36 | `BkDiaBudgetStreamed` | Budget | 流式加载 | 105 |
| 37 | `BkDiaBudgetShared` | Budget | 共享配置 | 63 |
| 38 | `BkDiaBudgetDeterministic` | Budget | 确定性 | 88 |
| 39 | `BkDiaBudgetIncremental` | Budget | 增量更新 | 72 |
| 40 | `BkDiaBudgetVerified` | Budget | 强校验 | 110 |
| 41 | `BkDiaTraceCompact` | Trace | 紧凑布局 | 83 |
| 42 | `BkDiaTraceFast` | Trace | 热路径优先 | 62 |
| 43 | `BkDiaTracePooled` | Trace | 池化复用 | 89 |
| 44 | `BkDiaTraceBatched` | Trace | 批处理 | 64 |
| 45 | `BkDiaTraceCached` | Trace | 缓存结果 | 87 |
| 46 | `BkDiaTraceStreamed` | Trace | 流式加载 | 105 |
| 47 | `BkDiaTraceShared` | Trace | 共享配置 | 63 |
| 48 | `BkDiaTraceDeterministic` | Trace | 确定性 | 88 |
| 49 | `BkDiaTraceIncremental` | Trace | 增量更新 | 72 |
| 50 | `BkDiaTraceVerified` | Trace | 强校验 | 110 |
| 51 | `BkDiaProfileCompact` | Profile | 紧凑布局 | 83 |
| 52 | `BkDiaProfileFast` | Profile | 热路径优先 | 62 |
| 53 | `BkDiaProfilePooled` | Profile | 池化复用 | 89 |
| 54 | `BkDiaProfileBatched` | Profile | 批处理 | 64 |
| 55 | `BkDiaProfileCached` | Profile | 缓存结果 | 87 |
| 56 | `BkDiaProfileStreamed` | Profile | 流式加载 | 105 |
| 57 | `BkDiaProfileShared` | Profile | 共享配置 | 63 |
| 58 | `BkDiaProfileDeterministic` | Profile | 确定性 | 88 |
| 59 | `BkDiaProfileIncremental` | Profile | 增量更新 | 72 |
| 60 | `BkDiaProfileVerified` | Profile | 强校验 | 110 |
| 61 | `BkDiaAssertCompact` | Assert | 紧凑布局 | 83 |
| 62 | `BkDiaAssertFast` | Assert | 热路径优先 | 62 |
| 63 | `BkDiaAssertPooled` | Assert | 池化复用 | 89 |
| 64 | `BkDiaAssertBatched` | Assert | 批处理 | 64 |
| 65 | `BkDiaAssertCached` | Assert | 缓存结果 | 87 |
| 66 | `BkDiaAssertStreamed` | Assert | 流式加载 | 105 |
| 67 | `BkDiaAssertShared` | Assert | 共享配置 | 63 |
| 68 | `BkDiaAssertDeterministic` | Assert | 确定性 | 88 |
| 69 | `BkDiaAssertIncremental` | Assert | 增量更新 | 72 |
| 70 | `BkDiaAssertVerified` | Assert | 强校验 | 110 |
| 71 | `BkDiaLogCompact` | Log | 紧凑布局 | 83 |
| 72 | `BkDiaLogFast` | Log | 热路径优先 | 62 |
| 73 | `BkDiaLogPooled` | Log | 池化复用 | 89 |
| 74 | `BkDiaLogBatched` | Log | 批处理 | 64 |
| 75 | `BkDiaLogCached` | Log | 缓存结果 | 87 |
| 76 | `BkDiaLogStreamed` | Log | 流式加载 | 105 |
| 77 | `BkDiaLogShared` | Log | 共享配置 | 63 |
| 78 | `BkDiaLogDeterministic` | Log | 确定性 | 88 |
| 79 | `BkDiaLogIncremental` | Log | 增量更新 | 72 |
| 80 | `BkDiaLogVerified` | Log | 强校验 | 110 |
| 81 | `BkDiaHeatmapCompact` | Heatmap | 紧凑布局 | 83 |
| 82 | `BkDiaHeatmapFast` | Heatmap | 热路径优先 | 62 |
| 83 | `BkDiaHeatmapPooled` | Heatmap | 池化复用 | 89 |
| 84 | `BkDiaHeatmapBatched` | Heatmap | 批处理 | 64 |
| 85 | `BkDiaHeatmapCached` | Heatmap | 缓存结果 | 87 |
| 86 | `BkDiaHeatmapStreamed` | Heatmap | 流式加载 | 105 |
| 87 | `BkDiaHeatmapShared` | Heatmap | 共享配置 | 63 |
| 88 | `BkDiaHeatmapDeterministic` | Heatmap | 确定性 | 88 |
| 89 | `BkDiaHeatmapIncremental` | Heatmap | 增量更新 | 72 |
| 90 | `BkDiaHeatmapVerified` | Heatmap | 强校验 | 110 |
| 91 | `BkDiaGaugeCompact` | Gauge | 紧凑布局 | 83 |
| 92 | `BkDiaGaugeFast` | Gauge | 热路径优先 | 62 |
| 93 | `BkDiaGaugePooled` | Gauge | 池化复用 | 89 |
| 94 | `BkDiaGaugeBatched` | Gauge | 批处理 | 64 |
| 95 | `BkDiaGaugeCached` | Gauge | 缓存结果 | 87 |
| 96 | `BkDiaGaugeStreamed` | Gauge | 流式加载 | 105 |
| 97 | `BkDiaGaugeShared` | Gauge | 共享配置 | 63 |
| 98 | `BkDiaGaugeDeterministic` | Gauge | 确定性 | 88 |
| 99 | `BkDiaGaugeIncremental` | Gauge | 增量更新 | 72 |
| 100 | `BkDiaGaugeVerified` | Gauge | 强校验 | 110 |
| 101 | `BkDiaHistogramCompact` | Histogram | 紧凑布局 | 83 |
| 102 | `BkDiaHistogramFast` | Histogram | 热路径优先 | 62 |
| 103 | `BkDiaHistogramPooled` | Histogram | 池化复用 | 89 |
| 104 | `BkDiaHistogramBatched` | Histogram | 批处理 | 64 |
| 105 | `BkDiaHistogramCached` | Histogram | 缓存结果 | 87 |
| 106 | `BkDiaHistogramStreamed` | Histogram | 流式加载 | 105 |
| 107 | `BkDiaHistogramShared` | Histogram | 共享配置 | 63 |
| 108 | `BkDiaHistogramDeterministic` | Histogram | 确定性 | 88 |
| 109 | `BkDiaHistogramIncremental` | Histogram | 增量更新 | 72 |
| 110 | `BkDiaHistogramVerified` | Histogram | 强校验 | 110 |
| 111 | `BkDiaSnapshotCompact` | Snapshot | 紧凑布局 | 83 |
| 112 | `BkDiaSnapshotFast` | Snapshot | 热路径优先 | 62 |
| 113 | `BkDiaSnapshotPooled` | Snapshot | 池化复用 | 89 |
| 114 | `BkDiaSnapshotBatched` | Snapshot | 批处理 | 64 |
| 115 | `BkDiaSnapshotCached` | Snapshot | 缓存结果 | 87 |
| 116 | `BkDiaSnapshotStreamed` | Snapshot | 流式加载 | 105 |
| 117 | `BkDiaSnapshotShared` | Snapshot | 共享配置 | 63 |
| 118 | `BkDiaSnapshotDeterministic` | Snapshot | 确定性 | 88 |
| 119 | `BkDiaSnapshotIncremental` | Snapshot | 增量更新 | 72 |
| 120 | `BkDiaSnapshotVerified` | Snapshot | 强校验 | 110 |
| 121 | `BkDiaWatchdogCompact` | Watchdog | 紧凑布局 | 83 |
| 122 | `BkDiaWatchdogFast` | Watchdog | 热路径优先 | 62 |
| 123 | `BkDiaWatchdogPooled` | Watchdog | 池化复用 | 89 |
| 124 | `BkDiaWatchdogBatched` | Watchdog | 批处理 | 64 |
| 125 | `BkDiaWatchdogCached` | Watchdog | 缓存结果 | 87 |
| 126 | `BkDiaWatchdogStreamed` | Watchdog | 流式加载 | 105 |
| 127 | `BkDiaWatchdogShared` | Watchdog | 共享配置 | 63 |
| 128 | `BkDiaWatchdogDeterministic` | Watchdog | 确定性 | 88 |
| 129 | `BkDiaWatchdogIncremental` | Watchdog | 增量更新 | 72 |
| 130 | `BkDiaWatchdogVerified` | Watchdog | 强校验 | 110 |
| 131 | `BkDiaLeakCompact` | Leak | 紧凑布局 | 83 |
| 132 | `BkDiaLeakFast` | Leak | 热路径优先 | 62 |
| 133 | `BkDiaLeakPooled` | Leak | 池化复用 | 89 |
| 134 | `BkDiaLeakBatched` | Leak | 批处理 | 64 |
| 135 | `BkDiaLeakCached` | Leak | 缓存结果 | 87 |
| 136 | `BkDiaLeakStreamed` | Leak | 流式加载 | 105 |
| 137 | `BkDiaLeakShared` | Leak | 共享配置 | 63 |
| 138 | `BkDiaLeakDeterministic` | Leak | 确定性 | 88 |
| 139 | `BkDiaLeakIncremental` | Leak | 增量更新 | 72 |
| 140 | `BkDiaLeakVerified` | Leak | 强校验 | 110 |
| 141 | `BkDiaAllocationCompact` | Allocation | 紧凑布局 | 83 |
| 142 | `BkDiaAllocationFast` | Allocation | 热路径优先 | 62 |
| 143 | `BkDiaAllocationPooled` | Allocation | 池化复用 | 89 |
| 144 | `BkDiaAllocationBatched` | Allocation | 批处理 | 64 |
| 145 | `BkDiaAllocationCached` | Allocation | 缓存结果 | 87 |
| 146 | `BkDiaAllocationStreamed` | Allocation | 流式加载 | 105 |
| 147 | `BkDiaAllocationShared` | Allocation | 共享配置 | 63 |
| 148 | `BkDiaAllocationDeterministic` | Allocation | 确定性 | 88 |
| 149 | `BkDiaAllocationIncremental` | Allocation | 增量更新 | 72 |
| 150 | `BkDiaAllocationVerified` | Allocation | 强校验 | 110 |
| 151 | `BkDiaFrameCompact` | Frame | 紧凑布局 | 83 |
| 152 | `BkDiaFrameFast` | Frame | 热路径优先 | 62 |
| 153 | `BkDiaFramePooled` | Frame | 池化复用 | 89 |
| 154 | `BkDiaFrameBatched` | Frame | 批处理 | 64 |
| 155 | `BkDiaFrameCached` | Frame | 缓存结果 | 87 |
| 156 | `BkDiaFrameStreamed` | Frame | 流式加载 | 105 |
| 157 | `BkDiaFrameShared` | Frame | 共享配置 | 63 |
| 158 | `BkDiaFrameDeterministic` | Frame | 确定性 | 88 |
| 159 | `BkDiaFrameIncremental` | Frame | 增量更新 | 72 |
| 160 | `BkDiaFrameVerified` | Frame | 强校验 | 110 |
| 161 | `BkDiaStackCompact` | Stack | 紧凑布局 | 83 |
| 162 | `BkDiaStackFast` | Stack | 热路径优先 | 62 |
| 163 | `BkDiaStackPooled` | Stack | 池化复用 | 89 |
| 164 | `BkDiaStackBatched` | Stack | 批处理 | 64 |
| 165 | `BkDiaStackCached` | Stack | 缓存结果 | 87 |
| 166 | `BkDiaStackStreamed` | Stack | 流式加载 | 105 |
| 167 | `BkDiaStackShared` | Stack | 共享配置 | 63 |
| 168 | `BkDiaStackDeterministic` | Stack | 确定性 | 88 |
| 169 | `BkDiaStackIncremental` | Stack | 增量更新 | 72 |
| 170 | `BkDiaStackVerified` | Stack | 强校验 | 110 |
| 171 | `BkDiaSampleCompact` | Sample | 紧凑布局 | 83 |
| 172 | `BkDiaSampleFast` | Sample | 热路径优先 | 62 |
| 173 | `BkDiaSamplePooled` | Sample | 池化复用 | 89 |
| 174 | `BkDiaSampleBatched` | Sample | 批处理 | 64 |
| 175 | `BkDiaSampleCached` | Sample | 缓存结果 | 87 |
| 176 | `BkDiaSampleStreamed` | Sample | 流式加载 | 105 |
| 177 | `BkDiaSampleShared` | Sample | 共享配置 | 63 |
| 178 | `BkDiaSampleDeterministic` | Sample | 确定性 | 88 |
| 179 | `BkDiaSampleIncremental` | Sample | 增量更新 | 72 |
| 180 | `BkDiaSampleVerified` | Sample | 强校验 | 110 |
| 181 | `BkDiaReportCompact` | Report | 紧凑布局 | 83 |
| 182 | `BkDiaReportFast` | Report | 热路径优先 | 62 |
| 183 | `BkDiaReportPooled` | Report | 池化复用 | 89 |
| 184 | `BkDiaReportBatched` | Report | 批处理 | 64 |
| 185 | `BkDiaReportCached` | Report | 缓存结果 | 87 |
| 186 | `BkDiaReportStreamed` | Report | 流式加载 | 105 |
| 187 | `BkDiaReportShared` | Report | 共享配置 | 63 |
| 188 | `BkDiaReportDeterministic` | Report | 确定性 | 88 |
| 189 | `BkDiaReportIncremental` | Report | 增量更新 | 72 |
| 190 | `BkDiaReportVerified` | Report | 强校验 | 110 |
| 191 | `BkDiaThresholdCompact` | Threshold | 紧凑布局 | 83 |
| 192 | `BkDiaThresholdFast` | Threshold | 热路径优先 | 62 |
| 193 | `BkDiaThresholdPooled` | Threshold | 池化复用 | 89 |
| 194 | `BkDiaThresholdBatched` | Threshold | 批处理 | 64 |
| 195 | `BkDiaThresholdCached` | Threshold | 缓存结果 | 87 |
| 196 | `BkDiaThresholdStreamed` | Threshold | 流式加载 | 105 |
| 197 | `BkDiaThresholdShared` | Threshold | 共享配置 | 63 |
| 198 | `BkDiaThresholdDeterministic` | Threshold | 确定性 | 88 |
| 199 | `BkDiaThresholdIncremental` | Threshold | 增量更新 | 72 |
| 200 | `BkDiaThresholdVerified` | Threshold | 强校验 | 110 |

## 逐组件规格

### `BkDiaCounterCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18389066857977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterCompact
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`82274495128774`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33944187249437`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229505239625507`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterBatched
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145691787202391`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterCached
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94696419081426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterStreamed
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271493694441550`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259485166072750`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59885801283556`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaCounterVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Counter / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214377193861588`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaCounterVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59510058999801`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerCompact
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67894577433317`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181128829882397`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68376344079984`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerBatched
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140271331115096`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerCached
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188410022126460`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237731564103420`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95001593183507`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129439655852551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTimerVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Timer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`241583689990098`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTimerVerified
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121596524247773`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerCompact
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133343139714703`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerFast
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198584912120431`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerPooled
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135870337569535`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198672575041380`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerCached
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`911517490975`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170707208944577`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130803472942146`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerDeterministic
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88291210857683`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerIncremental
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaMarkerVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Marker / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234362943718278`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaMarkerVerified
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105921278128511`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257657197591623`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8401323639133`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetPooled
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127747183591070`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetBatched
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203174719453189`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetCached
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94080113509680`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227804731691007`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetShared
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256890611199476`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetDeterministic
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124388823029236`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaBudgetVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Budget / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125405408968724`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaBudgetVerified
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8683079840621`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceCompact
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173447544676686`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceFast
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTracePooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190930182885701`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTracePooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2788550450620`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137294108997427`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceCached
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133186485931253`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90704704572166`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`231642077458347`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceDeterministic
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126620828352048`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaTraceVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Trace / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117892593138596`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaTraceVerified
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54887772912674`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182751143316195`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfilePooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135856309826028`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfilePooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246680449852429`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileBatched
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25860228516699`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81099930611347`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167777401341692`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileShared
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158555683658829`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58565498482599`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileIncremental
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaProfileVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Profile / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106633713411698`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaProfileVerified
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161504861758987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertCompact
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197991616846539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertFast
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180054567035327`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertPooled
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228107708422360`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213754141647583`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertCached
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173475816210034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertStreamed
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5268208694170`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertShared
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200094930585637`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`280946818892338`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertIncremental
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAssertVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Assert / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69983273147669`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAssertVerified
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171188974360263`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogCompact
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100204357170425`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126931606157636`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178538691323739`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238900499883281`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogCached
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109844699793129`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogStreamed
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177463395298475`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48131692701441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33439793459064`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLogVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Log / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170616469569228`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLogVerified
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43186558437610`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapCompact
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71335903397144`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapFast
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65974179870083`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapPooled
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85245726217964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapBatched
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268768054713762`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapCached
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14385937261439`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248153522904677`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137870902273070`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapDeterministic
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23748126078557`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapIncremental
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHeatmapVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Heatmap / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8784359892905`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHeatmapVerified
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3437631846097`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeCompact
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28865921438810`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugePooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42179797160017`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugePooled
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258732168889815`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181995992199622`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeCached
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137433325270260`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeStreamed
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92647516040693`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114576348270346`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183605883891325`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeIncremental
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaGaugeVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Gauge / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224903689675113`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaGaugeVerified
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246300355629203`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35938753057812`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramFast
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276802474632492`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramPooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91373600341707`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274797067160507`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramCached
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212519763258977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93499007976851`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182496170096032`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramDeterministic
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51998390885788`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaHistogramVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Histogram / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51158116627764`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaHistogramVerified
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24766190428668`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotCompact
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99366427198681`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotFast
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269226917372912`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232351424631124`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219108235229934`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotCached
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49645557262121`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotStreamed
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170554385008686`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotShared
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161155251845503`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotDeterministic
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141782788638261`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotIncremental
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSnapshotVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Snapshot / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170848543805157`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSnapshotVerified
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79509199264706`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37208065441868`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogFast
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`32017856408984`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65263720422388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogBatched
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36121800904725`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogCached
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205521870951155`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46645328773627`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogShared
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95898899532593`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogDeterministic
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244500702618216`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogIncremental
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaWatchdogVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Watchdog / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135056574433726`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaWatchdogVerified
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22565342710199`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51074619654462`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakFast
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112447856681138`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakPooled
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115082309772290`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakBatched
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269965605020440`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakCached
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68094009449823`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakStreamed
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1810364774904`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246035644546965`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakDeterministic
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270034889161384`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaLeakVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Leak / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219850448599612`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaLeakVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24083561734487`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18280384179649`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationFast
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70660929524938`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationPooled
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75551149805239`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111174671043939`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48562231754923`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationStreamed
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136880623474550`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationShared
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119243897690554`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationDeterministic
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39092503131613`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationIncremental
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaAllocationVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Allocation / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94653295161431`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaAllocationVerified
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123383720855468`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameCompact
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71192361214442`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFramePooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202638036976793`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFramePooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`331093267539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameBatched
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232395700655403`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameCached
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34432211485283`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38686735081202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameShared
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191701198141573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62826894208603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaFrameVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Frame / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40901099164648`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaFrameVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168234395678084`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackCompact
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260943594233458`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94077687386708`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackPooled
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174287988381047`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackBatched
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`108671970744586`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackCached
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23865573769177`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackStreamed
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277838352606635`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackShared
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272059424291773`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackDeterministic
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132731240777859`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackIncremental
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaStackVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Stack / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172308863888641`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaStackVerified
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2974421967971`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleCompact
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77014949681573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleFast
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSamplePooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102860156760384`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSamplePooled
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70436245193266`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleBatched
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266908837988724`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleCached
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78025431594222`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleStreamed
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113243682802109`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleShared
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167146143052922`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleDeterministic
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277659215183948`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleIncremental
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaSampleVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Sample / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139462519576255`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaSampleVerified
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187870615095759`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportCompact
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131910374984582`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportFast
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46534580130166`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportPooled
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257155331488677`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportBatched
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131327483507642`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportCached
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232180811116448`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportStreamed
Verbose=false
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`52255320207601`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportShared
Samples=256
Window=60
Bucket=0
Priority=0
Version=1
Interval=0.1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`166386779152691`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26092960474888`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportIncremental
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaReportVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Report / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9145144510432`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaReportVerified
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdCompact`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240905104040942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `83`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.498%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdCompact
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `83/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdFast`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218986193954302`（用于校验目录与实现同源）
- 登记预算：CPU ticks `62`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.372%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdFast
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
Bucket=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `62/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdPooled`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34241442569009`（用于校验目录与实现同源）
- 登记预算：CPU ticks `89`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.534%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `Window` | `int` | `60` | frames | 1 .. 65535 | Data | 统计窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Window`：默认值 `60`，序列化键 `Window`，校验规则 范围 1 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdPooled
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
Window=60
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `89/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdBatched`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150288243546715`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdBatched
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `64/88/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdCached`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61458852989798`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdCached
Interval=0.1f
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdStreamed`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182386866829511`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdStreamed
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdShared`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177447351778728`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `Samples` | `int` | `256` | count | 1 .. 1048576 | Budget | 采样容量 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `Samples`：默认值 `256`，序列化键 `Samples`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdShared
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
Samples=256
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `63/80/0`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdDeterministic`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239645880197867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdDeterministic
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdIncremental`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116510159392099`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Depth` | `int` | `4` | - | 0 .. 64 | Data | 跟踪深度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.8f` | - | 0f .. 1f | Budget | 告警阈值 |
| `Verbose` | `bool` | `false` | - | 0 .. 0 | Data | 详细输出 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Depth`：默认值 `4`，序列化键 `Depth`，校验规则 范围 0 .. 64，分组 Data。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.8f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Budget。
- `Verbose`：默认值 `false`，序列化键 `Verbose`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdIncremental
Enabled=true
Limit=16.6f
Depth=4
Tag=""
Threshold=0.8f
Verbose=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkDiaThresholdVerified`

- 命名空间：`YamaEngine.Bricks.Diagnostics`
- 概念 / 变体：Threshold / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`DiagnosticsBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92954631424223`（用于校验目录与实现同源）
- 登记预算：CPU ticks `110`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.66%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Bucket` | `int` | `0` | - | 0 .. 1024 | Data | 直方图桶 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Interval` | `float` | `0.1f` | s | 0.001f .. 600f | Scheduling | 采样间隔 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Limit` | `float` | `16.6f` | ms | 0f .. 1e6f | Budget | 预算上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Bucket`：默认值 `0`，序列化键 `Bucket`，校验规则 范围 0 .. 1024，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Interval`：默认值 `0.1f`，序列化键 `Interval`，校验规则 范围 0.001f .. 600f，分组 Scheduling。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Limit`：默认值 `16.6f`，序列化键 `Limit`，校验规则 范围 0f .. 1e6f，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkDiaThresholdVerified
Bucket=0
Priority=0
Version=1
Interval=0.1f
Enabled=true
Limit=16.6f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `110/80/24`。
- 对应回归用例：`TestBrick_Diagnostics_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

