# 回归核对清单 · Gameplay

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkGamHealthCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthCompact`
- [ ] `ComponentKind` 等于 `BkGamHealthCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `2130837868032`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthCompact`

### `BkGamHealthFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthFast`
- [ ] `ComponentKind` 等于 `BkGamHealthFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `224591782911378`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthFast`

### `BkGamHealthPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthPooled`
- [ ] `ComponentKind` 等于 `BkGamHealthPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `230856054951187`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthPooled`

### `BkGamHealthBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthBatched`
- [ ] `ComponentKind` 等于 `BkGamHealthBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `85765788778891`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthBatched`

### `BkGamHealthCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthCached`
- [ ] `ComponentKind` 等于 `BkGamHealthCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `275528152664802`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthCached`

### `BkGamHealthStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthStreamed`
- [ ] `ComponentKind` 等于 `BkGamHealthStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `174910967538049`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthStreamed`

### `BkGamHealthShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthShared`
- [ ] `ComponentKind` 等于 `BkGamHealthShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `209555105763787`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthShared`

### `BkGamHealthDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic`
- [ ] `ComponentKind` 等于 `BkGamHealthDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `253820021394134`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthDeterministic`

### `BkGamHealthIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthIncremental`
- [ ] `ComponentKind` 等于 `BkGamHealthIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `104036255036732`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthIncremental`

### `BkGamHealthVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamHealthVerified`
- [ ] `ComponentKind` 等于 `BkGamHealthVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `263375026746717`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `HealthVerified`

### `BkGamStaminaCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaCompact`
- [ ] `ComponentKind` 等于 `BkGamStaminaCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `176661764652398`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaCompact`

### `BkGamStaminaFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaFast`
- [ ] `ComponentKind` 等于 `BkGamStaminaFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `202477608186735`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaFast`

### `BkGamStaminaPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaPooled`
- [ ] `ComponentKind` 等于 `BkGamStaminaPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `33666530470854`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaPooled`

### `BkGamStaminaBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaBatched`
- [ ] `ComponentKind` 等于 `BkGamStaminaBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `25833486517793`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaBatched`

### `BkGamStaminaCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaCached`
- [ ] `ComponentKind` 等于 `BkGamStaminaCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `15020022365283`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaCached`

### `BkGamStaminaStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed`
- [ ] `ComponentKind` 等于 `BkGamStaminaStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `37106617907499`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaStreamed`

### `BkGamStaminaShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaShared`
- [ ] `ComponentKind` 等于 `BkGamStaminaShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `180022499881643`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaShared`

### `BkGamStaminaDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic`
- [ ] `ComponentKind` 等于 `BkGamStaminaDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `182319887713176`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaDeterministic`

### `BkGamStaminaIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental`
- [ ] `ComponentKind` 等于 `BkGamStaminaIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `7895892806526`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaIncremental`

### `BkGamStaminaVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStaminaVerified`
- [ ] `ComponentKind` 等于 `BkGamStaminaVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `35588949382733`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StaminaVerified`

### `BkGamInventoryCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryCompact`
- [ ] `ComponentKind` 等于 `BkGamInventoryCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `3769995317996`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryCompact`

### `BkGamInventoryFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryFast`
- [ ] `ComponentKind` 等于 `BkGamInventoryFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `225310641443254`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryFast`

### `BkGamInventoryPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryPooled`
- [ ] `ComponentKind` 等于 `BkGamInventoryPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `186922428053241`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryPooled`

### `BkGamInventoryBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryBatched`
- [ ] `ComponentKind` 等于 `BkGamInventoryBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `121148589577800`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryBatched`

### `BkGamInventoryCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryCached`
- [ ] `ComponentKind` 等于 `BkGamInventoryCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `42664453417303`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryCached`

### `BkGamInventoryStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed`
- [ ] `ComponentKind` 等于 `BkGamInventoryStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `70796358076141`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryStreamed`

### `BkGamInventoryShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryShared`
- [ ] `ComponentKind` 等于 `BkGamInventoryShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `87127428350932`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryShared`

### `BkGamInventoryDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic`
- [ ] `ComponentKind` 等于 `BkGamInventoryDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `43869607864157`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryDeterministic`

### `BkGamInventoryIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental`
- [ ] `ComponentKind` 等于 `BkGamInventoryIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `238475132071010`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryIncremental`

