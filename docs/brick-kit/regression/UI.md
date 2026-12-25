# 回归核对清单 · UI

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkUIxPanelCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelCompact`
- [ ] `ComponentKind` 等于 `BkUIxPanelCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `267066082247822`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelCompact`

### `BkUIxPanelFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelFast`
- [ ] `ComponentKind` 等于 `BkUIxPanelFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `62240178841869`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelFast`

### `BkUIxPanelPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelPooled`
- [ ] `ComponentKind` 等于 `BkUIxPanelPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `233908070021050`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelPooled`

### `BkUIxPanelBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelBatched`
- [ ] `ComponentKind` 等于 `BkUIxPanelBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `188308763006147`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelBatched`

### `BkUIxPanelCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelCached`
- [ ] `ComponentKind` 等于 `BkUIxPanelCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `131989254037934`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelCached`

### `BkUIxPanelStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelStreamed`
- [ ] `ComponentKind` 等于 `BkUIxPanelStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `272507771973424`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelStreamed`

### `BkUIxPanelShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelShared`
- [ ] `ComponentKind` 等于 `BkUIxPanelShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `254612692587149`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelShared`

### `BkUIxPanelDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxPanelDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `154559605011923`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelDeterministic`

### `BkUIxPanelIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelIncremental`
- [ ] `ComponentKind` 等于 `BkUIxPanelIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `268157606862831`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelIncremental`

### `BkUIxPanelVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPanelVerified`
- [ ] `ComponentKind` 等于 `BkUIxPanelVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `88764440748398`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PanelVerified`

### `BkUIxLabelCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelCompact`
- [ ] `ComponentKind` 等于 `BkUIxLabelCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `255753801809079`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelCompact`

### `BkUIxLabelFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelFast`
- [ ] `ComponentKind` 等于 `BkUIxLabelFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `73721318336713`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelFast`

### `BkUIxLabelPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelPooled`
- [ ] `ComponentKind` 等于 `BkUIxLabelPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `243384981481591`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelPooled`

### `BkUIxLabelBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelBatched`
- [ ] `ComponentKind` 等于 `BkUIxLabelBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `120836699102830`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelBatched`

### `BkUIxLabelCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelCached`
- [ ] `ComponentKind` 等于 `BkUIxLabelCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `1438417314160`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelCached`

### `BkUIxLabelStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelStreamed`
- [ ] `ComponentKind` 等于 `BkUIxLabelStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `47260709008062`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelStreamed`

### `BkUIxLabelShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelShared`
- [ ] `ComponentKind` 等于 `BkUIxLabelShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `243324509843685`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelShared`

### `BkUIxLabelDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxLabelDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `129816207206842`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelDeterministic`

### `BkUIxLabelIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelIncremental`
- [ ] `ComponentKind` 等于 `BkUIxLabelIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `69041424989403`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelIncremental`

### `BkUIxLabelVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLabelVerified`
- [ ] `ComponentKind` 等于 `BkUIxLabelVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `61472894244158`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LabelVerified`

### `BkUIxButtonCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonCompact`
- [ ] `ComponentKind` 等于 `BkUIxButtonCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `268609184443689`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonCompact`

### `BkUIxButtonFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonFast`
- [ ] `ComponentKind` 等于 `BkUIxButtonFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `66281454531794`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonFast`

### `BkUIxButtonPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonPooled`
- [ ] `ComponentKind` 等于 `BkUIxButtonPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `49308648024964`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonPooled`

### `BkUIxButtonBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonBatched`
- [ ] `ComponentKind` 等于 `BkUIxButtonBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `105268542515364`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonBatched`

### `BkUIxButtonCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonCached`
- [ ] `ComponentKind` 等于 `BkUIxButtonCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `14740605633303`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonCached`

### `BkUIxButtonStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonStreamed`
- [ ] `ComponentKind` 等于 `BkUIxButtonStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `153687213937787`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonStreamed`

### `BkUIxButtonShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonShared`
- [ ] `ComponentKind` 等于 `BkUIxButtonShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `5710463361879`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonShared`

### `BkUIxButtonDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxButtonDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `104639491712545`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonDeterministic`

### `BkUIxButtonIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonIncremental`
- [ ] `ComponentKind` 等于 `BkUIxButtonIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `203662215562260`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonIncremental`

### `BkUIxButtonVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxButtonVerified`
- [ ] `ComponentKind` 等于 `BkUIxButtonVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `89773191307919`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ButtonVerified`

### `BkUIxSliderCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderCompact`
- [ ] `ComponentKind` 等于 `BkUIxSliderCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `149169157965477`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderCompact`

### `BkUIxSliderFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderFast`
- [ ] `ComponentKind` 等于 `BkUIxSliderFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `35818394722951`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderFast`

### `BkUIxSliderPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderPooled`
- [ ] `ComponentKind` 等于 `BkUIxSliderPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `101410591040235`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderPooled`

### `BkUIxSliderBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderBatched`
- [ ] `ComponentKind` 等于 `BkUIxSliderBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `126440114617803`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderBatched`

### `BkUIxSliderCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderCached`
- [ ] `ComponentKind` 等于 `BkUIxSliderCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `21857344493346`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderCached`

### `BkUIxSliderStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderStreamed`
- [ ] `ComponentKind` 等于 `BkUIxSliderStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `243528660148826`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderStreamed`

### `BkUIxSliderShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderShared`
- [ ] `ComponentKind` 等于 `BkUIxSliderShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `91730155754553`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderShared`

### `BkUIxSliderDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxSliderDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `69722689118004`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderDeterministic`

### `BkUIxSliderIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderIncremental`
- [ ] `ComponentKind` 等于 `BkUIxSliderIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `85131088003021`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderIncremental`

### `BkUIxSliderVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxSliderVerified`
- [ ] `ComponentKind` 等于 `BkUIxSliderVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `139176773131962`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `SliderVerified`

