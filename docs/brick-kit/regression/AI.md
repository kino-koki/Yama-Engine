# 回归核对清单 · AI

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkAIxBehaviorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorCompact`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `187424765335397`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorCompact`

### `BkAIxBehaviorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorFast`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `86843826482419`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorFast`

### `BkAIxBehaviorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorPooled`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `104671544760956`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorPooled`

### `BkAIxBehaviorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorBatched`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `129001781722056`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorBatched`

### `BkAIxBehaviorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorCached`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `103762394444758`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorCached`

### `BkAIxBehaviorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorStreamed`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `130504678820240`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorStreamed`

### `BkAIxBehaviorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorShared`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `235806836481969`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorShared`

### `BkAIxBehaviorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `270744274601372`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorDeterministic`

### `BkAIxBehaviorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorIncremental`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `25911939723917`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorIncremental`

### `BkAIxBehaviorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBehaviorVerified`
- [ ] `ComponentKind` 等于 `BkAIxBehaviorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `99053121572192`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BehaviorVerified`

### `BkAIxNavigatorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorCompact`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `245488963779198`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorCompact`

### `BkAIxNavigatorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorFast`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `132883942183806`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorFast`

### `BkAIxNavigatorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorPooled`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `164596872873458`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorPooled`

### `BkAIxNavigatorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorBatched`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `122305919256839`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorBatched`

### `BkAIxNavigatorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorCached`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `225684613234761`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorCached`

### `BkAIxNavigatorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorStreamed`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `12033646964797`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorStreamed`

### `BkAIxNavigatorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorShared`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `259816908250856`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorShared`

### `BkAIxNavigatorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `51403406053947`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorDeterministic`

### `BkAIxNavigatorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorIncremental`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `154697096933720`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorIncremental`

### `BkAIxNavigatorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxNavigatorVerified`
- [ ] `ComponentKind` 等于 `BkAIxNavigatorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `167131551346238`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `NavigatorVerified`

### `BkAIxPerceptionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionCompact`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `144890598128987`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionCompact`

### `BkAIxPerceptionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionFast`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `64263372290568`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionFast`

### `BkAIxPerceptionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionPooled`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `70246110930082`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionPooled`

### `BkAIxPerceptionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionBatched`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `262555225228419`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionBatched`

### `BkAIxPerceptionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionCached`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `47903726890927`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionCached`

### `BkAIxPerceptionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionStreamed`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `248132605287034`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionStreamed`

### `BkAIxPerceptionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionShared`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `236139755541184`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionShared`

### `BkAIxPerceptionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `11747890948461`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionDeterministic`

### `BkAIxPerceptionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionIncremental`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `59886454945387`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionIncremental`

### `BkAIxPerceptionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPerceptionVerified`
- [ ] `ComponentKind` 等于 `BkAIxPerceptionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `112815718785042`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PerceptionVerified`

### `BkAIxMemoryCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryCompact`
- [ ] `ComponentKind` 等于 `BkAIxMemoryCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `279895677118388`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryCompact`

### `BkAIxMemoryFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryFast`
- [ ] `ComponentKind` 等于 `BkAIxMemoryFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `251140275781063`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryFast`

### `BkAIxMemoryPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryPooled`
- [ ] `ComponentKind` 等于 `BkAIxMemoryPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `92190578919979`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryPooled`

### `BkAIxMemoryBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryBatched`
- [ ] `ComponentKind` 等于 `BkAIxMemoryBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `214343203031502`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryBatched`

### `BkAIxMemoryCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryCached`
- [ ] `ComponentKind` 等于 `BkAIxMemoryCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `10417378478930`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryCached`

### `BkAIxMemoryStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryStreamed`
- [ ] `ComponentKind` 等于 `BkAIxMemoryStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `91354268909612`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryStreamed`

### `BkAIxMemoryShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryShared`
- [ ] `ComponentKind` 等于 `BkAIxMemoryShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `234507792820258`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryShared`

### `BkAIxMemoryDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxMemoryDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `170902664106373`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryDeterministic`

