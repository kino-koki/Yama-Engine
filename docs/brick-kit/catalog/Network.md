# 组件目录 · Network

> 200 个组件，命名空间 `YamaEngine.Bricks.Network`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkNetReplicateCompact` | Replicate | 紧凑布局 | 74 |
| 2 | `BkNetReplicateFast` | Replicate | 热路径优先 | 72 |
| 3 | `BkNetReplicatePooled` | Replicate | 池化复用 | 82 |
| 4 | `BkNetReplicateBatched` | Replicate | 批处理 | 76 |
| 5 | `BkNetReplicateCached` | Replicate | 缓存结果 | 99 |
| 6 | `BkNetReplicateStreamed` | Replicate | 流式加载 | 94 |
| 7 | `BkNetReplicateShared` | Replicate | 共享配置 | 68 |
| 8 | `BkNetReplicateDeterministic` | Replicate | 确定性 | 93 |
| 9 | `BkNetReplicateIncremental` | Replicate | 增量更新 | 69 |
| 10 | `BkNetReplicateVerified` | Replicate | 强校验 | 120 |
| 11 | `BkNetPredictionCompact` | Prediction | 紧凑布局 | 74 |
| 12 | `BkNetPredictionFast` | Prediction | 热路径优先 | 72 |
| 13 | `BkNetPredictionPooled` | Prediction | 池化复用 | 82 |
| 14 | `BkNetPredictionBatched` | Prediction | 批处理 | 76 |
| 15 | `BkNetPredictionCached` | Prediction | 缓存结果 | 99 |
| 16 | `BkNetPredictionStreamed` | Prediction | 流式加载 | 94 |
| 17 | `BkNetPredictionShared` | Prediction | 共享配置 | 68 |
| 18 | `BkNetPredictionDeterministic` | Prediction | 确定性 | 93 |
| 19 | `BkNetPredictionIncremental` | Prediction | 增量更新 | 69 |
| 20 | `BkNetPredictionVerified` | Prediction | 强校验 | 120 |
| 21 | `BkNetLagCompCompact` | LagComp | 紧凑布局 | 74 |
| 22 | `BkNetLagCompFast` | LagComp | 热路径优先 | 72 |
| 23 | `BkNetLagCompPooled` | LagComp | 池化复用 | 82 |
| 24 | `BkNetLagCompBatched` | LagComp | 批处理 | 76 |
| 25 | `BkNetLagCompCached` | LagComp | 缓存结果 | 99 |
| 26 | `BkNetLagCompStreamed` | LagComp | 流式加载 | 94 |
| 27 | `BkNetLagCompShared` | LagComp | 共享配置 | 68 |
| 28 | `BkNetLagCompDeterministic` | LagComp | 确定性 | 93 |
| 29 | `BkNetLagCompIncremental` | LagComp | 增量更新 | 69 |
| 30 | `BkNetLagCompVerified` | LagComp | 强校验 | 120 |
| 31 | `BkNetSnapshotCompact` | Snapshot | 紧凑布局 | 74 |
| 32 | `BkNetSnapshotFast` | Snapshot | 热路径优先 | 72 |
| 33 | `BkNetSnapshotPooled` | Snapshot | 池化复用 | 82 |
| 34 | `BkNetSnapshotBatched` | Snapshot | 批处理 | 76 |
| 35 | `BkNetSnapshotCached` | Snapshot | 缓存结果 | 99 |
| 36 | `BkNetSnapshotStreamed` | Snapshot | 流式加载 | 94 |
| 37 | `BkNetSnapshotShared` | Snapshot | 共享配置 | 68 |
| 38 | `BkNetSnapshotDeterministic` | Snapshot | 确定性 | 93 |
| 39 | `BkNetSnapshotIncremental` | Snapshot | 增量更新 | 69 |
| 40 | `BkNetSnapshotVerified` | Snapshot | 强校验 | 120 |
| 41 | `BkNetInterpolationCompact` | Interpolation | 紧凑布局 | 74 |
| 42 | `BkNetInterpolationFast` | Interpolation | 热路径优先 | 72 |
| 43 | `BkNetInterpolationPooled` | Interpolation | 池化复用 | 82 |
| 44 | `BkNetInterpolationBatched` | Interpolation | 批处理 | 76 |
| 45 | `BkNetInterpolationCached` | Interpolation | 缓存结果 | 99 |
| 46 | `BkNetInterpolationStreamed` | Interpolation | 流式加载 | 94 |
| 47 | `BkNetInterpolationShared` | Interpolation | 共享配置 | 68 |
| 48 | `BkNetInterpolationDeterministic` | Interpolation | 确定性 | 93 |
| 49 | `BkNetInterpolationIncremental` | Interpolation | 增量更新 | 69 |
| 50 | `BkNetInterpolationVerified` | Interpolation | 强校验 | 120 |
| 51 | `BkNetAuthorityCompact` | Authority | 紧凑布局 | 74 |
| 52 | `BkNetAuthorityFast` | Authority | 热路径优先 | 72 |
| 53 | `BkNetAuthorityPooled` | Authority | 池化复用 | 82 |
| 54 | `BkNetAuthorityBatched` | Authority | 批处理 | 76 |
| 55 | `BkNetAuthorityCached` | Authority | 缓存结果 | 99 |
| 56 | `BkNetAuthorityStreamed` | Authority | 流式加载 | 94 |
| 57 | `BkNetAuthorityShared` | Authority | 共享配置 | 68 |
| 58 | `BkNetAuthorityDeterministic` | Authority | 确定性 | 93 |
| 59 | `BkNetAuthorityIncremental` | Authority | 增量更新 | 69 |
| 60 | `BkNetAuthorityVerified` | Authority | 强校验 | 120 |
| 61 | `BkNetSessionCompact` | Session | 紧凑布局 | 74 |
| 62 | `BkNetSessionFast` | Session | 热路径优先 | 72 |
| 63 | `BkNetSessionPooled` | Session | 池化复用 | 82 |
| 64 | `BkNetSessionBatched` | Session | 批处理 | 76 |
| 65 | `BkNetSessionCached` | Session | 缓存结果 | 99 |
| 66 | `BkNetSessionStreamed` | Session | 流式加载 | 94 |
| 67 | `BkNetSessionShared` | Session | 共享配置 | 68 |
| 68 | `BkNetSessionDeterministic` | Session | 确定性 | 93 |
| 69 | `BkNetSessionIncremental` | Session | 增量更新 | 69 |
| 70 | `BkNetSessionVerified` | Session | 强校验 | 120 |
| 71 | `BkNetChannelCompact` | Channel | 紧凑布局 | 74 |
| 72 | `BkNetChannelFast` | Channel | 热路径优先 | 72 |
| 73 | `BkNetChannelPooled` | Channel | 池化复用 | 82 |
| 74 | `BkNetChannelBatched` | Channel | 批处理 | 76 |
| 75 | `BkNetChannelCached` | Channel | 缓存结果 | 99 |
| 76 | `BkNetChannelStreamed` | Channel | 流式加载 | 94 |
| 77 | `BkNetChannelShared` | Channel | 共享配置 | 68 |
| 78 | `BkNetChannelDeterministic` | Channel | 确定性 | 93 |
| 79 | `BkNetChannelIncremental` | Channel | 增量更新 | 69 |
| 80 | `BkNetChannelVerified` | Channel | 强校验 | 120 |
| 81 | `BkNetBandwidthCompact` | Bandwidth | 紧凑布局 | 74 |
| 82 | `BkNetBandwidthFast` | Bandwidth | 热路径优先 | 72 |
| 83 | `BkNetBandwidthPooled` | Bandwidth | 池化复用 | 82 |
| 84 | `BkNetBandwidthBatched` | Bandwidth | 批处理 | 76 |
| 85 | `BkNetBandwidthCached` | Bandwidth | 缓存结果 | 99 |
| 86 | `BkNetBandwidthStreamed` | Bandwidth | 流式加载 | 94 |
| 87 | `BkNetBandwidthShared` | Bandwidth | 共享配置 | 68 |
| 88 | `BkNetBandwidthDeterministic` | Bandwidth | 确定性 | 93 |
| 89 | `BkNetBandwidthIncremental` | Bandwidth | 增量更新 | 69 |
| 90 | `BkNetBandwidthVerified` | Bandwidth | 强校验 | 120 |
| 91 | `BkNetLatencyCompact` | Latency | 紧凑布局 | 74 |
| 92 | `BkNetLatencyFast` | Latency | 热路径优先 | 72 |
| 93 | `BkNetLatencyPooled` | Latency | 池化复用 | 82 |
| 94 | `BkNetLatencyBatched` | Latency | 批处理 | 76 |
| 95 | `BkNetLatencyCached` | Latency | 缓存结果 | 99 |
| 96 | `BkNetLatencyStreamed` | Latency | 流式加载 | 94 |
| 97 | `BkNetLatencyShared` | Latency | 共享配置 | 68 |
| 98 | `BkNetLatencyDeterministic` | Latency | 确定性 | 93 |
| 99 | `BkNetLatencyIncremental` | Latency | 增量更新 | 69 |
| 100 | `BkNetLatencyVerified` | Latency | 强校验 | 120 |
| 101 | `BkNetRollbackCompact` | Rollback | 紧凑布局 | 74 |
| 102 | `BkNetRollbackFast` | Rollback | 热路径优先 | 72 |
| 103 | `BkNetRollbackPooled` | Rollback | 池化复用 | 82 |
| 104 | `BkNetRollbackBatched` | Rollback | 批处理 | 76 |
| 105 | `BkNetRollbackCached` | Rollback | 缓存结果 | 99 |
| 106 | `BkNetRollbackStreamed` | Rollback | 流式加载 | 94 |
| 107 | `BkNetRollbackShared` | Rollback | 共享配置 | 68 |
| 108 | `BkNetRollbackDeterministic` | Rollback | 确定性 | 93 |
| 109 | `BkNetRollbackIncremental` | Rollback | 增量更新 | 69 |
| 110 | `BkNetRollbackVerified` | Rollback | 强校验 | 120 |
| 111 | `BkNetDeltaCompact` | Delta | 紧凑布局 | 74 |
| 112 | `BkNetDeltaFast` | Delta | 热路径优先 | 72 |
| 113 | `BkNetDeltaPooled` | Delta | 池化复用 | 82 |
| 114 | `BkNetDeltaBatched` | Delta | 批处理 | 76 |
| 115 | `BkNetDeltaCached` | Delta | 缓存结果 | 99 |
| 116 | `BkNetDeltaStreamed` | Delta | 流式加载 | 94 |
| 117 | `BkNetDeltaShared` | Delta | 共享配置 | 68 |
| 118 | `BkNetDeltaDeterministic` | Delta | 确定性 | 93 |
| 119 | `BkNetDeltaIncremental` | Delta | 增量更新 | 69 |
| 120 | `BkNetDeltaVerified` | Delta | 强校验 | 120 |
| 121 | `BkNetHeartbeatCompact` | Heartbeat | 紧凑布局 | 74 |
| 122 | `BkNetHeartbeatFast` | Heartbeat | 热路径优先 | 72 |
| 123 | `BkNetHeartbeatPooled` | Heartbeat | 池化复用 | 82 |
| 124 | `BkNetHeartbeatBatched` | Heartbeat | 批处理 | 76 |
| 125 | `BkNetHeartbeatCached` | Heartbeat | 缓存结果 | 99 |
| 126 | `BkNetHeartbeatStreamed` | Heartbeat | 流式加载 | 94 |
| 127 | `BkNetHeartbeatShared` | Heartbeat | 共享配置 | 68 |
| 128 | `BkNetHeartbeatDeterministic` | Heartbeat | 确定性 | 93 |
| 129 | `BkNetHeartbeatIncremental` | Heartbeat | 增量更新 | 69 |
| 130 | `BkNetHeartbeatVerified` | Heartbeat | 强校验 | 120 |
| 131 | `BkNetHandshakeCompact` | Handshake | 紧凑布局 | 74 |
| 132 | `BkNetHandshakeFast` | Handshake | 热路径优先 | 72 |
| 133 | `BkNetHandshakePooled` | Handshake | 池化复用 | 82 |
| 134 | `BkNetHandshakeBatched` | Handshake | 批处理 | 76 |
| 135 | `BkNetHandshakeCached` | Handshake | 缓存结果 | 99 |
| 136 | `BkNetHandshakeStreamed` | Handshake | 流式加载 | 94 |
| 137 | `BkNetHandshakeShared` | Handshake | 共享配置 | 68 |
| 138 | `BkNetHandshakeDeterministic` | Handshake | 确定性 | 93 |
| 139 | `BkNetHandshakeIncremental` | Handshake | 增量更新 | 69 |
| 140 | `BkNetHandshakeVerified` | Handshake | 强校验 | 120 |
| 141 | `BkNetMatchCompact` | Match | 紧凑布局 | 74 |
| 142 | `BkNetMatchFast` | Match | 热路径优先 | 72 |
| 143 | `BkNetMatchPooled` | Match | 池化复用 | 82 |
| 144 | `BkNetMatchBatched` | Match | 批处理 | 76 |
| 145 | `BkNetMatchCached` | Match | 缓存结果 | 99 |
| 146 | `BkNetMatchStreamed` | Match | 流式加载 | 94 |
| 147 | `BkNetMatchShared` | Match | 共享配置 | 68 |
| 148 | `BkNetMatchDeterministic` | Match | 确定性 | 93 |
| 149 | `BkNetMatchIncremental` | Match | 增量更新 | 69 |
| 150 | `BkNetMatchVerified` | Match | 强校验 | 120 |
| 151 | `BkNetTransportCompact` | Transport | 紧凑布局 | 74 |
| 152 | `BkNetTransportFast` | Transport | 热路径优先 | 72 |
| 153 | `BkNetTransportPooled` | Transport | 池化复用 | 82 |
| 154 | `BkNetTransportBatched` | Transport | 批处理 | 76 |
| 155 | `BkNetTransportCached` | Transport | 缓存结果 | 99 |
| 156 | `BkNetTransportStreamed` | Transport | 流式加载 | 94 |
| 157 | `BkNetTransportShared` | Transport | 共享配置 | 68 |
| 158 | `BkNetTransportDeterministic` | Transport | 确定性 | 93 |
| 159 | `BkNetTransportIncremental` | Transport | 增量更新 | 69 |
| 160 | `BkNetTransportVerified` | Transport | 强校验 | 120 |
| 161 | `BkNetSerializerCompact` | Serializer | 紧凑布局 | 74 |
| 162 | `BkNetSerializerFast` | Serializer | 热路径优先 | 72 |
| 163 | `BkNetSerializerPooled` | Serializer | 池化复用 | 82 |
| 164 | `BkNetSerializerBatched` | Serializer | 批处理 | 76 |
| 165 | `BkNetSerializerCached` | Serializer | 缓存结果 | 99 |
| 166 | `BkNetSerializerStreamed` | Serializer | 流式加载 | 94 |
| 167 | `BkNetSerializerShared` | Serializer | 共享配置 | 68 |
| 168 | `BkNetSerializerDeterministic` | Serializer | 确定性 | 93 |
| 169 | `BkNetSerializerIncremental` | Serializer | 增量更新 | 69 |
| 170 | `BkNetSerializerVerified` | Serializer | 强校验 | 120 |
| 171 | `BkNetPriorityCompact` | Priority | 紧凑布局 | 74 |
| 172 | `BkNetPriorityFast` | Priority | 热路径优先 | 72 |
| 173 | `BkNetPriorityPooled` | Priority | 池化复用 | 82 |
| 174 | `BkNetPriorityBatched` | Priority | 批处理 | 76 |
| 175 | `BkNetPriorityCached` | Priority | 缓存结果 | 99 |
| 176 | `BkNetPriorityStreamed` | Priority | 流式加载 | 94 |
| 177 | `BkNetPriorityShared` | Priority | 共享配置 | 68 |
| 178 | `BkNetPriorityDeterministic` | Priority | 确定性 | 93 |
| 179 | `BkNetPriorityIncremental` | Priority | 增量更新 | 69 |
| 180 | `BkNetPriorityVerified` | Priority | 强校验 | 120 |
| 181 | `BkNetReliabilityCompact` | Reliability | 紧凑布局 | 74 |
| 182 | `BkNetReliabilityFast` | Reliability | 热路径优先 | 72 |
| 183 | `BkNetReliabilityPooled` | Reliability | 池化复用 | 82 |
| 184 | `BkNetReliabilityBatched` | Reliability | 批处理 | 76 |
| 185 | `BkNetReliabilityCached` | Reliability | 缓存结果 | 99 |
| 186 | `BkNetReliabilityStreamed` | Reliability | 流式加载 | 94 |
| 187 | `BkNetReliabilityShared` | Reliability | 共享配置 | 68 |
| 188 | `BkNetReliabilityDeterministic` | Reliability | 确定性 | 93 |
| 189 | `BkNetReliabilityIncremental` | Reliability | 增量更新 | 69 |
| 190 | `BkNetReliabilityVerified` | Reliability | 强校验 | 120 |
| 191 | `BkNetClockCompact` | Clock | 紧凑布局 | 74 |
| 192 | `BkNetClockFast` | Clock | 热路径优先 | 72 |
| 193 | `BkNetClockPooled` | Clock | 池化复用 | 82 |
| 194 | `BkNetClockBatched` | Clock | 批处理 | 76 |
| 195 | `BkNetClockCached` | Clock | 缓存结果 | 99 |
| 196 | `BkNetClockStreamed` | Clock | 流式加载 | 94 |
| 197 | `BkNetClockShared` | Clock | 共享配置 | 68 |
| 198 | `BkNetClockDeterministic` | Clock | 确定性 | 93 |
| 199 | `BkNetClockIncremental` | Clock | 增量更新 | 69 |
| 200 | `BkNetClockVerified` | Clock | 强校验 | 120 |

## 逐组件规格

### `BkNetReplicateCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23486557653397`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3091298018257`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateFast
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicatePooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233289188341932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicatePooled
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100615110130827`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198744646115262`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141901234846167`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateStreamed
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21795170755274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateShared
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61764414578599`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateDeterministic
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68200700851271`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateIncremental
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReplicateVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Replicate / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244136197913983`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReplicateVerified
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86230323227120`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionCompact
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54577088080671`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionFast
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178955103523219`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionPooled
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225668280744735`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247013067883363`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135641359972961`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262052653150947`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionShared
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84550011512754`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionDeterministic
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200759166261667`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionIncremental
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPredictionVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Prediction / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250823792189149`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPredictionVerified
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215732048682109`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68427085042606`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompFast
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109172609787220`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompPooled
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261173853447176`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompBatched
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238565852404163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompCached
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194003759401910`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompStreamed
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240780189615893`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompShared
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111539950669684`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27673422094280`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompIncremental
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLagCompVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：LagComp / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124424413608653`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLagCompVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256011804199882`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotCompact
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163077688204889`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78453583498589`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotPooled
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`152241403471695`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotBatched
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88289909336693`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264701889122122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257936453273959`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137976249844599`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47884434805116`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSnapshotVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Snapshot / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202280650306064`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSnapshotVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239028423265978`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationCompact
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199674015113932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationFast
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276906556178202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationPooled
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`227078941593570`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationBatched
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33144221568361`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationCached
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5650748571619`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264404467368951`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationShared
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207954701440326`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationDeterministic
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199894382583069`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetInterpolationVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Interpolation / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234296837670809`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetInterpolationVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51228801376933`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59458188255858`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58225937307988`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityPooled
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`52488465388164`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityBatched
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111445628495062`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityCached
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`20582912181163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270350995092032`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45362240728`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`20255326478673`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetAuthorityVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Authority / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`223444455511710`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetAuthorityVerified
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75138578202456`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionCompact
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125409220427018`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionFast
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95636248566850`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionPooled
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232201029388595`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34417690290308`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionCached
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199343712310024`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionStreamed
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226670442772696`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionShared
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203919728795567`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`220719684351317`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSessionVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Session / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129712355134920`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSessionVerified
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172346425372496`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelCompact
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153920554070995`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelFast
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186048211033751`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelPooled
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59153499787708`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelBatched
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93075161062793`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145428429623237`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68524776758336`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2074208707678`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelDeterministic
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163497258941099`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelIncremental
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetChannelVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Channel / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139787482670373`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetChannelVerified
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42248087503179`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33347178322544`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthFast
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49908616632082`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthPooled
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18776943043274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256583169133636`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthCached
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198971215297441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthStreamed
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13262336279099`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthShared
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40554310687189`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188004247714560`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetBandwidthVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Bandwidth / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161555959022401`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetBandwidthVerified
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173521396400355`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79248764544345`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyFast
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198745108728925`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`184469263568373`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147433335516606`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198463168310519`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyStreamed
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277912915667388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90763738675312`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyDeterministic
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207375382988664`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetLatencyVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Latency / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35661047119470`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetLatencyVerified
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168943665885467`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackCompact
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232220572896314`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackFast
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173794503684464`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackPooled
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`15200240259461`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackBatched
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236238476829512`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackCached
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229653435217378`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73918237144392`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27645736074909`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackDeterministic
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91488427656085`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackIncremental
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetRollbackVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Rollback / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271630784393165`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetRollbackVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219918776917303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaCompact
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198203386138303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaFast
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276701204664932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaPooled
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49806193489622`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122436210168922`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaCached
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141248666780002`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50904629961967`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274100494184903`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229014425666374`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaIncremental
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetDeltaVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Delta / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97275879457640`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetDeltaVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187983065504989`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266331756597197`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159325123335501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatPooled
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86371518555501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199399216676418`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67840083580492`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatStreamed
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68341075110384`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142853087641172`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatDeterministic
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`184298484894408`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatIncremental
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHeartbeatVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Heartbeat / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278666475061520`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHeartbeatVerified
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140384871029862`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeCompact
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101446570847416`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeFast
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakePooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47654847814253`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakePooled
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114831375207899`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19582281445587`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeCached
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66934502022598`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61206169927043`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeShared
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189989131802175`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168552053712921`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetHandshakeVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Handshake / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34253682499948`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetHandshakeVerified
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183848081527977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchCompact
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194425047425346`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54282210596125`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123011608528283`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchBatched
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165602372723659`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128640935516502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchStreamed
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96782711011196`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchShared
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`223385916410087`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchDeterministic
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90075379350890`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchIncremental
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetMatchVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Match / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107191595452613`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetMatchVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24112234411179`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportCompact
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10345860670613`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportFast
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200718187688331`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportPooled
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`120721926746902`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportBatched
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121862086017869`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportCached
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138517841068509`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportStreamed
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237120033564997`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportShared
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172091164970341`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240370323165862`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportIncremental
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetTransportVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Transport / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30921356396687`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetTransportVerified
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8374800324376`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerCompact
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234497883416196`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerFast
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`32478762885534`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerPooled
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129332140547802`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerBatched
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11531798704603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerCached
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270435217720258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerStreamed
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175162569318684`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerShared
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79770174683763`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerDeterministic
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63292133559725`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetSerializerVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Serializer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`52454700092777`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetSerializerVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210940648481082`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityCompact
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245955110009631`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityFast
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189951442491506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityPooled
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119090863964854`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityBatched
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160733588400633`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityCached
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129281500642087`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityStreamed
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51767901269611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityShared
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216493525622217`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityDeterministic
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111946563542611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityIncremental
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetPriorityVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Priority / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43151828128881`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetPriorityVerified
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94981729429192`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityCompact
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190919260885530`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityFast
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28822217364265`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityPooled
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87355245879470`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityBatched
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97819409709111`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityCached
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234175546419696`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityStreamed
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192774821760566`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityShared
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216450952760113`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityDeterministic
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`193061469110565`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityIncremental
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetReliabilityVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Reliability / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124964469789629`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetReliabilityVerified
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockCompact`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76280811066085`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockCompact
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockFast`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`120610287733801`（用于校验目录与实现同源）
- 登记预算：CPU ticks `72`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.432%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockFast
Window=8
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `72/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockPooled`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`4749312236102`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockPooled
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockBatched`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111567300987489`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockBatched
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `76/88/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockCached`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44286673923918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockCached
Sequence=0
Channel=0
Priority=0
Version=1
Timeout=5f
Retries=3
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockStreamed`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81596950071377`（用于校验目录与实现同源）
- 登记预算：CPU ticks `94`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.564%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockStreamed
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `94/88/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockShared`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74923266148792`（用于校验目录与实现同源）
- 登记预算：CPU ticks `68`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.408%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 发送优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Timeout` | `float` | `5f` | s | 0f .. 600f | Transport | 超时 |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Timeout`：默认值 `5f`，序列化键 `Timeout`，校验规则 范围 0f .. 600f，分组 Transport。
- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockShared
Priority=0
Version=1
Timeout=5f
Retries=3
Rate=20
Threshold=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `68/80/0`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockDeterministic`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102597474466978`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `Channel` | `int` | `0` | - | 0 .. 255 | Data | 通道号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Channel`：默认值 `0`，序列化键 `Channel`，校验规则 范围 0 .. 255，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockDeterministic
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
Channel=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `93/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockIncremental`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240137204010725`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Window` | `int` | `8` | frames | 1 .. 1024 | Transport | 回滚窗口 |
| `Sequence` | `int` | `0` | - | 0 .. 1073741824 | Data | 序列号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Window`：默认值 `8`，序列化键 `Window`，校验规则 范围 1 .. 1024，分组 Transport。
- `Sequence`：默认值 `0`，序列化键 `Sequence`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockIncremental
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Window=8
Sequence=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkNetClockVerified`

