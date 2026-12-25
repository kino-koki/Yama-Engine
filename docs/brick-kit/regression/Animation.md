# 回归核对清单 · Animation

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkAniClipCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipCompact`
- [ ] `ComponentKind` 等于 `BkAniClipCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `135021417845680`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipCompact`

### `BkAniClipFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipFast`
- [ ] `ComponentKind` 等于 `BkAniClipFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `45851256578115`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipFast`

### `BkAniClipPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipPooled`
- [ ] `ComponentKind` 等于 `BkAniClipPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `215671212354988`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipPooled`

### `BkAniClipBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipBatched`
- [ ] `ComponentKind` 等于 `BkAniClipBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `190273230601251`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipBatched`

### `BkAniClipCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipCached`
- [ ] `ComponentKind` 等于 `BkAniClipCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `16648018888978`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipCached`

### `BkAniClipStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipStreamed`
- [ ] `ComponentKind` 等于 `BkAniClipStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `278215718298992`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipStreamed`

### `BkAniClipShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipShared`
- [ ] `ComponentKind` 等于 `BkAniClipShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `130693746250840`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipShared`

### `BkAniClipDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipDeterministic`
- [ ] `ComponentKind` 等于 `BkAniClipDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `127056230764578`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipDeterministic`

### `BkAniClipIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipIncremental`
- [ ] `ComponentKind` 等于 `BkAniClipIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `36256751178205`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipIncremental`

### `BkAniClipVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniClipVerified`
- [ ] `ComponentKind` 等于 `BkAniClipVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `278607403445583`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ClipVerified`

### `BkAniStateCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateCompact`
- [ ] `ComponentKind` 等于 `BkAniStateCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `142700740881702`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateCompact`

### `BkAniStateFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateFast`
- [ ] `ComponentKind` 等于 `BkAniStateFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `279306596274907`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateFast`

### `BkAniStatePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStatePooled`
- [ ] `ComponentKind` 等于 `BkAniStatePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `2323463182712`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StatePooled`

### `BkAniStateBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateBatched`
- [ ] `ComponentKind` 等于 `BkAniStateBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `115946210083376`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateBatched`

### `BkAniStateCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateCached`
- [ ] `ComponentKind` 等于 `BkAniStateCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `205205281479213`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateCached`

### `BkAniStateStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateStreamed`
- [ ] `ComponentKind` 等于 `BkAniStateStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `195577569350691`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateStreamed`

### `BkAniStateShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateShared`
- [ ] `ComponentKind` 等于 `BkAniStateShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `19862135145644`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateShared`

### `BkAniStateDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateDeterministic`
- [ ] `ComponentKind` 等于 `BkAniStateDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `270772502104264`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateDeterministic`

### `BkAniStateIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateIncremental`
- [ ] `ComponentKind` 等于 `BkAniStateIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `95171605193422`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateIncremental`

### `BkAniStateVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniStateVerified`
- [ ] `ComponentKind` 等于 `BkAniStateVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `249219250146690`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `StateVerified`

### `BkAniTransitionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionCompact`
- [ ] `ComponentKind` 等于 `BkAniTransitionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `48324640369502`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionCompact`

### `BkAniTransitionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionFast`
- [ ] `ComponentKind` 等于 `BkAniTransitionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `251896049386028`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionFast`

### `BkAniTransitionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionPooled`
- [ ] `ComponentKind` 等于 `BkAniTransitionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `218376953541973`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionPooled`

### `BkAniTransitionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionBatched`
- [ ] `ComponentKind` 等于 `BkAniTransitionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `169571519020719`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionBatched`

### `BkAniTransitionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionCached`
- [ ] `ComponentKind` 等于 `BkAniTransitionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `30812072492942`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionCached`

### `BkAniTransitionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionStreamed`
- [ ] `ComponentKind` 等于 `BkAniTransitionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `144705326966317`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionStreamed`

### `BkAniTransitionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionShared`
- [ ] `ComponentKind` 等于 `BkAniTransitionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `58506105800948`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionShared`

### `BkAniTransitionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionDeterministic`
- [ ] `ComponentKind` 等于 `BkAniTransitionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `160562615406750`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionDeterministic`

