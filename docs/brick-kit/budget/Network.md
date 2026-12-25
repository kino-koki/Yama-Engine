# 开销台账 · Network

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16940
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`101.638%`

## 逐组件台账

### `BkNetReplicateCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicatePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReplicateVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPredictionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLagCompVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSnapshotVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetInterpolationVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetAuthorityVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSessionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetChannelVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetBandwidthVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetLatencyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetRollbackVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetDeltaVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHeartbeatVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetHandshakeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetMatchVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetTransportVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetSerializerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetPriorityVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetReliabilityVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 74 | 0.444% |
| Clone | 逐字段复制为新实例 | 1.6 | 118 | 0.708% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 89 | 0.534% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 104 | 0.624% |
| Validate | 逐字段范围/长度校验 | 1.1 | 81 | 0.486% |
| Tick | 预算切片内的一次更新 | 1.0 | 74 | 0.444% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 72 | 0.432% |
| Clone | 逐字段复制为新实例 | 1.6 | 115 | 0.69% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 86 | 0.516% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 101 | 0.606% |
| Validate | 逐字段范围/长度校验 | 1.1 | 79 | 0.474% |
| Tick | 预算切片内的一次更新 | 1.0 | 72 | 0.432% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 82 | 0.492% |
| Clone | 逐字段复制为新实例 | 1.6 | 131 | 0.786% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 98 | 0.588% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 115 | 0.69% |
| Validate | 逐字段范围/长度校验 | 1.1 | 90 | 0.54% |
| Tick | 预算切片内的一次更新 | 1.0 | 82 | 0.492% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `76` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 99 | 0.594% |
| Clone | 逐字段复制为新实例 | 1.6 | 158 | 0.948% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 119 | 0.714% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 139 | 0.834% |
| Validate | 逐字段范围/长度校验 | 1.1 | 109 | 0.654% |
| Tick | 预算切片内的一次更新 | 1.0 | 99 | 0.594% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 94 | 0.564% |
| Clone | 逐字段复制为新实例 | 1.6 | 150 | 0.9% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 113 | 0.678% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 132 | 0.792% |
| Validate | 逐字段范围/长度校验 | 1.1 | 103 | 0.618% |
| Tick | 预算切片内的一次更新 | 1.0 | 94 | 0.564% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `68` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.408%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(67)` 为 true，`OverBudget(69)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Timeout` | `float` | 8 | 范围比较 | `Timeout` |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 68 | 0.408% |
| Clone | 逐字段复制为新实例 | 1.6 | 109 | 0.654% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 82 | 0.492% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 95 | 0.57% |
| Validate | 逐字段范围/长度校验 | 1.1 | 75 | 0.45% |
| Tick | 预算切片内的一次更新 | 1.0 | 68 | 0.408% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `93` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `Channel` | `int` | 8 | 范围比较 | `Channel` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 93 | 0.558% |
| Clone | 逐字段复制为新实例 | 1.6 | 149 | 0.894% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 112 | 0.672% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 130 | 0.78% |
| Validate | 逐字段范围/长度校验 | 1.1 | 102 | 0.612% |
| Tick | 预算切片内的一次更新 | 1.0 | 93 | 0.558% |
| Query | 按类型查询缓存命中 | 0.4 | 37 | 0.222% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Sequence` | `int` | 8 | 范围比较 | `Sequence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 69 | 0.414% |
| Clone | 逐字段复制为新实例 | 1.6 | 110 | 0.66% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 83 | 0.498% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 97 | 0.582% |
| Validate | 逐字段范围/长度校验 | 1.1 | 76 | 0.456% |
| Tick | 预算切片内的一次更新 | 1.0 | 69 | 0.414% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkNetClockVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `120` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.72%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(119)` 为 true，`OverBudget(121)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Retries` | `int` | 8 | 范围比较 | `Retries` |
| `Rate` | `int` | 8 | 范围比较 | `Rate` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BudgetBytes` | `int` | 8 | 范围比较 | `BudgetBytes` |
| `Reliable` | `bool` | 1 | 无 | `Reliable` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 120 | 0.72% |
| Clone | 逐字段复制为新实例 | 1.6 | 192 | 1.152% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 144 | 0.864% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 168 | 1.008% |
| Validate | 逐字段范围/长度校验 | 1.1 | 132 | 0.792% |
| Tick | 预算切片内的一次更新 | 1.0 | 120 | 0.72% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

