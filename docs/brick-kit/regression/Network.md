# 回归核对清单 · Network

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkNetReplicateCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateCompact`
- [ ] `ComponentKind` 等于 `BkNetReplicateCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `23486557653397`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateCompact`

### `BkNetReplicateFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateFast`
- [ ] `ComponentKind` 等于 `BkNetReplicateFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `3091298018257`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateFast`

### `BkNetReplicatePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicatePooled`
- [ ] `ComponentKind` 等于 `BkNetReplicatePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `233289188341932`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicatePooled`

### `BkNetReplicateBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateBatched`
- [ ] `ComponentKind` 等于 `BkNetReplicateBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `100615110130827`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateBatched`

### `BkNetReplicateCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateCached`
- [ ] `ComponentKind` 等于 `BkNetReplicateCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `198744646115262`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateCached`

### `BkNetReplicateStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateStreamed`
- [ ] `ComponentKind` 等于 `BkNetReplicateStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `141901234846167`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateStreamed`

### `BkNetReplicateShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateShared`
- [ ] `ComponentKind` 等于 `BkNetReplicateShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `21795170755274`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateShared`

### `BkNetReplicateDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateDeterministic`
- [ ] `ComponentKind` 等于 `BkNetReplicateDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `61764414578599`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateDeterministic`

### `BkNetReplicateIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateIncremental`
- [ ] `ComponentKind` 等于 `BkNetReplicateIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `68200700851271`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateIncremental`

### `BkNetReplicateVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReplicateVerified`
- [ ] `ComponentKind` 等于 `BkNetReplicateVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `244136197913983`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReplicateVerified`

### `BkNetPredictionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionCompact`
- [ ] `ComponentKind` 等于 `BkNetPredictionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `86230323227120`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionCompact`

### `BkNetPredictionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionFast`
- [ ] `ComponentKind` 等于 `BkNetPredictionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `54577088080671`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionFast`

### `BkNetPredictionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionPooled`
- [ ] `ComponentKind` 等于 `BkNetPredictionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `178955103523219`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionPooled`

### `BkNetPredictionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionBatched`
- [ ] `ComponentKind` 等于 `BkNetPredictionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `225668280744735`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionBatched`

### `BkNetPredictionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionCached`
- [ ] `ComponentKind` 等于 `BkNetPredictionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `247013067883363`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionCached`

### `BkNetPredictionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionStreamed`
- [ ] `ComponentKind` 等于 `BkNetPredictionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `135641359972961`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionStreamed`

### `BkNetPredictionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionShared`
- [ ] `ComponentKind` 等于 `BkNetPredictionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `262052653150947`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionShared`

### `BkNetPredictionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionDeterministic`
- [ ] `ComponentKind` 等于 `BkNetPredictionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `84550011512754`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionDeterministic`

### `BkNetPredictionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionIncremental`
- [ ] `ComponentKind` 等于 `BkNetPredictionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `200759166261667`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionIncremental`

### `BkNetPredictionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPredictionVerified`
- [ ] `ComponentKind` 等于 `BkNetPredictionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `250823792189149`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PredictionVerified`

### `BkNetLagCompCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompCompact`
- [ ] `ComponentKind` 等于 `BkNetLagCompCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `215732048682109`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompCompact`

### `BkNetLagCompFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompFast`
- [ ] `ComponentKind` 等于 `BkNetLagCompFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `68427085042606`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompFast`

### `BkNetLagCompPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompPooled`
- [ ] `ComponentKind` 等于 `BkNetLagCompPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `109172609787220`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompPooled`

### `BkNetLagCompBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompBatched`
- [ ] `ComponentKind` 等于 `BkNetLagCompBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `261173853447176`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompBatched`

### `BkNetLagCompCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompCached`
- [ ] `ComponentKind` 等于 `BkNetLagCompCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `238565852404163`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompCached`

### `BkNetLagCompStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompStreamed`
- [ ] `ComponentKind` 等于 `BkNetLagCompStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `194003759401910`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompStreamed`

### `BkNetLagCompShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompShared`
- [ ] `ComponentKind` 等于 `BkNetLagCompShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `240780189615893`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompShared`

### `BkNetLagCompDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompDeterministic`
- [ ] `ComponentKind` 等于 `BkNetLagCompDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `111539950669684`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompDeterministic`

### `BkNetLagCompIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompIncremental`
- [ ] `ComponentKind` 等于 `BkNetLagCompIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `27673422094280`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompIncremental`

### `BkNetLagCompVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLagCompVerified`
- [ ] `ComponentKind` 等于 `BkNetLagCompVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `124424413608653`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LagCompVerified`

### `BkNetSnapshotCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotCompact`
- [ ] `ComponentKind` 等于 `BkNetSnapshotCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `256011804199882`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotCompact`

### `BkNetSnapshotFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotFast`
- [ ] `ComponentKind` 等于 `BkNetSnapshotFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `163077688204889`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotFast`

### `BkNetSnapshotPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotPooled`
- [ ] `ComponentKind` 等于 `BkNetSnapshotPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `78453583498589`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotPooled`

### `BkNetSnapshotBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotBatched`
- [ ] `ComponentKind` 等于 `BkNetSnapshotBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `152241403471695`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotBatched`

### `BkNetSnapshotCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotCached`
- [ ] `ComponentKind` 等于 `BkNetSnapshotCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `88289909336693`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotCached`

### `BkNetSnapshotStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotStreamed`
- [ ] `ComponentKind` 等于 `BkNetSnapshotStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `264701889122122`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotStreamed`

### `BkNetSnapshotShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotShared`
- [ ] `ComponentKind` 等于 `BkNetSnapshotShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `257936453273959`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotShared`

### `BkNetSnapshotDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotDeterministic`
- [ ] `ComponentKind` 等于 `BkNetSnapshotDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `137976249844599`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotDeterministic`

### `BkNetSnapshotIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotIncremental`
- [ ] `ComponentKind` 等于 `BkNetSnapshotIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `47884434805116`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotIncremental`

### `BkNetSnapshotVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSnapshotVerified`
- [ ] `ComponentKind` 等于 `BkNetSnapshotVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `202280650306064`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SnapshotVerified`

### `BkNetInterpolationCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationCompact`
- [ ] `ComponentKind` 等于 `BkNetInterpolationCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `239028423265978`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationCompact`

### `BkNetInterpolationFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationFast`
- [ ] `ComponentKind` 等于 `BkNetInterpolationFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `199674015113932`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationFast`

### `BkNetInterpolationPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationPooled`
- [ ] `ComponentKind` 等于 `BkNetInterpolationPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `276906556178202`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationPooled`

### `BkNetInterpolationBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationBatched`
- [ ] `ComponentKind` 等于 `BkNetInterpolationBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `227078941593570`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationBatched`

### `BkNetInterpolationCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationCached`
- [ ] `ComponentKind` 等于 `BkNetInterpolationCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `33144221568361`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationCached`

### `BkNetInterpolationStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationStreamed`
- [ ] `ComponentKind` 等于 `BkNetInterpolationStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `5650748571619`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationStreamed`

### `BkNetInterpolationShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationShared`
- [ ] `ComponentKind` 等于 `BkNetInterpolationShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `264404467368951`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationShared`

### `BkNetInterpolationDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationDeterministic`
- [ ] `ComponentKind` 等于 `BkNetInterpolationDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `207954701440326`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationDeterministic`

### `BkNetInterpolationIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationIncremental`
- [ ] `ComponentKind` 等于 `BkNetInterpolationIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `199894382583069`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationIncremental`

### `BkNetInterpolationVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetInterpolationVerified`
- [ ] `ComponentKind` 等于 `BkNetInterpolationVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `234296837670809`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `InterpolationVerified`