### `BkAniTransitionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionIncremental`
- [ ] `ComponentKind` 等于 `BkAniTransitionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `116161972171782`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionIncremental`

### `BkAniTransitionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTransitionVerified`
- [ ] `ComponentKind` 等于 `BkAniTransitionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `230751571523099`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TransitionVerified`

### `BkAniBlendCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendCompact`
- [ ] `ComponentKind` 等于 `BkAniBlendCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `153098248165637`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendCompact`

### `BkAniBlendFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendFast`
- [ ] `ComponentKind` 等于 `BkAniBlendFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `22162045112140`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendFast`

### `BkAniBlendPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendPooled`
- [ ] `ComponentKind` 等于 `BkAniBlendPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `198589245084327`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendPooled`

### `BkAniBlendBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendBatched`
- [ ] `ComponentKind` 等于 `BkAniBlendBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `247903560197056`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendBatched`

### `BkAniBlendCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendCached`
- [ ] `ComponentKind` 等于 `BkAniBlendCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `109983673637268`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendCached`

### `BkAniBlendStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendStreamed`
- [ ] `ComponentKind` 等于 `BkAniBlendStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `35989912150810`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendStreamed`

### `BkAniBlendShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendShared`
- [ ] `ComponentKind` 等于 `BkAniBlendShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `24945838325432`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendShared`

### `BkAniBlendDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendDeterministic`
- [ ] `ComponentKind` 等于 `BkAniBlendDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `101374209504528`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendDeterministic`

### `BkAniBlendIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendIncremental`
- [ ] `ComponentKind` 等于 `BkAniBlendIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `7604860700557`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendIncremental`

### `BkAniBlendVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBlendVerified`
- [ ] `ComponentKind` 等于 `BkAniBlendVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `189872780449581`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BlendVerified`

### `BkAniLayerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerCompact`
- [ ] `ComponentKind` 等于 `BkAniLayerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `49706796575588`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerCompact`

### `BkAniLayerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerFast`
- [ ] `ComponentKind` 等于 `BkAniLayerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `110497402663563`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerFast`

### `BkAniLayerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerPooled`
- [ ] `ComponentKind` 等于 `BkAniLayerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `195004439397782`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerPooled`

### `BkAniLayerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerBatched`
- [ ] `ComponentKind` 等于 `BkAniLayerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `85112110023501`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerBatched`

### `BkAniLayerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerCached`
- [ ] `ComponentKind` 等于 `BkAniLayerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `271824092079250`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerCached`

### `BkAniLayerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerStreamed`
- [ ] `ComponentKind` 等于 `BkAniLayerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `104631153755715`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerStreamed`

### `BkAniLayerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerShared`
- [ ] `ComponentKind` 等于 `BkAniLayerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `80266193970787`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerShared`

### `BkAniLayerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerDeterministic`
- [ ] `ComponentKind` 等于 `BkAniLayerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `8453492973023`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerDeterministic`

### `BkAniLayerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerIncremental`
- [ ] `ComponentKind` 等于 `BkAniLayerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `195544326042107`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerIncremental`

