# 回归核对清单 · Transform

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkTraPositionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionCompact`
- [ ] `ComponentKind` 等于 `BkTraPositionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `251296552936397`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionCompact`

### `BkTraPositionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionFast`
- [ ] `ComponentKind` 等于 `BkTraPositionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `24188927656498`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionFast`

### `BkTraPositionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionPooled`
- [ ] `ComponentKind` 等于 `BkTraPositionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `272317603979632`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionPooled`

### `BkTraPositionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionBatched`
- [ ] `ComponentKind` 等于 `BkTraPositionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `99472428291011`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionBatched`

### `BkTraPositionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionCached`
- [ ] `ComponentKind` 等于 `BkTraPositionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `263975707203748`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionCached`

### `BkTraPositionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionStreamed`
- [ ] `ComponentKind` 等于 `BkTraPositionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `174154849331183`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionStreamed`

### `BkTraPositionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionShared`
- [ ] `ComponentKind` 等于 `BkTraPositionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `93409180229445`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionShared`

### `BkTraPositionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionDeterministic`
- [ ] `ComponentKind` 等于 `BkTraPositionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `1363769808542`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionDeterministic`

### `BkTraPositionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionIncremental`
- [ ] `ComponentKind` 等于 `BkTraPositionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `65703649167098`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionIncremental`

### `BkTraPositionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPositionVerified`
- [ ] `ComponentKind` 等于 `BkTraPositionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `92682433767455`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PositionVerified`

### `BkTraRotationCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationCompact`
- [ ] `ComponentKind` 等于 `BkTraRotationCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `206580638402850`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationCompact`

### `BkTraRotationFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationFast`
- [ ] `ComponentKind` 等于 `BkTraRotationFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `217777781950882`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationFast`

### `BkTraRotationPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationPooled`
- [ ] `ComponentKind` 等于 `BkTraRotationPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `88580493840239`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationPooled`

### `BkTraRotationBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationBatched`
- [ ] `ComponentKind` 等于 `BkTraRotationBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `134516336110608`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationBatched`

### `BkTraRotationCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationCached`
- [ ] `ComponentKind` 等于 `BkTraRotationCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `212560524103059`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationCached`

### `BkTraRotationStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationStreamed`
- [ ] `ComponentKind` 等于 `BkTraRotationStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `200100504566017`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationStreamed`

### `BkTraRotationShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationShared`
- [ ] `ComponentKind` 等于 `BkTraRotationShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `119696227221966`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationShared`

### `BkTraRotationDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationDeterministic`
- [ ] `ComponentKind` 等于 `BkTraRotationDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `183243139240881`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationDeterministic`

### `BkTraRotationIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationIncremental`
- [ ] `ComponentKind` 等于 `BkTraRotationIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `34524692031945`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationIncremental`

### `BkTraRotationVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraRotationVerified`
- [ ] `ComponentKind` 等于 `BkTraRotationVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `235801138180521`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `RotationVerified`

### `BkTraScaleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleCompact`
- [ ] `ComponentKind` 等于 `BkTraScaleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `262255797380224`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleCompact`

### `BkTraScaleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleFast`
- [ ] `ComponentKind` 等于 `BkTraScaleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `233374142971399`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleFast`

### `BkTraScalePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScalePooled`
- [ ] `ComponentKind` 等于 `BkTraScalePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `225318578461573`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScalePooled`

### `BkTraScaleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleBatched`
- [ ] `ComponentKind` 等于 `BkTraScaleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `93611018430085`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleBatched`

### `BkTraScaleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleCached`
- [ ] `ComponentKind` 等于 `BkTraScaleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `202449075582987`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleCached`

### `BkTraScaleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleStreamed`
- [ ] `ComponentKind` 等于 `BkTraScaleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `87600651450974`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleStreamed`

### `BkTraScaleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleShared`
- [ ] `ComponentKind` 等于 `BkTraScaleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `33553400060276`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleShared`

### `BkTraScaleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleDeterministic`
- [ ] `ComponentKind` 等于 `BkTraScaleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `67340123086927`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleDeterministic`

### `BkTraScaleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleIncremental`
- [ ] `ComponentKind` 等于 `BkTraScaleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `219174102433042`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleIncremental`

### `BkTraScaleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraScaleVerified`
- [ ] `ComponentKind` 等于 `BkTraScaleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `36653655754337`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ScaleVerified`

