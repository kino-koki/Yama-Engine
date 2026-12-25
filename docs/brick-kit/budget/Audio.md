# 开销台账 · Audio

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16680
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`100.078%`

## 逐组件台账

### `BkAudSourceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourcePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSourceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudListenerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudMixerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudBusVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudFilterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudReverbVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudEchoVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudCompressorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudLimiterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSpatialVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudOcclusionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudDopplerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudAttenuationVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudStreamVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudClipVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoicePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudVoiceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGroupVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudSnapshotVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudPanningVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 63 | 0.378% |
| Clone | 逐字段复制为新实例 | 1.6 | 101 | 0.606% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 76 | 0.456% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 88 | 0.528% |
| Validate | 逐字段范围/长度校验 | 1.1 | 69 | 0.414% |
| Tick | 预算切片内的一次更新 | 1.0 | 63 | 0.378% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 80 | 0.48% |
| Clone | 逐字段复制为新实例 | 1.6 | 128 | 0.768% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 96 | 0.576% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 112 | 0.672% |
| Validate | 逐字段范围/长度校验 | 1.1 | 88 | 0.528% |
| Tick | 预算切片内的一次更新 | 1.0 | 80 | 0.48% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `Voices` | `int` | 8 | 范围比较 | `Voices` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 65 | 0.39% |
| Clone | 逐字段复制为新实例 | 1.6 | 104 | 0.624% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 78 | 0.468% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 91 | 0.546% |
| Validate | 逐字段范围/长度校验 | 1.1 | 72 | 0.432% |
| Tick | 预算切片内的一次更新 | 1.0 | 65 | 0.39% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `88` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 88 | 0.528% |
| Clone | 逐字段复制为新实例 | 1.6 | 141 | 0.846% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 106 | 0.636% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 123 | 0.738% |
| Validate | 逐字段范围/长度校验 | 1.1 | 97 | 0.582% |
| Tick | 预算切片内的一次更新 | 1.0 | 88 | 0.528% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `106` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.636%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(105)` 为 true，`OverBudget(107)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 106 | 0.636% |
| Clone | 逐字段复制为新实例 | 1.6 | 170 | 1.02% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 127 | 0.762% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 148 | 0.888% |
| Validate | 逐字段范围/长度校验 | 1.1 | 117 | 0.702% |
| Tick | 预算切片内的一次更新 | 1.0 | 106 | 0.636% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `67` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Attack` | `float` | 8 | 范围比较 | `Attack` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 67 | 0.402% |
| Clone | 逐字段复制为新实例 | 1.6 | 107 | 0.642% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 80 | 0.48% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 94 | 0.564% |
| Validate | 逐字段范围/长度校验 | 1.1 | 74 | 0.444% |
| Tick | 预算切片内的一次更新 | 1.0 | 67 | 0.402% |
| Query | 按类型查询缓存命中 | 0.4 | 27 | 0.162% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Pan` | `float` | 8 | 范围比较 | `Pan` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 90 | 0.54% |
| Clone | 逐字段复制为新实例 | 1.6 | 144 | 0.864% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 108 | 0.648% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 126 | 0.756% |
| Validate | 逐字段范围/长度校验 | 1.1 | 99 | 0.594% |
| Tick | 预算切片内的一次更新 | 1.0 | 90 | 0.54% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 79 | 0.474% |
| Clone | 逐字段复制为新实例 | 1.6 | 126 | 0.756% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 95 | 0.57% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 111 | 0.666% |
| Validate | 逐字段范围/长度校验 | 1.1 | 87 | 0.522% |
| Tick | 预算切片内的一次更新 | 1.0 | 79 | 0.474% |
| Query | 按类型查询缓存命中 | 0.4 | 32 | 0.192% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 24 | 0.144% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAudGainVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Gain` | `float` | 8 | 范围比较 | `Gain` |
| `Release` | `float` | 8 | 范围比较 | `Release` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 116 | 0.696% |
| Clone | 逐字段复制为新实例 | 1.6 | 186 | 1.116% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 139 | 0.834% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 162 | 0.972% |
| Validate | 逐字段范围/长度校验 | 1.1 | 128 | 0.768% |
| Tick | 预算切片内的一次更新 | 1.0 | 116 | 0.696% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