### `BkAniLayerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniLayerVerified`
- [ ] `ComponentKind` 等于 `BkAniLayerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `73814691588388`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `LayerVerified`

### `BkAniMaskCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskCompact`
- [ ] `ComponentKind` 等于 `BkAniMaskCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `225872110469942`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskCompact`

### `BkAniMaskFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskFast`
- [ ] `ComponentKind` 等于 `BkAniMaskFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `62627969063514`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskFast`

### `BkAniMaskPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskPooled`
- [ ] `ComponentKind` 等于 `BkAniMaskPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `185385996808782`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskPooled`

### `BkAniMaskBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskBatched`
- [ ] `ComponentKind` 等于 `BkAniMaskBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `214749235013020`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskBatched`

### `BkAniMaskCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskCached`
- [ ] `ComponentKind` 等于 `BkAniMaskCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `28694180417708`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskCached`

### `BkAniMaskStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskStreamed`
- [ ] `ComponentKind` 等于 `BkAniMaskStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `221362455073182`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskStreamed`

### `BkAniMaskShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskShared`
- [ ] `ComponentKind` 等于 `BkAniMaskShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `109323455287407`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskShared`

### `BkAniMaskDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskDeterministic`
- [ ] `ComponentKind` 等于 `BkAniMaskDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `122858736549940`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskDeterministic`

### `BkAniMaskIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskIncremental`
- [ ] `ComponentKind` 等于 `BkAniMaskIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `138353915846199`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskIncremental`

### `BkAniMaskVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMaskVerified`
- [ ] `ComponentKind` 等于 `BkAniMaskVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `107668221854499`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MaskVerified`

### `BkAniIkCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkCompact`
- [ ] `ComponentKind` 等于 `BkAniIkCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `136891581350652`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkCompact`

### `BkAniIkFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkFast`
- [ ] `ComponentKind` 等于 `BkAniIkFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `224157382477211`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkFast`

### `BkAniIkPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkPooled`
- [ ] `ComponentKind` 等于 `BkAniIkPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `18386559214830`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkPooled`

### `BkAniIkBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkBatched`
- [ ] `ComponentKind` 等于 `BkAniIkBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `14025561970522`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkBatched`

### `BkAniIkCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkCached`
- [ ] `ComponentKind` 等于 `BkAniIkCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `226227897797024`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkCached`

### `BkAniIkStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkStreamed`
- [ ] `ComponentKind` 等于 `BkAniIkStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `136120280204637`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkStreamed`

### `BkAniIkShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkShared`
- [ ] `ComponentKind` 等于 `BkAniIkShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `20599827056334`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkShared`

### `BkAniIkDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkDeterministic`
- [ ] `ComponentKind` 等于 `BkAniIkDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `44422792686223`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkDeterministic`

### `BkAniIkIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkIncremental`
- [ ] `ComponentKind` 等于 `BkAniIkIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `115266189894578`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkIncremental`

### `BkAniIkVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniIkVerified`
- [ ] `ComponentKind` 等于 `BkAniIkVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `76217934173233`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `IkVerified`

### `BkAniBoneCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneCompact`
- [ ] `ComponentKind` 等于 `BkAniBoneCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `122677960850033`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneCompact`

### `BkAniBoneFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneFast`
- [ ] `ComponentKind` 等于 `BkAniBoneFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `189034647588374`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneFast`

### `BkAniBonePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBonePooled`
- [ ] `ComponentKind` 等于 `BkAniBonePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `88577155596872`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BonePooled`

### `BkAniBoneBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneBatched`
- [ ] `ComponentKind` 等于 `BkAniBoneBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `93451791557867`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneBatched`

### `BkAniBoneCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneCached`
- [ ] `ComponentKind` 等于 `BkAniBoneCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `251558132941878`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneCached`

### `BkAniBoneStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneStreamed`
- [ ] `ComponentKind` 等于 `BkAniBoneStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `35036086166404`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneStreamed`

### `BkAniBoneShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneShared`
- [ ] `ComponentKind` 等于 `BkAniBoneShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `157729759221013`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneShared`

### `BkAniBoneDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneDeterministic`
- [ ] `ComponentKind` 等于 `BkAniBoneDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `24300841195517`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneDeterministic`

### `BkAniBoneIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneIncremental`
- [ ] `ComponentKind` 等于 `BkAniBoneIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `196003230834447`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneIncremental`

### `BkAniBoneVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniBoneVerified`
- [ ] `ComponentKind` 等于 `BkAniBoneVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `264164233902883`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `BoneVerified`

### `BkAniCurveCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveCompact`
- [ ] `ComponentKind` 等于 `BkAniCurveCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `269306126611637`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveCompact`

### `BkAniCurveFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveFast`
- [ ] `ComponentKind` 等于 `BkAniCurveFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `9797885587776`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveFast`

### `BkAniCurvePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurvePooled`
- [ ] `ComponentKind` 等于 `BkAniCurvePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `41429488544860`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurvePooled`

### `BkAniCurveBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveBatched`
- [ ] `ComponentKind` 等于 `BkAniCurveBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `154680622284863`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveBatched`

### `BkAniCurveCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveCached`
- [ ] `ComponentKind` 等于 `BkAniCurveCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `195104827645122`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveCached`

### `BkAniCurveStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveStreamed`
- [ ] `ComponentKind` 等于 `BkAniCurveStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `44333706202484`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveStreamed`

### `BkAniCurveShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveShared`
- [ ] `ComponentKind` 等于 `BkAniCurveShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `261625300707190`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveShared`

### `BkAniCurveDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveDeterministic`
- [ ] `ComponentKind` 等于 `BkAniCurveDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `257426202065673`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveDeterministic`

### `BkAniCurveIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveIncremental`
- [ ] `ComponentKind` 等于 `BkAniCurveIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `131059356347690`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveIncremental`

### `BkAniCurveVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniCurveVerified`
- [ ] `ComponentKind` 等于 `BkAniCurveVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `23986895908964`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `CurveVerified`

