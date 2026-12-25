# 开销台账 · Rendering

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

### `BkRenMeshCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenMeshShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenMeshDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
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

### `BkRenMeshIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMeshVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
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

### `BkRenMaterialShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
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

### `BkRenMaterialDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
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

### `BkRenMaterialIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenMaterialVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenShaderShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenShaderDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenShaderIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShaderVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTexturePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkRenTextureShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenTextureDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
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

### `BkRenTextureIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTextureVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenCullingShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenCullingDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenCullingIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenCullingVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenLightmapShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenLightmapDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenLightmapIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLightmapVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenShadowShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenShadowDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkRenShadowIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenShadowVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenReflectionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenReflectionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenReflectionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenReflectionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenFogVolumeShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenFogVolumeDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenFogVolumeIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenFogVolumeVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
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

### `BkRenDecalShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenDecalDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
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

### `BkRenDecalIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenDecalVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpritePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenSpriteShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenSpriteDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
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

### `BkRenSpriteIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSpriteVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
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

### `BkRenSplatShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenSplatDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkRenSplatIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenSplatVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenLodShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenLodDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenLodIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenLodVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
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

### `BkRenOcclusionShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenOcclusionDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenOcclusionIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOcclusionVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenTessellationShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenTessellationDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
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

### `BkRenTessellationIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTessellationVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenBillboardShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenBillboardDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenBillboardIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenBillboardVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenTrailShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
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

### `BkRenTrailDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenTrailIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTrailVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlinePooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenOutlineShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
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

### `BkRenOutlineDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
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

### `BkRenOutlineIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenOutlineVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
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

### `BkRenTransparencyShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenTransparencyDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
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

### `BkRenTransparencyIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTransparencyVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapCompact`

- 变体：紧凑布局；字段数：7
- 登记预算：ticks `69` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.414%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(68)` 为 true，`OverBudget(70)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `PackFlags` | `int` | 8 | 范围比较 | `PackFlags` |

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

- 采用「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapFast`

- 变体：热路径优先；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `InlineBudget` | `int` | 8 | 范围比较 | `InlineBudget` |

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

- 采用「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapPooled`

- 变体：池化复用；字段数：7
- 登记预算：ticks `91` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.546%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(90)` 为 true，`OverBudget(92)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `PoolId` | `int` | 8 | 范围比较 | `PoolId` |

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

- 采用「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapBatched`

- 变体：批处理；字段数：7
- 登记预算：ticks `75` / managed `88` / alloc `0`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `BatchSize` | `int` | 8 | 范围比较 | `BatchSize` |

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

- 采用「批处理」策略：按批合并更新，摊薄每实体调度开销。
- 分配字节为 0，该变体走池化/紧凑/共享路径，热路径不产生托管分配。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapCached`

- 变体：缓存结果；字段数：7
- 登记预算：ticks `95` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.57%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(94)` 为 true，`OverBudget(96)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `CacheVersion` | `int` | 8 | 范围比较 | `CacheVersion` |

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

- 采用「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapStreamed`

- 变体：流式加载；字段数：7
- 登记预算：ticks `99` / managed `88` / alloc `24`
- 帧预算占比（16667 ticks）：`0.594%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(98)` 为 true，`OverBudget(100)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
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

### `BkRenTonemapShared`

- 变体：共享配置；字段数：7
- 登记预算：ticks `64` / managed `80` / alloc `0`
- 帧预算占比（16667 ticks）：`0.384%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(63)` 为 true，`OverBudget(65)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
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

### `BkRenTonemapDeterministic`

- 变体：确定性；字段数：7
- 登记预算：ticks `77` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.462%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(76)` 为 true，`OverBudget(78)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `Threshold` | `float` | 8 | 范围比较 | `Threshold` |
| `Quality` | `int` | 8 | 范围比较 | `Quality` |
| `Intensity` | `float` | 8 | 范围比较 | `Intensity` |
| `CpuTicks` | `int` | 8 | 范围比较 | `CpuTicks` |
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

### `BkRenTonemapIncremental`

- 变体：增量更新；字段数：7
- 登记预算：ticks `75` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.45%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(74)` 为 true，`OverBudget(76)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `LodBias` | `float` | 8 | 范围比较 | `LodBias` |
| `Dirty` | `bool` | 1 | 无 | `Dirty` |
| `DirtyMask` | `int` | 8 | 范围比较 | `DirtyMask` |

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

- 采用「增量更新」策略：只处理变更集，避免全量遍历。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

### `BkRenTonemapVerified`

- 变体：强校验；字段数：7
- 登记预算：ticks `119` / managed `80` / alloc `24`
- 帧预算占比（16667 ticks）：`0.714%`
- 超额判定示例：`BrickBudgetLedger.OverBudget(118)` 为 true，`OverBudget(120)` 为 false。

#### 字段级开销账

| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |
| --- | --- | ---: | --- | --- |
| `Version` | `int` | 8 | 范围比较 | `Version` |
| `LayerMask` | `int` | 8 | 范围比较 | `LayerMask` |
| `Fade` | `float` | 8 | 范围比较 | `Fade` |
| `Radius` | `float` | 8 | 范围比较 | `Radius` |
| `MaxInstances` | `int` | 8 | 范围比较 | `MaxInstances` |
| `Tag` | `string` | 24 | 长度检查 | `Tag` |
| `Checksum` | `int` | 8 | 范围比较 | `Checksum` |

#### 操作预算矩阵

倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。

| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |
| --- | --- | ---: | ---: | ---: |
| Attach | 挂到实体并触发 OnAttach | 1.0 | 119 | 0.714% |
| Clone | 逐字段复制为新实例 | 1.6 | 190 | 1.14% |
| Serialize | 按字段顺序写入 BrickWriter | 1.2 | 143 | 0.858% |
| Deserialize | 按 key 线性解析回落默认值 | 1.4 | 167 | 1.002% |
| Validate | 逐字段范围/长度校验 | 1.1 | 131 | 0.786% |
| Tick | 预算切片内的一次更新 | 1.0 | 119 | 0.714% |
| Query | 按类型查询缓存命中 | 0.4 | 48 | 0.288% |
| Pool | 归还到 BrickPool 待复用 | 0.3 | 36 | 0.216% |

#### 优化建议

- 采用「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- 分配字节为 24，可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。
- 逐字段 `Validate` 有 7 步；Verified 变体可用校验和一次性比对。
- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。

---