### `BkTraPivotCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotCompact`
- [ ] `ComponentKind` 等于 `BkTraPivotCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `69705539433936`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotCompact`

### `BkTraPivotFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotFast`
- [ ] `ComponentKind` 等于 `BkTraPivotFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `10849038364431`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotFast`

### `BkTraPivotPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotPooled`
- [ ] `ComponentKind` 等于 `BkTraPivotPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `36264928610791`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotPooled`

### `BkTraPivotBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotBatched`
- [ ] `ComponentKind` 等于 `BkTraPivotBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `130656923415408`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotBatched`

### `BkTraPivotCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotCached`
- [ ] `ComponentKind` 等于 `BkTraPivotCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `197432699377440`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotCached`

### `BkTraPivotStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotStreamed`
- [ ] `ComponentKind` 等于 `BkTraPivotStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `278708445732501`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotStreamed`

### `BkTraPivotShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotShared`
- [ ] `ComponentKind` 等于 `BkTraPivotShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `210577413226468`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotShared`

### `BkTraPivotDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotDeterministic`
- [ ] `ComponentKind` 等于 `BkTraPivotDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `259373884303070`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotDeterministic`

### `BkTraPivotIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotIncremental`
- [ ] `ComponentKind` 等于 `BkTraPivotIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `137980579311845`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotIncremental`

### `BkTraPivotVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraPivotVerified`
- [ ] `ComponentKind` 等于 `BkTraPivotVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `277010110435694`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `PivotVerified`

### `BkTraAnchorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorCompact`
- [ ] `ComponentKind` 等于 `BkTraAnchorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `156526583241075`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorCompact`

### `BkTraAnchorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorFast`
- [ ] `ComponentKind` 等于 `BkTraAnchorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `149629951300172`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorFast`

### `BkTraAnchorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorPooled`
- [ ] `ComponentKind` 等于 `BkTraAnchorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `35493338906332`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorPooled`

### `BkTraAnchorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorBatched`
- [ ] `ComponentKind` 等于 `BkTraAnchorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `5694021005945`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorBatched`

### `BkTraAnchorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorCached`
- [ ] `ComponentKind` 等于 `BkTraAnchorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `267882672950874`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorCached`

### `BkTraAnchorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorStreamed`
- [ ] `ComponentKind` 等于 `BkTraAnchorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `25194887382204`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorStreamed`

### `BkTraAnchorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorShared`
- [ ] `ComponentKind` 等于 `BkTraAnchorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `197399681240739`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorShared`

### `BkTraAnchorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorDeterministic`
- [ ] `ComponentKind` 等于 `BkTraAnchorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `206716457352422`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorDeterministic`

### `BkTraAnchorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorIncremental`
- [ ] `ComponentKind` 等于 `BkTraAnchorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `160263727133373`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorIncremental`

### `BkTraAnchorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraAnchorVerified`
- [ ] `ComponentKind` 等于 `BkTraAnchorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `182731808036443`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `AnchorVerified`

### `BkTraOffsetCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetCompact`
- [ ] `ComponentKind` 等于 `BkTraOffsetCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `247426069426450`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetCompact`

### `BkTraOffsetFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetFast`
- [ ] `ComponentKind` 等于 `BkTraOffsetFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `29400599273682`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetFast`

### `BkTraOffsetPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetPooled`
- [ ] `ComponentKind` 等于 `BkTraOffsetPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `94185323669775`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetPooled`

### `BkTraOffsetBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetBatched`
- [ ] `ComponentKind` 等于 `BkTraOffsetBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `196145305669124`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetBatched`

### `BkTraOffsetCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetCached`
- [ ] `ComponentKind` 等于 `BkTraOffsetCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `21921100809979`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetCached`

### `BkTraOffsetStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetStreamed`
- [ ] `ComponentKind` 等于 `BkTraOffsetStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `42727515173704`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetStreamed`

### `BkTraOffsetShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetShared`
- [ ] `ComponentKind` 等于 `BkTraOffsetShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `281297157343537`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetShared`

### `BkTraOffsetDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetDeterministic`
- [ ] `ComponentKind` 等于 `BkTraOffsetDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `158841645870602`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetDeterministic`

### `BkTraOffsetIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetIncremental`
- [ ] `ComponentKind` 等于 `BkTraOffsetIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `79109870579091`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetIncremental`