### `BkUIxCanvasCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasCompact`
- [ ] `ComponentKind` 等于 `BkUIxCanvasCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `186058020952211`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasCompact`

### `BkUIxCanvasFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasFast`
- [ ] `ComponentKind` 等于 `BkUIxCanvasFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `168969129072804`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasFast`

### `BkUIxCanvasPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasPooled`
- [ ] `ComponentKind` 等于 `BkUIxCanvasPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `41903943681301`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasPooled`

### `BkUIxCanvasBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasBatched`
- [ ] `ComponentKind` 等于 `BkUIxCanvasBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `18632685072855`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasBatched`

### `BkUIxCanvasCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasCached`
- [ ] `ComponentKind` 等于 `BkUIxCanvasCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `71342317140122`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasCached`

### `BkUIxCanvasStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasStreamed`
- [ ] `ComponentKind` 等于 `BkUIxCanvasStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `209832624794842`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasStreamed`

### `BkUIxCanvasShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasShared`
- [ ] `ComponentKind` 等于 `BkUIxCanvasShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `100011322164726`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasShared`

### `BkUIxCanvasDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxCanvasDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `56089455841697`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasDeterministic`

### `BkUIxCanvasIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasIncremental`
- [ ] `ComponentKind` 等于 `BkUIxCanvasIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `115803216806788`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasIncremental`

### `BkUIxCanvasVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCanvasVerified`
- [ ] `ComponentKind` 等于 `BkUIxCanvasVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `203178609391247`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CanvasVerified`

### `BkUIxLayoutCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutCompact`
- [ ] `ComponentKind` 等于 `BkUIxLayoutCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `179217669504080`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutCompact`

### `BkUIxLayoutFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutFast`
- [ ] `ComponentKind` 等于 `BkUIxLayoutFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `143994143956614`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutFast`

### `BkUIxLayoutPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutPooled`
- [ ] `ComponentKind` 等于 `BkUIxLayoutPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `138123552589238`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutPooled`

### `BkUIxLayoutBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutBatched`
- [ ] `ComponentKind` 等于 `BkUIxLayoutBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `243366554925435`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutBatched`

### `BkUIxLayoutCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutCached`
- [ ] `ComponentKind` 等于 `BkUIxLayoutCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `238602707611323`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutCached`

### `BkUIxLayoutStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutStreamed`
- [ ] `ComponentKind` 等于 `BkUIxLayoutStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `204616397447695`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutStreamed`

### `BkUIxLayoutShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutShared`
- [ ] `ComponentKind` 等于 `BkUIxLayoutShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `116728916095228`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutShared`