- 命名空间：`YamaEngine.Bricks.Network`
- 概念 / 变体：Clock / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`NetworkBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29023570595347`（用于校验目录与实现同源）
- 登记预算：CPU ticks `120`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.72%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Retries` | `int` | `3` | count | 0 .. 64 | Transport | 重试次数 |
| `Rate` | `int` | `20` | Hz | 1 .. 240 | Transport | 发送频率 |
| `Threshold` | `float` | `0.01f` | - | 0f .. 1f | Transport | 增量阈值 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BudgetBytes` | `int` | `1400` | bytes | 0 .. 1048576 | Budget | 单包预算 |
| `Reliable` | `bool` | `false` | - | 0 .. 0 | Data | 可靠传输 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Retries`：默认值 `3`，序列化键 `Retries`，校验规则 范围 0 .. 64，分组 Transport。
- `Rate`：默认值 `20`，序列化键 `Rate`，校验规则 范围 1 .. 240，分组 Transport。
- `Threshold`：默认值 `0.01f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Transport。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BudgetBytes`：默认值 `1400`，序列化键 `BudgetBytes`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Reliable`：默认值 `false`，序列化键 `Reliable`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkNetClockVerified
Retries=3
Rate=20
Threshold=0.01f
Tag=""
BudgetBytes=1400
Reliable=false
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `120/80/24`。
- 对应回归用例：`TestBrick_Network_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