### `BkNetAuthorityCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityCompact`
- [ ] `ComponentKind` 等于 `BkNetAuthorityCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `51228801376933`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityCompact`

### `BkNetAuthorityFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityFast`
- [ ] `ComponentKind` 等于 `BkNetAuthorityFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `59458188255858`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityFast`

### `BkNetAuthorityPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityPooled`
- [ ] `ComponentKind` 等于 `BkNetAuthorityPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `58225937307988`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityPooled`

### `BkNetAuthorityBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityBatched`
- [ ] `ComponentKind` 等于 `BkNetAuthorityBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `52488465388164`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityBatched`

### `BkNetAuthorityCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityCached`
- [ ] `ComponentKind` 等于 `BkNetAuthorityCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `111445628495062`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityCached`

### `BkNetAuthorityStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityStreamed`
- [ ] `ComponentKind` 等于 `BkNetAuthorityStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `20582912181163`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityStreamed`

### `BkNetAuthorityShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityShared`
- [ ] `ComponentKind` 等于 `BkNetAuthorityShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `270350995092032`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityShared`

### `BkNetAuthorityDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityDeterministic`
- [ ] `ComponentKind` 等于 `BkNetAuthorityDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `45362240728`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityDeterministic`

