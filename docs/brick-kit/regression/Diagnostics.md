# 回归核对清单 · Diagnostics

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkDiaCounterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact`
- [ ] `ComponentKind` 等于 `BkDiaCounterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `18389066857977`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterCompact`

### `BkDiaCounterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterFast`
- [ ] `ComponentKind` 等于 `BkDiaCounterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `82274495128774`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterFast`

### `BkDiaCounterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled`
- [ ] `ComponentKind` 等于 `BkDiaCounterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `33944187249437`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterPooled`

### `BkDiaCounterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched`
- [ ] `ComponentKind` 等于 `BkDiaCounterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `229505239625507`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterBatched`

### `BkDiaCounterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterCached`
- [ ] `ComponentKind` 等于 `BkDiaCounterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `145691787202391`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterCached`

### `BkDiaCounterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed`
- [ ] `ComponentKind` 等于 `BkDiaCounterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `94696419081426`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterStreamed`

### `BkDiaCounterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterShared`
- [ ] `ComponentKind` 等于 `BkDiaCounterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `271493694441550`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterShared`

### `BkDiaCounterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaCounterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `259485166072750`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterDeterministic`

### `BkDiaCounterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental`
- [ ] `ComponentKind` 等于 `BkDiaCounterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `59885801283556`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterIncremental`

### `BkDiaCounterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified`
- [ ] `ComponentKind` 等于 `BkDiaCounterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `214377193861588`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `CounterVerified`

### `BkDiaTimerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact`
- [ ] `ComponentKind` 等于 `BkDiaTimerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `59510058999801`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerCompact`

### `BkDiaTimerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerFast`
- [ ] `ComponentKind` 等于 `BkDiaTimerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `67894577433317`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerFast`

### `BkDiaTimerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled`
- [ ] `ComponentKind` 等于 `BkDiaTimerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `181128829882397`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerPooled`

### `BkDiaTimerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched`
- [ ] `ComponentKind` 等于 `BkDiaTimerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `68376344079984`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerBatched`

### `BkDiaTimerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerCached`
- [ ] `ComponentKind` 等于 `BkDiaTimerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `140271331115096`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerCached`

### `BkDiaTimerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed`
- [ ] `ComponentKind` 等于 `BkDiaTimerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `188410022126460`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerStreamed`

### `BkDiaTimerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerShared`
- [ ] `ComponentKind` 等于 `BkDiaTimerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `237731564103420`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerShared`

### `BkDiaTimerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaTimerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `95001593183507`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerDeterministic`

### `BkDiaTimerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental`
- [ ] `ComponentKind` 等于 `BkDiaTimerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `129439655852551`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerIncremental`

### `BkDiaTimerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified`
- [ ] `ComponentKind` 等于 `BkDiaTimerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `241583689990098`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TimerVerified`

### `BkDiaMarkerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact`
- [ ] `ComponentKind` 等于 `BkDiaMarkerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `121596524247773`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerCompact`

### `BkDiaMarkerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast`
- [ ] `ComponentKind` 等于 `BkDiaMarkerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `133343139714703`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerFast`

### `BkDiaMarkerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled`
- [ ] `ComponentKind` 等于 `BkDiaMarkerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `198584912120431`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerPooled`

### `BkDiaMarkerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched`
- [ ] `ComponentKind` 等于 `BkDiaMarkerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `135870337569535`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerBatched`

### `BkDiaMarkerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached`
- [ ] `ComponentKind` 等于 `BkDiaMarkerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `198672575041380`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerCached`

### `BkDiaMarkerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed`
- [ ] `ComponentKind` 等于 `BkDiaMarkerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `911517490975`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerStreamed`

### `BkDiaMarkerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared`
- [ ] `ComponentKind` 等于 `BkDiaMarkerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `170707208944577`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerShared`

### `BkDiaMarkerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaMarkerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `130803472942146`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerDeterministic`

### `BkDiaMarkerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental`
- [ ] `ComponentKind` 等于 `BkDiaMarkerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `88291210857683`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerIncremental`

