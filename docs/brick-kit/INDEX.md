# Brick Kit 总索引

> 类 Unity 搭积木组件套件、性能优化基础设施与开销治理台账。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

| 指标 | 值 |
| --- | ---: |
| 组件数 | 2400 |
| 域 | 12 |
| 变体策略 | 10 |
| 字段总数 | 16800 |
| 登记 ticks 合计 | 200160 |
| 登记托管字节合计 | 197760 |

## 目录导航

| 路径 | 内容 |
| --- | --- |
| `CATALOG.json` | 机器可读单一数据源 |
| `catalog/` | 12 份逐组件规格与字段核对清单 |
| `recipes/` | 12 份搭积木场景食谱 |
| `budget/` | 12 份字段级开销账与操作预算矩阵 |
| `regression/` | 12 份回归断言映射清单 |
| `performance/OPTIMIZATION_MATRIX.md` | 组件 × 策略登记预算矩阵 |
| `guides/` | 4 份手写指南（开发/性能/开销/可复现性） |
| `YamaEngine/Gameplay/Bricks/` | 可编译实现 |
| `YamaEngine.Tests/BrickKitTests.cs` | 确定性回归测试 |

## 域分布

| 域 | 组件 | 登记 ticks | 托管字节 | 分配字节 |
| --- | ---: | ---: | ---: | ---: |
| [Transform](catalog/Transform.md) | 200 | 16060 | 16480 | 2880 |
| [Rendering](catalog/Rendering.md) | 200 | 16820 | 16480 | 2880 |
| [Physics](catalog/Physics.md) | 200 | 16580 | 16480 | 2880 |
| [Audio](catalog/Audio.md) | 200 | 16680 | 16480 | 2880 |
| [AI](catalog/AI.md) | 200 | 16340 | 16480 | 2880 |
| [UI](catalog/UI.md) | 200 | 16820 | 16480 | 2880 |
| [Gameplay](catalog/Gameplay.md) | 200 | 16980 | 16480 | 2880 |
| [Network](catalog/Network.md) | 200 | 16940 | 16480 | 2880 |
| [Animation](catalog/Animation.md) | 200 | 16680 | 16480 | 2880 |
| [Vfx](catalog/Vfx.md) | 200 | 16780 | 16480 | 2880 |
| [World](catalog/World.md) | 200 | 17020 | 16480 | 2880 |
| [Diagnostics](catalog/Diagnostics.md) | 200 | 16460 | 16480 | 2880 |

## 变体策略

| 变体 | 标签 | 说明 |
| --- | --- | --- |
| Compact | 紧凑布局 | 字段裁剪为最小集，适合海量实体的内存敏感场景 |
| Fast | 热路径优先 | 内联校验与顺序访问，牺牲可配置性换取热路径稳定 |
| Pooled | 池化复用 | 实例由 BrickPool 复用，避免逐帧托管分配 |
| Batched | 批处理 | 按批合并更新，摊薄每实体调度开销 |
| Cached | 缓存结果 | 缓存派生值，仅在脏标记变化时重算 |
| Streamed | 流式加载 | 字段按块读写，适配流式资产与分帧加载 |
| Shared | 共享配置 | 多实体共享同一份只读配置，降低内存占用 |
| Deterministic | 确定性 | 固定步长与定点顺序，用于回放与网络同步 |
| Incremental | 增量更新 | 只处理变更集，避免全量遍历 |
| Verified | 强校验 | 逐字段范围与一致性校验，用于编辑器与调试构建 |

## 再生与核对

见 `guides/reproducibility.md`。预算为登记口径，不是真机性能实测。