### `BkAniEventCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventCompact`
- [ ] `ComponentKind` 等于 `BkAniEventCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `23049932169316`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventCompact`

### `BkAniEventFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventFast`
- [ ] `ComponentKind` 等于 `BkAniEventFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `65412304525953`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventFast`

### `BkAniEventPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventPooled`
- [ ] `ComponentKind` 等于 `BkAniEventPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `25338276504403`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventPooled`

### `BkAniEventBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventBatched`
- [ ] `ComponentKind` 等于 `BkAniEventBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `154144594456103`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventBatched`

### `BkAniEventCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventCached`
- [ ] `ComponentKind` 等于 `BkAniEventCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `94163398032862`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventCached`

### `BkAniEventStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventStreamed`
- [ ] `ComponentKind` 等于 `BkAniEventStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `179811261027030`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventStreamed`

### `BkAniEventShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventShared`
- [ ] `ComponentKind` 等于 `BkAniEventShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `153023459745698`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventShared`

### `BkAniEventDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventDeterministic`
- [ ] `ComponentKind` 等于 `BkAniEventDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `61621502110443`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventDeterministic`

### `BkAniEventIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventIncremental`
- [ ] `ComponentKind` 等于 `BkAniEventIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `75411978403149`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventIncremental`

### `BkAniEventVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniEventVerified`
- [ ] `ComponentKind` 等于 `BkAniEventVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `204012139837692`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `EventVerified`

### `BkAniRetargetCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetCompact`
- [ ] `ComponentKind` 等于 `BkAniRetargetCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `115993708684407`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetCompact`

### `BkAniRetargetFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetFast`
- [ ] `ComponentKind` 等于 `BkAniRetargetFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `43377141740135`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetFast`

### `BkAniRetargetPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetPooled`
- [ ] `ComponentKind` 等于 `BkAniRetargetPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `141568901202697`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetPooled`

### `BkAniRetargetBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetBatched`
- [ ] `ComponentKind` 等于 `BkAniRetargetBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `226300430047697`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetBatched`

### `BkAniRetargetCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetCached`
- [ ] `ComponentKind` 等于 `BkAniRetargetCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `11431077495466`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetCached`

### `BkAniRetargetStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetStreamed`
- [ ] `ComponentKind` 等于 `BkAniRetargetStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `267648718482878`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetStreamed`

### `BkAniRetargetShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetShared`
- [ ] `ComponentKind` 等于 `BkAniRetargetShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `124390138723933`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetShared`

### `BkAniRetargetDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetDeterministic`
- [ ] `ComponentKind` 等于 `BkAniRetargetDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `74043372723263`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetDeterministic`

### `BkAniRetargetIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetIncremental`
- [ ] `ComponentKind` 等于 `BkAniRetargetIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `57590487559896`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetIncremental`

### `BkAniRetargetVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRetargetVerified`
- [ ] `ComponentKind` 等于 `BkAniRetargetVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `90823595060443`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RetargetVerified`

### `BkAniPoseCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseCompact`
- [ ] `ComponentKind` 等于 `BkAniPoseCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `199239738724573`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseCompact`

### `BkAniPoseFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseFast`
- [ ] `ComponentKind` 等于 `BkAniPoseFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `177822188848770`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseFast`

### `BkAniPosePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPosePooled`
- [ ] `ComponentKind` 等于 `BkAniPosePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `25110877617218`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PosePooled`

### `BkAniPoseBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseBatched`
- [ ] `ComponentKind` 等于 `BkAniPoseBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `90827467521158`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseBatched`

### `BkAniPoseCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseCached`
- [ ] `ComponentKind` 等于 `BkAniPoseCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `112344136092293`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseCached`

### `BkAniPoseStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseStreamed`
- [ ] `ComponentKind` 等于 `BkAniPoseStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `60769958466164`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseStreamed`

### `BkAniPoseShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseShared`
- [ ] `ComponentKind` 等于 `BkAniPoseShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `138502163146324`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseShared`

### `BkAniPoseDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseDeterministic`
- [ ] `ComponentKind` 等于 `BkAniPoseDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `226832547932853`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseDeterministic`

### `BkAniPoseIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseIncremental`
- [ ] `ComponentKind` 等于 `BkAniPoseIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `3259421506330`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseIncremental`

### `BkAniPoseVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniPoseVerified`
- [ ] `ComponentKind` 等于 `BkAniPoseVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `33508918844215`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `PoseVerified`