### `BkDiaMarkerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified`
- [ ] `ComponentKind` 等于 `BkDiaMarkerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `234362943718278`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `MarkerVerified`

### `BkDiaBudgetCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact`
- [ ] `ComponentKind` 等于 `BkDiaBudgetCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `105921278128511`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetCompact`

### `BkDiaBudgetFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast`
- [ ] `ComponentKind` 等于 `BkDiaBudgetFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `257657197591623`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetFast`

### `BkDiaBudgetPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled`
- [ ] `ComponentKind` 等于 `BkDiaBudgetPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `8401323639133`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetPooled`

### `BkDiaBudgetBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched`
- [ ] `ComponentKind` 等于 `BkDiaBudgetBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `127747183591070`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetBatched`

### `BkDiaBudgetCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached`
- [ ] `ComponentKind` 等于 `BkDiaBudgetCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `203174719453189`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetCached`

### `BkDiaBudgetStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed`
- [ ] `ComponentKind` 等于 `BkDiaBudgetStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `94080113509680`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetStreamed`

### `BkDiaBudgetShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared`
- [ ] `ComponentKind` 等于 `BkDiaBudgetShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `227804731691007`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetShared`

### `BkDiaBudgetDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaBudgetDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `256890611199476`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetDeterministic`

### `BkDiaBudgetIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental`
- [ ] `ComponentKind` 等于 `BkDiaBudgetIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `124388823029236`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetIncremental`

### `BkDiaBudgetVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified`
- [ ] `ComponentKind` 等于 `BkDiaBudgetVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `125405408968724`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `BudgetVerified`

### `BkDiaTraceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact`
- [ ] `ComponentKind` 等于 `BkDiaTraceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `8683079840621`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceCompact`

### `BkDiaTraceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceFast`
- [ ] `ComponentKind` 等于 `BkDiaTraceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `173447544676686`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceFast`

### `BkDiaTracePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTracePooled`
- [ ] `ComponentKind` 等于 `BkDiaTracePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `190930182885701`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TracePooled`

### `BkDiaTraceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched`
- [ ] `ComponentKind` 等于 `BkDiaTraceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `2788550450620`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceBatched`

### `BkDiaTraceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceCached`
- [ ] `ComponentKind` 等于 `BkDiaTraceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `137294108997427`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceCached`

### `BkDiaTraceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed`
- [ ] `ComponentKind` 等于 `BkDiaTraceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `133186485931253`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceStreamed`

### `BkDiaTraceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceShared`
- [ ] `ComponentKind` 等于 `BkDiaTraceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `90704704572166`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceShared`

### `BkDiaTraceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaTraceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `231642077458347`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceDeterministic`

### `BkDiaTraceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental`
- [ ] `ComponentKind` 等于 `BkDiaTraceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `126620828352048`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceIncremental`