### `BkUIxLayoutDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxLayoutDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `225853357988464`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutDeterministic`

### `BkUIxLayoutIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutIncremental`
- [ ] `ComponentKind` 等于 `BkUIxLayoutIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `252376850107332`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutIncremental`

### `BkUIxLayoutVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxLayoutVerified`
- [ ] `ComponentKind` 等于 `BkUIxLayoutVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `22286738390629`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `LayoutVerified`

### `BkUIxAnchorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorCompact`
- [ ] `ComponentKind` 等于 `BkUIxAnchorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `78243691743511`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorCompact`

### `BkUIxAnchorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorFast`
- [ ] `ComponentKind` 等于 `BkUIxAnchorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `138778440186316`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorFast`

### `BkUIxAnchorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorPooled`
- [ ] `ComponentKind` 等于 `BkUIxAnchorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `193683564466813`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorPooled`

### `BkUIxAnchorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorBatched`
- [ ] `ComponentKind` 等于 `BkUIxAnchorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `163082188572931`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorBatched`

### `BkUIxAnchorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorCached`
- [ ] `ComponentKind` 等于 `BkUIxAnchorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `185044797603488`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorCached`

### `BkUIxAnchorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorStreamed`
- [ ] `ComponentKind` 等于 `BkUIxAnchorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `25672153878942`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorStreamed`

### `BkUIxAnchorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorShared`
- [ ] `ComponentKind` 等于 `BkUIxAnchorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `199388058661292`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorShared`

### `BkUIxAnchorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxAnchorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `13891029922806`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorDeterministic`

### `BkUIxAnchorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorIncremental`
- [ ] `ComponentKind` 等于 `BkUIxAnchorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `120867891170948`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorIncremental`

### `BkUIxAnchorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxAnchorVerified`
- [ ] `ComponentKind` 等于 `BkUIxAnchorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `139278361452163`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `AnchorVerified`

### `BkUIxPaddingCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingCompact`
- [ ] `ComponentKind` 等于 `BkUIxPaddingCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `23036159856448`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingCompact`

### `BkUIxPaddingFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingFast`
- [ ] `ComponentKind` 等于 `BkUIxPaddingFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `149808992764163`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingFast`

### `BkUIxPaddingPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingPooled`
- [ ] `ComponentKind` 等于 `BkUIxPaddingPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `218417248667959`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingPooled`

### `BkUIxPaddingBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingBatched`
- [ ] `ComponentKind` 等于 `BkUIxPaddingBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `271301639662533`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingBatched`

### `BkUIxPaddingCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingCached`
- [ ] `ComponentKind` 等于 `BkUIxPaddingCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `148464275540301`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingCached`

### `BkUIxPaddingStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingStreamed`
- [ ] `ComponentKind` 等于 `BkUIxPaddingStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `18502688702194`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingStreamed`

### `BkUIxPaddingShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingShared`
- [ ] `ComponentKind` 等于 `BkUIxPaddingShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `132485815157573`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingShared`

### `BkUIxPaddingDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxPaddingDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `235512490952198`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingDeterministic`

### `BkUIxPaddingIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingIncremental`
- [ ] `ComponentKind` 等于 `BkUIxPaddingIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `99212025956621`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingIncremental`