### `BkTraOffsetVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOffsetVerified`
- [ ] `ComponentKind` 等于 `BkTraOffsetVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `218749350306903`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OffsetVerified`

### `BkTraSkewCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewCompact`
- [ ] `ComponentKind` 等于 `BkTraSkewCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `103720631214284`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewCompact`

### `BkTraSkewFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewFast`
- [ ] `ComponentKind` 等于 `BkTraSkewFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `242923137596331`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewFast`

### `BkTraSkewPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewPooled`
- [ ] `ComponentKind` 等于 `BkTraSkewPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `56835769516081`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewPooled`

### `BkTraSkewBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewBatched`
- [ ] `ComponentKind` 等于 `BkTraSkewBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `26605403595134`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewBatched`

### `BkTraSkewCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewCached`
- [ ] `ComponentKind` 等于 `BkTraSkewCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `145124277617724`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewCached`

### `BkTraSkewStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewStreamed`
- [ ] `ComponentKind` 等于 `BkTraSkewStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `50267118799611`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewStreamed`

### `BkTraSkewShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewShared`
- [ ] `ComponentKind` 等于 `BkTraSkewShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `68555291917560`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewShared`

### `BkTraSkewDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewDeterministic`
- [ ] `ComponentKind` 等于 `BkTraSkewDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `118363209102075`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewDeterministic`

### `BkTraSkewIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewIncremental`
- [ ] `ComponentKind` 等于 `BkTraSkewIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `231042472323778`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewIncremental`

### `BkTraSkewVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSkewVerified`
- [ ] `ComponentKind` 等于 `BkTraSkewVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `258616447086378`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SkewVerified`

### `BkTraShearCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearCompact`
- [ ] `ComponentKind` 等于 `BkTraShearCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `201053817422369`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearCompact`

### `BkTraShearFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearFast`
- [ ] `ComponentKind` 等于 `BkTraShearFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `176073631457850`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearFast`

### `BkTraShearPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearPooled`
- [ ] `ComponentKind` 等于 `BkTraShearPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `23112592349653`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearPooled`

### `BkTraShearBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearBatched`
- [ ] `ComponentKind` 等于 `BkTraShearBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `198594117347184`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearBatched`

### `BkTraShearCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearCached`
- [ ] `ComponentKind` 等于 `BkTraShearCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `145793528367754`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearCached`

### `BkTraShearStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearStreamed`
- [ ] `ComponentKind` 等于 `BkTraShearStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `102882974618361`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearStreamed`

### `BkTraShearShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearShared`
- [ ] `ComponentKind` 等于 `BkTraShearShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `111228668253663`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearShared`

### `BkTraShearDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearDeterministic`
- [ ] `ComponentKind` 等于 `BkTraShearDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `216266257568382`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearDeterministic`

### `BkTraShearIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearIncremental`
- [ ] `ComponentKind` 等于 `BkTraShearIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `36931751121436`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearIncremental`

### `BkTraShearVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraShearVerified`
- [ ] `ComponentKind` 等于 `BkTraShearVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `122331681262480`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ShearVerified`

### `BkTraDepthCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthCompact`
- [ ] `ComponentKind` 等于 `BkTraDepthCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `92562050933776`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthCompact`

### `BkTraDepthFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthFast`
- [ ] `ComponentKind` 等于 `BkTraDepthFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `99992575071514`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthFast`

### `BkTraDepthPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthPooled`
- [ ] `ComponentKind` 等于 `BkTraDepthPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `56405565583757`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthPooled`

### `BkTraDepthBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthBatched`
- [ ] `ComponentKind` 等于 `BkTraDepthBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `26817087347186`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthBatched`

### `BkTraDepthCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthCached`
- [ ] `ComponentKind` 等于 `BkTraDepthCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `67676156470450`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthCached`

### `BkTraDepthStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthStreamed`
- [ ] `ComponentKind` 等于 `BkTraDepthStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `127096165879097`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthStreamed`

### `BkTraDepthShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthShared`
- [ ] `ComponentKind` 等于 `BkTraDepthShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `246191981761915`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthShared`

### `BkTraDepthDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthDeterministic`
- [ ] `ComponentKind` 等于 `BkTraDepthDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `85924919505022`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthDeterministic`