### `BkAIxMemoryIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryIncremental`
- [ ] `ComponentKind` 等于 `BkAIxMemoryIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `21083828466674`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryIncremental`

### `BkAIxMemoryVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxMemoryVerified`
- [ ] `ComponentKind` 等于 `BkAIxMemoryVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `50495384436344`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `MemoryVerified`

### `BkAIxGoalCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalCompact`
- [ ] `ComponentKind` 等于 `BkAIxGoalCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `23321070690119`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalCompact`

### `BkAIxGoalFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalFast`
- [ ] `ComponentKind` 等于 `BkAIxGoalFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `246397379351436`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalFast`

### `BkAIxGoalPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalPooled`
- [ ] `ComponentKind` 等于 `BkAIxGoalPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `260842711629075`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalPooled`

### `BkAIxGoalBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalBatched`
- [ ] `ComponentKind` 等于 `BkAIxGoalBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `252377848076222`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalBatched`

### `BkAIxGoalCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalCached`
- [ ] `ComponentKind` 等于 `BkAIxGoalCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `10445989540846`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalCached`

### `BkAIxGoalStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalStreamed`
- [ ] `ComponentKind` 等于 `BkAIxGoalStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `9772616868485`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalStreamed`

### `BkAIxGoalShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalShared`
- [ ] `ComponentKind` 等于 `BkAIxGoalShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `185632220051963`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalShared`

### `BkAIxGoalDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxGoalDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `98513809699410`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalDeterministic`

### `BkAIxGoalIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalIncremental`
- [ ] `ComponentKind` 等于 `BkAIxGoalIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `263031316824212`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalIncremental`

### `BkAIxGoalVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxGoalVerified`
- [ ] `ComponentKind` 等于 `BkAIxGoalVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `257299746890347`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `GoalVerified`

### `BkAIxPlannerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerCompact`
- [ ] `ComponentKind` 等于 `BkAIxPlannerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `58121111140080`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerCompact`

### `BkAIxPlannerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerFast`
- [ ] `ComponentKind` 等于 `BkAIxPlannerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `169652259247200`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerFast`

### `BkAIxPlannerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerPooled`
- [ ] `ComponentKind` 等于 `BkAIxPlannerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `140452917525436`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerPooled`

### `BkAIxPlannerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerBatched`
- [ ] `ComponentKind` 等于 `BkAIxPlannerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `205177069759920`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerBatched`

### `BkAIxPlannerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerCached`
- [ ] `ComponentKind` 等于 `BkAIxPlannerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `176845336859205`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerCached`

### `BkAIxPlannerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerStreamed`
- [ ] `ComponentKind` 等于 `BkAIxPlannerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `177537312029399`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerStreamed`

### `BkAIxPlannerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerShared`
- [ ] `ComponentKind` 等于 `BkAIxPlannerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `121227796764720`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerShared`

### `BkAIxPlannerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxPlannerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `207520428176790`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerDeterministic`

### `BkAIxPlannerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerIncremental`
- [ ] `ComponentKind` 等于 `BkAIxPlannerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `258550494868710`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerIncremental`

### `BkAIxPlannerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPlannerVerified`
- [ ] `ComponentKind` 等于 `BkAIxPlannerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `57716512401068`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PlannerVerified`

### `BkAIxBlackboardCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardCompact`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `116721746576909`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardCompact`

### `BkAIxBlackboardFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardFast`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `99362921853385`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardFast`

### `BkAIxBlackboardPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardPooled`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `97059942657441`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardPooled`

### `BkAIxBlackboardBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardBatched`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `267957635954701`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardBatched`

### `BkAIxBlackboardCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardCached`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `193248637529716`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardCached`

### `BkAIxBlackboardStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardStreamed`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `251706602079979`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardStreamed`

### `BkAIxBlackboardShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardShared`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `99622411936292`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardShared`

