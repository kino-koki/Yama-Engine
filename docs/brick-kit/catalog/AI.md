# 组件目录 · AI

> 200 个组件，命名空间 `YamaEngine.Bricks.AI`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkAIxBehaviorCompact` | Behavior | 紧凑布局 | 82 |
| 2 | `BkAIxBehaviorFast` | Behavior | 热路径优先 | 69 |
| 3 | `BkAIxBehaviorPooled` | Behavior | 池化复用 | 88 |
| 4 | `BkAIxBehaviorBatched` | Behavior | 批处理 | 67 |
| 5 | `BkAIxBehaviorCached` | Behavior | 缓存结果 | 87 |
| 6 | `BkAIxBehaviorStreamed` | Behavior | 流式加载 | 99 |
| 7 | `BkAIxBehaviorShared` | Behavior | 共享配置 | 53 |
| 8 | `BkAIxBehaviorDeterministic` | Behavior | 确定性 | 86 |
| 9 | `BkAIxBehaviorIncremental` | Behavior | 增量更新 | 70 |
| 10 | `BkAIxBehaviorVerified` | Behavior | 强校验 | 116 |
| 11 | `BkAIxNavigatorCompact` | Navigator | 紧凑布局 | 82 |
| 12 | `BkAIxNavigatorFast` | Navigator | 热路径优先 | 69 |
| 13 | `BkAIxNavigatorPooled` | Navigator | 池化复用 | 88 |
| 14 | `BkAIxNavigatorBatched` | Navigator | 批处理 | 67 |
| 15 | `BkAIxNavigatorCached` | Navigator | 缓存结果 | 87 |
| 16 | `BkAIxNavigatorStreamed` | Navigator | 流式加载 | 99 |
| 17 | `BkAIxNavigatorShared` | Navigator | 共享配置 | 53 |
| 18 | `BkAIxNavigatorDeterministic` | Navigator | 确定性 | 86 |
| 19 | `BkAIxNavigatorIncremental` | Navigator | 增量更新 | 70 |
| 20 | `BkAIxNavigatorVerified` | Navigator | 强校验 | 116 |
| 21 | `BkAIxPerceptionCompact` | Perception | 紧凑布局 | 82 |
| 22 | `BkAIxPerceptionFast` | Perception | 热路径优先 | 69 |
| 23 | `BkAIxPerceptionPooled` | Perception | 池化复用 | 88 |
| 24 | `BkAIxPerceptionBatched` | Perception | 批处理 | 67 |
| 25 | `BkAIxPerceptionCached` | Perception | 缓存结果 | 87 |
| 26 | `BkAIxPerceptionStreamed` | Perception | 流式加载 | 99 |
| 27 | `BkAIxPerceptionShared` | Perception | 共享配置 | 53 |
| 28 | `BkAIxPerceptionDeterministic` | Perception | 确定性 | 86 |
| 29 | `BkAIxPerceptionIncremental` | Perception | 增量更新 | 70 |
| 30 | `BkAIxPerceptionVerified` | Perception | 强校验 | 116 |
| 31 | `BkAIxMemoryCompact` | Memory | 紧凑布局 | 82 |
| 32 | `BkAIxMemoryFast` | Memory | 热路径优先 | 69 |
| 33 | `BkAIxMemoryPooled` | Memory | 池化复用 | 88 |
| 34 | `BkAIxMemoryBatched` | Memory | 批处理 | 67 |
| 35 | `BkAIxMemoryCached` | Memory | 缓存结果 | 87 |
| 36 | `BkAIxMemoryStreamed` | Memory | 流式加载 | 99 |
| 37 | `BkAIxMemoryShared` | Memory | 共享配置 | 53 |
| 38 | `BkAIxMemoryDeterministic` | Memory | 确定性 | 86 |
| 39 | `BkAIxMemoryIncremental` | Memory | 增量更新 | 70 |
| 40 | `BkAIxMemoryVerified` | Memory | 强校验 | 116 |
| 41 | `BkAIxGoalCompact` | Goal | 紧凑布局 | 82 |
| 42 | `BkAIxGoalFast` | Goal | 热路径优先 | 69 |
| 43 | `BkAIxGoalPooled` | Goal | 池化复用 | 88 |
| 44 | `BkAIxGoalBatched` | Goal | 批处理 | 67 |
| 45 | `BkAIxGoalCached` | Goal | 缓存结果 | 87 |
| 46 | `BkAIxGoalStreamed` | Goal | 流式加载 | 99 |
| 47 | `BkAIxGoalShared` | Goal | 共享配置 | 53 |
| 48 | `BkAIxGoalDeterministic` | Goal | 确定性 | 86 |
| 49 | `BkAIxGoalIncremental` | Goal | 增量更新 | 70 |
| 50 | `BkAIxGoalVerified` | Goal | 强校验 | 116 |
| 51 | `BkAIxPlannerCompact` | Planner | 紧凑布局 | 82 |
| 52 | `BkAIxPlannerFast` | Planner | 热路径优先 | 69 |
| 53 | `BkAIxPlannerPooled` | Planner | 池化复用 | 88 |
| 54 | `BkAIxPlannerBatched` | Planner | 批处理 | 67 |
| 55 | `BkAIxPlannerCached` | Planner | 缓存结果 | 87 |
| 56 | `BkAIxPlannerStreamed` | Planner | 流式加载 | 99 |
| 57 | `BkAIxPlannerShared` | Planner | 共享配置 | 53 |
| 58 | `BkAIxPlannerDeterministic` | Planner | 确定性 | 86 |
| 59 | `BkAIxPlannerIncremental` | Planner | 增量更新 | 70 |
| 60 | `BkAIxPlannerVerified` | Planner | 强校验 | 116 |
| 61 | `BkAIxBlackboardCompact` | Blackboard | 紧凑布局 | 82 |
| 62 | `BkAIxBlackboardFast` | Blackboard | 热路径优先 | 69 |
| 63 | `BkAIxBlackboardPooled` | Blackboard | 池化复用 | 88 |
| 64 | `BkAIxBlackboardBatched` | Blackboard | 批处理 | 67 |
| 65 | `BkAIxBlackboardCached` | Blackboard | 缓存结果 | 87 |
| 66 | `BkAIxBlackboardStreamed` | Blackboard | 流式加载 | 99 |
| 67 | `BkAIxBlackboardShared` | Blackboard | 共享配置 | 53 |
| 68 | `BkAIxBlackboardDeterministic` | Blackboard | 确定性 | 86 |
| 69 | `BkAIxBlackboardIncremental` | Blackboard | 增量更新 | 70 |
| 70 | `BkAIxBlackboardVerified` | Blackboard | 强校验 | 116 |
| 71 | `BkAIxSelectorCompact` | Selector | 紧凑布局 | 82 |
| 72 | `BkAIxSelectorFast` | Selector | 热路径优先 | 69 |
| 73 | `BkAIxSelectorPooled` | Selector | 池化复用 | 88 |
| 74 | `BkAIxSelectorBatched` | Selector | 批处理 | 67 |
| 75 | `BkAIxSelectorCached` | Selector | 缓存结果 | 87 |
| 76 | `BkAIxSelectorStreamed` | Selector | 流式加载 | 99 |
| 77 | `BkAIxSelectorShared` | Selector | 共享配置 | 53 |
| 78 | `BkAIxSelectorDeterministic` | Selector | 确定性 | 86 |
| 79 | `BkAIxSelectorIncremental` | Selector | 增量更新 | 70 |
| 80 | `BkAIxSelectorVerified` | Selector | 强校验 | 116 |
| 81 | `BkAIxSequenceCompact` | Sequence | 紧凑布局 | 82 |
| 82 | `BkAIxSequenceFast` | Sequence | 热路径优先 | 69 |
| 83 | `BkAIxSequencePooled` | Sequence | 池化复用 | 88 |
| 84 | `BkAIxSequenceBatched` | Sequence | 批处理 | 67 |
| 85 | `BkAIxSequenceCached` | Sequence | 缓存结果 | 87 |
| 86 | `BkAIxSequenceStreamed` | Sequence | 流式加载 | 99 |
| 87 | `BkAIxSequenceShared` | Sequence | 共享配置 | 53 |
| 88 | `BkAIxSequenceDeterministic` | Sequence | 确定性 | 86 |
| 89 | `BkAIxSequenceIncremental` | Sequence | 增量更新 | 70 |
| 90 | `BkAIxSequenceVerified` | Sequence | 强校验 | 116 |
| 91 | `BkAIxDecisionCompact` | Decision | 紧凑布局 | 82 |
| 92 | `BkAIxDecisionFast` | Decision | 热路径优先 | 69 |
| 93 | `BkAIxDecisionPooled` | Decision | 池化复用 | 88 |
| 94 | `BkAIxDecisionBatched` | Decision | 批处理 | 67 |
| 95 | `BkAIxDecisionCached` | Decision | 缓存结果 | 87 |
| 96 | `BkAIxDecisionStreamed` | Decision | 流式加载 | 99 |
| 97 | `BkAIxDecisionShared` | Decision | 共享配置 | 53 |
| 98 | `BkAIxDecisionDeterministic` | Decision | 确定性 | 86 |
| 99 | `BkAIxDecisionIncremental` | Decision | 增量更新 | 70 |
| 100 | `BkAIxDecisionVerified` | Decision | 强校验 | 116 |
| 101 | `BkAIxPatrolCompact` | Patrol | 紧凑布局 | 82 |
| 102 | `BkAIxPatrolFast` | Patrol | 热路径优先 | 69 |
| 103 | `BkAIxPatrolPooled` | Patrol | 池化复用 | 88 |
| 104 | `BkAIxPatrolBatched` | Patrol | 批处理 | 67 |
| 105 | `BkAIxPatrolCached` | Patrol | 缓存结果 | 87 |
| 106 | `BkAIxPatrolStreamed` | Patrol | 流式加载 | 99 |
| 107 | `BkAIxPatrolShared` | Patrol | 共享配置 | 53 |
| 108 | `BkAIxPatrolDeterministic` | Patrol | 确定性 | 86 |
| 109 | `BkAIxPatrolIncremental` | Patrol | 增量更新 | 70 |
| 110 | `BkAIxPatrolVerified` | Patrol | 强校验 | 116 |
| 111 | `BkAIxSquadCompact` | Squad | 紧凑布局 | 82 |
| 112 | `BkAIxSquadFast` | Squad | 热路径优先 | 69 |
| 113 | `BkAIxSquadPooled` | Squad | 池化复用 | 88 |
| 114 | `BkAIxSquadBatched` | Squad | 批处理 | 67 |
| 115 | `BkAIxSquadCached` | Squad | 缓存结果 | 87 |
| 116 | `BkAIxSquadStreamed` | Squad | 流式加载 | 99 |
| 117 | `BkAIxSquadShared` | Squad | 共享配置 | 53 |
| 118 | `BkAIxSquadDeterministic` | Squad | 确定性 | 86 |
| 119 | `BkAIxSquadIncremental` | Squad | 增量更新 | 70 |
| 120 | `BkAIxSquadVerified` | Squad | 强校验 | 116 |
| 121 | `BkAIxThreatCompact` | Threat | 紧凑布局 | 82 |
| 122 | `BkAIxThreatFast` | Threat | 热路径优先 | 69 |
| 123 | `BkAIxThreatPooled` | Threat | 池化复用 | 88 |
| 124 | `BkAIxThreatBatched` | Threat | 批处理 | 67 |
| 125 | `BkAIxThreatCached` | Threat | 缓存结果 | 87 |
| 126 | `BkAIxThreatStreamed` | Threat | 流式加载 | 99 |
| 127 | `BkAIxThreatShared` | Threat | 共享配置 | 53 |
| 128 | `BkAIxThreatDeterministic` | Threat | 确定性 | 86 |
| 129 | `BkAIxThreatIncremental` | Threat | 增量更新 | 70 |
| 130 | `BkAIxThreatVerified` | Threat | 强校验 | 116 |
| 131 | `BkAIxUtilityCompact` | Utility | 紧凑布局 | 82 |
| 132 | `BkAIxUtilityFast` | Utility | 热路径优先 | 69 |
| 133 | `BkAIxUtilityPooled` | Utility | 池化复用 | 88 |
| 134 | `BkAIxUtilityBatched` | Utility | 批处理 | 67 |
| 135 | `BkAIxUtilityCached` | Utility | 缓存结果 | 87 |
| 136 | `BkAIxUtilityStreamed` | Utility | 流式加载 | 99 |
| 137 | `BkAIxUtilityShared` | Utility | 共享配置 | 53 |
| 138 | `BkAIxUtilityDeterministic` | Utility | 确定性 | 86 |
| 139 | `BkAIxUtilityIncremental` | Utility | 增量更新 | 70 |
| 140 | `BkAIxUtilityVerified` | Utility | 强校验 | 116 |
| 141 | `BkAIxLearningCompact` | Learning | 紧凑布局 | 82 |
| 142 | `BkAIxLearningFast` | Learning | 热路径优先 | 69 |
| 143 | `BkAIxLearningPooled` | Learning | 池化复用 | 88 |
| 144 | `BkAIxLearningBatched` | Learning | 批处理 | 67 |
| 145 | `BkAIxLearningCached` | Learning | 缓存结果 | 87 |
| 146 | `BkAIxLearningStreamed` | Learning | 流式加载 | 99 |
| 147 | `BkAIxLearningShared` | Learning | 共享配置 | 53 |
| 148 | `BkAIxLearningDeterministic` | Learning | 确定性 | 86 |
| 149 | `BkAIxLearningIncremental` | Learning | 增量更新 | 70 |
| 150 | `BkAIxLearningVerified` | Learning | 强校验 | 116 |
| 151 | `BkAIxDialogueCompact` | Dialogue | 紧凑布局 | 82 |
| 152 | `BkAIxDialogueFast` | Dialogue | 热路径优先 | 69 |
| 153 | `BkAIxDialoguePooled` | Dialogue | 池化复用 | 88 |
| 154 | `BkAIxDialogueBatched` | Dialogue | 批处理 | 67 |
| 155 | `BkAIxDialogueCached` | Dialogue | 缓存结果 | 87 |
| 156 | `BkAIxDialogueStreamed` | Dialogue | 流式加载 | 99 |
| 157 | `BkAIxDialogueShared` | Dialogue | 共享配置 | 53 |
| 158 | `BkAIxDialogueDeterministic` | Dialogue | 确定性 | 86 |
| 159 | `BkAIxDialogueIncremental` | Dialogue | 增量更新 | 70 |
| 160 | `BkAIxDialogueVerified` | Dialogue | 强校验 | 116 |
| 161 | `BkAIxScheduleCompact` | Schedule | 紧凑布局 | 82 |
| 162 | `BkAIxScheduleFast` | Schedule | 热路径优先 | 69 |
| 163 | `BkAIxSchedulePooled` | Schedule | 池化复用 | 88 |
| 164 | `BkAIxScheduleBatched` | Schedule | 批处理 | 67 |
| 165 | `BkAIxScheduleCached` | Schedule | 缓存结果 | 87 |
| 166 | `BkAIxScheduleStreamed` | Schedule | 流式加载 | 99 |
| 167 | `BkAIxScheduleShared` | Schedule | 共享配置 | 53 |
| 168 | `BkAIxScheduleDeterministic` | Schedule | 确定性 | 86 |
| 169 | `BkAIxScheduleIncremental` | Schedule | 增量更新 | 70 |
| 170 | `BkAIxScheduleVerified` | Schedule | 强校验 | 116 |
| 171 | `BkAIxTerritoryCompact` | Territory | 紧凑布局 | 82 |
| 172 | `BkAIxTerritoryFast` | Territory | 热路径优先 | 69 |
| 173 | `BkAIxTerritoryPooled` | Territory | 池化复用 | 88 |
| 174 | `BkAIxTerritoryBatched` | Territory | 批处理 | 67 |
| 175 | `BkAIxTerritoryCached` | Territory | 缓存结果 | 87 |
| 176 | `BkAIxTerritoryStreamed` | Territory | 流式加载 | 99 |
| 177 | `BkAIxTerritoryShared` | Territory | 共享配置 | 53 |
| 178 | `BkAIxTerritoryDeterministic` | Territory | 确定性 | 86 |
| 179 | `BkAIxTerritoryIncremental` | Territory | 增量更新 | 70 |
| 180 | `BkAIxTerritoryVerified` | Territory | 强校验 | 116 |
| 181 | `BkAIxAttentionCompact` | Attention | 紧凑布局 | 82 |
| 182 | `BkAIxAttentionFast` | Attention | 热路径优先 | 69 |
| 183 | `BkAIxAttentionPooled` | Attention | 池化复用 | 88 |
| 184 | `BkAIxAttentionBatched` | Attention | 批处理 | 67 |
| 185 | `BkAIxAttentionCached` | Attention | 缓存结果 | 87 |
| 186 | `BkAIxAttentionStreamed` | Attention | 流式加载 | 99 |
| 187 | `BkAIxAttentionShared` | Attention | 共享配置 | 53 |
| 188 | `BkAIxAttentionDeterministic` | Attention | 确定性 | 86 |
| 189 | `BkAIxAttentionIncremental` | Attention | 增量更新 | 70 |
| 190 | `BkAIxAttentionVerified` | Attention | 强校验 | 116 |
| 191 | `BkAIxIntentCompact` | Intent | 紧凑布局 | 82 |
| 192 | `BkAIxIntentFast` | Intent | 热路径优先 | 69 |
| 193 | `BkAIxIntentPooled` | Intent | 池化复用 | 88 |
| 194 | `BkAIxIntentBatched` | Intent | 批处理 | 67 |
| 195 | `BkAIxIntentCached` | Intent | 缓存结果 | 87 |
| 196 | `BkAIxIntentStreamed` | Intent | 流式加载 | 99 |
| 197 | `BkAIxIntentShared` | Intent | 共享配置 | 53 |
| 198 | `BkAIxIntentDeterministic` | Intent | 确定性 | 86 |
| 199 | `BkAIxIntentIncremental` | Intent | 增量更新 | 70 |
| 200 | `BkAIxIntentVerified` | Intent | 强校验 | 116 |

## 逐组件规格

### `BkAIxBehaviorCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187424765335397`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorCompact
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86843826482419`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104671544760956`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorPooled
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129001781722056`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorBatched
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103762394444758`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorCached
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130504678820240`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235806836481969`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorShared
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270744274601372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorDeterministic
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25911939723917`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBehaviorVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Behavior / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99053121572192`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBehaviorVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245488963779198`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorCompact
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132883942183806`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164596872873458`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorPooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122305919256839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225684613234761`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`12033646964797`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259816908250856`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51403406053947`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorDeterministic
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154697096933720`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorIncremental
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxNavigatorVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Navigator / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167131551346238`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxNavigatorVerified
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144890598128987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`64263372290568`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70246110930082`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionPooled
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262555225228419`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionBatched
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47903726890927`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionCached
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248132605287034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionStreamed
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236139755541184`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionShared
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11747890948461`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59886454945387`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionIncremental
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPerceptionVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Perception / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112815718785042`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPerceptionVerified
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`279895677118388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryCompact
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251140275781063`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92190578919979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryPooled
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214343203031502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryBatched
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10417378478930`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryCached
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91354268909612`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234507792820258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryShared
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170902664106373`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryDeterministic
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21083828466674`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryIncremental
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxMemoryVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Memory / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50495384436344`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxMemoryVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23321070690119`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246397379351436`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260842711629075`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalPooled
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`252377848076222`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalBatched
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10445989540846`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalCached
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9772616868485`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalStreamed
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185632220051963`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98513809699410`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263031316824212`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalIncremental
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxGoalVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Goal / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257299746890347`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxGoalVerified
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58121111140080`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169652259247200`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140452917525436`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerPooled
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205177069759920`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerBatched
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176845336859205`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177537312029399`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121227796764720`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerShared
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207520428176790`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258550494868710`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPlannerVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Planner / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57716512401068`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPlannerVerified
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116721746576909`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardCompact
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99362921853385`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardFast
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97059942657441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardPooled
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267957635954701`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardBatched
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`193248637529716`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardCached
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251706602079979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardStreamed
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99622411936292`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182398019850178`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardDeterministic
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94404504265733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxBlackboardVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Blackboard / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28505996057212`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxBlackboardVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90861689385482`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorCompact
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113173617986903`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorFast
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54351807644705`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146022779313679`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240464227316691`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorCached
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138432220177856`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorStreamed
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271209891722687`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266023128941242`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorDeterministic
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37897470955514`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorIncremental
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSelectorVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Selector / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23147036704023`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSelectorVerified
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127876157720280`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276243867611814`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequencePooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276583363427269`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequencePooled
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234201224263204`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceBatched
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219208526713712`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceCached
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246191289247887`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceStreamed
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248964418787003`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207206444853918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6549817685319`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSequenceVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Sequence / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92706614021409`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSequenceVerified
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104770016646825`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionCompact
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14196319135987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionFast
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219547274272240`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionPooled
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77339502172208`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionBatched
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`923802424087`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionCached
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275687665555323`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionStreamed
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261165301264038`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273683679613461`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162600414586390`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionIncremental
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDecisionVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Decision / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61000917641062`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDecisionVerified
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238666610457493`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolCompact
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175831206756497`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolFast
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42020163834498`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolPooled
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109703641486987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267227463206613`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`152924782565629`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228643161299056`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolShared
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110429955019997`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolDeterministic
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`20540086012655`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolIncremental
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxPatrolVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Patrol / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46482373060320`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxPatrolVerified
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135422487284238`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadCompact
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215249674010288`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadFast
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58607770531848`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadPooled
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67012189875608`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadBatched
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198669644576417`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266075543027309`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadStreamed
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`108564685991111`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25007010426450`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248802532451059`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadIncremental
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSquadVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Squad / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25442829572652`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSquadVerified
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17436584827571`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatCompact
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74250666663954`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatFast
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191367974043193`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatPooled
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274668464004006`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatBatched
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45425758041468`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatCached
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5871518430326`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatStreamed
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259553897723994`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`281462706350826`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195232354009782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxThreatVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Threat / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`222794718914983`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxThreatVerified
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172031223440662`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87862272850632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`72655228334552`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityPooled
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178065889390306`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityBatched
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5867228862529`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityCached
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100041236200777`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityStreamed
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177338212811582`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityShared
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44669450007962`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityDeterministic
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22311746764698`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityIncremental
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxUtilityVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Utility / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122128984072252`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxUtilityVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`72655018373786`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningCompact
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249419582416294`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningFast
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66639835810586`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningPooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164974720399543`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221126320784325`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningCached
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213900746371259`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86589981621282`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningShared
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244771403249391`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningDeterministic
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126565234420611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxLearningVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Learning / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257095648318097`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxLearningVerified
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27474479600545`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueCompact
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110973563311582`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueFast
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialoguePooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78999359683106`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialoguePooled
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153641429980979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139567307009763`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueCached
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`83506577619958`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueStreamed
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195195247800303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueShared
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93873897544152`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196821629674269`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueIncremental
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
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
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxDialogueVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Dialogue / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17586638235078`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxDialogueVerified
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102613048352652`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleCompact
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154414831791230`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleFast
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxSchedulePooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130615413346571`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxSchedulePooled
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238582879059626`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleBatched
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216543028678573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleCached
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149703373687375`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleStreamed
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`148878443714942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleShared
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247284579814620`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19832360854021`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleIncremental
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxScheduleVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Schedule / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117902083788244`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxScheduleVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123747556693426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133779757053264`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryFast
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147015283278761`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132750267712576`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryBatched
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91835273258441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202577359411209`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryStreamed
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212514626972312`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryShared
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74765889439410`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryDeterministic
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261354808752495`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryIncremental
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxTerritoryVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Territory / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198118591606825`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxTerritoryVerified
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270434741238843`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionCompact
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27267998279817`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionFast
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97283159859605`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionPooled
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240291713148251`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionBatched
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210141090148403`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionCached
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142572155679626`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionStreamed
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201410401268556`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionShared
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218863671011088`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionDeterministic
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191665494019289`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionIncremental
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxAttentionVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Attention / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171833803475536`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxAttentionVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentCompact`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111258528633694`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentCompact
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentFast`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183580167443288`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentFast
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
Seed=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `69/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentPooled`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218399467015167`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentPooled
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
Tag=""
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentBatched`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115117885199719`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentBatched
Cooldown=1f
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `67/88/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentCached`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79774485867713`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `Confidence` | `float` | `0.5f` | - | 0f .. 1f | Decision | 置信度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `Confidence`：默认值 `0.5f`，序列化键 `Confidence`，校验规则 范围 0f .. 1f，分组 Decision。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentCached
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
Confidence=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `87/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentStreamed`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84498973078271`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentStreamed
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentShared`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44396822498867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentShared
Tag=""
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentDeterministic`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225058936674141`（用于校验目录与实现同源）
- 登记预算：CPU ticks `86`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.516%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentDeterministic
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `86/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentIncremental`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262932484258860`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Memory` | `int` | `64` | count | 1 .. 65535 | Budget | 记忆条目上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 参与决策 |
| `Radius` | `float` | `20f` | m | 0f .. 4096f | Perception | 感知半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Memory`：默认值 `64`，序列化键 `Memory`，校验规则 范围 1 .. 65535，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Radius`：默认值 `20f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Perception。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentIncremental
Weight=1f
Priority=0
Version=1
Memory=64
Enabled=true
Radius=20f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAIxIntentVerified`

- 命名空间：`YamaEngine.Bricks.AI`
- 概念 / 变体：Intent / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105032089333444`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Decision | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 确定性随机种子 |
| `Interval` | `float` | `0.25f` | s | 0.01f .. 60f | Scheduling | 思考间隔 |
| `Cooldown` | `float` | `1f` | s | 0f .. 600f | Scheduling | 冷却时间 |
| `Weight` | `float` | `1f` | - | 0f .. 100f | Decision | 决策权重 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Decision。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Interval`：默认值 `0.25f`，序列化键 `Interval`，校验规则 范围 0.01f .. 60f，分组 Scheduling。
- `Cooldown`：默认值 `1f`，序列化键 `Cooldown`，校验规则 范围 0f .. 600f，分组 Scheduling。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 100f，分组 Decision。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAIxIntentVerified
Threshold=0.5f
Seed=0
Interval=0.25f
Cooldown=1f
Weight=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_AI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