### `BkGamInventoryVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamInventoryVerified`
- [ ] `ComponentKind` 等于 `BkGamInventoryVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `214502881548688`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `InventoryVerified`

### `BkGamQuestCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestCompact`
- [ ] `ComponentKind` 等于 `BkGamQuestCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `240948265112514`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestCompact`

### `BkGamQuestFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestFast`
- [ ] `ComponentKind` 等于 `BkGamQuestFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `259043500469400`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestFast`

### `BkGamQuestPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestPooled`
- [ ] `ComponentKind` 等于 `BkGamQuestPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `48712849706412`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestPooled`

### `BkGamQuestBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestBatched`
- [ ] `ComponentKind` 等于 `BkGamQuestBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `206648819072921`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestBatched`

### `BkGamQuestCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestCached`
- [ ] `ComponentKind` 等于 `BkGamQuestCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `164291095850426`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestCached`

### `BkGamQuestStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestStreamed`
- [ ] `ComponentKind` 等于 `BkGamQuestStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `254198851368601`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestStreamed`

### `BkGamQuestShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestShared`
- [ ] `ComponentKind` 等于 `BkGamQuestShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `195877526946184`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestShared`

### `BkGamQuestDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic`
- [ ] `ComponentKind` 等于 `BkGamQuestDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `158755116796554`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestDeterministic`

### `BkGamQuestIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestIncremental`
- [ ] `ComponentKind` 等于 `BkGamQuestIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `33736288855740`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestIncremental`

### `BkGamQuestVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamQuestVerified`
- [ ] `ComponentKind` 等于 `BkGamQuestVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `251071386220312`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `QuestVerified`

### `BkGamScoreCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreCompact`
- [ ] `ComponentKind` 等于 `BkGamScoreCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `25465659959159`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreCompact`

### `BkGamScoreFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreFast`
- [ ] `ComponentKind` 等于 `BkGamScoreFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `254857811850671`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreFast`

### `BkGamScorePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScorePooled`
- [ ] `ComponentKind` 等于 `BkGamScorePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `173630005353884`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScorePooled`

### `BkGamScoreBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreBatched`
- [ ] `ComponentKind` 等于 `BkGamScoreBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `44342061877606`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreBatched`

### `BkGamScoreCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreCached`
- [ ] `ComponentKind` 等于 `BkGamScoreCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `136151933325069`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreCached`

### `BkGamScoreStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreStreamed`
- [ ] `ComponentKind` 等于 `BkGamScoreStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `103833223063348`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreStreamed`

### `BkGamScoreShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreShared`
- [ ] `ComponentKind` 等于 `BkGamScoreShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `38205808359324`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreShared`

### `BkGamScoreDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic`
- [ ] `ComponentKind` 等于 `BkGamScoreDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `250532527088090`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreDeterministic`

### `BkGamScoreIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreIncremental`
- [ ] `ComponentKind` 等于 `BkGamScoreIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `64785037510331`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreIncremental`

### `BkGamScoreVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamScoreVerified`
- [ ] `ComponentKind` 等于 `BkGamScoreVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `46142906914224`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `ScoreVerified`

### `BkGamSpawnCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnCompact`
- [ ] `ComponentKind` 等于 `BkGamSpawnCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `3672757787925`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnCompact`

### `BkGamSpawnFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnFast`
- [ ] `ComponentKind` 等于 `BkGamSpawnFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `94585087745456`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnFast`

### `BkGamSpawnPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnPooled`
- [ ] `ComponentKind` 等于 `BkGamSpawnPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `113427544677899`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnPooled`

### `BkGamSpawnBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnBatched`
- [ ] `ComponentKind` 等于 `BkGamSpawnBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `58122920435069`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnBatched`

### `BkGamSpawnCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnCached`
- [ ] `ComponentKind` 等于 `BkGamSpawnCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `270424600718429`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnCached`

### `BkGamSpawnStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed`
- [ ] `ComponentKind` 等于 `BkGamSpawnStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `103506639838792`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnStreamed`

### `BkGamSpawnShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnShared`
- [ ] `ComponentKind` 等于 `BkGamSpawnShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `149747791615106`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnShared`

### `BkGamSpawnDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic`
- [ ] `ComponentKind` 等于 `BkGamSpawnDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `237094753519430`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnDeterministic`

### `BkGamSpawnIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental`
- [ ] `ComponentKind` 等于 `BkGamSpawnIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `192652397396382`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnIncremental`

### `BkGamSpawnVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamSpawnVerified`
- [ ] `ComponentKind` 等于 `BkGamSpawnVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `258318426330441`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `SpawnVerified`