### `BkDiaTraceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified`
- [ ] `ComponentKind` 等于 `BkDiaTraceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `117892593138596`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `TraceVerified`

### `BkDiaProfileCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact`
- [ ] `ComponentKind` 等于 `BkDiaProfileCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `54887772912674`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileCompact`

### `BkDiaProfileFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileFast`
- [ ] `ComponentKind` 等于 `BkDiaProfileFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `182751143316195`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileFast`

### `BkDiaProfilePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled`
- [ ] `ComponentKind` 等于 `BkDiaProfilePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `135856309826028`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfilePooled`

### `BkDiaProfileBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched`
- [ ] `ComponentKind` 等于 `BkDiaProfileBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `246680449852429`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileBatched`

### `BkDiaProfileCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileCached`
- [ ] `ComponentKind` 等于 `BkDiaProfileCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `25860228516699`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileCached`

### `BkDiaProfileStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed`
- [ ] `ComponentKind` 等于 `BkDiaProfileStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `81099930611347`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileStreamed`

### `BkDiaProfileShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileShared`
- [ ] `ComponentKind` 等于 `BkDiaProfileShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `167777401341692`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileShared`

### `BkDiaProfileDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaProfileDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `158555683658829`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileDeterministic`

### `BkDiaProfileIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental`
- [ ] `ComponentKind` 等于 `BkDiaProfileIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `58565498482599`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileIncremental`

### `BkDiaProfileVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified`
- [ ] `ComponentKind` 等于 `BkDiaProfileVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `106633713411698`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ProfileVerified`

### `BkDiaAssertCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact`
- [ ] `ComponentKind` 等于 `BkDiaAssertCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `161504861758987`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertCompact`

### `BkDiaAssertFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertFast`
- [ ] `ComponentKind` 等于 `BkDiaAssertFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `197991616846539`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertFast`

### `BkDiaAssertPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled`
- [ ] `ComponentKind` 等于 `BkDiaAssertPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `180054567035327`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertPooled`

### `BkDiaAssertBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched`
- [ ] `ComponentKind` 等于 `BkDiaAssertBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `228107708422360`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertBatched`

### `BkDiaAssertCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertCached`
- [ ] `ComponentKind` 等于 `BkDiaAssertCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `213754141647583`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertCached`

### `BkDiaAssertStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed`
- [ ] `ComponentKind` 等于 `BkDiaAssertStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `173475816210034`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertStreamed`

### `BkDiaAssertShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertShared`
- [ ] `ComponentKind` 等于 `BkDiaAssertShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `5268208694170`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertShared`

### `BkDiaAssertDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaAssertDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `200094930585637`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertDeterministic`

### `BkDiaAssertIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental`
- [ ] `ComponentKind` 等于 `BkDiaAssertIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `280946818892338`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertIncremental`

### `BkDiaAssertVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified`
- [ ] `ComponentKind` 等于 `BkDiaAssertVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `69983273147669`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AssertVerified`

### `BkDiaLogCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogCompact`
- [ ] `ComponentKind` 等于 `BkDiaLogCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `171188974360263`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogCompact`

### `BkDiaLogFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogFast`
- [ ] `ComponentKind` 等于 `BkDiaLogFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `100204357170425`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogFast`

### `BkDiaLogPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogPooled`
- [ ] `ComponentKind` 等于 `BkDiaLogPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `126931606157636`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogPooled`

### `BkDiaLogBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogBatched`
- [ ] `ComponentKind` 等于 `BkDiaLogBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `178538691323739`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogBatched`

### `BkDiaLogCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogCached`
- [ ] `ComponentKind` 等于 `BkDiaLogCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `238900499883281`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogCached`

### `BkDiaLogStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed`
- [ ] `ComponentKind` 等于 `BkDiaLogStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `109844699793129`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogStreamed`

### `BkDiaLogShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogShared`
- [ ] `ComponentKind` 等于 `BkDiaLogShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `177463395298475`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogShared`

### `BkDiaLogDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaLogDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `48131692701441`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogDeterministic`

### `BkDiaLogIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental`
- [ ] `ComponentKind` 等于 `BkDiaLogIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `33439793459064`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogIncremental`

### `BkDiaLogVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLogVerified`
- [ ] `ComponentKind` 等于 `BkDiaLogVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `170616469569228`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LogVerified`

### `BkDiaHeatmapCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `43186558437610`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapCompact`

### `BkDiaHeatmapFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `71335903397144`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapFast`

### `BkDiaHeatmapPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `65974179870083`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapPooled`

### `BkDiaHeatmapBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `85245726217964`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapBatched`

### `BkDiaHeatmapCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `268768054713762`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapCached`

### `BkDiaHeatmapStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `14385937261439`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapStreamed`

### `BkDiaHeatmapShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `248153522904677`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapShared`

### `BkDiaHeatmapDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `137870902273070`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapDeterministic`

### `BkDiaHeatmapIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `23748126078557`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapIncremental`

### `BkDiaHeatmapVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified`
- [ ] `ComponentKind` 等于 `BkDiaHeatmapVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `8784359892905`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HeatmapVerified`

### `BkDiaGaugeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact`
- [ ] `ComponentKind` 等于 `BkDiaGaugeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `3437631846097`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeCompact`

### `BkDiaGaugeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast`
- [ ] `ComponentKind` 等于 `BkDiaGaugeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `28865921438810`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeFast`

### `BkDiaGaugePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled`
- [ ] `ComponentKind` 等于 `BkDiaGaugePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `42179797160017`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugePooled`

### `BkDiaGaugeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched`
- [ ] `ComponentKind` 等于 `BkDiaGaugeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `258732168889815`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeBatched`

### `BkDiaGaugeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached`
- [ ] `ComponentKind` 等于 `BkDiaGaugeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `181995992199622`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeCached`

### `BkDiaGaugeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed`
- [ ] `ComponentKind` 等于 `BkDiaGaugeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `137433325270260`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeStreamed`

### `BkDiaGaugeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared`
- [ ] `ComponentKind` 等于 `BkDiaGaugeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `92647516040693`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeShared`

### `BkDiaGaugeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaGaugeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `114576348270346`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeDeterministic`

### `BkDiaGaugeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental`
- [ ] `ComponentKind` 等于 `BkDiaGaugeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `183605883891325`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeIncremental`

### `BkDiaGaugeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified`
- [ ] `ComponentKind` 等于 `BkDiaGaugeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `224903689675113`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `GaugeVerified`

### `BkDiaHistogramCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact`
- [ ] `ComponentKind` 等于 `BkDiaHistogramCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `246300355629203`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramCompact`