### `BkNetAuthorityIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityIncremental`
- [ ] `ComponentKind` 等于 `BkNetAuthorityIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `20255326478673`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityIncremental`

### `BkNetAuthorityVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetAuthorityVerified`
- [ ] `ComponentKind` 等于 `BkNetAuthorityVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `223444455511710`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `AuthorityVerified`

### `BkNetSessionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionCompact`
- [ ] `ComponentKind` 等于 `BkNetSessionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `75138578202456`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionCompact`

### `BkNetSessionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionFast`
- [ ] `ComponentKind` 等于 `BkNetSessionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `125409220427018`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionFast`

### `BkNetSessionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionPooled`
- [ ] `ComponentKind` 等于 `BkNetSessionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `95636248566850`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionPooled`

### `BkNetSessionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionBatched`
- [ ] `ComponentKind` 等于 `BkNetSessionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `232201029388595`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionBatched`

### `BkNetSessionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionCached`
- [ ] `ComponentKind` 等于 `BkNetSessionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `34417690290308`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionCached`

### `BkNetSessionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionStreamed`
- [ ] `ComponentKind` 等于 `BkNetSessionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `199343712310024`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionStreamed`

### `BkNetSessionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionShared`
- [ ] `ComponentKind` 等于 `BkNetSessionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `226670442772696`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionShared`

### `BkNetSessionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionDeterministic`
- [ ] `ComponentKind` 等于 `BkNetSessionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `203919728795567`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionDeterministic`

### `BkNetSessionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionIncremental`
- [ ] `ComponentKind` 等于 `BkNetSessionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `220719684351317`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionIncremental`

### `BkNetSessionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSessionVerified`
- [ ] `ComponentKind` 等于 `BkNetSessionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `129712355134920`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SessionVerified`

### `BkNetChannelCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelCompact`
- [ ] `ComponentKind` 等于 `BkNetChannelCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `172346425372496`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelCompact`

### `BkNetChannelFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelFast`
- [ ] `ComponentKind` 等于 `BkNetChannelFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `153920554070995`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelFast`

### `BkNetChannelPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelPooled`
- [ ] `ComponentKind` 等于 `BkNetChannelPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `186048211033751`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelPooled`

### `BkNetChannelBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelBatched`
- [ ] `ComponentKind` 等于 `BkNetChannelBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `59153499787708`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelBatched`

### `BkNetChannelCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelCached`
- [ ] `ComponentKind` 等于 `BkNetChannelCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `93075161062793`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelCached`

### `BkNetChannelStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelStreamed`
- [ ] `ComponentKind` 等于 `BkNetChannelStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `145428429623237`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelStreamed`

### `BkNetChannelShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelShared`
- [ ] `ComponentKind` 等于 `BkNetChannelShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `68524776758336`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelShared`

### `BkNetChannelDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelDeterministic`
- [ ] `ComponentKind` 等于 `BkNetChannelDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `2074208707678`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelDeterministic`

### `BkNetChannelIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelIncremental`
- [ ] `ComponentKind` 等于 `BkNetChannelIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `163497258941099`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelIncremental`

### `BkNetChannelVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetChannelVerified`
- [ ] `ComponentKind` 等于 `BkNetChannelVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `139787482670373`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ChannelVerified`

### `BkNetBandwidthCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthCompact`
- [ ] `ComponentKind` 等于 `BkNetBandwidthCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `42248087503179`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthCompact`

### `BkNetBandwidthFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthFast`
- [ ] `ComponentKind` 等于 `BkNetBandwidthFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `33347178322544`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthFast`

### `BkNetBandwidthPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthPooled`
- [ ] `ComponentKind` 等于 `BkNetBandwidthPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `49908616632082`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthPooled`

### `BkNetBandwidthBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthBatched`
- [ ] `ComponentKind` 等于 `BkNetBandwidthBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `18776943043274`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthBatched`

### `BkNetBandwidthCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthCached`
- [ ] `ComponentKind` 等于 `BkNetBandwidthCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `256583169133636`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthCached`

### `BkNetBandwidthStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthStreamed`
- [ ] `ComponentKind` 等于 `BkNetBandwidthStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `198971215297441`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthStreamed`

### `BkNetBandwidthShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthShared`
- [ ] `ComponentKind` 等于 `BkNetBandwidthShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `13262336279099`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthShared`

### `BkNetBandwidthDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthDeterministic`
- [ ] `ComponentKind` 等于 `BkNetBandwidthDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `40554310687189`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthDeterministic`

### `BkNetBandwidthIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthIncremental`
- [ ] `ComponentKind` 等于 `BkNetBandwidthIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `188004247714560`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthIncremental`

### `BkNetBandwidthVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetBandwidthVerified`
- [ ] `ComponentKind` 等于 `BkNetBandwidthVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `161555959022401`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `BandwidthVerified`

