# 开销台账 · Diagnostics

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16460
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`98.758%`

## 逐组件台账

### `BkDiaCounterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkDiaCounterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaCounterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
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

### `BkDiaTimerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTimerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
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

### `BkDiaMarkerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaMarkerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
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

### `BkDiaBudgetShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaBudgetVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTracePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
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

### `BkDiaTraceShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaTraceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfilePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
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

### `BkDiaProfileShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaProfileVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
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

### `BkDiaAssertShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAssertVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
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

### `BkDiaLogShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLogVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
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

### `BkDiaHeatmapShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHeatmapVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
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

### `BkDiaGaugeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaGaugeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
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

### `BkDiaHistogramShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaHistogramVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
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

### `BkDiaSnapshotShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSnapshotVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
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

### `BkDiaWatchdogShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaWatchdogVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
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

### `BkDiaLeakShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaLeakVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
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

### `BkDiaAllocationShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaAllocationVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFramePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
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

### `BkDiaFrameShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaFrameVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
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

### `BkDiaStackShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaStackVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSamplePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkDiaSampleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaSampleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkDiaReportShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaReportVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 83 | 0.498% |
| Clone | 逐字段复制为新实例 | 1.6 | 133 | 0.798% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 100 | 0.6% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 116 | 0.696% |
| Validate | 逐字段范围/长度校验 | 1.1 | 91 | 0.546% |
| Tick | 预算切片内的一次更新 | 1.0 | 83 | 0.498% |
| Query | 按类型查询缓存命中 | 0.4 | 33 | 0.198% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `62` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.372%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(61)` 为 true，`OverBudget(63)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 62 | 0.372% |
| Clone | 逐字段复制为新实例 | 1.6 | 99 | 0.594% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 74 | 0.444% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 87 | 0.522% |
| Validate | 逐字段范围/长度校验 | 1.1 | 68 | 0.408% |
| Tick | 预算切片内的一次更新 | 1.0 | 62 | 0.372% |
| Query | 按类型查询缓存命中 | 0.4 | 25 | 0.15% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `89` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.534%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(88)` 为 true，`OverBudget(90)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `Window` | `int` | 8 | 范围比较 | `Window` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 89 | 0.534% |
| Clone | 逐字段复制为新实例 | 1.6 | 142 | 0.852% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 107 | 0.642% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 125 | 0.75% |
| Validate | 逐字段范围/长度校验 | 1.1 | 98 | 0.588% |
| Tick | 预算切片内的一次更新 | 1.0 | 89 | 0.534% |
| Query | 按类型查询缓存命中 | 0.4 | 36 | 0.216% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 27 | 0.162% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 64 | 0.384% |
| Clone | 逐字段复制为新实例 | 1.6 | 102 | 0.612% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 77 | 0.462% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 90 | 0.54% |
| Validate | 逐字段范围/长度校验 | 1.1 | 70 | 0.42% |
| Tick | 预算切片内的一次更新 | 1.0 | 64 | 0.384% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 19 | 0.114% |

#### 优化建议

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 87 | 0.522% |
| Clone | 逐字段复制为新实例 | 1.6 | 139 | 0.834% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 104 | 0.624% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 122 | 0.732% |
| Validate | 逐字段范围/长度校验 | 1.1 | 96 | 0.576% |
| Tick | 预算切片内的一次更新 | 1.0 | 87 | 0.522% |
| Query | 按类型查询缓存命中 | 0.4 | 35 | 0.21% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `105` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.63%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(104)` 为 true，`OverBudget(106)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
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

### `BkDiaThresholdShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `63` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.378%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(62)` 为 true，`OverBudget(64)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `Samples` | `int` | 8 | 范围比较 | `Samples` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `72` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.432%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(71)` 为 true，`OverBudget(73)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Depth` | `int` | 8 | 范围比较 | `Depth` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Verbose` | `bool` | 1 | 无 | `Verbose` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkDiaThresholdVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `110` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.66%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(109)` 为 true，`OverBudget(111)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Bucket` | `int` | 8 | 范围比较 | `Bucket` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Limit` | `float` | 8 | 范围比较 | `Limit` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 110 | 0.66% |
| Clone | 逐字段复制为新实例 | 1.6 | 176 | 1.056% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 132 | 0.792% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 154 | 0.924% |
| Validate | 逐字段范围/长度校验 | 1.1 | 121 | 0.726% |
| Tick | 预算切片内的一次更新 | 1.0 | 110 | 0.66% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