### `BkDiaHistogramFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast`
- [ ] `ComponentKind` 等于 `BkDiaHistogramFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `35938753057812`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramFast`

### `BkDiaHistogramPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled`
- [ ] `ComponentKind` 等于 `BkDiaHistogramPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `276802474632492`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramPooled`

### `BkDiaHistogramBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched`
- [ ] `ComponentKind` 等于 `BkDiaHistogramBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `91373600341707`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramBatched`

### `BkDiaHistogramCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached`
- [ ] `ComponentKind` 等于 `BkDiaHistogramCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `274797067160507`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramCached`

### `BkDiaHistogramStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed`
- [ ] `ComponentKind` 等于 `BkDiaHistogramStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `212519763258977`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramStreamed`

### `BkDiaHistogramShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared`
- [ ] `ComponentKind` 等于 `BkDiaHistogramShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `93499007976851`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramShared`

### `BkDiaHistogramDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaHistogramDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `182496170096032`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramDeterministic`

### `BkDiaHistogramIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental`
- [ ] `ComponentKind` 等于 `BkDiaHistogramIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `51998390885788`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramIncremental`

### `BkDiaHistogramVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified`
- [ ] `ComponentKind` 等于 `BkDiaHistogramVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `51158116627764`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `HistogramVerified`

### `BkDiaSnapshotCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `24766190428668`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotCompact`

### `BkDiaSnapshotFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `99366427198681`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotFast`

### `BkDiaSnapshotPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `269226917372912`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotPooled`

### `BkDiaSnapshotBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `232351424631124`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotBatched`

### `BkDiaSnapshotCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `219108235229934`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotCached`

### `BkDiaSnapshotStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `49645557262121`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotStreamed`

### `BkDiaSnapshotShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `170554385008686`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotShared`

### `BkDiaSnapshotDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `161155251845503`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotDeterministic`

### `BkDiaSnapshotIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `141782788638261`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotIncremental`

### `BkDiaSnapshotVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified`
- [ ] `ComponentKind` 等于 `BkDiaSnapshotVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `170848543805157`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SnapshotVerified`

### `BkDiaWatchdogCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `79509199264706`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogCompact`

### `BkDiaWatchdogFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `37208065441868`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogFast`

### `BkDiaWatchdogPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `32017856408984`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogPooled`

### `BkDiaWatchdogBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `65263720422388`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogBatched`

### `BkDiaWatchdogCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `36121800904725`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogCached`

### `BkDiaWatchdogStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `205521870951155`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogStreamed`

### `BkDiaWatchdogShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `46645328773627`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogShared`

### `BkDiaWatchdogDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `95898899532593`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogDeterministic`

### `BkDiaWatchdogIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `244500702618216`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogIncremental`

### `BkDiaWatchdogVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified`
- [ ] `ComponentKind` 等于 `BkDiaWatchdogVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `135056574433726`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `WatchdogVerified`

### `BkDiaLeakCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact`
- [ ] `ComponentKind` 等于 `BkDiaLeakCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `22565342710199`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakCompact`

### `BkDiaLeakFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakFast`
- [ ] `ComponentKind` 等于 `BkDiaLeakFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `51074619654462`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakFast`

### `BkDiaLeakPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled`
- [ ] `ComponentKind` 等于 `BkDiaLeakPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `112447856681138`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakPooled`

### `BkDiaLeakBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched`
- [ ] `ComponentKind` 等于 `BkDiaLeakBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `115082309772290`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakBatched`

### `BkDiaLeakCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakCached`
- [ ] `ComponentKind` 等于 `BkDiaLeakCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `269965605020440`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakCached`

### `BkDiaLeakStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed`
- [ ] `ComponentKind` 等于 `BkDiaLeakStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `68094009449823`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakStreamed`

### `BkDiaLeakShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakShared`
- [ ] `ComponentKind` 等于 `BkDiaLeakShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `1810364774904`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakShared`

### `BkDiaLeakDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaLeakDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `246035644546965`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakDeterministic`

### `BkDiaLeakIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental`
- [ ] `ComponentKind` 等于 `BkDiaLeakIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `270034889161384`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakIncremental`