### `BkNetLatencyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyCompact`
- [ ] `ComponentKind` 等于 `BkNetLatencyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `173521396400355`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyCompact`

### `BkNetLatencyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyFast`
- [ ] `ComponentKind` 等于 `BkNetLatencyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `79248764544345`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyFast`

### `BkNetLatencyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyPooled`
- [ ] `ComponentKind` 等于 `BkNetLatencyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `198745108728925`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyPooled`

### `BkNetLatencyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyBatched`
- [ ] `ComponentKind` 等于 `BkNetLatencyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `184469263568373`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyBatched`

### `BkNetLatencyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyCached`
- [ ] `ComponentKind` 等于 `BkNetLatencyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `147433335516606`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyCached`

### `BkNetLatencyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyStreamed`
- [ ] `ComponentKind` 等于 `BkNetLatencyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `198463168310519`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyStreamed`

### `BkNetLatencyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyShared`
- [ ] `ComponentKind` 等于 `BkNetLatencyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `277912915667388`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyShared`

### `BkNetLatencyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyDeterministic`
- [ ] `ComponentKind` 等于 `BkNetLatencyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `90763738675312`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyDeterministic`

### `BkNetLatencyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyIncremental`
- [ ] `ComponentKind` 等于 `BkNetLatencyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `207375382988664`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyIncremental`

### `BkNetLatencyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetLatencyVerified`
- [ ] `ComponentKind` 等于 `BkNetLatencyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `35661047119470`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `LatencyVerified`

### `BkNetRollbackCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackCompact`
- [ ] `ComponentKind` 等于 `BkNetRollbackCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `168943665885467`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackCompact`

### `BkNetRollbackFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackFast`
- [ ] `ComponentKind` 等于 `BkNetRollbackFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `232220572896314`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackFast`

### `BkNetRollbackPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackPooled`
- [ ] `ComponentKind` 等于 `BkNetRollbackPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `173794503684464`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackPooled`

### `BkNetRollbackBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackBatched`
- [ ] `ComponentKind` 等于 `BkNetRollbackBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `15200240259461`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackBatched`

### `BkNetRollbackCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackCached`
- [ ] `ComponentKind` 等于 `BkNetRollbackCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `236238476829512`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackCached`

### `BkNetRollbackStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackStreamed`
- [ ] `ComponentKind` 等于 `BkNetRollbackStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `229653435217378`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackStreamed`

### `BkNetRollbackShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackShared`
- [ ] `ComponentKind` 等于 `BkNetRollbackShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `73918237144392`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackShared`

### `BkNetRollbackDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackDeterministic`
- [ ] `ComponentKind` 等于 `BkNetRollbackDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `27645736074909`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackDeterministic`

### `BkNetRollbackIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackIncremental`
- [ ] `ComponentKind` 等于 `BkNetRollbackIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `91488427656085`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackIncremental`

### `BkNetRollbackVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetRollbackVerified`
- [ ] `ComponentKind` 等于 `BkNetRollbackVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `271630784393165`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `RollbackVerified`

### `BkNetDeltaCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaCompact`
- [ ] `ComponentKind` 等于 `BkNetDeltaCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `219918776917303`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaCompact`

### `BkNetDeltaFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaFast`
- [ ] `ComponentKind` 等于 `BkNetDeltaFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `198203386138303`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaFast`

### `BkNetDeltaPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaPooled`
- [ ] `ComponentKind` 等于 `BkNetDeltaPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `276701204664932`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaPooled`

### `BkNetDeltaBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaBatched`
- [ ] `ComponentKind` 等于 `BkNetDeltaBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `49806193489622`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaBatched`