### `BkTraDepthIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthIncremental`
- [ ] `ComponentKind` 等于 `BkTraDepthIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `172413882369434`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthIncremental`

### `BkTraDepthVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraDepthVerified`
- [ ] `ComponentKind` 等于 `BkTraDepthVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `23806542454047`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `DepthVerified`

### `BkTraLayerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerCompact`
- [ ] `ComponentKind` 等于 `BkTraLayerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `84510233634095`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerCompact`

### `BkTraLayerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerFast`
- [ ] `ComponentKind` 等于 `BkTraLayerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `196610308306084`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerFast`

### `BkTraLayerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerPooled`
- [ ] `ComponentKind` 等于 `BkTraLayerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `96213943094538`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerPooled`

### `BkTraLayerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerBatched`
- [ ] `ComponentKind` 等于 `BkTraLayerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `132477930806393`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerBatched`

### `BkTraLayerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerCached`
- [ ] `ComponentKind` 等于 `BkTraLayerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `77470855994332`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerCached`

### `BkTraLayerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerStreamed`
- [ ] `ComponentKind` 等于 `BkTraLayerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `208004768000885`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerStreamed`

### `BkTraLayerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerShared`
- [ ] `ComponentKind` 等于 `BkTraLayerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `165740771635546`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerShared`

### `BkTraLayerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerDeterministic`
- [ ] `ComponentKind` 等于 `BkTraLayerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `273032057816959`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerDeterministic`

### `BkTraLayerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerIncremental`
- [ ] `ComponentKind` 等于 `BkTraLayerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `4496741410520`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerIncremental`

### `BkTraLayerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraLayerVerified`
- [ ] `ComponentKind` 等于 `BkTraLayerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `266563905833270`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `LayerVerified`

### `BkTraSnapCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapCompact`
- [ ] `ComponentKind` 等于 `BkTraSnapCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `134068642643485`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapCompact`

### `BkTraSnapFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapFast`
- [ ] `ComponentKind` 等于 `BkTraSnapFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `256597575175792`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapFast`

### `BkTraSnapPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapPooled`
- [ ] `ComponentKind` 等于 `BkTraSnapPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `264682178581328`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapPooled`

### `BkTraSnapBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapBatched`
- [ ] `ComponentKind` 等于 `BkTraSnapBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `262407580001319`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapBatched`

### `BkTraSnapCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapCached`
- [ ] `ComponentKind` 等于 `BkTraSnapCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `239530680693462`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapCached`

### `BkTraSnapStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapStreamed`
- [ ] `ComponentKind` 等于 `BkTraSnapStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `242419234239511`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapStreamed`

### `BkTraSnapShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapShared`
- [ ] `ComponentKind` 等于 `BkTraSnapShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `12551281297254`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapShared`

### `BkTraSnapDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapDeterministic`
- [ ] `ComponentKind` 等于 `BkTraSnapDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `201841127075083`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapDeterministic`

### `BkTraSnapIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapIncremental`
- [ ] `ComponentKind` 等于 `BkTraSnapIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `247674340686551`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapIncremental`

### `BkTraSnapVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraSnapVerified`
- [ ] `ComponentKind` 等于 `BkTraSnapVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `188759498716529`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `SnapVerified`

### `BkTraGridCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridCompact`
- [ ] `ComponentKind` 等于 `BkTraGridCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `78944565697628`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridCompact`

### `BkTraGridFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridFast`
- [ ] `ComponentKind` 等于 `BkTraGridFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `138936264321294`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridFast`

### `BkTraGridPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridPooled`
- [ ] `ComponentKind` 等于 `BkTraGridPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `114727542264880`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridPooled`

### `BkTraGridBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridBatched`
- [ ] `ComponentKind` 等于 `BkTraGridBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `129212959235350`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridBatched`

### `BkTraGridCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridCached`
- [ ] `ComponentKind` 等于 `BkTraGridCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `93069319610885`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridCached`

### `BkTraGridStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridStreamed`
- [ ] `ComponentKind` 等于 `BkTraGridStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `97629952437663`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridStreamed`

### `BkTraGridShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridShared`
- [ ] `ComponentKind` 等于 `BkTraGridShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `55001090631422`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridShared`

### `BkTraGridDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridDeterministic`
- [ ] `ComponentKind` 等于 `BkTraGridDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `180356245760090`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridDeterministic`

### `BkTraGridIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridIncremental`
- [ ] `ComponentKind` 等于 `BkTraGridIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `144674887927213`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridIncremental`

### `BkTraGridVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraGridVerified`
- [ ] `ComponentKind` 等于 `BkTraGridVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `194729712047625`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `GridVerified`