### `BkGamCheckpointCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact`
- [ ] `ComponentKind` 等于 `BkGamCheckpointCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `257622156049988`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointCompact`

### `BkGamCheckpointFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointFast`
- [ ] `ComponentKind` 等于 `BkGamCheckpointFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `25523419876526`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointFast`

### `BkGamCheckpointPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled`
- [ ] `ComponentKind` 等于 `BkGamCheckpointPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `84100098242665`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointPooled`

### `BkGamCheckpointBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched`
- [ ] `ComponentKind` 等于 `BkGamCheckpointBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `194489109969981`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointBatched`

### `BkGamCheckpointCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointCached`
- [ ] `ComponentKind` 等于 `BkGamCheckpointCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `151585423948807`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointCached`

### `BkGamCheckpointStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed`
- [ ] `ComponentKind` 等于 `BkGamCheckpointStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `207003969090998`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointStreamed`

### `BkGamCheckpointShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointShared`
- [ ] `ComponentKind` 等于 `BkGamCheckpointShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `120213815753668`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointShared`

### `BkGamCheckpointDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic`
- [ ] `ComponentKind` 等于 `BkGamCheckpointDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `106761425002324`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointDeterministic`

### `BkGamCheckpointIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental`
- [ ] `ComponentKind` 等于 `BkGamCheckpointIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `252657623176206`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointIncremental`

### `BkGamCheckpointVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified`
- [ ] `ComponentKind` 等于 `BkGamCheckpointVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `45980786721761`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CheckpointVerified`

### `BkGamTimerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerCompact`
- [ ] `ComponentKind` 等于 `BkGamTimerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `398900006615`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerCompact`

### `BkGamTimerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerFast`
- [ ] `ComponentKind` 等于 `BkGamTimerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `259079180273886`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerFast`

### `BkGamTimerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerPooled`
- [ ] `ComponentKind` 等于 `BkGamTimerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `161117952952243`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerPooled`

### `BkGamTimerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerBatched`
- [ ] `ComponentKind` 等于 `BkGamTimerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `117949565535710`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerBatched`

### `BkGamTimerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerCached`
- [ ] `ComponentKind` 等于 `BkGamTimerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `219627873601506`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerCached`

### `BkGamTimerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerStreamed`
- [ ] `ComponentKind` 等于 `BkGamTimerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `207675640012241`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerStreamed`

### `BkGamTimerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerShared`
- [ ] `ComponentKind` 等于 `BkGamTimerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `46767785902214`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerShared`

### `BkGamTimerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic`
- [ ] `ComponentKind` 等于 `BkGamTimerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `7876491135213`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerDeterministic`

### `BkGamTimerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerIncremental`
- [ ] `ComponentKind` 等于 `BkGamTimerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `66412700296266`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerIncremental`

### `BkGamTimerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTimerVerified`
- [ ] `ComponentKind` 等于 `BkGamTimerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `142386014380634`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TimerVerified`

### `BkGamTriggerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerCompact`
- [ ] `ComponentKind` 等于 `BkGamTriggerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `89902228823088`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerCompact`

### `BkGamTriggerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerFast`
- [ ] `ComponentKind` 等于 `BkGamTriggerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `253824339665081`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerFast`

### `BkGamTriggerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerPooled`
- [ ] `ComponentKind` 等于 `BkGamTriggerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `232367988365203`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerPooled`

### `BkGamTriggerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerBatched`
- [ ] `ComponentKind` 等于 `BkGamTriggerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `184405967191552`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerBatched`

### `BkGamTriggerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerCached`
- [ ] `ComponentKind` 等于 `BkGamTriggerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `179107857920171`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerCached`

### `BkGamTriggerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed`
- [ ] `ComponentKind` 等于 `BkGamTriggerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `174835915154615`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerStreamed`

### `BkGamTriggerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerShared`
- [ ] `ComponentKind` 等于 `BkGamTriggerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `32605425674383`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerShared`