### `BkUIxPaddingVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxPaddingVerified`
- [ ] `ComponentKind` 等于 `BkUIxPaddingVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `248032271986281`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `PaddingVerified`

### `BkUIxScrollCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollCompact`
- [ ] `ComponentKind` 等于 `BkUIxScrollCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `267034501574677`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollCompact`

### `BkUIxScrollFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollFast`
- [ ] `ComponentKind` 等于 `BkUIxScrollFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `266396718891813`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollFast`

### `BkUIxScrollPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollPooled`
- [ ] `ComponentKind` 等于 `BkUIxScrollPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `272114661378834`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollPooled`

### `BkUIxScrollBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollBatched`
- [ ] `ComponentKind` 等于 `BkUIxScrollBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `132572829150366`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollBatched`

### `BkUIxScrollCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollCached`
- [ ] `ComponentKind` 等于 `BkUIxScrollCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `242040278718844`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollCached`

### `BkUIxScrollStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollStreamed`
- [ ] `ComponentKind` 等于 `BkUIxScrollStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `221882069271258`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollStreamed`

### `BkUIxScrollShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollShared`
- [ ] `ComponentKind` 等于 `BkUIxScrollShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `233234871512271`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollShared`

### `BkUIxScrollDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxScrollDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `245509419610400`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollDeterministic`

### `BkUIxScrollIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollIncremental`
- [ ] `ComponentKind` 等于 `BkUIxScrollIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `136637488381308`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollIncremental`

### `BkUIxScrollVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxScrollVerified`
- [ ] `ComponentKind` 等于 `BkUIxScrollVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `119116130084523`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ScrollVerified`

### `BkUIxTooltipCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipCompact`
- [ ] `ComponentKind` 等于 `BkUIxTooltipCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `27800605993956`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipCompact`

### `BkUIxTooltipFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipFast`
- [ ] `ComponentKind` 等于 `BkUIxTooltipFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `178593083180894`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipFast`

### `BkUIxTooltipPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipPooled`
- [ ] `ComponentKind` 等于 `BkUIxTooltipPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `101009230568207`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipPooled`

### `BkUIxTooltipBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipBatched`
- [ ] `ComponentKind` 等于 `BkUIxTooltipBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `230485519184058`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipBatched`

### `BkUIxTooltipCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipCached`
- [ ] `ComponentKind` 等于 `BkUIxTooltipCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `36342043586882`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipCached`

### `BkUIxTooltipStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipStreamed`
- [ ] `ComponentKind` 等于 `BkUIxTooltipStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `126951052504156`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipStreamed`

### `BkUIxTooltipShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipShared`
- [ ] `ComponentKind` 等于 `BkUIxTooltipShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `56335625452644`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipShared`

### `BkUIxTooltipDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxTooltipDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `123794353281911`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipDeterministic`

### `BkUIxTooltipIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipIncremental`
- [ ] `ComponentKind` 等于 `BkUIxTooltipIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `170425860351511`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipIncremental`

### `BkUIxTooltipVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTooltipVerified`
- [ ] `ComponentKind` 等于 `BkUIxTooltipVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `272778341179853`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TooltipVerified`

### `BkUIxInputFieldCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldCompact`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `2787356124486`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldCompact`

### `BkUIxInputFieldFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldFast`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `174287252473936`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldFast`

### `BkUIxInputFieldPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldPooled`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `203822758883584`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldPooled`

### `BkUIxInputFieldBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldBatched`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `172530763446650`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldBatched`

### `BkUIxInputFieldCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldCached`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `251432728725644`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldCached`

### `BkUIxInputFieldStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldStreamed`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `10558614477400`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldStreamed`

### `BkUIxInputFieldShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldShared`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `251555766696306`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldShared`

### `BkUIxInputFieldDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `74545444313627`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldDeterministic`

### `BkUIxInputFieldIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldIncremental`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `112487402236063`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldIncremental`