### `BkNetDeltaCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaCached`
- [ ] `ComponentKind` 等于 `BkNetDeltaCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `122436210168922`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaCached`

### `BkNetDeltaStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaStreamed`
- [ ] `ComponentKind` 等于 `BkNetDeltaStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `141248666780002`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaStreamed`

### `BkNetDeltaShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaShared`
- [ ] `ComponentKind` 等于 `BkNetDeltaShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `50904629961967`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaShared`

### `BkNetDeltaDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaDeterministic`
- [ ] `ComponentKind` 等于 `BkNetDeltaDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `274100494184903`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaDeterministic`

### `BkNetDeltaIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaIncremental`
- [ ] `ComponentKind` 等于 `BkNetDeltaIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `229014425666374`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaIncremental`

### `BkNetDeltaVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetDeltaVerified`
- [ ] `ComponentKind` 等于 `BkNetDeltaVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `97275879457640`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `DeltaVerified`

### `BkNetHeartbeatCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatCompact`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `187983065504989`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatCompact`

### `BkNetHeartbeatFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatFast`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `266331756597197`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatFast`

### `BkNetHeartbeatPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatPooled`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `159325123335501`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatPooled`

### `BkNetHeartbeatBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatBatched`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `86371518555501`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatBatched`

### `BkNetHeartbeatCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatCached`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `199399216676418`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatCached`

### `BkNetHeartbeatStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatStreamed`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `67840083580492`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatStreamed`

### `BkNetHeartbeatShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatShared`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `68341075110384`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatShared`

### `BkNetHeartbeatDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `142853087641172`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatDeterministic`

### `BkNetHeartbeatIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatIncremental`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `184298484894408`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatIncremental`

### `BkNetHeartbeatVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHeartbeatVerified`
- [ ] `ComponentKind` 等于 `BkNetHeartbeatVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `278666475061520`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HeartbeatVerified`

### `BkNetHandshakeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeCompact`
- [ ] `ComponentKind` 等于 `BkNetHandshakeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `140384871029862`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeCompact`

### `BkNetHandshakeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeFast`
- [ ] `ComponentKind` 等于 `BkNetHandshakeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `101446570847416`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeFast`

### `BkNetHandshakePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakePooled`
- [ ] `ComponentKind` 等于 `BkNetHandshakePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `47654847814253`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakePooled`

### `BkNetHandshakeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeBatched`
- [ ] `ComponentKind` 等于 `BkNetHandshakeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `114831375207899`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeBatched`

### `BkNetHandshakeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeCached`
- [ ] `ComponentKind` 等于 `BkNetHandshakeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `19582281445587`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeCached`

### `BkNetHandshakeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeStreamed`
- [ ] `ComponentKind` 等于 `BkNetHandshakeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `66934502022598`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeStreamed`

### `BkNetHandshakeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeShared`
- [ ] `ComponentKind` 等于 `BkNetHandshakeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `61206169927043`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeShared`

### `BkNetHandshakeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeDeterministic`
- [ ] `ComponentKind` 等于 `BkNetHandshakeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `189989131802175`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeDeterministic`

### `BkNetHandshakeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeIncremental`
- [ ] `ComponentKind` 等于 `BkNetHandshakeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `168552053712921`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeIncremental`

### `BkNetHandshakeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetHandshakeVerified`
- [ ] `ComponentKind` 等于 `BkNetHandshakeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `34253682499948`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `HandshakeVerified`

### `BkNetMatchCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchCompact`
- [ ] `ComponentKind` 等于 `BkNetMatchCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `183848081527977`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchCompact`

### `BkNetMatchFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchFast`
- [ ] `ComponentKind` 等于 `BkNetMatchFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `194425047425346`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchFast`

### `BkNetMatchPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchPooled`
- [ ] `ComponentKind` 等于 `BkNetMatchPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `54282210596125`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchPooled`

### `BkNetMatchBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchBatched`
- [ ] `ComponentKind` 等于 `BkNetMatchBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `123011608528283`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchBatched`

### `BkNetMatchCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchCached`
- [ ] `ComponentKind` 等于 `BkNetMatchCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `165602372723659`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchCached`

### `BkNetMatchStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchStreamed`
- [ ] `ComponentKind` 等于 `BkNetMatchStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `128640935516502`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchStreamed`

### `BkNetMatchShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchShared`
- [ ] `ComponentKind` 等于 `BkNetMatchShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `96782711011196`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchShared`

### `BkNetMatchDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchDeterministic`
- [ ] `ComponentKind` 等于 `BkNetMatchDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `223385916410087`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchDeterministic`

### `BkNetMatchIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchIncremental`
- [ ] `ComponentKind` 等于 `BkNetMatchIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `90075379350890`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchIncremental`

### `BkNetMatchVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetMatchVerified`
- [ ] `ComponentKind` 等于 `BkNetMatchVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `107191595452613`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `MatchVerified`