### `BkGamTriggerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic`
- [ ] `ComponentKind` 等于 `BkGamTriggerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `144246390353369`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerDeterministic`

### `BkGamTriggerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental`
- [ ] `ComponentKind` 等于 `BkGamTriggerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `278970639098436`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerIncremental`

### `BkGamTriggerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamTriggerVerified`
- [ ] `ComponentKind` 等于 `BkGamTriggerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `255731213663135`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `TriggerVerified`

### `BkGamRewardCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardCompact`
- [ ] `ComponentKind` 等于 `BkGamRewardCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `39513384663037`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardCompact`

### `BkGamRewardFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardFast`
- [ ] `ComponentKind` 等于 `BkGamRewardFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `50190027237300`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardFast`

### `BkGamRewardPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardPooled`
- [ ] `ComponentKind` 等于 `BkGamRewardPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `191486810527441`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardPooled`

### `BkGamRewardBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardBatched`
- [ ] `ComponentKind` 等于 `BkGamRewardBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `10890023189603`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardBatched`

### `BkGamRewardCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardCached`
- [ ] `ComponentKind` 等于 `BkGamRewardCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `214003764094609`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardCached`

### `BkGamRewardStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardStreamed`
- [ ] `ComponentKind` 等于 `BkGamRewardStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `19260021757998`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardStreamed`

### `BkGamRewardShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardShared`
- [ ] `ComponentKind` 等于 `BkGamRewardShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `39043127275893`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardShared`

### `BkGamRewardDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic`
- [ ] `ComponentKind` 等于 `BkGamRewardDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `95381010224510`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardDeterministic`

### `BkGamRewardIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardIncremental`
- [ ] `ComponentKind` 等于 `BkGamRewardIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `112947829817524`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardIncremental`

### `BkGamRewardVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRewardVerified`
- [ ] `ComponentKind` 等于 `BkGamRewardVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `237324121598714`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RewardVerified`

### `BkGamCurrencyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact`
- [ ] `ComponentKind` 等于 `BkGamCurrencyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `213245738591521`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyCompact`

### `BkGamCurrencyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyFast`
- [ ] `ComponentKind` 等于 `BkGamCurrencyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `89651766508409`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyFast`

### `BkGamCurrencyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled`
- [ ] `ComponentKind` 等于 `BkGamCurrencyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `236961508363376`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyPooled`

### `BkGamCurrencyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched`
- [ ] `ComponentKind` 等于 `BkGamCurrencyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `74194457770838`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyBatched`

### `BkGamCurrencyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyCached`
- [ ] `ComponentKind` 等于 `BkGamCurrencyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `257077906422991`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyCached`

### `BkGamCurrencyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed`
- [ ] `ComponentKind` 等于 `BkGamCurrencyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `97605916988848`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyStreamed`

### `BkGamCurrencyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyShared`
- [ ] `ComponentKind` 等于 `BkGamCurrencyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `137094501794404`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyShared`

### `BkGamCurrencyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic`
- [ ] `ComponentKind` 等于 `BkGamCurrencyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `43472736318318`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyDeterministic`

### `BkGamCurrencyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental`
- [ ] `ComponentKind` 等于 `BkGamCurrencyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `204806827718075`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyIncremental`

### `BkGamCurrencyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified`
- [ ] `ComponentKind` 等于 `BkGamCurrencyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `81190272848274`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CurrencyVerified`

### `BkGamAbilityCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityCompact`
- [ ] `ComponentKind` 等于 `BkGamAbilityCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `210791130057321`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityCompact`

### `BkGamAbilityFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityFast`
- [ ] `ComponentKind` 等于 `BkGamAbilityFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `205667978183430`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityFast`

### `BkGamAbilityPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityPooled`
- [ ] `ComponentKind` 等于 `BkGamAbilityPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `194167068511333`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityPooled`

### `BkGamAbilityBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityBatched`
- [ ] `ComponentKind` 等于 `BkGamAbilityBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `92359442923415`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityBatched`

### `BkGamAbilityCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityCached`
- [ ] `ComponentKind` 等于 `BkGamAbilityCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `185699414417856`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityCached`

### `BkGamAbilityStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed`
- [ ] `ComponentKind` 等于 `BkGamAbilityStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `270753275978246`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityStreamed`

### `BkGamAbilityShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityShared`
- [ ] `ComponentKind` 等于 `BkGamAbilityShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `163852121503539`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityShared`

### `BkGamAbilityDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic`
- [ ] `ComponentKind` 等于 `BkGamAbilityDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `250376285607426`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityDeterministic`

### `BkGamAbilityIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental`
- [ ] `ComponentKind` 等于 `BkGamAbilityIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `58849254659236`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityIncremental`

### `BkGamAbilityVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamAbilityVerified`
- [ ] `ComponentKind` 等于 `BkGamAbilityVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `123410856571154`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `AbilityVerified`

