# 开销台账 · Vfx

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16780
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`100.678%`

## 逐组件台账

### `BkVfxEmitterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxEmitterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxEmitterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticlePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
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

### `BkVfxParticleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxParticleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkVfxBurstIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxBurstVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkVfxAttractorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxAttractorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoisePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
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

### `BkVfxNoiseIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxNoiseVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForcePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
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

### `BkVfxForceIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxForceVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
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

### `BkVfxribbonIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxribbonVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxRibbonIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxRibbonVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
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

### `BkVfxTrailIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxTrailVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkVfxGlowIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxGlowVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwavePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxShockwaveIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxShockwaveVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxDebrisIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDebrisVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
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

### `BkVfxSplashIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSplashVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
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

### `BkVfxSmokeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSmokeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkVfxSparkIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxSparkVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolvePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxDissolveIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDissolveVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkVfxDistortionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDistortionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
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

### `BkVfxLightIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxLightVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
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

### `BkVfxDecalIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxDecalVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `87` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.522%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(86)` 为 true，`OverBudget(88)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `77` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `96` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.576%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(95)` 为 true，`OverBudget(97)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 96 | 0.576% |
| Clone | 逐字段复制为新实例 | 1.6 | 154 | 0.924% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 115 | 0.69% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 134 | 0.804% |
| Validate | 逐字段范围/长度校验 | 1.1 | 106 | 0.636% |
| Tick | 预算切片内的一次更新 | 1.0 | 96 | 0.576% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 29 | 0.174% |

#### 优化建议

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 95 | 0.57% |
| Clone | 逐字段复制为新实例 | 1.6 | 152 | 0.912% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 114 | 0.684% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 133 | 0.798% |
| Validate | 逐字段范围/长度校验 | 1.1 | 105 | 0.63% |
| Tick | 预算切片内的一次更新 | 1.0 | 95 | 0.57% |
| Query | 按类型查询缓存命中 | 0.4 | 38 | 0.228% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 28 | 0.168% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `66` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.396%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(65)` 为 true，`OverBudget(67)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 66 | 0.396% |
| Clone | 逐字段复制为新实例 | 1.6 | 106 | 0.636% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 79 | 0.474% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 92 | 0.552% |
| Validate | 逐字段范围/长度校验 | 1.1 | 73 | 0.438% |
| Tick | 预算切片内的一次更新 | 1.0 | 66 | 0.396% |
| Query | 按类型查询缓存命中 | 0.4 | 26 | 0.156% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 20 | 0.12% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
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

### `BkVfxFieldIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `85` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Rate` | `float` | 8 | 范围比较 | `Rate` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkVfxFieldVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `111` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.666%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(110)` 为 true，`OverBudget(112)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Strength` | `float` | 8 | 范围比较 | `Strength` |
| `Seed` | `int` | 8 | 范围比较 | `Seed` |
| `Lifetime` | `float` | 8 | 范围比较 | `Lifetime` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Count` | `int` | 8 | 范围比较 | `Count` |
| `Noise` | `float` | 8 | 范围比较 | `Noise` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 111 | 0.666% |
| Clone | 逐字段复制为新实例 | 1.6 | 178 | 1.068% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 133 | 0.798% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 155 | 0.93% |
| Validate | 逐字段范围/长度校验 | 1.1 | 122 | 0.732% |
| Tick | 预算切片内的一次更新 | 1.0 | 111 | 0.666% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