### `BkNetTransportCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportCompact`
- [ ] `ComponentKind` 等于 `BkNetTransportCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `24112234411179`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportCompact`

### `BkNetTransportFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportFast`
- [ ] `ComponentKind` 等于 `BkNetTransportFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `10345860670613`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportFast`

### `BkNetTransportPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportPooled`
- [ ] `ComponentKind` 等于 `BkNetTransportPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `200718187688331`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportPooled`

### `BkNetTransportBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportBatched`
- [ ] `ComponentKind` 等于 `BkNetTransportBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `120721926746902`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportBatched`

### `BkNetTransportCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportCached`
- [ ] `ComponentKind` 等于 `BkNetTransportCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `121862086017869`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportCached`

### `BkNetTransportStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportStreamed`
- [ ] `ComponentKind` 等于 `BkNetTransportStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `138517841068509`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportStreamed`

### `BkNetTransportShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportShared`
- [ ] `ComponentKind` 等于 `BkNetTransportShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `237120033564997`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportShared`

### `BkNetTransportDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportDeterministic`
- [ ] `ComponentKind` 等于 `BkNetTransportDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `172091164970341`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportDeterministic`

### `BkNetTransportIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportIncremental`
- [ ] `ComponentKind` 等于 `BkNetTransportIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `240370323165862`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportIncremental`

### `BkNetTransportVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetTransportVerified`
- [ ] `ComponentKind` 等于 `BkNetTransportVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `30921356396687`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `TransportVerified`

### `BkNetSerializerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerCompact`
- [ ] `ComponentKind` 等于 `BkNetSerializerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `8374800324376`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerCompact`

### `BkNetSerializerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerFast`
- [ ] `ComponentKind` 等于 `BkNetSerializerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `234497883416196`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerFast`

### `BkNetSerializerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerPooled`
- [ ] `ComponentKind` 等于 `BkNetSerializerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `32478762885534`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerPooled`

### `BkNetSerializerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerBatched`
- [ ] `ComponentKind` 等于 `BkNetSerializerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `129332140547802`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerBatched`

### `BkNetSerializerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerCached`
- [ ] `ComponentKind` 等于 `BkNetSerializerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `11531798704603`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerCached`

### `BkNetSerializerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerStreamed`
- [ ] `ComponentKind` 等于 `BkNetSerializerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `270435217720258`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerStreamed`

### `BkNetSerializerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerShared`
- [ ] `ComponentKind` 等于 `BkNetSerializerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `175162569318684`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerShared`

### `BkNetSerializerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerDeterministic`
- [ ] `ComponentKind` 等于 `BkNetSerializerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `79770174683763`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerDeterministic`

### `BkNetSerializerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerIncremental`
- [ ] `ComponentKind` 等于 `BkNetSerializerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `63292133559725`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerIncremental`

### `BkNetSerializerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetSerializerVerified`
- [ ] `ComponentKind` 等于 `BkNetSerializerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `52454700092777`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `SerializerVerified`

### `BkNetPriorityCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityCompact`
- [ ] `ComponentKind` 等于 `BkNetPriorityCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `210940648481082`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityCompact`

### `BkNetPriorityFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityFast`
- [ ] `ComponentKind` 等于 `BkNetPriorityFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `245955110009631`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityFast`

### `BkNetPriorityPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityPooled`
- [ ] `ComponentKind` 等于 `BkNetPriorityPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `189951442491506`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityPooled`

### `BkNetPriorityBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityBatched`
- [ ] `ComponentKind` 等于 `BkNetPriorityBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `119090863964854`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityBatched`

### `BkNetPriorityCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityCached`
- [ ] `ComponentKind` 等于 `BkNetPriorityCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `160733588400633`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityCached`

### `BkNetPriorityStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityStreamed`
- [ ] `ComponentKind` 等于 `BkNetPriorityStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `129281500642087`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityStreamed`