### `BkAIxBlackboardDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `182398019850178`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardDeterministic`

### `BkAIxBlackboardIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardIncremental`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `94404504265733`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardIncremental`

### `BkAIxBlackboardVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxBlackboardVerified`
- [ ] `ComponentKind` 等于 `BkAIxBlackboardVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `28505996057212`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `BlackboardVerified`

### `BkAIxSelectorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorCompact`
- [ ] `ComponentKind` 等于 `BkAIxSelectorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `90861689385482`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorCompact`

### `BkAIxSelectorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorFast`
- [ ] `ComponentKind` 等于 `BkAIxSelectorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `113173617986903`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorFast`

### `BkAIxSelectorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorPooled`
- [ ] `ComponentKind` 等于 `BkAIxSelectorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `54351807644705`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorPooled`

### `BkAIxSelectorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorBatched`
- [ ] `ComponentKind` 等于 `BkAIxSelectorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `146022779313679`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorBatched`

### `BkAIxSelectorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorCached`
- [ ] `ComponentKind` 等于 `BkAIxSelectorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `240464227316691`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorCached`

### `BkAIxSelectorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorStreamed`
- [ ] `ComponentKind` 等于 `BkAIxSelectorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `138432220177856`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorStreamed`

### `BkAIxSelectorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorShared`
- [ ] `ComponentKind` 等于 `BkAIxSelectorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `271209891722687`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorShared`

### `BkAIxSelectorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxSelectorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `266023128941242`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorDeterministic`

### `BkAIxSelectorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorIncremental`
- [ ] `ComponentKind` 等于 `BkAIxSelectorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `37897470955514`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorIncremental`

### `BkAIxSelectorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSelectorVerified`
- [ ] `ComponentKind` 等于 `BkAIxSelectorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `23147036704023`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SelectorVerified`

### `BkAIxSequenceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceCompact`
- [ ] `ComponentKind` 等于 `BkAIxSequenceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `127876157720280`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceCompact`

### `BkAIxSequenceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceFast`
- [ ] `ComponentKind` 等于 `BkAIxSequenceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `276243867611814`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceFast`

### `BkAIxSequencePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequencePooled`
- [ ] `ComponentKind` 等于 `BkAIxSequencePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `276583363427269`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequencePooled`

### `BkAIxSequenceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceBatched`
- [ ] `ComponentKind` 等于 `BkAIxSequenceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `234201224263204`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceBatched`

### `BkAIxSequenceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceCached`
- [ ] `ComponentKind` 等于 `BkAIxSequenceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `219208526713712`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceCached`

### `BkAIxSequenceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceStreamed`
- [ ] `ComponentKind` 等于 `BkAIxSequenceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `246191289247887`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceStreamed`

### `BkAIxSequenceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceShared`
- [ ] `ComponentKind` 等于 `BkAIxSequenceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `248964418787003`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceShared`

### `BkAIxSequenceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxSequenceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `207206444853918`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceDeterministic`

### `BkAIxSequenceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceIncremental`
- [ ] `ComponentKind` 等于 `BkAIxSequenceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `6549817685319`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceIncremental`

### `BkAIxSequenceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSequenceVerified`
- [ ] `ComponentKind` 等于 `BkAIxSequenceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `92706614021409`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SequenceVerified`

### `BkAIxDecisionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionCompact`
- [ ] `ComponentKind` 等于 `BkAIxDecisionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `104770016646825`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionCompact`

### `BkAIxDecisionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionFast`
- [ ] `ComponentKind` 等于 `BkAIxDecisionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `14196319135987`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionFast`

### `BkAIxDecisionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionPooled`
- [ ] `ComponentKind` 等于 `BkAIxDecisionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `219547274272240`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionPooled`

### `BkAIxDecisionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionBatched`
- [ ] `ComponentKind` 等于 `BkAIxDecisionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `77339502172208`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionBatched`

### `BkAIxDecisionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionCached`
- [ ] `ComponentKind` 等于 `BkAIxDecisionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `923802424087`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionCached`

### `BkAIxDecisionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionStreamed`
- [ ] `ComponentKind` 等于 `BkAIxDecisionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `275687665555323`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionStreamed`

### `BkAIxDecisionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionShared`
- [ ] `ComponentKind` 等于 `BkAIxDecisionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `261165301264038`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionShared`

### `BkAIxDecisionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxDecisionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `273683679613461`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionDeterministic`

### `BkAIxDecisionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionIncremental`
- [ ] `ComponentKind` 等于 `BkAIxDecisionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `162600414586390`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionIncremental`

### `BkAIxDecisionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDecisionVerified`
- [ ] `ComponentKind` 等于 `BkAIxDecisionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `61000917641062`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DecisionVerified`

### `BkAIxPatrolCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolCompact`
- [ ] `ComponentKind` 等于 `BkAIxPatrolCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `238666610457493`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolCompact`

### `BkAIxPatrolFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolFast`
- [ ] `ComponentKind` 等于 `BkAIxPatrolFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `175831206756497`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolFast`

### `BkAIxPatrolPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolPooled`
- [ ] `ComponentKind` 等于 `BkAIxPatrolPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `42020163834498`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolPooled`

### `BkAIxPatrolBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolBatched`
- [ ] `ComponentKind` 等于 `BkAIxPatrolBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `109703641486987`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolBatched`

### `BkAIxPatrolCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolCached`
- [ ] `ComponentKind` 等于 `BkAIxPatrolCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `267227463206613`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolCached`

### `BkAIxPatrolStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolStreamed`
- [ ] `ComponentKind` 等于 `BkAIxPatrolStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `152924782565629`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolStreamed`

### `BkAIxPatrolShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolShared`
- [ ] `ComponentKind` 等于 `BkAIxPatrolShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `228643161299056`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolShared`

### `BkAIxPatrolDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxPatrolDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `110429955019997`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolDeterministic`

### `BkAIxPatrolIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolIncremental`
- [ ] `ComponentKind` 等于 `BkAIxPatrolIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `20540086012655`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolIncremental`

### `BkAIxPatrolVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxPatrolVerified`
- [ ] `ComponentKind` 等于 `BkAIxPatrolVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `46482373060320`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `PatrolVerified`

