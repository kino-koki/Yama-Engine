# 开销台账 · World

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：17020
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`102.118%`

## 逐组件台账

### `BkWorChunkCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorChunkFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorChunkPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorChunkBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorChunkCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorChunkStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorChunkShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorChunkDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorChunkIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorChunkVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorTileCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTileFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorTilePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTileBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorTileCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorTileStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTileShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorTileDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorTileIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTileVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorBiomeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBiomeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorBiomePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBiomeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorBiomeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorBiomeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBiomeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorBiomeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorBiomeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBiomeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorWeatherCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWeatherFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorWeatherPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWeatherBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorWeatherCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorWeatherStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWeatherShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorWeatherDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorWeatherIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWeatherVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorTimeOfDayCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTimeOfDayFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorTimeOfDayPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTimeOfDayBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorTimeOfDayCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorTimeOfDayStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTimeOfDayShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorTimeOfDayDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorTimeOfDayIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTimeOfDayVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorTerrainCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTerrainFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorTerrainPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTerrainBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorTerrainCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorTerrainStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTerrainShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorTerrainDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorTerrainIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorTerrainVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorFoliageCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorFoliageFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorFoliagePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorFoliageBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorFoliageCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorFoliageStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorFoliageShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorFoliageDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorFoliageIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorFoliageVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorWaterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWaterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorWaterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWaterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorWaterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorWaterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWaterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorWaterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorWaterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorWaterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSkyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSkyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSkyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSkyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorSkyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorSkyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSkyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorSkyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorSkyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSkyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorNavRegionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorNavRegionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorNavRegionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorNavRegionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorNavRegionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorNavRegionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorNavRegionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorNavRegionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorNavRegionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorNavRegionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorPortalCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPortalFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorPortalPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPortalBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorPortalCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorPortalStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPortalShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorPortalDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorPortalIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPortalVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorStreamingCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorStreamingFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkWorStreamingPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorStreamingBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorStreamingCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorStreamingStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorStreamingShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorStreamingDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorStreamingIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorStreamingVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorLightProbeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLightProbeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkWorLightProbePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLightProbeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorLightProbeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorLightProbeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLightProbeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorLightProbeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorLightProbeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLightProbeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorZoneCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorZoneFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorZonePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorZoneBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorZoneCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkWorZoneStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorZoneShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorZoneDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorZoneIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorZoneVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorLandmarkCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLandmarkFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkWorLandmarkPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLandmarkBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorLandmarkCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkWorLandmarkStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLandmarkShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorLandmarkDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorLandmarkIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorLandmarkVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorResourceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorResourceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorResourcePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorResourceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkWorResourceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkWorResourceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorResourceShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkWorResourceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorResourceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorResourceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorSettlementCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSettlementFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSettlementPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSettlementBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSettlementCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSettlementStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSettlementShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorSettlementDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorSettlementIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSettlementVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorPathCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPathFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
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

### `BkWorPathPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPathBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

### `BkWorPathCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorPathStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPathShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorPathDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorPathIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorPathVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorBoundaryCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBoundaryFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkWorBoundaryPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBoundaryBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorBoundaryCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorBoundaryStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBoundaryShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkWorBoundaryDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorBoundaryIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorBoundaryVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSeedCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSeedFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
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

### `BkWorSeedPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `84` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.504%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(83)` 为 true，`OverBudget(85)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 84 | 0.504% |
| Clone | 逐字段复制为新实例 | 1.6 | 134 | 0.804% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 101 | 0.606% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 118 | 0.708% |
| Validate | 逐字段范围/长度校验 | 1.1 | 92 | 0.552% |
| Tick | 预算切片内的一次更新 | 1.0 | 84 | 0.504% |
| Query | 按类型查询缓存命中 | 0.4 | 34 | 0.204% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 25 | 0.15% |

#### 优化建议

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSeedBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `64` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkWorSeedCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `100` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.6%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(99)` 为 true，`OverBudget(101)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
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

### `BkWorSeedStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `101` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.606%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(100)` 为 true，`OverBudget(102)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 101 | 0.606% |
| Clone | 逐字段复制为新实例 | 1.6 | 162 | 0.972% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 121 | 0.726% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 141 | 0.846% |
| Validate | 逐字段范围/长度校验 | 1.1 | 111 | 0.666% |
| Tick | 预算切片内的一次更新 | 1.0 | 101 | 0.606% |
| Query | 按类型查询缓存命中 | 0.4 | 40 | 0.24% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 30 | 0.18% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSeedShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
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

### `BkWorSeedDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Size` | `float` | 8 | 范围比较 | `Size` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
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

### `BkWorSeedIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
| `Level` | `int` | 8 | 范围比较 | `Level` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Density` | `float` | 8 | 范围比较 | `Density` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 71 | 0.426% |
| Clone | 逐字段复制为新实例 | 1.6 | 114 | 0.684% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 85 | 0.51% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 99 | 0.594% |
| Validate | 逐字段范围/长度校验 | 1.1 | 78 | 0.468% |
| Tick | 预算切片内的一次更新 | 1.0 | 71 | 0.426% |
| Query | 按类型查询缓存命中 | 0.4 | 28 | 0.168% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 21 | 0.126% |

#### 优化建议

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkWorSeedVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `116` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.696%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(115)` 为 true，`OverBudget(117)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Height` | `float` | 8 | 范围比较 | `Height` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Budget` | `int` | 8 | 范围比较 | `Budget` |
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