### `BkTraBoundsCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsCompact`
- [ ] `ComponentKind` 等于 `BkTraBoundsCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `102520152232154`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsCompact`

### `BkTraBoundsFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsFast`
- [ ] `ComponentKind` 等于 `BkTraBoundsFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `258920529008936`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsFast`

### `BkTraBoundsPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsPooled`
- [ ] `ComponentKind` 等于 `BkTraBoundsPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `181859919976587`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsPooled`

### `BkTraBoundsBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsBatched`
- [ ] `ComponentKind` 等于 `BkTraBoundsBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `79366428689089`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsBatched`

### `BkTraBoundsCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsCached`
- [ ] `ComponentKind` 等于 `BkTraBoundsCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `272144525692355`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsCached`

### `BkTraBoundsStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsStreamed`
- [ ] `ComponentKind` 等于 `BkTraBoundsStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `155138580969003`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsStreamed`

### `BkTraBoundsShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsShared`
- [ ] `ComponentKind` 等于 `BkTraBoundsShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `190969899166280`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsShared`

### `BkTraBoundsDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsDeterministic`
- [ ] `ComponentKind` 等于 `BkTraBoundsDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `88492181443796`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsDeterministic`

### `BkTraBoundsIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsIncremental`
- [ ] `ComponentKind` 等于 `BkTraBoundsIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `141155773730509`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsIncremental`

### `BkTraBoundsVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBoundsVerified`
- [ ] `ComponentKind` 等于 `BkTraBoundsVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `246191642368724`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BoundsVerified`

### `BkTraExtentCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentCompact`
- [ ] `ComponentKind` 等于 `BkTraExtentCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `117958347233012`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentCompact`

### `BkTraExtentFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentFast`
- [ ] `ComponentKind` 等于 `BkTraExtentFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `265076536935982`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentFast`

### `BkTraExtentPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentPooled`
- [ ] `ComponentKind` 等于 `BkTraExtentPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `138317130444521`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentPooled`

### `BkTraExtentBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentBatched`
- [ ] `ComponentKind` 等于 `BkTraExtentBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `133699752489307`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentBatched`

### `BkTraExtentCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentCached`
- [ ] `ComponentKind` 等于 `BkTraExtentCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `199107229719646`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentCached`

### `BkTraExtentStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentStreamed`
- [ ] `ComponentKind` 等于 `BkTraExtentStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `27738836461107`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentStreamed`

### `BkTraExtentShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentShared`
- [ ] `ComponentKind` 等于 `BkTraExtentShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `92468302128238`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentShared`

### `BkTraExtentDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentDeterministic`
- [ ] `ComponentKind` 等于 `BkTraExtentDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `212660431090734`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentDeterministic`

### `BkTraExtentIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentIncremental`
- [ ] `ComponentKind` 等于 `BkTraExtentIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `202898167960148`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentIncremental`

### `BkTraExtentVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraExtentVerified`
- [ ] `ComponentKind` 等于 `BkTraExtentVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `21457955561809`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `ExtentVerified`

### `BkTraOriginCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginCompact`
- [ ] `ComponentKind` 等于 `BkTraOriginCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `140974548880592`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginCompact`

### `BkTraOriginFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginFast`
- [ ] `ComponentKind` 等于 `BkTraOriginFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `180126779095273`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginFast`

### `BkTraOriginPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginPooled`
- [ ] `ComponentKind` 等于 `BkTraOriginPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `76502335690585`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginPooled`

### `BkTraOriginBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginBatched`
- [ ] `ComponentKind` 等于 `BkTraOriginBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `84714198216235`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginBatched`

### `BkTraOriginCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginCached`
- [ ] `ComponentKind` 等于 `BkTraOriginCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `202475391832733`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginCached`

### `BkTraOriginStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginStreamed`
- [ ] `ComponentKind` 等于 `BkTraOriginStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `123554670530983`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginStreamed`

### `BkTraOriginShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginShared`
- [ ] `ComponentKind` 等于 `BkTraOriginShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `122582898702090`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginShared`

### `BkTraOriginDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginDeterministic`
- [ ] `ComponentKind` 等于 `BkTraOriginDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `85421189835224`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginDeterministic`

### `BkTraOriginIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginIncremental`
- [ ] `ComponentKind` 等于 `BkTraOriginIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `219023290668570`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginIncremental`

### `BkTraOriginVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraOriginVerified`
- [ ] `ComponentKind` 等于 `BkTraOriginVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `130310048101262`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `OriginVerified`