### `BkAIxSquadCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadCompact`
- [ ] `ComponentKind` 等于 `BkAIxSquadCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `135422487284238`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadCompact`

### `BkAIxSquadFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadFast`
- [ ] `ComponentKind` 等于 `BkAIxSquadFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `215249674010288`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadFast`

### `BkAIxSquadPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadPooled`
- [ ] `ComponentKind` 等于 `BkAIxSquadPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `58607770531848`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadPooled`

### `BkAIxSquadBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadBatched`
- [ ] `ComponentKind` 等于 `BkAIxSquadBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `67012189875608`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadBatched`

### `BkAIxSquadCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadCached`
- [ ] `ComponentKind` 等于 `BkAIxSquadCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `198669644576417`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadCached`

### `BkAIxSquadStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadStreamed`
- [ ] `ComponentKind` 等于 `BkAIxSquadStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `266075543027309`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadStreamed`

### `BkAIxSquadShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadShared`
- [ ] `ComponentKind` 等于 `BkAIxSquadShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `108564685991111`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadShared`

### `BkAIxSquadDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxSquadDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `25007010426450`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadDeterministic`

### `BkAIxSquadIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadIncremental`
- [ ] `ComponentKind` 等于 `BkAIxSquadIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `248802532451059`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadIncremental`

### `BkAIxSquadVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSquadVerified`
- [ ] `ComponentKind` 等于 `BkAIxSquadVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `25442829572652`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SquadVerified`

### `BkAIxThreatCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatCompact`
- [ ] `ComponentKind` 等于 `BkAIxThreatCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `17436584827571`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatCompact`

### `BkAIxThreatFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatFast`
- [ ] `ComponentKind` 等于 `BkAIxThreatFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `74250666663954`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatFast`