### `BkUIxInputFieldVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxInputFieldVerified`
- [ ] `ComponentKind` 等于 `BkUIxInputFieldVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `90908337366737`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `InputFieldVerified`

### `BkUIxImageCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageCompact`
- [ ] `ComponentKind` 等于 `BkUIxImageCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `198807681583541`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageCompact`

### `BkUIxImageFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageFast`
- [ ] `ComponentKind` 等于 `BkUIxImageFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `218152312417420`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageFast`

### `BkUIxImagePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImagePooled`
- [ ] `ComponentKind` 等于 `BkUIxImagePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `236025208410267`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImagePooled`

### `BkUIxImageBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageBatched`
- [ ] `ComponentKind` 等于 `BkUIxImageBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `192701781623932`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageBatched`

### `BkUIxImageCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageCached`
- [ ] `ComponentKind` 等于 `BkUIxImageCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `264459857663131`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageCached`

### `BkUIxImageStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageStreamed`
- [ ] `ComponentKind` 等于 `BkUIxImageStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `35106731457437`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageStreamed`

### `BkUIxImageShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageShared`
- [ ] `ComponentKind` 等于 `BkUIxImageShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `29512081532102`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageShared`

### `BkUIxImageDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxImageDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `160419373579392`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageDeterministic`

### `BkUIxImageIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageIncremental`
- [ ] `ComponentKind` 等于 `BkUIxImageIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `2652638700039`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageIncremental`

### `BkUIxImageVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxImageVerified`
- [ ] `ComponentKind` 等于 `BkUIxImageVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `147841098403629`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ImageVerified`

### `BkUIxToggleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleCompact`
- [ ] `ComponentKind` 等于 `BkUIxToggleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `177317878873523`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleCompact`

### `BkUIxToggleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleFast`
- [ ] `ComponentKind` 等于 `BkUIxToggleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `204307660609710`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleFast`

### `BkUIxTogglePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTogglePooled`
- [ ] `ComponentKind` 等于 `BkUIxTogglePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `221412187499448`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TogglePooled`

### `BkUIxToggleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleBatched`
- [ ] `ComponentKind` 等于 `BkUIxToggleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `281250198219551`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleBatched`

### `BkUIxToggleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleCached`
- [ ] `ComponentKind` 等于 `BkUIxToggleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `4511261568269`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleCached`

### `BkUIxToggleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleStreamed`
- [ ] `ComponentKind` 等于 `BkUIxToggleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `146898329102678`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleStreamed`

### `BkUIxToggleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleShared`
- [ ] `ComponentKind` 等于 `BkUIxToggleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `80503971723614`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleShared`

### `BkUIxToggleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxToggleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `236495280391526`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleDeterministic`

### `BkUIxToggleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleIncremental`
- [ ] `ComponentKind` 等于 `BkUIxToggleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `78154889789608`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleIncremental`

### `BkUIxToggleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxToggleVerified`
- [ ] `ComponentKind` 等于 `BkUIxToggleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `215706806636620`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ToggleVerified`

### `BkUIxDropdownCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownCompact`
- [ ] `ComponentKind` 等于 `BkUIxDropdownCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `98270262802200`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownCompact`

### `BkUIxDropdownFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownFast`
- [ ] `ComponentKind` 等于 `BkUIxDropdownFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `102584929558891`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownFast`

### `BkUIxDropdownPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownPooled`
- [ ] `ComponentKind` 等于 `BkUIxDropdownPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `165371507548784`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownPooled`

### `BkUIxDropdownBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownBatched`
- [ ] `ComponentKind` 等于 `BkUIxDropdownBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `250502460261182`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownBatched`

### `BkUIxDropdownCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownCached`
- [ ] `ComponentKind` 等于 `BkUIxDropdownCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `43743690610918`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownCached`

### `BkUIxDropdownStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownStreamed`
- [ ] `ComponentKind` 等于 `BkUIxDropdownStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `40216298886271`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownStreamed`

### `BkUIxDropdownShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownShared`
- [ ] `ComponentKind` 等于 `BkUIxDropdownShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `267173077721377`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownShared`

### `BkUIxDropdownDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxDropdownDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `240663375780457`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownDeterministic`

### `BkUIxDropdownIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownIncremental`
- [ ] `ComponentKind` 等于 `BkUIxDropdownIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `38715139459453`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownIncremental`

### `BkUIxDropdownVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxDropdownVerified`
- [ ] `ComponentKind` 等于 `BkUIxDropdownVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `669046395379`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `DropdownVerified`

### `BkUIxCursorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorCompact`
- [ ] `ComponentKind` 等于 `BkUIxCursorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `92845335699711`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorCompact`

### `BkUIxCursorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorFast`
- [ ] `ComponentKind` 等于 `BkUIxCursorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `104190049508878`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorFast`

### `BkUIxCursorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorPooled`
- [ ] `ComponentKind` 等于 `BkUIxCursorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `139236510242610`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorPooled`

### `BkUIxCursorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorBatched`
- [ ] `ComponentKind` 等于 `BkUIxCursorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `1215605578389`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorBatched`

### `BkUIxCursorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorCached`
- [ ] `ComponentKind` 等于 `BkUIxCursorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `41186730630537`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorCached`

### `BkUIxCursorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorStreamed`
- [ ] `ComponentKind` 等于 `BkUIxCursorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `28568905597421`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorStreamed`

### `BkUIxCursorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorShared`
- [ ] `ComponentKind` 等于 `BkUIxCursorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `130966881984358`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorShared`