### `BkDiaLeakVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified`
- [ ] `ComponentKind` 等于 `BkDiaLeakVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `219850448599612`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `LeakVerified`

### `BkDiaAllocationCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact`
- [ ] `ComponentKind` 等于 `BkDiaAllocationCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `24083561734487`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationCompact`

### `BkDiaAllocationFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast`
- [ ] `ComponentKind` 等于 `BkDiaAllocationFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `18280384179649`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationFast`

### `BkDiaAllocationPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled`
- [ ] `ComponentKind` 等于 `BkDiaAllocationPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `70660929524938`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationPooled`

### `BkDiaAllocationBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched`
- [ ] `ComponentKind` 等于 `BkDiaAllocationBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `75551149805239`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationBatched`

### `BkDiaAllocationCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached`
- [ ] `ComponentKind` 等于 `BkDiaAllocationCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `111174671043939`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationCached`

### `BkDiaAllocationStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed`
- [ ] `ComponentKind` 等于 `BkDiaAllocationStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `48562231754923`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationStreamed`

### `BkDiaAllocationShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared`
- [ ] `ComponentKind` 等于 `BkDiaAllocationShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `136880623474550`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationShared`

### `BkDiaAllocationDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaAllocationDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `119243897690554`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationDeterministic`

### `BkDiaAllocationIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental`
- [ ] `ComponentKind` 等于 `BkDiaAllocationIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `39092503131613`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationIncremental`

### `BkDiaAllocationVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified`
- [ ] `ComponentKind` 等于 `BkDiaAllocationVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `94653295161431`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `AllocationVerified`

### `BkDiaFrameCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact`
- [ ] `ComponentKind` 等于 `BkDiaFrameCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `123383720855468`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameCompact`

### `BkDiaFrameFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameFast`
- [ ] `ComponentKind` 等于 `BkDiaFrameFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `71192361214442`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameFast`

### `BkDiaFramePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFramePooled`
- [ ] `ComponentKind` 等于 `BkDiaFramePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `202638036976793`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FramePooled`

### `BkDiaFrameBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched`
- [ ] `ComponentKind` 等于 `BkDiaFrameBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `331093267539`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameBatched`

### `BkDiaFrameCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameCached`
- [ ] `ComponentKind` 等于 `BkDiaFrameCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `232395700655403`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameCached`

### `BkDiaFrameStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed`
- [ ] `ComponentKind` 等于 `BkDiaFrameStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `34432211485283`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameStreamed`

### `BkDiaFrameShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameShared`
- [ ] `ComponentKind` 等于 `BkDiaFrameShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `38686735081202`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameShared`

### `BkDiaFrameDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaFrameDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `191701198141573`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameDeterministic`

### `BkDiaFrameIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental`
- [ ] `ComponentKind` 等于 `BkDiaFrameIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `62826894208603`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameIncremental`

### `BkDiaFrameVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified`
- [ ] `ComponentKind` 等于 `BkDiaFrameVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `40901099164648`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `FrameVerified`

### `BkDiaStackCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackCompact`
- [ ] `ComponentKind` 等于 `BkDiaStackCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `168234395678084`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackCompact`

### `BkDiaStackFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackFast`
- [ ] `ComponentKind` 等于 `BkDiaStackFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `260943594233458`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackFast`

### `BkDiaStackPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackPooled`
- [ ] `ComponentKind` 等于 `BkDiaStackPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `94077687386708`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackPooled`

### `BkDiaStackBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackBatched`
- [ ] `ComponentKind` 等于 `BkDiaStackBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `174287988381047`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackBatched`

### `BkDiaStackCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackCached`
- [ ] `ComponentKind` 等于 `BkDiaStackCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `108671970744586`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackCached`

### `BkDiaStackStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed`
- [ ] `ComponentKind` 等于 `BkDiaStackStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `23865573769177`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackStreamed`

### `BkDiaStackShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackShared`
- [ ] `ComponentKind` 等于 `BkDiaStackShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `277838352606635`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackShared`

### `BkDiaStackDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaStackDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `272059424291773`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackDeterministic`

### `BkDiaStackIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental`
- [ ] `ComponentKind` 等于 `BkDiaStackIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `132731240777859`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackIncremental`

### `BkDiaStackVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaStackVerified`
- [ ] `ComponentKind` 等于 `BkDiaStackVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `172308863888641`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `StackVerified`

### `BkDiaSampleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact`
- [ ] `ComponentKind` 等于 `BkDiaSampleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `2974421967971`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleCompact`

### `BkDiaSampleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleFast`
- [ ] `ComponentKind` 等于 `BkDiaSampleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `77014949681573`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleFast`

### `BkDiaSamplePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled`
- [ ] `ComponentKind` 等于 `BkDiaSamplePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `102860156760384`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SamplePooled`