### `BkAIxThreatPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatPooled`
- [ ] `ComponentKind` 等于 `BkAIxThreatPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `191367974043193`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatPooled`

### `BkAIxThreatBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatBatched`
- [ ] `ComponentKind` 等于 `BkAIxThreatBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `274668464004006`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatBatched`

### `BkAIxThreatCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatCached`
- [ ] `ComponentKind` 等于 `BkAIxThreatCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `45425758041468`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatCached`

### `BkAIxThreatStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatStreamed`
- [ ] `ComponentKind` 等于 `BkAIxThreatStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `5871518430326`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatStreamed`

### `BkAIxThreatShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatShared`
- [ ] `ComponentKind` 等于 `BkAIxThreatShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `259553897723994`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatShared`

### `BkAIxThreatDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxThreatDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `281462706350826`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatDeterministic`

### `BkAIxThreatIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatIncremental`
- [ ] `ComponentKind` 等于 `BkAIxThreatIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `195232354009782`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatIncremental`

### `BkAIxThreatVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxThreatVerified`
- [ ] `ComponentKind` 等于 `BkAIxThreatVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `222794718914983`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ThreatVerified`

### `BkAIxUtilityCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityCompact`
- [ ] `ComponentKind` 等于 `BkAIxUtilityCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `172031223440662`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityCompact`

### `BkAIxUtilityFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityFast`
- [ ] `ComponentKind` 等于 `BkAIxUtilityFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `87862272850632`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityFast`

### `BkAIxUtilityPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityPooled`
- [ ] `ComponentKind` 等于 `BkAIxUtilityPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `72655228334552`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityPooled`

### `BkAIxUtilityBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityBatched`
- [ ] `ComponentKind` 等于 `BkAIxUtilityBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `178065889390306`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityBatched`

### `BkAIxUtilityCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityCached`
- [ ] `ComponentKind` 等于 `BkAIxUtilityCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `5867228862529`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityCached`

### `BkAIxUtilityStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityStreamed`
- [ ] `ComponentKind` 等于 `BkAIxUtilityStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `100041236200777`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityStreamed`

### `BkAIxUtilityShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityShared`
- [ ] `ComponentKind` 等于 `BkAIxUtilityShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `177338212811582`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityShared`

### `BkAIxUtilityDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxUtilityDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `44669450007962`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityDeterministic`

### `BkAIxUtilityIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityIncremental`
- [ ] `ComponentKind` 等于 `BkAIxUtilityIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `22311746764698`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityIncremental`

### `BkAIxUtilityVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxUtilityVerified`
- [ ] `ComponentKind` 等于 `BkAIxUtilityVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `122128984072252`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `UtilityVerified`

### `BkAIxLearningCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningCompact`
- [ ] `ComponentKind` 等于 `BkAIxLearningCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `72655018373786`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningCompact`

### `BkAIxLearningFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningFast`
- [ ] `ComponentKind` 等于 `BkAIxLearningFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `249419582416294`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningFast`

### `BkAIxLearningPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningPooled`
- [ ] `ComponentKind` 等于 `BkAIxLearningPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `66639835810586`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningPooled`

### `BkAIxLearningBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningBatched`
- [ ] `ComponentKind` 等于 `BkAIxLearningBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `164974720399543`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningBatched`

### `BkAIxLearningCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningCached`
- [ ] `ComponentKind` 等于 `BkAIxLearningCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `221126320784325`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningCached`

### `BkAIxLearningStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningStreamed`
- [ ] `ComponentKind` 等于 `BkAIxLearningStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `213900746371259`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningStreamed`

### `BkAIxLearningShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningShared`
- [ ] `ComponentKind` 等于 `BkAIxLearningShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `86589981621282`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningShared`

### `BkAIxLearningDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxLearningDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `244771403249391`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningDeterministic`

### `BkAIxLearningIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningIncremental`
- [ ] `ComponentKind` 等于 `BkAIxLearningIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `126565234420611`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningIncremental`

### `BkAIxLearningVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxLearningVerified`
- [ ] `ComponentKind` 等于 `BkAIxLearningVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `257095648318097`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `LearningVerified`