### `BkTraTiltCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltCompact`
- [ ] `ComponentKind` 等于 `BkTraTiltCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `218395332880010`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltCompact`

### `BkTraTiltFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltFast`
- [ ] `ComponentKind` 等于 `BkTraTiltFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `273403444381929`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltFast`

### `BkTraTiltPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltPooled`
- [ ] `ComponentKind` 等于 `BkTraTiltPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `277174629166148`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltPooled`

### `BkTraTiltBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltBatched`
- [ ] `ComponentKind` 等于 `BkTraTiltBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `203093140311274`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltBatched`

### `BkTraTiltCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltCached`
- [ ] `ComponentKind` 等于 `BkTraTiltCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `82201174148306`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltCached`

### `BkTraTiltStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltStreamed`
- [ ] `ComponentKind` 等于 `BkTraTiltStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `170607851802004`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltStreamed`

### `BkTraTiltShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltShared`
- [ ] `ComponentKind` 等于 `BkTraTiltShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `186007139057833`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltShared`

### `BkTraTiltDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltDeterministic`
- [ ] `ComponentKind` 等于 `BkTraTiltDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `65036477196096`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltDeterministic`

### `BkTraTiltIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltIncremental`
- [ ] `ComponentKind` 等于 `BkTraTiltIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `276485685711110`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltIncremental`

### `BkTraTiltVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTiltVerified`
- [ ] `ComponentKind` 等于 `BkTraTiltVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `35365281224483`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TiltVerified`

### `BkTraTwistCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistCompact`
- [ ] `ComponentKind` 等于 `BkTraTwistCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `192318186410262`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistCompact`

### `BkTraTwistFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistFast`
- [ ] `ComponentKind` 等于 `BkTraTwistFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `77414177937674`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistFast`

### `BkTraTwistPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistPooled`
- [ ] `ComponentKind` 等于 `BkTraTwistPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `268248660066467`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistPooled`

### `BkTraTwistBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistBatched`
- [ ] `ComponentKind` 等于 `BkTraTwistBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `125975862493088`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistBatched`

### `BkTraTwistCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistCached`
- [ ] `ComponentKind` 等于 `BkTraTwistCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `255024611175258`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistCached`

### `BkTraTwistStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistStreamed`
- [ ] `ComponentKind` 等于 `BkTraTwistStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `188464215294460`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistStreamed`

### `BkTraTwistShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistShared`
- [ ] `ComponentKind` 等于 `BkTraTwistShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `205290471088541`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistShared`

### `BkTraTwistDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistDeterministic`
- [ ] `ComponentKind` 等于 `BkTraTwistDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `162789995133144`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistDeterministic`

### `BkTraTwistIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistIncremental`
- [ ] `ComponentKind` 等于 `BkTraTwistIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `67342954739544`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistIncremental`

### `BkTraTwistVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraTwistVerified`
- [ ] `ComponentKind` 等于 `BkTraTwistVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `228403124794855`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `TwistVerified`

### `BkTraBendCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendCompact`
- [ ] `ComponentKind` 等于 `BkTraBendCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `48407025122527`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendCompact`

### `BkTraBendFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendFast`
- [ ] `ComponentKind` 等于 `BkTraBendFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `36234785012718`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendFast`

### `BkTraBendPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendPooled`
- [ ] `ComponentKind` 等于 `BkTraBendPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `256013582571664`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendPooled`

### `BkTraBendBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendBatched`
- [ ] `ComponentKind` 等于 `BkTraBendBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `265580668276122`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendBatched`

### `BkTraBendCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendCached`
- [ ] `ComponentKind` 等于 `BkTraBendCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `107452458392341`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendCached`

### `BkTraBendStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendStreamed`
- [ ] `ComponentKind` 等于 `BkTraBendStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `182892016304647`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendStreamed`

### `BkTraBendShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendShared`
- [ ] `ComponentKind` 等于 `BkTraBendShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `96081253703957`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendShared`

### `BkTraBendDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendDeterministic`
- [ ] `ComponentKind` 等于 `BkTraBendDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `217835356833806`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendDeterministic`

### `BkTraBendIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendIncremental`
- [ ] `ComponentKind` 等于 `BkTraBendIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `255140752654160`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendIncremental`

### `BkTraBendVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraBendVerified`
- [ ] `ComponentKind` 等于 `BkTraBendVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `3562558330312`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `BendVerified`

