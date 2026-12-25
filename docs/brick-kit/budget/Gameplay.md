# 开销台账 · Gameplay

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16980
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`101.878%`

## 逐组件台账

### `BkGamHealthCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamHealthVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStaminaVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamInventoryVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamQuestVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScorePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamScoreVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamSpawnVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCheckpointVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTimerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamTriggerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRewardVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCurrencyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamAbilityVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCooldownVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamBuffVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamLootVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialoguePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamDialogueVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamCameraVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRulePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamRuleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStatePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamStateVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 77 | 0.462% |
| Clone | 逐字段复制为新实例 | 1.6 | 123 | 0.738% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 92 | 0.552% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 108 | 0.648% |
| Validate | 逐字段范围/长度校验 | 1.1 | 85 | 0.51% |
| Tick | 预算切片内的一次更新 | 1.0 | 77 | 0.462% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 76 | 0.456% |
| Clone | 逐字段复制为新实例 | 1.6 | 122 | 0.732% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 91 | 0.546% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 106 | 0.636% |
| Validate | 逐字段范围/长度校验 | 1.1 | 84 | 0.504% |
| Tick | 预算切片内的一次更新 | 1.0 | 76 | 0.456% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 91 | 0.546% |
| Clone | 逐字段复制为新实例 | 1.6 | 146 | 0.876% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 109 | 0.654% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 127 | 0.762% |
| Validate | 逐字段范围/长度校验 | 1.1 | 100 | 0.6% |
| Tick | 预算切片内的一次更新 | 1.0 | 91 | 0.546% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `61` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 61 | 0.366% |
| Clone | 逐字段复制为新实例 | 1.6 | 98 | 0.588% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 73 | 0.438% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 85 | 0.51% |
| Validate | 逐字段范围/长度校验 | 1.1 | 67 | 0.402% |
| Tick | 预算切片内的一次更新 | 1.0 | 61 | 0.366% |
| Query | 按类型查询缓存命中 | 0.4 | 24 | 0.144% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 18 | 0.108% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 100 | 0.6% |
| Clone | 逐字段复制为新实例 | 1.6 | 160 | 0.96% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 120 | 0.72% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 140 | 0.84% |
| Validate | 逐字段范围/长度校验 | 1.1 | 110 | 0.66% |
| Tick | 预算切片内的一次更新 | 1.0 | 100 | 0.6% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `103` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.618%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(102)` 为 true，`OverBudget(104)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 103 | 0.618% |
| Clone | 逐字段复制为新实例 | 1.6 | 165 | 0.99% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 124 | 0.744% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 144 | 0.864% |
| Validate | 逐字段范围/长度校验 | 1.1 | 113 | 0.678% |
| Tick | 预算切片内的一次更新 | 1.0 | 103 | 0.618% |
| Query | 按类型查询缓存命中 | 0.4 | 41 | 0.246% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 31 | 0.186% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `Amount` | `float` | 8 | 范围比较 | `Amount` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 53 | 0.318% |
| Clone | 逐字段复制为新实例 | 1.6 | 85 | 0.51% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 64 | 0.384% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 74 | 0.444% |
| Validate | 逐字段范围/长度校验 | 1.1 | 58 | 0.348% |
| Tick | 预算切片内的一次更新 | 1.0 | 53 | 0.318% |
| Query | 按类型查询缓存命中 | 0.4 | 21 | 0.126% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Capacity` | `int` | 8 | 范围比较 | `Capacity` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 85 | 0.51% |
| Clone | 逐字段复制为新实例 | 1.6 | 136 | 0.816% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 102 | 0.612% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 119 | 0.714% |
| Validate | 逐字段范围/长度校验 | 1.1 | 94 | 0.564% |
| Tick | 预算切片内的一次更新 | 1.0 | 85 | 0.51% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Stacks` | `int` | 8 | 范围比较 | `Stacks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 81 | 0.486% |
| Clone | 逐字段复制为新实例 | 1.6 | 130 | 0.78% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 97 | 0.582% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 113 | 0.678% |
| Validate | 逐字段范围/长度校验 | 1.1 | 89 | 0.534% |
| Tick | 预算切片内的一次更新 | 1.0 | 81 | 0.486% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkGamEventVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `122` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.732%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(121)` 为 true，`OverBudget(123)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Chance` | `float` | 8 | 范围比较 | `Chance` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 122 | 0.732% |
| Clone | 逐字段复制为新实例 | 1.6 | 195 | 1.17% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 146 | 0.876% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 171 | 1.026% |
| Validate | 逐字段范围/长度校验 | 1.1 | 134 | 0.804% |
| Tick | 预算切片内的一次更新 | 1.0 | 122 | 0.732% |
| Query | 按类型查询缓存命中 | 0.4 | 49 | 0.294% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

