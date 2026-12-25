# 开销台账 · AI

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16340
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`98.038%`

## 逐组件台账

### `BkAIxBehaviorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxBehaviorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxBehaviorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBehaviorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxNavigatorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxNavigatorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxNavigatorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxNavigatorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxPerceptionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxPerceptionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxPerceptionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPerceptionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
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

### `BkAIxMemoryCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxMemoryStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkAIxMemoryDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxMemoryVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxGoalCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxGoalStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalShared`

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
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxGoalDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxGoalVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkAIxPlannerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxPlannerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkAIxPlannerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPlannerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxBlackboardCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxBlackboardStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxBlackboardDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxBlackboardVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAIxSelectorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxSelectorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorShared`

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
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxSelectorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSelectorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkAIxSequenceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequencePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxSequenceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceShared`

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
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxSequenceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSequenceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAIxDecisionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxDecisionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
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

### `BkAIxDecisionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDecisionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkAIxPatrolCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxPatrolStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxPatrolDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxPatrolVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkAIxSquadCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxSquadStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadShared`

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
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxSquadDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSquadVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkAIxThreatCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkAIxThreatStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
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

### `BkAIxThreatDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxThreatVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkAIxUtilityCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxUtilityStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxUtilityDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxUtilityVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAIxLearningCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxLearningStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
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

### `BkAIxLearningDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxLearningVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxDialogueCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialoguePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxDialogueStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxDialogueDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxDialogueVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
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

### `BkAIxScheduleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxSchedulePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkAIxScheduleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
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

### `BkAIxScheduleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxScheduleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAIxTerritoryCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxTerritoryStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxTerritoryDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxTerritoryVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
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

### `BkAIxAttentionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxAttentionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `53` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.318%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(52)` 为 true，`OverBudget(54)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkAIxAttentionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxAttentionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAIxIntentCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `67` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.402%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(66)` 为 true，`OverBudget(68)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `87` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Confidence` | `float` | 8 | 范围比较 | `Confidence` |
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

### `BkAIxIntentStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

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

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentShared`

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
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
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

### `BkAIxIntentDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `86` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.516%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(85)` 为 true，`OverBudget(87)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 86 | 0.516% |
| Clone | 逐字段复制为新实例 | 1.6 | 138 | 0.828% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 103 | 0.618% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 120 | 0.72% |
| Validate | 逐字段范围/长度校验 | 1.1 | 95 | 0.57% |
| Tick | 预算切片内的一次更新 | 1.0 | 86 | 0.516% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 26 | 0.156% |

#### 优化建议

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Memory` | `int` | 8 | 范围比较 | `Memory` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 70 | 0.42% |
| Clone | 逐字段复制为新实例 | 1.6 | 112 | 0.672% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 84 | 0.504% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 98 | 0.588% |
| Validate | 逐字段范围/长度校验 | 1.1 | 77 | 0.462% |
| Tick | 预算切片内的一次更新 | 1.0 | 70 | 0.42% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAIxIntentVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Interval` | `float` | 8 | 范围比较 | `Interval` |
| `Cooldown` | `float` | 8 | 范围比较 | `Cooldown` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