### `BkTraWarpCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpCompact`
- [ ] `ComponentKind` 等于 `BkTraWarpCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `106596132804394`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpCompact`

### `BkTraWarpFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpFast`
- [ ] `ComponentKind` 等于 `BkTraWarpFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `272015008096479`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpFast`

### `BkTraWarpPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpPooled`
- [ ] `ComponentKind` 等于 `BkTraWarpPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `249743416624005`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpPooled`

### `BkTraWarpBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpBatched`
- [ ] `ComponentKind` 等于 `BkTraWarpBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `34373881092416`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpBatched`

### `BkTraWarpCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpCached`
- [ ] `ComponentKind` 等于 `BkTraWarpCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `236644147056872`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpCached`

### `BkTraWarpStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpStreamed`
- [ ] `ComponentKind` 等于 `BkTraWarpStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `225052372093414`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpStreamed`

### `BkTraWarpShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpShared`
- [ ] `ComponentKind` 等于 `BkTraWarpShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `53371828869859`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpShared`

### `BkTraWarpDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpDeterministic`
- [ ] `ComponentKind` 等于 `BkTraWarpDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `70951458297833`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpDeterministic`

### `BkTraWarpIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpIncremental`
- [ ] `ComponentKind` 等于 `BkTraWarpIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `151647144396035`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpIncremental`

### `BkTraWarpVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraWarpVerified`
- [ ] `ComponentKind` 等于 `BkTraWarpVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `227543055281268`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `WarpVerified`

### `BkTraFollowCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowCompact`
- [ ] `ComponentKind` 等于 `BkTraFollowCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `189563570040048`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowCompact`

### `BkTraFollowFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowFast`
- [ ] `ComponentKind` 等于 `BkTraFollowFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `61/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Y` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `153637582816069`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 61
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowFast`

### `BkTraFollowPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowPooled`
- [ ] `ComponentKind` 等于 `BkTraFollowPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `103070496838733`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowPooled`

### `BkTraFollowBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowBatched`
- [ ] `ComponentKind` 等于 `BkTraFollowBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `210038084756022`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowBatched`

### `BkTraFollowCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowCached`
- [ ] `ComponentKind` 等于 `BkTraFollowCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `60805345045509`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowCached`

### `BkTraFollowStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowStreamed`
- [ ] `ComponentKind` 等于 `BkTraFollowStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `SnapStep` 的默认值为 `0.25f`，校验范围 0f .. 16f
- [ ] 序列化键 `Z` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `119502130158213`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowStreamed`

### `BkTraFollowShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowShared`
- [ ] `ComponentKind` 等于 `BkTraFollowShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `196525709971882`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowShared`

### `BkTraFollowDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowDeterministic`
- [ ] `ComponentKind` 等于 `BkTraFollowDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Scale` 的默认值为 `1f`，校验范围 0.001f .. 1000f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `0f`，校验范围 -90f .. 90f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `111450535885338`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowDeterministic`

### `BkTraFollowIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowIncremental`
- [ ] `ComponentKind` 等于 `BkTraFollowIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Yaw` 的默认值为 `0f`，校验范围 -360f .. 360f
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `180915811075990`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowIncremental`

### `BkTraFollowVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/TransformBricks*.cs`，类型 `YamaEngine.Bricks.Transform.BkTraFollowVerified`
- [ ] `ComponentKind` 等于 `BkTraFollowVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `115/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `X` 的默认值为 `0f`，校验范围 -10000f .. 10000f
- [ ] 序列化键 `Roll` 的默认值为 `0f`，校验范围 -180f .. 180f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `263955656494279`
- [ ] `docs/brick-kit/budget/Transform.md` 中登记 ticks 为 115
- [ ] `docs/brick-kit/recipes/Transform.md` 中存在场景 `FollowVerified`

