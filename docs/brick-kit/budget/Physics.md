# 开销台账 · Physics

> 200 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 域汇总

- 组件数：200
- 登记 ticks 合计：16580
- 托管字节合计：16480
- 每次分配字节合计：2880
- 若全部组件同帧执行，占 16667 ticks 帧预算：`99.478%`

## 逐组件台账

### `BkPhyRigidBodyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyRigidBodyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyRigidBodyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRigidBodyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRigidBodyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRigidBodyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyRigidBodyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRigidBodyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyRigidBodyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRigidBodyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyColliderFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyColliderPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyColliderShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyColliderIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyColliderVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyJointFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyJointPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyJointShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyJointIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyJointVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhySpringFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhySpringPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhySpringShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhySpringIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySpringVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyDamperFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyDamperPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyDamperShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyDamperIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyDamperVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyFrictionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyFrictionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyFrictionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyFrictionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFrictionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyRestitutionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkPhyRestitutionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyRestitutionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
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

### `BkPhyRestitutionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRestitutionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkPhyMassFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyMassPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyMassShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyMassIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMassVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyInertiaFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkPhyInertiaPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkPhyInertiaShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyInertiaIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyInertiaVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyConstraintFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkPhyConstraintPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyConstraintShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyConstraintIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyConstraintVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyTriggerFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyTriggerPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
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

### `BkPhyTriggerShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyTriggerIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyTriggerVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyRaycastFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyRaycastPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkPhyRaycastShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyRaycastIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyRaycastVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyBuoyancyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyBuoyancyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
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

### `BkPhyBuoyancyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyBuoyancyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBuoyancyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhySoftBodyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkPhySoftBodyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhySoftBodyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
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

### `BkPhySoftBodyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySoftBodyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyClothFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyClothPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyClothShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyClothIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyClothVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyFluidFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyFluidPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyFluidShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyFluidIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyFluidVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhyContactFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhyContactPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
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

### `BkPhyContactShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyContactIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyContactVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkPhySolverFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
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

### `BkPhySolverPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhySolverShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhySolverIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhySolverVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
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

### `BkPhyBroadphaseFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyBroadphasePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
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

### `BkPhyBroadphaseShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyBroadphaseIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyBroadphaseVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `70` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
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

### `BkPhyMotorFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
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

### `BkPhyMotorPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `83` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.498%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(82)` 为 true，`OverBudget(84)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `70` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.42%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(69)` 为 true，`OverBudget(71)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `91` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `94` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.564%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(93)` 为 true，`OverBudget(95)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Restitution` | `float` | 8 | 范围比较 | `Restitution` |
| `Priority` | `int` | 8 | 范围比较 | `Priority` |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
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

### `BkPhyMotorShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `54` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.324%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(53)` 为 true，`OverBudget(55)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `RefCount` | `int` | 8 | 范围比较 | `RefCount` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 54 | 0.324% |
| Clone | 逐字段复制为新实例 | 1.6 | 86 | 0.516% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 65 | 0.39% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 76 | 0.456% |
| Validate | 逐字段范围/长度校验 | 1.1 | 59 | 0.354% |
| Tick | 预算切片内的一次更新 | 1.0 | 54 | 0.324% |
| Query | 按类型查询缓存命中 | 0.4 | 22 | 0.132% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 16 | 0.096% |

#### 优化建议

- 采用「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `90` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.54%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(89)` 为 true，`OverBudget(91)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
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

### `BkPhyMotorIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `76` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.456%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(75)` 为 true，`OverBudget(77)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Substeps` | `int` | 8 | 范围比较 | `Substeps` |
| `Mass` | `float` | 8 | 范围比较 | `Mass` |
| `Iterations` | `int` | 8 | 范围比较 | `Iterations` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkPhyMotorVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `125` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.75%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(124)` 为 true，`OverBudget(126)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Stiffness` | `float` | 8 | 范围比较 | `Stiffness` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Friction` | `float` | 8 | 范围比较 | `Friction` |
| `Enabled` | `bool` | 1 | 无 | `Enabled` |
| `Damping` | `float` | 8 | 范围比较 | `Damping` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 125 | 0.75% |
| Clone | 逐字段复制为新实例 | 1.6 | 200 | 1.2% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 150 | 0.9% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 175 | 1.05% |
| Validate | 逐字段范围/长度校验 | 1.1 | 138 | 0.828% |
| Tick | 预算切片内的一次更新 | 1.0 | 125 | 0.75% |
| Query | 按类型查询缓存命中 | 0.4 | 50 | 0.3% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 38 | 0.228% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