### `BkAniRootMotionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionCompact`
- [ ] `ComponentKind` 等于 `BkAniRootMotionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `201206639080159`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionCompact`

### `BkAniRootMotionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionFast`
- [ ] `ComponentKind` 等于 `BkAniRootMotionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `63650423062989`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionFast`

### `BkAniRootMotionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionPooled`
- [ ] `ComponentKind` 等于 `BkAniRootMotionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `104466019780879`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionPooled`

### `BkAniRootMotionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionBatched`
- [ ] `ComponentKind` 等于 `BkAniRootMotionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `162134318917477`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionBatched`

### `BkAniRootMotionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionCached`
- [ ] `ComponentKind` 等于 `BkAniRootMotionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `143520879057357`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionCached`

### `BkAniRootMotionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionStreamed`
- [ ] `ComponentKind` 等于 `BkAniRootMotionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `170573912295438`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionStreamed`

### `BkAniRootMotionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionShared`
- [ ] `ComponentKind` 等于 `BkAniRootMotionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `154831535626785`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionShared`

### `BkAniRootMotionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic`
- [ ] `ComponentKind` 等于 `BkAniRootMotionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `223965130272942`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionDeterministic`

### `BkAniRootMotionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionIncremental`
- [ ] `ComponentKind` 等于 `BkAniRootMotionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `101740070254258`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionIncremental`

### `BkAniRootMotionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRootMotionVerified`
- [ ] `ComponentKind` 等于 `BkAniRootMotionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `8017111463558`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RootMotionVerified`

### `BkAniSyncCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncCompact`
- [ ] `ComponentKind` 等于 `BkAniSyncCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `111250576636611`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncCompact`

### `BkAniSyncFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncFast`
- [ ] `ComponentKind` 等于 `BkAniSyncFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `172280152033652`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncFast`

### `BkAniSyncPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncPooled`
- [ ] `ComponentKind` 等于 `BkAniSyncPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `131749026726813`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncPooled`

### `BkAniSyncBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncBatched`
- [ ] `ComponentKind` 等于 `BkAniSyncBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `217938001056254`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncBatched`

### `BkAniSyncCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncCached`
- [ ] `ComponentKind` 等于 `BkAniSyncCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `200248879355376`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncCached`

### `BkAniSyncStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncStreamed`
- [ ] `ComponentKind` 等于 `BkAniSyncStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `191787368057108`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncStreamed`

### `BkAniSyncShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncShared`
- [ ] `ComponentKind` 等于 `BkAniSyncShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `242889558811344`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncShared`

### `BkAniSyncDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncDeterministic`
- [ ] `ComponentKind` 等于 `BkAniSyncDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `34645218536377`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncDeterministic`

### `BkAniSyncIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncIncremental`
- [ ] `ComponentKind` 等于 `BkAniSyncIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `214001839713949`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncIncremental`