### `BkDiaSampleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched`
- [ ] `ComponentKind` 等于 `BkDiaSampleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `70436245193266`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleBatched`

### `BkDiaSampleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleCached`
- [ ] `ComponentKind` 等于 `BkDiaSampleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `266908837988724`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleCached`

### `BkDiaSampleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed`
- [ ] `ComponentKind` 等于 `BkDiaSampleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `78025431594222`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleStreamed`

### `BkDiaSampleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleShared`
- [ ] `ComponentKind` 等于 `BkDiaSampleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `113243682802109`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleShared`

### `BkDiaSampleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaSampleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `167146143052922`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleDeterministic`

### `BkDiaSampleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental`
- [ ] `ComponentKind` 等于 `BkDiaSampleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `277659215183948`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleIncremental`

### `BkDiaSampleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified`
- [ ] `ComponentKind` 等于 `BkDiaSampleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `139462519576255`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `SampleVerified`

### `BkDiaReportCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportCompact`
- [ ] `ComponentKind` 等于 `BkDiaReportCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `187870615095759`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportCompact`

### `BkDiaReportFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportFast`
- [ ] `ComponentKind` 等于 `BkDiaReportFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `131910374984582`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportFast`

### `BkDiaReportPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportPooled`
- [ ] `ComponentKind` 等于 `BkDiaReportPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `46534580130166`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportPooled`

### `BkDiaReportBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportBatched`
- [ ] `ComponentKind` 等于 `BkDiaReportBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `257155331488677`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportBatched`

### `BkDiaReportCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportCached`
- [ ] `ComponentKind` 等于 `BkDiaReportCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `131327483507642`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportCached`

### `BkDiaReportStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed`
- [ ] `ComponentKind` 等于 `BkDiaReportStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `232180811116448`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportStreamed`

### `BkDiaReportShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportShared`
- [ ] `ComponentKind` 等于 `BkDiaReportShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Samples` 的默认值为 `256`，校验范围 1 .. 1048576
- [ ] 序列化键 `Window` 的默认值为 `60`，校验范围 1 .. 65535
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `52255320207601`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportShared`

### `BkDiaReportDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaReportDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `166386779152691`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportDeterministic`

### `BkDiaReportIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental`
- [ ] `ComponentKind` 等于 `BkDiaReportIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `26092960474888`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportIncremental`

### `BkDiaReportVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaReportVerified`
- [ ] `ComponentKind` 等于 `BkDiaReportVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `9145144510432`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ReportVerified`

### `BkDiaThresholdCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact`
- [ ] `ComponentKind` 等于 `BkDiaThresholdCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `240905104040942`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdCompact`

### `BkDiaThresholdFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast`
- [ ] `ComponentKind` 等于 `BkDiaThresholdFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `62/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] 序列化键 `Verbose` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `218986193954302`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 62
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdFast`

### `BkDiaThresholdPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled`
- [ ] `ComponentKind` 等于 `BkDiaThresholdPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `89/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.8f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `34241442569009`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 89
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdPooled`

### `BkDiaThresholdBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched`
- [ ] `ComponentKind` 等于 `BkDiaThresholdBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `150288243546715`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdBatched`

### `BkDiaThresholdCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached`
- [ ] `ComponentKind` 等于 `BkDiaThresholdCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.1f`，校验范围 0.001f .. 600f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `61458852989798`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdCached`

### `BkDiaThresholdStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed`
- [ ] `ComponentKind` 等于 `BkDiaThresholdStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `182386866829511`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdStreamed`

### `BkDiaThresholdShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared`
- [ ] `ComponentKind` 等于 `BkDiaThresholdShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `177447351778728`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdShared`

### `BkDiaThresholdDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic`
- [ ] `ComponentKind` 等于 `BkDiaThresholdDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `239645880197867`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdDeterministic`

### `BkDiaThresholdIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental`
- [ ] `ComponentKind` 等于 `BkDiaThresholdIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `72/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Limit` 的默认值为 `16.6f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Depth` 的默认值为 `4`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `116510159392099`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 72
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdIncremental`

### `BkDiaThresholdVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/DiagnosticsBricks*.cs`，类型 `YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified`
- [ ] `ComponentKind` 等于 `BkDiaThresholdVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `110/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Bucket` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `92954631424223`
- [ ] `docs/brick-kit/budget/Diagnostics.md` 中登记 ticks 为 110
- [ ] `docs/brick-kit/recipes/Diagnostics.md` 中存在场景 `ThresholdVerified`

