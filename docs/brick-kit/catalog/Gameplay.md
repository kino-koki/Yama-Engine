# 组件目录 · Gameplay

> 200 个组件，命名空间 `YamaEngine.Bricks.Gameplay`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkGamHealthCompact` | Health | 紧凑布局 | 77 |
| 2 | `BkGamHealthFast` | Health | 热路径优先 | 76 |
| 3 | `BkGamHealthPooled` | Health | 池化复用 | 91 |
| 4 | `BkGamHealthBatched` | Health | 批处理 | 61 |
| 5 | `BkGamHealthCached` | Health | 缓存结果 | 100 |
| 6 | `BkGamHealthStreamed` | Health | 流式加载 | 103 |
| 7 | `BkGamHealthShared` | Health | 共享配置 | 53 |
| 8 | `BkGamHealthDeterministic` | Health | 确定性 | 85 |
| 9 | `BkGamHealthIncremental` | Health | 增量更新 | 81 |
| 10 | `BkGamHealthVerified` | Health | 强校验 | 122 |
| 11 | `BkGamStaminaCompact` | Stamina | 紧凑布局 | 77 |
| 12 | `BkGamStaminaFast` | Stamina | 热路径优先 | 76 |
| 13 | `BkGamStaminaPooled` | Stamina | 池化复用 | 91 |
| 14 | `BkGamStaminaBatched` | Stamina | 批处理 | 61 |
| 15 | `BkGamStaminaCached` | Stamina | 缓存结果 | 100 |
| 16 | `BkGamStaminaStreamed` | Stamina | 流式加载 | 103 |
| 17 | `BkGamStaminaShared` | Stamina | 共享配置 | 53 |
| 18 | `BkGamStaminaDeterministic` | Stamina | 确定性 | 85 |
| 19 | `BkGamStaminaIncremental` | Stamina | 增量更新 | 81 |
| 20 | `BkGamStaminaVerified` | Stamina | 强校验 | 122 |
| 21 | `BkGamInventoryCompact` | Inventory | 紧凑布局 | 77 |
| 22 | `BkGamInventoryFast` | Inventory | 热路径优先 | 76 |
| 23 | `BkGamInventoryPooled` | Inventory | 池化复用 | 91 |
| 24 | `BkGamInventoryBatched` | Inventory | 批处理 | 61 |
| 25 | `BkGamInventoryCached` | Inventory | 缓存结果 | 100 |
| 26 | `BkGamInventoryStreamed` | Inventory | 流式加载 | 103 |
| 27 | `BkGamInventoryShared` | Inventory | 共享配置 | 53 |
| 28 | `BkGamInventoryDeterministic` | Inventory | 确定性 | 85 |
| 29 | `BkGamInventoryIncremental` | Inventory | 增量更新 | 81 |
| 30 | `BkGamInventoryVerified` | Inventory | 强校验 | 122 |
| 31 | `BkGamQuestCompact` | Quest | 紧凑布局 | 77 |
| 32 | `BkGamQuestFast` | Quest | 热路径优先 | 76 |
| 33 | `BkGamQuestPooled` | Quest | 池化复用 | 91 |
| 34 | `BkGamQuestBatched` | Quest | 批处理 | 61 |
| 35 | `BkGamQuestCached` | Quest | 缓存结果 | 100 |
| 36 | `BkGamQuestStreamed` | Quest | 流式加载 | 103 |
| 37 | `BkGamQuestShared` | Quest | 共享配置 | 53 |
| 38 | `BkGamQuestDeterministic` | Quest | 确定性 | 85 |
| 39 | `BkGamQuestIncremental` | Quest | 增量更新 | 81 |
| 40 | `BkGamQuestVerified` | Quest | 强校验 | 122 |
| 41 | `BkGamScoreCompact` | Score | 紧凑布局 | 77 |
| 42 | `BkGamScoreFast` | Score | 热路径优先 | 76 |
| 43 | `BkGamScorePooled` | Score | 池化复用 | 91 |
| 44 | `BkGamScoreBatched` | Score | 批处理 | 61 |
| 45 | `BkGamScoreCached` | Score | 缓存结果 | 100 |
| 46 | `BkGamScoreStreamed` | Score | 流式加载 | 103 |
| 47 | `BkGamScoreShared` | Score | 共享配置 | 53 |
| 48 | `BkGamScoreDeterministic` | Score | 确定性 | 85 |
| 49 | `BkGamScoreIncremental` | Score | 增量更新 | 81 |
| 50 | `BkGamScoreVerified` | Score | 强校验 | 122 |
| 51 | `BkGamSpawnCompact` | Spawn | 紧凑布局 | 77 |
| 52 | `BkGamSpawnFast` | Spawn | 热路径优先 | 76 |
| 53 | `BkGamSpawnPooled` | Spawn | 池化复用 | 91 |
| 54 | `BkGamSpawnBatched` | Spawn | 批处理 | 61 |
| 55 | `BkGamSpawnCached` | Spawn | 缓存结果 | 100 |
| 56 | `BkGamSpawnStreamed` | Spawn | 流式加载 | 103 |
| 57 | `BkGamSpawnShared` | Spawn | 共享配置 | 53 |
| 58 | `BkGamSpawnDeterministic` | Spawn | 确定性 | 85 |
| 59 | `BkGamSpawnIncremental` | Spawn | 增量更新 | 81 |
| 60 | `BkGamSpawnVerified` | Spawn | 强校验 | 122 |
| 61 | `BkGamCheckpointCompact` | Checkpoint | 紧凑布局 | 77 |
| 62 | `BkGamCheckpointFast` | Checkpoint | 热路径优先 | 76 |
| 63 | `BkGamCheckpointPooled` | Checkpoint | 池化复用 | 91 |
| 64 | `BkGamCheckpointBatched` | Checkpoint | 批处理 | 61 |
| 65 | `BkGamCheckpointCached` | Checkpoint | 缓存结果 | 100 |
| 66 | `BkGamCheckpointStreamed` | Checkpoint | 流式加载 | 103 |
| 67 | `BkGamCheckpointShared` | Checkpoint | 共享配置 | 53 |
| 68 | `BkGamCheckpointDeterministic` | Checkpoint | 确定性 | 85 |
| 69 | `BkGamCheckpointIncremental` | Checkpoint | 增量更新 | 81 |
| 70 | `BkGamCheckpointVerified` | Checkpoint | 强校验 | 122 |
| 71 | `BkGamTimerCompact` | Timer | 紧凑布局 | 77 |
| 72 | `BkGamTimerFast` | Timer | 热路径优先 | 76 |
| 73 | `BkGamTimerPooled` | Timer | 池化复用 | 91 |
| 74 | `BkGamTimerBatched` | Timer | 批处理 | 61 |
| 75 | `BkGamTimerCached` | Timer | 缓存结果 | 100 |
| 76 | `BkGamTimerStreamed` | Timer | 流式加载 | 103 |
| 77 | `BkGamTimerShared` | Timer | 共享配置 | 53 |
| 78 | `BkGamTimerDeterministic` | Timer | 确定性 | 85 |
| 79 | `BkGamTimerIncremental` | Timer | 增量更新 | 81 |
| 80 | `BkGamTimerVerified` | Timer | 强校验 | 122 |
| 81 | `BkGamTriggerCompact` | Trigger | 紧凑布局 | 77 |
| 82 | `BkGamTriggerFast` | Trigger | 热路径优先 | 76 |
| 83 | `BkGamTriggerPooled` | Trigger | 池化复用 | 91 |
| 84 | `BkGamTriggerBatched` | Trigger | 批处理 | 61 |
| 85 | `BkGamTriggerCached` | Trigger | 缓存结果 | 100 |
| 86 | `BkGamTriggerStreamed` | Trigger | 流式加载 | 103 |
| 87 | `BkGamTriggerShared` | Trigger | 共享配置 | 53 |
| 88 | `BkGamTriggerDeterministic` | Trigger | 确定性 | 85 |
| 89 | `BkGamTriggerIncremental` | Trigger | 增量更新 | 81 |
| 90 | `BkGamTriggerVerified` | Trigger | 强校验 | 122 |
| 91 | `BkGamRewardCompact` | Reward | 紧凑布局 | 77 |
| 92 | `BkGamRewardFast` | Reward | 热路径优先 | 76 |
| 93 | `BkGamRewardPooled` | Reward | 池化复用 | 91 |
| 94 | `BkGamRewardBatched` | Reward | 批处理 | 61 |
| 95 | `BkGamRewardCached` | Reward | 缓存结果 | 100 |
| 96 | `BkGamRewardStreamed` | Reward | 流式加载 | 103 |
| 97 | `BkGamRewardShared` | Reward | 共享配置 | 53 |
| 98 | `BkGamRewardDeterministic` | Reward | 确定性 | 85 |
| 99 | `BkGamRewardIncremental` | Reward | 增量更新 | 81 |
| 100 | `BkGamRewardVerified` | Reward | 强校验 | 122 |
| 101 | `BkGamCurrencyCompact` | Currency | 紧凑布局 | 77 |
| 102 | `BkGamCurrencyFast` | Currency | 热路径优先 | 76 |
| 103 | `BkGamCurrencyPooled` | Currency | 池化复用 | 91 |
| 104 | `BkGamCurrencyBatched` | Currency | 批处理 | 61 |
| 105 | `BkGamCurrencyCached` | Currency | 缓存结果 | 100 |
| 106 | `BkGamCurrencyStreamed` | Currency | 流式加载 | 103 |
| 107 | `BkGamCurrencyShared` | Currency | 共享配置 | 53 |
| 108 | `BkGamCurrencyDeterministic` | Currency | 确定性 | 85 |
| 109 | `BkGamCurrencyIncremental` | Currency | 增量更新 | 81 |
| 110 | `BkGamCurrencyVerified` | Currency | 强校验 | 122 |
| 111 | `BkGamAbilityCompact` | Ability | 紧凑布局 | 77 |
| 112 | `BkGamAbilityFast` | Ability | 热路径优先 | 76 |
| 113 | `BkGamAbilityPooled` | Ability | 池化复用 | 91 |
| 114 | `BkGamAbilityBatched` | Ability | 批处理 | 61 |
| 115 | `BkGamAbilityCached` | Ability | 缓存结果 | 100 |
| 116 | `BkGamAbilityStreamed` | Ability | 流式加载 | 103 |
| 117 | `BkGamAbilityShared` | Ability | 共享配置 | 53 |
| 118 | `BkGamAbilityDeterministic` | Ability | 确定性 | 85 |
| 119 | `BkGamAbilityIncremental` | Ability | 增量更新 | 81 |
| 120 | `BkGamAbilityVerified` | Ability | 强校验 | 122 |
| 121 | `BkGamCooldownCompact` | Cooldown | 紧凑布局 | 77 |
| 122 | `BkGamCooldownFast` | Cooldown | 热路径优先 | 76 |
| 123 | `BkGamCooldownPooled` | Cooldown | 池化复用 | 91 |
| 124 | `BkGamCooldownBatched` | Cooldown | 批处理 | 61 |
| 125 | `BkGamCooldownCached` | Cooldown | 缓存结果 | 100 |
| 126 | `BkGamCooldownStreamed` | Cooldown | 流式加载 | 103 |
| 127 | `BkGamCooldownShared` | Cooldown | 共享配置 | 53 |
| 128 | `BkGamCooldownDeterministic` | Cooldown | 确定性 | 85 |
| 129 | `BkGamCooldownIncremental` | Cooldown | 增量更新 | 81 |
| 130 | `BkGamCooldownVerified` | Cooldown | 强校验 | 122 |
| 131 | `BkGamBuffCompact` | Buff | 紧凑布局 | 77 |
| 132 | `BkGamBuffFast` | Buff | 热路径优先 | 76 |
| 133 | `BkGamBuffPooled` | Buff | 池化复用 | 91 |
| 134 | `BkGamBuffBatched` | Buff | 批处理 | 61 |
| 135 | `BkGamBuffCached` | Buff | 缓存结果 | 100 |
| 136 | `BkGamBuffStreamed` | Buff | 流式加载 | 103 |
| 137 | `BkGamBuffShared` | Buff | 共享配置 | 53 |
| 138 | `BkGamBuffDeterministic` | Buff | 确定性 | 85 |
| 139 | `BkGamBuffIncremental` | Buff | 增量更新 | 81 |
| 140 | `BkGamBuffVerified` | Buff | 强校验 | 122 |
| 141 | `BkGamLootCompact` | Loot | 紧凑布局 | 77 |
| 142 | `BkGamLootFast` | Loot | 热路径优先 | 76 |
| 143 | `BkGamLootPooled` | Loot | 池化复用 | 91 |
| 144 | `BkGamLootBatched` | Loot | 批处理 | 61 |
| 145 | `BkGamLootCached` | Loot | 缓存结果 | 100 |
| 146 | `BkGamLootStreamed` | Loot | 流式加载 | 103 |
| 147 | `BkGamLootShared` | Loot | 共享配置 | 53 |
| 148 | `BkGamLootDeterministic` | Loot | 确定性 | 85 |
| 149 | `BkGamLootIncremental` | Loot | 增量更新 | 81 |
| 150 | `BkGamLootVerified` | Loot | 强校验 | 122 |
| 151 | `BkGamDialogueCompact` | Dialogue | 紧凑布局 | 77 |
| 152 | `BkGamDialogueFast` | Dialogue | 热路径优先 | 76 |
| 153 | `BkGamDialoguePooled` | Dialogue | 池化复用 | 91 |
| 154 | `BkGamDialogueBatched` | Dialogue | 批处理 | 61 |
| 155 | `BkGamDialogueCached` | Dialogue | 缓存结果 | 100 |
| 156 | `BkGamDialogueStreamed` | Dialogue | 流式加载 | 103 |
| 157 | `BkGamDialogueShared` | Dialogue | 共享配置 | 53 |
| 158 | `BkGamDialogueDeterministic` | Dialogue | 确定性 | 85 |
| 159 | `BkGamDialogueIncremental` | Dialogue | 增量更新 | 81 |
| 160 | `BkGamDialogueVerified` | Dialogue | 强校验 | 122 |
| 161 | `BkGamCameraCompact` | Camera | 紧凑布局 | 77 |
| 162 | `BkGamCameraFast` | Camera | 热路径优先 | 76 |
| 163 | `BkGamCameraPooled` | Camera | 池化复用 | 91 |
| 164 | `BkGamCameraBatched` | Camera | 批处理 | 61 |
| 165 | `BkGamCameraCached` | Camera | 缓存结果 | 100 |
| 166 | `BkGamCameraStreamed` | Camera | 流式加载 | 103 |
| 167 | `BkGamCameraShared` | Camera | 共享配置 | 53 |
| 168 | `BkGamCameraDeterministic` | Camera | 确定性 | 85 |
| 169 | `BkGamCameraIncremental` | Camera | 增量更新 | 81 |
| 170 | `BkGamCameraVerified` | Camera | 强校验 | 122 |
| 171 | `BkGamRuleCompact` | Rule | 紧凑布局 | 77 |
| 172 | `BkGamRuleFast` | Rule | 热路径优先 | 76 |
| 173 | `BkGamRulePooled` | Rule | 池化复用 | 91 |
| 174 | `BkGamRuleBatched` | Rule | 批处理 | 61 |
| 175 | `BkGamRuleCached` | Rule | 缓存结果 | 100 |
| 176 | `BkGamRuleStreamed` | Rule | 流式加载 | 103 |
| 177 | `BkGamRuleShared` | Rule | 共享配置 | 53 |
| 178 | `BkGamRuleDeterministic` | Rule | 确定性 | 85 |
| 179 | `BkGamRuleIncremental` | Rule | 增量更新 | 81 |
| 180 | `BkGamRuleVerified` | Rule | 强校验 | 122 |
| 181 | `BkGamStateCompact` | State | 紧凑布局 | 77 |
| 182 | `BkGamStateFast` | State | 热路径优先 | 76 |
| 183 | `BkGamStatePooled` | State | 池化复用 | 91 |
| 184 | `BkGamStateBatched` | State | 批处理 | 61 |
| 185 | `BkGamStateCached` | State | 缓存结果 | 100 |
| 186 | `BkGamStateStreamed` | State | 流式加载 | 103 |
| 187 | `BkGamStateShared` | State | 共享配置 | 53 |
| 188 | `BkGamStateDeterministic` | State | 确定性 | 85 |
| 189 | `BkGamStateIncremental` | State | 增量更新 | 81 |
| 190 | `BkGamStateVerified` | State | 强校验 | 122 |
| 191 | `BkGamEventCompact` | Event | 紧凑布局 | 77 |
| 192 | `BkGamEventFast` | Event | 热路径优先 | 76 |
| 193 | `BkGamEventPooled` | Event | 池化复用 | 91 |
| 194 | `BkGamEventBatched` | Event | 批处理 | 61 |
| 195 | `BkGamEventCached` | Event | 缓存结果 | 100 |
| 196 | `BkGamEventStreamed` | Event | 流式加载 | 103 |
| 197 | `BkGamEventShared` | Event | 共享配置 | 53 |
| 198 | `BkGamEventDeterministic` | Event | 确定性 | 85 |
| 199 | `BkGamEventIncremental` | Event | 增量更新 | 81 |
| 200 | `BkGamEventVerified` | Event | 强校验 | 122 |

## 逐组件规格

### `BkGamHealthCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2130837868032`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthCompact
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224591782911378`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230856054951187`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85765788778891`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthBatched
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275528152664802`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174910967538049`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209555105763787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253820021394134`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104036255036732`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthIncremental
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamHealthVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Health / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263375026746717`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamHealthVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176661764652398`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaCompact
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202477608186735`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaFast
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33666530470854`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaPooled
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25833486517793`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`15020022365283`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaCached
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37106617907499`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaStreamed
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180022499881643`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaShared
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182319887713176`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaDeterministic
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7895892806526`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStaminaVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Stamina / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35588949382733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStaminaVerified
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3769995317996`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryCompact
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225310641443254`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryFast
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186922428053241`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryPooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121148589577800`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryBatched
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42664453417303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70796358076141`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87127428350932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43869607864157`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryDeterministic
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238475132071010`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryIncremental
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamInventoryVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Inventory / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214502881548688`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamInventoryVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240948265112514`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestCompact
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259043500469400`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48712849706412`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestPooled
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206648819072921`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164291095850426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestCached
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254198851368601`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195877526946184`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158755116796554`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33736288855740`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamQuestVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Quest / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251071386220312`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamQuestVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25465659959159`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254857811850671`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreFast
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScorePooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173630005353884`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScorePooled
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44342061877606`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreBatched
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136151933325069`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreCached
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103833223063348`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38205808359324`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250532527088090`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`64785037510331`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamScoreVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Score / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46142906914224`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamScoreVerified
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3672757787925`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnCompact
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94585087745456`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnFast
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113427544677899`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnPooled
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58122920435069`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnBatched
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270424600718429`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnCached
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103506639838792`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149747791615106`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnShared
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237094753519430`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192652397396382`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamSpawnVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Spawn / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258318426330441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamSpawnVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257622156049988`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointCompact
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25523419876526`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointFast
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84100098242665`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194489109969981`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointBatched
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151585423948807`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207003969090998`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`120213815753668`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106761425002324`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointDeterministic
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`252657623176206`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCheckpointVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Checkpoint / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45980786721761`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCheckpointVerified
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`398900006615`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259079180273886`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161117952952243`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117949565535710`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219627873601506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207675640012241`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerStreamed
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46767785902214`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerShared
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7876491135213`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerDeterministic
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66412700296266`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTimerVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Timer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142386014380634`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTimerVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89902228823088`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerCompact
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253824339665081`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232367988365203`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerPooled
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`184405967191552`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerBatched
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`179107857920171`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerCached
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174835915154615`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerStreamed
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`32605425674383`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144246390353369`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerDeterministic
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278970639098436`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamTriggerVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Trigger / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255731213663135`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamTriggerVerified
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39513384663037`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50190027237300`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191486810527441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10890023189603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214003764094609`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardCached
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19260021757998`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardStreamed
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39043127275893`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardShared
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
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
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95381010224510`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardDeterministic
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112947829817524`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardIncremental
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRewardVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Reward / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237324121598714`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRewardVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213245738591521`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89651766508409`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236961508363376`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyPooled
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74194457770838`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257077906422991`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`97605916988848`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137094501794404`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43472736318318`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204806827718075`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCurrencyVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Currency / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81190272848274`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCurrencyVerified
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210791130057321`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityCompact
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205667978183430`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194167068511333`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92359442923415`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185699414417856`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270753275978246`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163852121503539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityShared
Capacity=16
Enabled=true
Duration=1f
Chance=1f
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
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250376285607426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58849254659236`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityIncremental
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamAbilityVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Ability / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123410856571154`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamAbilityVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190912626342064`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownCompact
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71019945761689`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254712621942745`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161849871912920`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownBatched
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205311000875704`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownCached
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101102523813025`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownStreamed
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167824841400308`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownShared
Enabled=true
Duration=1f
Chance=1f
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
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`229409505656767`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownDeterministic
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101971469337713`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownIncremental
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCooldownVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Cooldown / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70901369744128`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCooldownVerified
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196894024959373`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffCompact
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41177178686046`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffFast
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63332310040165`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149498104682918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffBatched
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89673617759`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffCached
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26855920925443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113643186207720`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269403778123960`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffDeterministic
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57957440376137`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffIncremental
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamBuffVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Buff / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91605385040641`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamBuffVerified
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165910770515039`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootCompact
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6179045240385`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootFast
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234567092061459`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootPooled
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95388300170048`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootBatched
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35622558922248`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75519001558843`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86976393513592`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootShared
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86401145324460`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootDeterministic
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62978010918945`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootIncremental
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamLootVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Loot / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17806643980260`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamLootVerified
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192623854133`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueCompact
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43613555334361`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialoguePooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27601857391689`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialoguePooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157705349200544`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueBatched
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207923909583458`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueCached
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218011401802406`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueStreamed
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49665997945460`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueShared
Enabled=true
Duration=1f
Chance=1f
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
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`37901109261006`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99150105416218`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueIncremental
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamDialogueVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Dialogue / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175381541039126`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamDialogueVerified
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137528117470954`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraCompact
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110804947573409`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraFast
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116748261296973`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraPooled
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197400910301052`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraBatched
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`187718254800594`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127826626358861`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraStreamed
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256686906667068`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253584438877146`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraDeterministic
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90348469311899`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraIncremental
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamCameraVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Camera / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`67954395492034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamCameraVerified
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`143896996622802`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleCompact
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13924421565961`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleFast
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRulePooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`108013197060580`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRulePooled
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38108424085175`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleBatched
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88389671269243`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleCached
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177051842370784`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleStreamed
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104411593014804`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleShared
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76185095283236`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleDeterministic
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111105507128839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleIncremental
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamRuleVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Rule / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5590279988541`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamRuleVerified
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81248293194004`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateCompact
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
Amount=1f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133185000180742`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateFast
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStatePooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216863872074802`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStatePooled
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`182806963912903`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateBatched
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95186668418016`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateCached
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14352014727715`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateStreamed
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109188372507690`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateShared
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48793426178686`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateDeterministic
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3230074586772`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateIncremental
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamStateVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：State / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150604076220121`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamStateVerified
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventCompact`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127632376515247`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventCompact
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `77/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventFast`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122748135323112`（用于校验目录与实现同源）
- 登记预算：CPU ticks `76`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.456%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventFast
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
Duration=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `76/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventPooled`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39095621559157`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventPooled
Duration=1f
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventBatched`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163088788798510`（用于校验目录与实现同源）
- 登记预算：CPU ticks `61`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.366%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventBatched
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `61/88/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventCached`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69117976819242`（用于校验目录与实现同源）
- 登记预算：CPU ticks `100`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.6%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventCached
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `100/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventStreamed`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113501838841604`（用于校验目录与实现同源）
- 登记预算：CPU ticks `103`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.618%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventStreamed
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `103/88/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventShared`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`161008455276307`（用于校验目录与实现同源）
- 登记预算：CPU ticks `53`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.318%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `Amount` | `float` | `1f` | - | 0f .. 1e6f | Rule | 数量 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `Amount`：默认值 `1f`，序列化键 `Amount`，校验规则 范围 0f .. 1e6f，分组 Rule。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventShared
Stacks=1
Amount=1f
Priority=0
Version=1
Capacity=16
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `53/80/0`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventDeterministic`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209830351480054`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Capacity` | `int` | `16` | count | 1 .. 1048576 | Budget | 容量上限 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Capacity`：默认值 `16`，序列化键 `Capacity`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventDeterministic
Version=1
Capacity=16
Enabled=true
Duration=1f
Chance=1f
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventIncremental`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186237614408286`（用于校验目录与实现同源）
- 登记预算：CPU ticks `81`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.486%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Cooldown` | `float` | `0f` | s | 0f .. 86400f | Rule | 冷却时间 |
| `Stacks` | `int` | `1` | count | 0 .. 9999 | Rule | 叠加层数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Cooldown`：默认值 `0f`，序列化键 `Cooldown`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Stacks`：默认值 `1`，序列化键 `Stacks`，校验规则 范围 0 .. 9999，分组 Rule。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventIncremental
Chance=1f
Tag=""
Threshold=0.5f
Seed=0
Cooldown=0f
Stacks=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `81/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkGamEventVerified`

- 命名空间：`YamaEngine.Bricks.Gameplay`
- 概念 / 变体：Event / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`GameplayBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270943752704480`（用于校验目录与实现同源）
- 登记预算：CPU ticks `122`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.732%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Duration` | `float` | `1f` | s | 0f .. 86400f | Rule | 持续时间 |
| `Chance` | `float` | `1f` | - | 0f .. 1f | Rule | 概率 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Rule | 触发阈值 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 86400f，分组 Rule。
- `Chance`：默认值 `1f`，序列化键 `Chance`，校验规则 范围 0f .. 1f，分组 Rule。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Rule。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkGamEventVerified
Enabled=true
Duration=1f
Chance=1f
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
- `EstimateCost` 返回登记预算 `122/80/24`。
- 对应回归用例：`TestBrick_Gameplay_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