### `BkAniSyncVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniSyncVerified`
- [ ] `ComponentKind` 等于 `BkAniSyncVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `40304021529362`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `SyncVerified`

### `BkAniTimelineCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineCompact`
- [ ] `ComponentKind` 等于 `BkAniTimelineCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `14844429124775`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineCompact`

### `BkAniTimelineFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineFast`
- [ ] `ComponentKind` 等于 `BkAniTimelineFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `42083218230919`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineFast`

### `BkAniTimelinePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelinePooled`
- [ ] `ComponentKind` 等于 `BkAniTimelinePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `173015890055307`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelinePooled`

### `BkAniTimelineBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineBatched`
- [ ] `ComponentKind` 等于 `BkAniTimelineBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `78217569249976`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineBatched`

### `BkAniTimelineCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineCached`
- [ ] `ComponentKind` 等于 `BkAniTimelineCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `164551457338213`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineCached`

### `BkAniTimelineStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineStreamed`
- [ ] `ComponentKind` 等于 `BkAniTimelineStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `178326522716443`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineStreamed`

### `BkAniTimelineShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineShared`
- [ ] `ComponentKind` 等于 `BkAniTimelineShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `116855583271745`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineShared`

### `BkAniTimelineDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineDeterministic`
- [ ] `ComponentKind` 等于 `BkAniTimelineDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `271425268540688`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineDeterministic`

### `BkAniTimelineIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineIncremental`
- [ ] `ComponentKind` 等于 `BkAniTimelineIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `154230557860919`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineIncremental`

### `BkAniTimelineVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniTimelineVerified`
- [ ] `ComponentKind` 等于 `BkAniTimelineVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `233595895445174`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `TimelineVerified`

### `BkAniParameterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterCompact`
- [ ] `ComponentKind` 等于 `BkAniParameterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `181132918574125`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterCompact`

### `BkAniParameterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterFast`
- [ ] `ComponentKind` 等于 `BkAniParameterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `145606715635643`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterFast`

### `BkAniParameterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterPooled`
- [ ] `ComponentKind` 等于 `BkAniParameterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `251589006546743`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterPooled`

### `BkAniParameterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterBatched`
- [ ] `ComponentKind` 等于 `BkAniParameterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `106929191525242`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterBatched`

### `BkAniParameterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterCached`
- [ ] `ComponentKind` 等于 `BkAniParameterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `150446272330563`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterCached`

### `BkAniParameterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterStreamed`
- [ ] `ComponentKind` 等于 `BkAniParameterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `153599068622124`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterStreamed`

### `BkAniParameterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterShared`
- [ ] `ComponentKind` 等于 `BkAniParameterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `265416019579612`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterShared`

### `BkAniParameterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterDeterministic`
- [ ] `ComponentKind` 等于 `BkAniParameterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `256626302526868`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterDeterministic`

### `BkAniParameterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterIncremental`
- [ ] `ComponentKind` 等于 `BkAniParameterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `141509301245605`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterIncremental`

### `BkAniParameterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniParameterVerified`
- [ ] `ComponentKind` 等于 `BkAniParameterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `135620770799518`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `ParameterVerified`

### `BkAniWeightCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightCompact`
- [ ] `ComponentKind` 等于 `BkAniWeightCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `213415693007713`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightCompact`

### `BkAniWeightFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightFast`
- [ ] `ComponentKind` 等于 `BkAniWeightFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `115531457087337`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightFast`

### `BkAniWeightPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightPooled`
- [ ] `ComponentKind` 等于 `BkAniWeightPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `268877888080966`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightPooled`

### `BkAniWeightBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightBatched`
- [ ] `ComponentKind` 等于 `BkAniWeightBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `129623445788421`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightBatched`

### `BkAniWeightCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightCached`
- [ ] `ComponentKind` 等于 `BkAniWeightCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `200816117351061`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightCached`

### `BkAniWeightStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightStreamed`
- [ ] `ComponentKind` 等于 `BkAniWeightStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `26293965502608`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightStreamed`

### `BkAniWeightShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightShared`
- [ ] `ComponentKind` 等于 `BkAniWeightShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `17952688132221`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightShared`

### `BkAniWeightDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightDeterministic`
- [ ] `ComponentKind` 等于 `BkAniWeightDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `85403330531091`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightDeterministic`

### `BkAniWeightIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightIncremental`
- [ ] `ComponentKind` 等于 `BkAniWeightIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `238158203927296`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightIncremental`

### `BkAniWeightVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniWeightVerified`
- [ ] `ComponentKind` 等于 `BkAniWeightVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `118535986510637`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `WeightVerified`

### `BkAniFadeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeCompact`
- [ ] `ComponentKind` 等于 `BkAniFadeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `278921415263927`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeCompact`

### `BkAniFadeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeFast`
- [ ] `ComponentKind` 等于 `BkAniFadeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `277676395667006`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeFast`

### `BkAniFadePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadePooled`
- [ ] `ComponentKind` 等于 `BkAniFadePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `142177600346479`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadePooled`

### `BkAniFadeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeBatched`
- [ ] `ComponentKind` 等于 `BkAniFadeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `146636065997217`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeBatched`

