# 开销台账 · Transform

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16060
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`96.358%`

## 逐组件台账

### `BkTraPositionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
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

### `BkTraPositionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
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

### `BkTraPositionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPositionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraPositionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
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

### `BkTraRotationCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraRotationShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraRotationIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraRotationVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScalePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraScaleCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraScaleShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraScaleIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkTraScaleVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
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

### `BkTraPivotCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraPivotShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraPivotIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraPivotVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraAnchorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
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

### `BkTraAnchorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraAnchorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraAnchorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraOffsetCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraOffsetShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOffsetIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkTraOffsetVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraSkewCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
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

### `BkTraSkewShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSkewIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkTraSkewVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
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

### `BkTraShearCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraShearShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraShearIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraShearVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraDepthCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraDepthShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraDepthIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraDepthVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraLayerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraLayerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraLayerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraLayerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkTraSnapCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkTraSnapShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraSnapIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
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

### `BkTraSnapVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraGridCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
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

### `BkTraGridShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraGridIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraGridVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraBoundsCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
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

### `BkTraBoundsShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBoundsIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraBoundsVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkTraExtentCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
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

### `BkTraExtentShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraExtentIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraExtentVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkTraOriginCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkTraOriginShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraOriginIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraOriginVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraTiltCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraTiltShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTiltIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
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

### `BkTraTiltVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraTwistCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraTwistShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraTwistIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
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

### `BkTraTwistVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraBendCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkTraBendShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraBendIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraBendVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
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

### `BkTraWarpCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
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

### `BkTraWarpShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraWarpIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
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

### `BkTraWarpVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `61` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.366%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(60)` 为 true，`OverBudget(62)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `81` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.486%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(80)` 为 true，`OverBudget(82)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `65` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.39%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(64)` 为 true，`OverBudget(66)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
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

### `BkTraFollowCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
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

### `BkTraFollowShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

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

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Pitch` | `float` | 8 | 范围比较 | `Pitch` |
| `SnapStep` | `float` | 8 | 范围比较 | `SnapStep` |
| `Z` | `float` | 8 | 范围比较 | `Z` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkTraFollowIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Y` | `float` | 8 | 范围比较 | `Y` |
| `Scale` | `float` | 8 | 范围比较 | `Scale` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkTraFollowVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `115` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.69%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(114)` 为 true，`OverBudget(116)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `X` | `float` | 8 | 范围比较 | `X` |
| `Roll` | `float` | 8 | 范围比较 | `Roll` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Yaw` | `float` | 8 | 范围比较 | `Yaw` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 115 | 0.69% |
| Clone | 逐字段复制为新实例 | 1.6 | 184 | 1.104% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 138 | 0.828% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 161 | 0.966% |
| Validate | 逐字段范围/长度校验 | 1.1 | 127 | 0.762% |
| Tick | 预算切片内的一次更新 | 1.0 | 115 | 0.69% |
| Query | 按类型查询缓存命中 | 0.4 | 46 | 0.276% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 34 | 0.204% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