### `BkGamCooldownCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownCompact`
- [ ] `ComponentKind` 等于 `BkGamCooldownCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `190912626342064`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownCompact`

### `BkGamCooldownFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownFast`
- [ ] `ComponentKind` 等于 `BkGamCooldownFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `71019945761689`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownFast`

### `BkGamCooldownPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownPooled`
- [ ] `ComponentKind` 等于 `BkGamCooldownPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `254712621942745`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownPooled`

### `BkGamCooldownBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownBatched`
- [ ] `ComponentKind` 等于 `BkGamCooldownBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `161849871912920`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownBatched`

### `BkGamCooldownCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownCached`
- [ ] `ComponentKind` 等于 `BkGamCooldownCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `205311000875704`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownCached`

### `BkGamCooldownStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed`
- [ ] `ComponentKind` 等于 `BkGamCooldownStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `101102523813025`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownStreamed`

### `BkGamCooldownShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownShared`
- [ ] `ComponentKind` 等于 `BkGamCooldownShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `167824841400308`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownShared`

### `BkGamCooldownDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic`
- [ ] `ComponentKind` 等于 `BkGamCooldownDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `229409505656767`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownDeterministic`

### `BkGamCooldownIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental`
- [ ] `ComponentKind` 等于 `BkGamCooldownIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `101971469337713`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownIncremental`

### `BkGamCooldownVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCooldownVerified`
- [ ] `ComponentKind` 等于 `BkGamCooldownVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `70901369744128`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CooldownVerified`

### `BkGamBuffCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffCompact`
- [ ] `ComponentKind` 等于 `BkGamBuffCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `196894024959373`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffCompact`

### `BkGamBuffFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffFast`
- [ ] `ComponentKind` 等于 `BkGamBuffFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `41177178686046`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffFast`

### `BkGamBuffPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffPooled`
- [ ] `ComponentKind` 等于 `BkGamBuffPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `63332310040165`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffPooled`

### `BkGamBuffBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffBatched`
- [ ] `ComponentKind` 等于 `BkGamBuffBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `149498104682918`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffBatched`

### `BkGamBuffCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffCached`
- [ ] `ComponentKind` 等于 `BkGamBuffCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `89673617759`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffCached`

### `BkGamBuffStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffStreamed`
- [ ] `ComponentKind` 等于 `BkGamBuffStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `26855920925443`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffStreamed`

### `BkGamBuffShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffShared`
- [ ] `ComponentKind` 等于 `BkGamBuffShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `113643186207720`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffShared`

### `BkGamBuffDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic`
- [ ] `ComponentKind` 等于 `BkGamBuffDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `269403778123960`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffDeterministic`

### `BkGamBuffIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffIncremental`
- [ ] `ComponentKind` 等于 `BkGamBuffIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `57957440376137`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffIncremental`

### `BkGamBuffVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamBuffVerified`
- [ ] `ComponentKind` 等于 `BkGamBuffVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `91605385040641`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `BuffVerified`

### `BkGamLootCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootCompact`
- [ ] `ComponentKind` 等于 `BkGamLootCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `165910770515039`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootCompact`

### `BkGamLootFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootFast`
- [ ] `ComponentKind` 等于 `BkGamLootFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `6179045240385`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootFast`

### `BkGamLootPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootPooled`
- [ ] `ComponentKind` 等于 `BkGamLootPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `234567092061459`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootPooled`

### `BkGamLootBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootBatched`
- [ ] `ComponentKind` 等于 `BkGamLootBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `95388300170048`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootBatched`

### `BkGamLootCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootCached`
- [ ] `ComponentKind` 等于 `BkGamLootCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `35622558922248`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootCached`

### `BkGamLootStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootStreamed`
- [ ] `ComponentKind` 等于 `BkGamLootStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `75519001558843`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootStreamed`

### `BkGamLootShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootShared`
- [ ] `ComponentKind` 等于 `BkGamLootShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `86976393513592`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootShared`

### `BkGamLootDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootDeterministic`
- [ ] `ComponentKind` 等于 `BkGamLootDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `86401145324460`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootDeterministic`

### `BkGamLootIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootIncremental`
- [ ] `ComponentKind` 等于 `BkGamLootIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `62978010918945`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootIncremental`

### `BkGamLootVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamLootVerified`
- [ ] `ComponentKind` 等于 `BkGamLootVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `17806643980260`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `LootVerified`