### `BkAniFadeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeCached`
- [ ] `ComponentKind` 等于 `BkAniFadeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `110959736815549`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeCached`

### `BkAniFadeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeStreamed`
- [ ] `ComponentKind` 等于 `BkAniFadeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `212086758171050`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeStreamed`

### `BkAniFadeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeShared`
- [ ] `ComponentKind` 等于 `BkAniFadeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `131455921028414`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeShared`

### `BkAniFadeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeDeterministic`
- [ ] `ComponentKind` 等于 `BkAniFadeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `172248157194529`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeDeterministic`

### `BkAniFadeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeIncremental`
- [ ] `ComponentKind` 等于 `BkAniFadeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `40262002151839`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeIncremental`

### `BkAniFadeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniFadeVerified`
- [ ] `ComponentKind` 等于 `BkAniFadeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `108583666066604`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `FadeVerified`

### `BkAniMirrorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorCompact`
- [ ] `ComponentKind` 等于 `BkAniMirrorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `140837927844423`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorCompact`

### `BkAniMirrorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorFast`
- [ ] `ComponentKind` 等于 `BkAniMirrorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `79963079466547`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorFast`

### `BkAniMirrorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorPooled`
- [ ] `ComponentKind` 等于 `BkAniMirrorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `158350189642481`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorPooled`

### `BkAniMirrorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorBatched`
- [ ] `ComponentKind` 等于 `BkAniMirrorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `63535863802318`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorBatched`

### `BkAniMirrorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorCached`
- [ ] `ComponentKind` 等于 `BkAniMirrorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `53071722647202`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorCached`

### `BkAniMirrorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorStreamed`
- [ ] `ComponentKind` 等于 `BkAniMirrorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `149448950704858`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorStreamed`

### `BkAniMirrorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorShared`
- [ ] `ComponentKind` 等于 `BkAniMirrorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `183660236996759`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorShared`

### `BkAniMirrorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorDeterministic`
- [ ] `ComponentKind` 等于 `BkAniMirrorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `45480596059603`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorDeterministic`

### `BkAniMirrorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorIncremental`
- [ ] `ComponentKind` 等于 `BkAniMirrorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `85753383181365`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorIncremental`

### `BkAniMirrorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniMirrorVerified`
- [ ] `ComponentKind` 等于 `BkAniMirrorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `276583959155610`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `MirrorVerified`

### `BkAniRigCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigCompact`
- [ ] `ComponentKind` 等于 `BkAniRigCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `47441706145509`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigCompact`

### `BkAniRigFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigFast`
- [ ] `ComponentKind` 等于 `BkAniRigFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `124393102711241`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigFast`

### `BkAniRigPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigPooled`
- [ ] `ComponentKind` 等于 `BkAniRigPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 5 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Frame` 的默认值为 `0`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `118231973690503`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigPooled`

### `BkAniRigBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigBatched`
- [ ] `ComponentKind` 等于 `BkAniRigBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `166422638705874`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigBatched`

### `BkAniRigCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigCached`
- [ ] `ComponentKind` 等于 `BkAniRigCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `153504602833168`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigCached`

### `BkAniRigStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigStreamed`
- [ ] `ComponentKind` 等于 `BkAniRigStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `109/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Layer` 的默认值为 `0`，校验范围 0 .. 64
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `83503466690495`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 109
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigStreamed`

### `BkAniRigShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigShared`
- [ ] `ComponentKind` 等于 `BkAniRigShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `55/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `206219628057640`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 55
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigShared`

### `BkAniRigDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigDeterministic`
- [ ] `ComponentKind` 等于 `BkAniRigDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Blend` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `27149834282727`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigDeterministic`

### `BkAniRigIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigIncremental`
- [ ] `ComponentKind` 等于 `BkAniRigIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Speed` 的默认值为 `1f`，校验范围 0f .. 16f
- [ ] 序列化键 `Influence` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `144688426845104`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigIncremental`

### `BkAniRigVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AnimationBricks*.cs`，类型 `YamaEngine.Bricks.Animation.BkAniRigVerified`
- [ ] `ComponentKind` 等于 `BkAniRigVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `124/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Duration` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `55108482954940`
- [ ] `docs/brick-kit/budget/Animation.md` 中登记 ticks 为 124
- [ ] `docs/brick-kit/recipes/Animation.md` 中存在场景 `RigVerified`