### `BkUIxCursorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxCursorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `280780749835716`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorDeterministic`

### `BkUIxCursorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorIncremental`
- [ ] `ComponentKind` 等于 `BkUIxCursorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `106146386550339`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorIncremental`

### `BkUIxCursorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxCursorVerified`
- [ ] `ComponentKind` 等于 `BkUIxCursorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `259029628102168`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `CursorVerified`

### `BkUIxThemeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeCompact`
- [ ] `ComponentKind` 等于 `BkUIxThemeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `233907807161067`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeCompact`

### `BkUIxThemeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeFast`
- [ ] `ComponentKind` 等于 `BkUIxThemeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `54169340056296`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeFast`

### `BkUIxThemePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemePooled`
- [ ] `ComponentKind` 等于 `BkUIxThemePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `86214534772490`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemePooled`

### `BkUIxThemeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeBatched`
- [ ] `ComponentKind` 等于 `BkUIxThemeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `42853259509490`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeBatched`

### `BkUIxThemeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeCached`
- [ ] `ComponentKind` 等于 `BkUIxThemeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `32367430521430`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeCached`

### `BkUIxThemeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeStreamed`
- [ ] `ComponentKind` 等于 `BkUIxThemeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `98468812902878`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeStreamed`

### `BkUIxThemeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeShared`
- [ ] `ComponentKind` 等于 `BkUIxThemeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `273860295989232`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeShared`

### `BkUIxThemeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxThemeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `250195344754721`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeDeterministic`

### `BkUIxThemeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeIncremental`
- [ ] `ComponentKind` 等于 `BkUIxThemeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `38613129061398`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeIncremental`

### `BkUIxThemeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxThemeVerified`
- [ ] `ComponentKind` 等于 `BkUIxThemeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `96864839258161`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ThemeVerified`

### `BkUIxTransitionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionCompact`
- [ ] `ComponentKind` 等于 `BkUIxTransitionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `84448190057231`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionCompact`

### `BkUIxTransitionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionFast`
- [ ] `ComponentKind` 等于 `BkUIxTransitionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `33420244039205`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionFast`

### `BkUIxTransitionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionPooled`
- [ ] `ComponentKind` 等于 `BkUIxTransitionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `226830411566310`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionPooled`

### `BkUIxTransitionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionBatched`
- [ ] `ComponentKind` 等于 `BkUIxTransitionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `243550202209576`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionBatched`

### `BkUIxTransitionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionCached`
- [ ] `ComponentKind` 等于 `BkUIxTransitionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `191273567167673`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionCached`

### `BkUIxTransitionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionStreamed`
- [ ] `ComponentKind` 等于 `BkUIxTransitionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `113783014461142`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionStreamed`

### `BkUIxTransitionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionShared`
- [ ] `ComponentKind` 等于 `BkUIxTransitionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `140126415763698`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionShared`

### `BkUIxTransitionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxTransitionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `98623050917607`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionDeterministic`

### `BkUIxTransitionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionIncremental`
- [ ] `ComponentKind` 等于 `BkUIxTransitionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `14367375759605`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionIncremental`

### `BkUIxTransitionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxTransitionVerified`
- [ ] `ComponentKind` 等于 `BkUIxTransitionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `74908138025555`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `TransitionVerified`

### `BkUIxModalCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalCompact`
- [ ] `ComponentKind` 等于 `BkUIxModalCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `9784291283192`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalCompact`

### `BkUIxModalFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalFast`
- [ ] `ComponentKind` 等于 `BkUIxModalFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `249448148196382`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalFast`

### `BkUIxModalPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalPooled`
- [ ] `ComponentKind` 等于 `BkUIxModalPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `267589168608251`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalPooled`

### `BkUIxModalBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalBatched`
- [ ] `ComponentKind` 等于 `BkUIxModalBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `183906662620801`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalBatched`

### `BkUIxModalCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalCached`
- [ ] `ComponentKind` 等于 `BkUIxModalCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `141599852631308`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalCached`

### `BkUIxModalStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalStreamed`
- [ ] `ComponentKind` 等于 `BkUIxModalStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `202510191763053`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalStreamed`

### `BkUIxModalShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalShared`
- [ ] `ComponentKind` 等于 `BkUIxModalShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `61112897908571`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalShared`