### `BkGamDialogueCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueCompact`
- [ ] `ComponentKind` 等于 `BkGamDialogueCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `192623854133`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueCompact`

### `BkGamDialogueFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueFast`
- [ ] `ComponentKind` 等于 `BkGamDialogueFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `43613555334361`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueFast`

### `BkGamDialoguePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialoguePooled`
- [ ] `ComponentKind` 等于 `BkGamDialoguePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `27601857391689`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialoguePooled`

### `BkGamDialogueBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueBatched`
- [ ] `ComponentKind` 等于 `BkGamDialogueBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `157705349200544`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueBatched`

### `BkGamDialogueCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueCached`
- [ ] `ComponentKind` 等于 `BkGamDialogueCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `207923909583458`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueCached`

### `BkGamDialogueStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed`
- [ ] `ComponentKind` 等于 `BkGamDialogueStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `218011401802406`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueStreamed`

### `BkGamDialogueShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueShared`
- [ ] `ComponentKind` 等于 `BkGamDialogueShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `49665997945460`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueShared`

### `BkGamDialogueDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic`
- [ ] `ComponentKind` 等于 `BkGamDialogueDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `37901109261006`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueDeterministic`

### `BkGamDialogueIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental`
- [ ] `ComponentKind` 等于 `BkGamDialogueIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `99150105416218`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueIncremental`

### `BkGamDialogueVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamDialogueVerified`
- [ ] `ComponentKind` 等于 `BkGamDialogueVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `175381541039126`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `DialogueVerified`

### `BkGamCameraCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraCompact`
- [ ] `ComponentKind` 等于 `BkGamCameraCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `137528117470954`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraCompact`

### `BkGamCameraFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraFast`
- [ ] `ComponentKind` 等于 `BkGamCameraFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `110804947573409`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraFast`

### `BkGamCameraPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraPooled`
- [ ] `ComponentKind` 等于 `BkGamCameraPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `116748261296973`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraPooled`

### `BkGamCameraBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraBatched`
- [ ] `ComponentKind` 等于 `BkGamCameraBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `197400910301052`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraBatched`

### `BkGamCameraCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraCached`
- [ ] `ComponentKind` 等于 `BkGamCameraCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `187718254800594`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraCached`

### `BkGamCameraStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraStreamed`
- [ ] `ComponentKind` 等于 `BkGamCameraStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `127826626358861`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraStreamed`

### `BkGamCameraShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraShared`
- [ ] `ComponentKind` 等于 `BkGamCameraShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `256686906667068`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraShared`

### `BkGamCameraDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic`
- [ ] `ComponentKind` 等于 `BkGamCameraDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `253584438877146`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraDeterministic`

### `BkGamCameraIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraIncremental`
- [ ] `ComponentKind` 等于 `BkGamCameraIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `90348469311899`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraIncremental`

### `BkGamCameraVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamCameraVerified`
- [ ] `ComponentKind` 等于 `BkGamCameraVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `67954395492034`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `CameraVerified`

### `BkGamRuleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleCompact`
- [ ] `ComponentKind` 等于 `BkGamRuleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `143896996622802`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleCompact`

### `BkGamRuleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleFast`
- [ ] `ComponentKind` 等于 `BkGamRuleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `13924421565961`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleFast`

### `BkGamRulePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRulePooled`
- [ ] `ComponentKind` 等于 `BkGamRulePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `108013197060580`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RulePooled`

### `BkGamRuleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleBatched`
- [ ] `ComponentKind` 等于 `BkGamRuleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `38108424085175`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleBatched`