### `BkNetPriorityShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityShared`
- [ ] `ComponentKind` 等于 `BkNetPriorityShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `51767901269611`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityShared`

### `BkNetPriorityDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityDeterministic`
- [ ] `ComponentKind` 等于 `BkNetPriorityDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `216493525622217`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityDeterministic`

### `BkNetPriorityIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityIncremental`
- [ ] `ComponentKind` 等于 `BkNetPriorityIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `111946563542611`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityIncremental`

### `BkNetPriorityVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetPriorityVerified`
- [ ] `ComponentKind` 等于 `BkNetPriorityVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `43151828128881`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `PriorityVerified`

### `BkNetReliabilityCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityCompact`
- [ ] `ComponentKind` 等于 `BkNetReliabilityCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `94981729429192`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityCompact`

### `BkNetReliabilityFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityFast`
- [ ] `ComponentKind` 等于 `BkNetReliabilityFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `190919260885530`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityFast`

### `BkNetReliabilityPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityPooled`
- [ ] `ComponentKind` 等于 `BkNetReliabilityPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `28822217364265`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityPooled`

### `BkNetReliabilityBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityBatched`
- [ ] `ComponentKind` 等于 `BkNetReliabilityBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `87355245879470`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityBatched`

### `BkNetReliabilityCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityCached`
- [ ] `ComponentKind` 等于 `BkNetReliabilityCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `97819409709111`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityCached`

### `BkNetReliabilityStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityStreamed`
- [ ] `ComponentKind` 等于 `BkNetReliabilityStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `234175546419696`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityStreamed`

### `BkNetReliabilityShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityShared`
- [ ] `ComponentKind` 等于 `BkNetReliabilityShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `192774821760566`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityShared`

### `BkNetReliabilityDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityDeterministic`
- [ ] `ComponentKind` 等于 `BkNetReliabilityDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `216450952760113`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityDeterministic`

### `BkNetReliabilityIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityIncremental`
- [ ] `ComponentKind` 等于 `BkNetReliabilityIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `193061469110565`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityIncremental`

### `BkNetReliabilityVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetReliabilityVerified`
- [ ] `ComponentKind` 等于 `BkNetReliabilityVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `124964469789629`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ReliabilityVerified`

### `BkNetClockCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockCompact`
- [ ] `ComponentKind` 等于 `BkNetClockCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `76280811066085`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockCompact`

### `BkNetClockFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockFast`
- [ ] `ComponentKind` 等于 `BkNetClockFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `8`，校验范围 1 .. 1024
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `120610287733801`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockFast`

### `BkNetClockPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockPooled`
- [ ] `ComponentKind` 等于 `BkNetClockPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `4749312236102`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockPooled`

### `BkNetClockBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockBatched`
- [ ] `ComponentKind` 等于 `BkNetClockBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `111567300987489`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockBatched`

### `BkNetClockCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockCached`
- [ ] `ComponentKind` 等于 `BkNetClockCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Sequence` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Channel` 的默认值为 `0`，校验范围 0 .. 255
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `44286673923918`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockCached`

### `BkNetClockStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockStreamed`
- [ ] `ComponentKind` 等于 `BkNetClockStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `81596950071377`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockStreamed`

### `BkNetClockShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockShared`
- [ ] `ComponentKind` 等于 `BkNetClockShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `68/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Timeout` 的默认值为 `5f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `74923266148792`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 68
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockShared`

### `BkNetClockDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockDeterministic`
- [ ] `ComponentKind` 等于 `BkNetClockDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] 序列化键 `Reliable` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `102597474466978`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockDeterministic`

### `BkNetClockIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockIncremental`
- [ ] `ComponentKind` 等于 `BkNetClockIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `BudgetBytes` 的默认值为 `1400`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `240137204010725`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockIncremental`

### `BkNetClockVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/NetworkBricks*.cs`，类型 `YamaEngine.Bricks.Network.BkNetClockVerified`
- [ ] `ComponentKind` 等于 `BkNetClockVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `120/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Retries` 的默认值为 `3`，校验范围 0 .. 64
- [ ] 序列化键 `Rate` 的默认值为 `20`，校验范围 1 .. 240
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `29023570595347`
- [ ] `docs/brick-kit/budget/Network.md` 中登记 ticks 为 120
- [ ] `docs/brick-kit/recipes/Network.md` 中存在场景 `ClockVerified`

