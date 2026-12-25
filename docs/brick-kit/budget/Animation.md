# 开销台账 · Animation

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

### `BkAniClipCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniClipFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniClipPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniClipBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniClipCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniClipStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniClipShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniClipDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniClipIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniClipVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStateCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniStateFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStatePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniStateBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStateCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniStateStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStateShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStateDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniStateIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniStateVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniTransitionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniTransitionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniTransitionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTransitionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniTransitionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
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

### `BkAniBlendFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniBlendBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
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

### `BkAniBlendStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBlendIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniBlendVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniLayerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniLayerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniLayerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniLayerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniLayerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniMaskFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniMaskBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniMaskStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMaskIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniMaskVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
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

### `BkAniIkFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniIkBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniIkStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniIkIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniIkVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBoneCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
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

### `BkAniBoneFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBonePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniBoneBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBoneCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniBoneStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBoneShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBoneDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniBoneIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniBoneVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurveCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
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

### `BkAniCurveFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurvePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniCurveBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurveCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniCurveStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurveShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurveDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniCurveIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniCurveVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniEventFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniEventBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniEventStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniEventIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniEventVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniRetargetFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniRetargetBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniRetargetStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRetargetIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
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

### `BkAniRetargetVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPoseCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniPoseFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPosePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniPoseBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPoseCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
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

### `BkAniPoseStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPoseShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPoseDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniPoseIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniPoseVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkAniRootMotionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniRootMotionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniRootMotionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRootMotionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniRootMotionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniSyncFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniSyncBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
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

### `BkAniSyncStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniSyncIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniSyncVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelineCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniTimelineFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelinePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniTimelineBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelineCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniTimelineStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelineShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelineDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniTimelineIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniTimelineVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniParameterFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniParameterBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniParameterStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniParameterIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniParameterVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniWeightFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniWeightBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniWeightStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniWeightIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniWeightVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniFadeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniFadeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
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

### `BkAniFadeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniFadeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniFadeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkAniMirrorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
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

### `BkAniMirrorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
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

### `BkAniMirrorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniMirrorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniMirrorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `82` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.492%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(81)` 为 true，`OverBudget(83)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniRigFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `71` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `88` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.528%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(87)` 为 true，`OverBudget(89)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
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

### `BkAniRigBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `71` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.426%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(70)` 为 true，`OverBudget(72)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `85` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.51%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(84)` 为 true，`OverBudget(86)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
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

### `BkAniRigStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `109` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.654%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(108)` 为 true，`OverBudget(110)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `ChunkBytes` | `int` | 8 | 范围比较 | `ChunkBytes` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 109 | 0.654% |
| Clone | 逐字段复制为新实例 | 1.6 | 174 | 1.044% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 131 | 0.786% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 153 | 0.918% |
| Validate | 逐字段范围/长度校验 | 1.1 | 120 | 0.72% |
| Tick | 预算切片内的一次更新 | 1.0 | 109 | 0.654% |
| Query | 按类型查询缓存命中 | 0.4 | 44 | 0.264% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 33 | 0.198% |

#### 优化建议

- 采用「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `55` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.33%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(54)` 为 true，`OverBudget(56)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 55 | 0.33% |
| Clone | 逐字段复制为新实例 | 1.6 | 88 | 0.528% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 66 | 0.396% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 77 | 0.462% |
| Validate | 逐字段范围/长度校验 | 1.1 | 61 | 0.366% |
| Tick | 预算切片内的一次更新 | 1.0 | 55 | 0.33% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `79` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.474%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(78)` 为 true，`OverBudget(80)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Blend` | `float` | 8 | 范围比较 | `Blend` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `StepIndex` | `int` | 8 | 范围比较 | `StepIndex` |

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

- 采用「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkAniRigIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Speed` | `float` | 8 | 范围比较 | `Speed` |
| `Influence` | `float` | 8 | 范围比较 | `Influence` |
| `Layer` | `int` | 8 | 范围比较 | `Layer` |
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

### `BkAniRigVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `124` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.744%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(123)` 为 true，`OverBudget(125)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Duration` | `float` | 8 | 范围比较 | `Duration` |
| `Loop` | `bool` | 1 | 无 | `Loop` |
| `Weight` | `float` | 8 | 范围比较 | `Weight` |
| `Frame` | `int` | 8 | 范围比较 | `Frame` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 124 | 0.744% |
| Clone | 逐字段复制为新实例 | 1.6 | 198 | 1.188% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 149 | 0.894% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 174 | 1.044% |
| Validate | 逐字段范围/长度校验 | 1.1 | 136 | 0.816% |
| Tick | 预算切片内的一次更新 | 1.0 | 124 | 0.744% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 37 | 0.222% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

