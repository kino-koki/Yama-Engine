# 开销台账 · UI

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16820
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`100.918%`

## 逐组件台账

### `BkUIxPanelCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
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

### `BkUIxPanelFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPanelVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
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

### `BkUIxLabelFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLabelVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkUIxButtonFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxButtonVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkUIxSliderFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxSliderVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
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

### `BkUIxCanvasFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCanvasVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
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

### `BkUIxLayoutFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxLayoutVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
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

### `BkUIxAnchorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxAnchorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkUIxPaddingFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxPaddingVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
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

### `BkUIxScrollFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxScrollVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkUIxTooltipFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTooltipVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkUIxInputFieldFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxInputFieldVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkUIxImageFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImagePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxImageVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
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

### `BkUIxToggleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTogglePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxToggleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkUIxDropdownFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxDropdownVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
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

### `BkUIxCursorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxCursorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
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

### `BkUIxThemeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxThemeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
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

### `BkUIxTransitionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxTransitionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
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

### `BkUIxModalFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxModalVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkUIxBindingFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxBindingVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `74` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.444%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(73)` 为 true，`OverBudget(75)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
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

### `BkUIxFocusFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 75 | 0.45% |
| Clone | 逐字段复制为新实例 | 1.6 | 120 | 0.72% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 90 | 0.54% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 105 | 0.63% |
| Validate | 逐字段范围/长度校验 | 1.1 | 82 | 0.492% |
| Tick | 预算切片内的一次更新 | 1.0 | 75 | 0.45% |
| Query | 按类型查询缓存命中 | 0.4 | 30 | 0.18% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `78` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.468%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(77)` 为 true，`OverBudget(79)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 78 | 0.468% |
| Clone | 逐字段复制为新实例 | 1.6 | 125 | 0.75% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 94 | 0.564% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 109 | 0.654% |
| Validate | 逐字段范围/长度校验 | 1.1 | 86 | 0.516% |
| Tick | 预算切片内的一次更新 | 1.0 | 78 | 0.468% |
| Query | 按类型查询缓存命中 | 0.4 | 31 | 0.186% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 23 | 0.138% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `73` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.438%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(72)` 为 true，`OverBudget(74)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 73 | 0.438% |
| Clone | 逐字段复制为新实例 | 1.6 | 117 | 0.702% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 88 | 0.528% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 102 | 0.612% |
| Validate | 逐字段范围/长度校验 | 1.1 | 80 | 0.48% |
| Tick | 预算切片内的一次更新 | 1.0 | 73 | 0.438% |
| Query | 按类型查询缓存命中 | 0.4 | 29 | 0.174% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 22 | 0.132% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `93` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.558%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(92)` 为 true，`OverBudget(94)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 105 | 0.63% |
| Clone | 逐字段复制为新实例 | 1.6 | 168 | 1.008% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 126 | 0.756% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 147 | 0.882% |
| Validate | 逐字段范围/长度校验 | 1.1 | 116 | 0.696% |
| Tick | 预算切片内的一次更新 | 1.0 | 105 | 0.63% |
| Query | 按类型查询缓存命中 | 0.4 | 42 | 0.252% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 32 | 0.192% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Width` | `float` | 8 | 范围比较 | `Width` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `80` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.48%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(79)` 为 true，`OverBudget(81)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Order` | `int` | 8 | 范围比较 | `Order` |
| `Value` | `float` | 8 | 范围比较 | `Value` |
| `Opacity` | `float` | 8 | 范围比较 | `Opacity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkUIxFocusVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `117` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.702%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(116)` 为 true，`OverBudget(118)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Padding` | `float` | 8 | 范围比较 | `Padding` |
| `Interactive` | `bool` | 1 | 无 | `Interactive` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 117 | 0.702% |
| Clone | 逐字段复制为新实例 | 1.6 | 187 | 1.122% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 140 | 0.84% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 164 | 0.984% |
| Validate | 逐字段范围/长度校验 | 1.1 | 129 | 0.774% |
| Tick | 预算切片内的一次更新 | 1.0 | 117 | 0.702% |
| Query | 按类型查询缓存命中 | 0.4 | 47 | 0.282% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 35 | 0.21% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