### `BkAIxDialogueCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueCompact`
- [ ] `ComponentKind` 等于 `BkAIxDialogueCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `27474479600545`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueCompact`

### `BkAIxDialogueFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueFast`
- [ ] `ComponentKind` 等于 `BkAIxDialogueFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `110973563311582`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueFast`

### `BkAIxDialoguePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialoguePooled`
- [ ] `ComponentKind` 等于 `BkAIxDialoguePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `78999359683106`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialoguePooled`

### `BkAIxDialogueBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueBatched`
- [ ] `ComponentKind` 等于 `BkAIxDialogueBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `153641429980979`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueBatched`

### `BkAIxDialogueCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueCached`
- [ ] `ComponentKind` 等于 `BkAIxDialogueCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `139567307009763`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueCached`

### `BkAIxDialogueStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueStreamed`
- [ ] `ComponentKind` 等于 `BkAIxDialogueStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `83506577619958`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueStreamed`

### `BkAIxDialogueShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueShared`
- [ ] `ComponentKind` 等于 `BkAIxDialogueShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `195195247800303`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueShared`

### `BkAIxDialogueDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxDialogueDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `93873897544152`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueDeterministic`

### `BkAIxDialogueIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueIncremental`
- [ ] `ComponentKind` 等于 `BkAIxDialogueIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `196821629674269`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueIncremental`

### `BkAIxDialogueVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxDialogueVerified`
- [ ] `ComponentKind` 等于 `BkAIxDialogueVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `17586638235078`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `DialogueVerified`

### `BkAIxScheduleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleCompact`
- [ ] `ComponentKind` 等于 `BkAIxScheduleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `102613048352652`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleCompact`

### `BkAIxScheduleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleFast`
- [ ] `ComponentKind` 等于 `BkAIxScheduleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `154414831791230`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleFast`

### `BkAIxSchedulePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxSchedulePooled`
- [ ] `ComponentKind` 等于 `BkAIxSchedulePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `130615413346571`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `SchedulePooled`

### `BkAIxScheduleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleBatched`
- [ ] `ComponentKind` 等于 `BkAIxScheduleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `238582879059626`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleBatched`

### `BkAIxScheduleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleCached`
- [ ] `ComponentKind` 等于 `BkAIxScheduleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `216543028678573`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleCached`

### `BkAIxScheduleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleStreamed`
- [ ] `ComponentKind` 等于 `BkAIxScheduleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `149703373687375`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleStreamed`

### `BkAIxScheduleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleShared`
- [ ] `ComponentKind` 等于 `BkAIxScheduleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `148878443714942`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleShared`

### `BkAIxScheduleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxScheduleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `247284579814620`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleDeterministic`

### `BkAIxScheduleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleIncremental`
- [ ] `ComponentKind` 等于 `BkAIxScheduleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `19832360854021`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleIncremental`

### `BkAIxScheduleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxScheduleVerified`
- [ ] `ComponentKind` 等于 `BkAIxScheduleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `117902083788244`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `ScheduleVerified`

### `BkAIxTerritoryCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryCompact`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `123747556693426`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryCompact`

### `BkAIxTerritoryFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryFast`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `133779757053264`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryFast`

### `BkAIxTerritoryPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryPooled`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `147015283278761`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryPooled`

### `BkAIxTerritoryBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryBatched`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `132750267712576`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryBatched`

### `BkAIxTerritoryCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryCached`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `91835273258441`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryCached`

### `BkAIxTerritoryStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryStreamed`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `202577359411209`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryStreamed`