### `BkUIxModalDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxModalDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `104404167592685`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalDeterministic`

### `BkUIxModalIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalIncremental`
- [ ] `ComponentKind` 等于 `BkUIxModalIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `110108418316877`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalIncremental`

### `BkUIxModalVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxModalVerified`
- [ ] `ComponentKind` 等于 `BkUIxModalVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `46540879595734`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `ModalVerified`

### `BkUIxBindingCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingCompact`
- [ ] `ComponentKind` 等于 `BkUIxBindingCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `154330525590`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingCompact`

### `BkUIxBindingFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingFast`
- [ ] `ComponentKind` 等于 `BkUIxBindingFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `220802510164602`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingFast`

### `BkUIxBindingPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingPooled`
- [ ] `ComponentKind` 等于 `BkUIxBindingPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `231131740604689`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingPooled`

### `BkUIxBindingBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingBatched`
- [ ] `ComponentKind` 等于 `BkUIxBindingBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `236943920590936`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingBatched`

### `BkUIxBindingCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingCached`
- [ ] `ComponentKind` 等于 `BkUIxBindingCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `24409192616858`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingCached`

### `BkUIxBindingStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingStreamed`
- [ ] `ComponentKind` 等于 `BkUIxBindingStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `139849207119066`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingStreamed`

### `BkUIxBindingShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingShared`
- [ ] `ComponentKind` 等于 `BkUIxBindingShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `251341744149096`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingShared`

### `BkUIxBindingDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxBindingDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `14250431627639`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingDeterministic`

### `BkUIxBindingIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingIncremental`
- [ ] `ComponentKind` 等于 `BkUIxBindingIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `194424122167901`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingIncremental`

### `BkUIxBindingVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxBindingVerified`
- [ ] `ComponentKind` 等于 `BkUIxBindingVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `163111609153372`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `BindingVerified`

### `BkUIxFocusCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusCompact`
- [ ] `ComponentKind` 等于 `BkUIxFocusCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `74/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `222148301948507`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 74
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusCompact`

### `BkUIxFocusFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusFast`
- [ ] `ComponentKind` 等于 `BkUIxFocusFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Duration` 的默认值为 `0.2f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `185960257802263`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusFast`

### `BkUIxFocusPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusPooled`
- [ ] `ComponentKind` 等于 `BkUIxFocusPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `78/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Opacity` 的默认值为 `1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Width` 的默认值为 `100f`，校验范围 0f .. 8192f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `17063511295862`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 78
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusPooled`

### `BkUIxFocusBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusBatched`
- [ ] `ComponentKind` 等于 `BkUIxFocusBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `73/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `17474236741259`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 73
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusBatched`

### `BkUIxFocusCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusCached`
- [ ] `ComponentKind` 等于 `BkUIxFocusCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `93/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `36845165057180`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 93
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusCached`

### `BkUIxFocusStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusStreamed`
- [ ] `ComponentKind` 等于 `BkUIxFocusStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `105/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `167532111194267`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 105
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusStreamed`

### `BkUIxFocusShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusShared`
- [ ] `ComponentKind` 等于 `BkUIxFocusShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `121212491456502`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusShared`

### `BkUIxFocusDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusDeterministic`
- [ ] `ComponentKind` 等于 `BkUIxFocusDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Order` 的默认值为 `0`，校验范围 0 .. 65535
- [ ] 序列化键 `Value` 的默认值为 `0f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `207800573903603`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusDeterministic`

### `BkUIxFocusIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusIncremental`
- [ ] `ComponentKind` 等于 `BkUIxFocusIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `40f`，校验范围 0f .. 8192f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `118414655670133`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusIncremental`

### `BkUIxFocusVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/UIBricks*.cs`，类型 `YamaEngine.Bricks.UI.BkUIxFocusVerified`
- [ ] `ComponentKind` 等于 `BkUIxFocusVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `117/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Padding` 的默认值为 `4f`，校验范围 0f .. 256f
- [ ] 序列化键 `Interactive` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `194947929724618`
- [ ] `docs/brick-kit/budget/UI.md` 中登记 ticks 为 117
- [ ] `docs/brick-kit/recipes/UI.md` 中存在场景 `FocusVerified`