### `BkGamRuleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleCached`
- [ ] `ComponentKind` 等于 `BkGamRuleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `88389671269243`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleCached`

### `BkGamRuleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleStreamed`
- [ ] `ComponentKind` 等于 `BkGamRuleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `177051842370784`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleStreamed`

### `BkGamRuleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleShared`
- [ ] `ComponentKind` 等于 `BkGamRuleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `104411593014804`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleShared`

### `BkGamRuleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic`
- [ ] `ComponentKind` 等于 `BkGamRuleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `76185095283236`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleDeterministic`

### `BkGamRuleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleIncremental`
- [ ] `ComponentKind` 等于 `BkGamRuleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `111105507128839`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleIncremental`

### `BkGamRuleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamRuleVerified`
- [ ] `ComponentKind` 等于 `BkGamRuleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `5590279988541`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `RuleVerified`

### `BkGamStateCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateCompact`
- [ ] `ComponentKind` 等于 `BkGamStateCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Cooldown` 的默认值为 `0f`，校验范围 0f .. 86400f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `81248293194004`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateCompact`

### `BkGamStateFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateFast`
- [ ] `ComponentKind` 等于 `BkGamStateFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `133185000180742`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateFast`

### `BkGamStatePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStatePooled`
- [ ] `ComponentKind` 等于 `BkGamStatePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `216863872074802`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StatePooled`

### `BkGamStateBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateBatched`
- [ ] `ComponentKind` 等于 `BkGamStateBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `182806963912903`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateBatched`

### `BkGamStateCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateCached`
- [ ] `ComponentKind` 等于 `BkGamStateCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `95186668418016`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateCached`

### `BkGamStateStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateStreamed`
- [ ] `ComponentKind` 等于 `BkGamStateStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `14352014727715`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateStreamed`

### `BkGamStateShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateShared`
- [ ] `ComponentKind` 等于 `BkGamStateShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `109188372507690`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateShared`

### `BkGamStateDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateDeterministic`
- [ ] `ComponentKind` 等于 `BkGamStateDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `48793426178686`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateDeterministic`

### `BkGamStateIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateIncremental`
- [ ] `ComponentKind` 等于 `BkGamStateIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `3230074586772`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateIncremental`

### `BkGamStateVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamStateVerified`
- [ ] `ComponentKind` 等于 `BkGamStateVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `150604076220121`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `StateVerified`

### `BkGamEventCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventCompact`
- [ ] `ComponentKind` 等于 `BkGamEventCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `127632376515247`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventCompact`

### `BkGamEventFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventFast`
- [ ] `ComponentKind` 等于 `BkGamEventFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `122748135323112`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventFast`

### `BkGamEventPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventPooled`
- [ ] `ComponentKind` 等于 `BkGamEventPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `39095621559157`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventPooled`

### `BkGamEventBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventBatched`
- [ ] `ComponentKind` 等于 `BkGamEventBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `163088788798510`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventBatched`

### `BkGamEventCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventCached`
- [ ] `ComponentKind` 等于 `BkGamEventCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `69117976819242`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventCached`

### `BkGamEventStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventStreamed`
- [ ] `ComponentKind` 等于 `BkGamEventStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `103/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `113501838841604`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 103
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventStreamed`

### `BkGamEventShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventShared`
- [ ] `ComponentKind` 等于 `BkGamEventShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stacks` 的默认值为 `1`，校验范围 0 .. 9999
- [ ] 序列化键 `Amount` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `161008455276307`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventShared`

### `BkGamEventDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventDeterministic`
- [ ] `ComponentKind` 等于 `BkGamEventDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Capacity` 的默认值为 `16`，校验范围 1 .. 1048576
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `209830351480054`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventDeterministic`

### `BkGamEventIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventIncremental`
- [ ] `ComponentKind` 等于 `BkGamEventIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `186237614408286`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventIncremental`

### `BkGamEventVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/GameplayBricks*.cs`，类型 `YamaEngine.Bricks.Gameplay.BkGamEventVerified`
- [ ] `ComponentKind` 等于 `BkGamEventVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `122/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 86400f
- [ ] 序列化键 `Chance` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `270943752704480`
- [ ] `docs/brick-kit/budget/Gameplay.md` 中登记 ticks 为 122
- [ ] `docs/brick-kit/recipes/Gameplay.md` 中存在场景 `EventVerified`