### `BkAIxTerritoryShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryShared`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `212514626972312`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryShared`

### `BkAIxTerritoryDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `74765889439410`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryDeterministic`

### `BkAIxTerritoryIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryIncremental`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `261354808752495`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryIncremental`

### `BkAIxTerritoryVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxTerritoryVerified`
- [ ] `ComponentKind` 等于 `BkAIxTerritoryVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `198118591606825`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `TerritoryVerified`

### `BkAIxAttentionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionCompact`
- [ ] `ComponentKind` 等于 `BkAIxAttentionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `270434741238843`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionCompact`

### `BkAIxAttentionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionFast`
- [ ] `ComponentKind` 等于 `BkAIxAttentionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `27267998279817`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionFast`

### `BkAIxAttentionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionPooled`
- [ ] `ComponentKind` 等于 `BkAIxAttentionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `97283159859605`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionPooled`

### `BkAIxAttentionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionBatched`
- [ ] `ComponentKind` 等于 `BkAIxAttentionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `240291713148251`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionBatched`

### `BkAIxAttentionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionCached`
- [ ] `ComponentKind` 等于 `BkAIxAttentionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `210141090148403`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionCached`

### `BkAIxAttentionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionStreamed`
- [ ] `ComponentKind` 等于 `BkAIxAttentionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `142572155679626`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionStreamed`

### `BkAIxAttentionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionShared`
- [ ] `ComponentKind` 等于 `BkAIxAttentionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `201410401268556`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionShared`

### `BkAIxAttentionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxAttentionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `218863671011088`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionDeterministic`

### `BkAIxAttentionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionIncremental`
- [ ] `ComponentKind` 等于 `BkAIxAttentionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `191665494019289`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionIncremental`

### `BkAIxAttentionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxAttentionVerified`
- [ ] `ComponentKind` 等于 `BkAIxAttentionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `171833803475536`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `AttentionVerified`

### `BkAIxIntentCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentCompact`
- [ ] `ComponentKind` 等于 `BkAIxIntentCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `82/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `111258528633694`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 82
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentCompact`

### `BkAIxIntentFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentFast`
- [ ] `ComponentKind` 等于 `BkAIxIntentFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Confidence` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `183580167443288`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentFast`

### `BkAIxIntentPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentPooled`
- [ ] `ComponentKind` 等于 `BkAIxIntentPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Radius` 的默认值为 `20f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `218399467015167`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentPooled`

### `BkAIxIntentBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentBatched`
- [ ] `ComponentKind` 等于 `BkAIxIntentBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `115117885199719`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentBatched`

### `BkAIxIntentCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentCached`
- [ ] `ComponentKind` 等于 `BkAIxIntentCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Memory` 的默认值为 `64`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `79774485867713`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentCached`

### `BkAIxIntentStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentStreamed`
- [ ] `ComponentKind` 等于 `BkAIxIntentStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `84498973078271`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentStreamed`

### `BkAIxIntentShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentShared`
- [ ] `ComponentKind` 等于 `BkAIxIntentShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `53/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `44396822498867`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 53
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentShared`

### `BkAIxIntentDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentDeterministic`
- [ ] `ComponentKind` 等于 `BkAIxIntentDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `86/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] 序列化键 `Cooldown` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `225058936674141`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 86
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentDeterministic`

### `BkAIxIntentIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentIncremental`
- [ ] `ComponentKind` 等于 `BkAIxIntentIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Weight` 的默认值为 `1f`，校验范围 0f .. 100f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `262932484258860`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentIncremental`

### `BkAIxIntentVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AIBricks*.cs`，类型 `YamaEngine.Bricks.AI.BkAIxIntentVerified`
- [ ] `ComponentKind` 等于 `BkAIxIntentVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Interval` 的默认值为 `0.25f`，校验范围 0.01f .. 60f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `105032089333444`
- [ ] `docs/brick-kit/budget/AI.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/AI.md` 中存在场景 `IntentVerified`

