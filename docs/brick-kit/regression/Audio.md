# 回归核对清单 · Audio

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkAudSourceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceCompact`
- [ ] `ComponentKind` 等于 `BkAudSourceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `125028818824288`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceCompact`

### `BkAudSourceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceFast`
- [ ] `ComponentKind` 等于 `BkAudSourceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `219020361256639`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceFast`

### `BkAudSourcePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourcePooled`
- [ ] `ComponentKind` 等于 `BkAudSourcePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `93933786510800`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourcePooled`

### `BkAudSourceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceBatched`
- [ ] `ComponentKind` 等于 `BkAudSourceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `98754526375725`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceBatched`

### `BkAudSourceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceCached`
- [ ] `ComponentKind` 等于 `BkAudSourceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `6359555032603`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceCached`

### `BkAudSourceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceStreamed`
- [ ] `ComponentKind` 等于 `BkAudSourceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `45370673779406`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceStreamed`

### `BkAudSourceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceShared`
- [ ] `ComponentKind` 等于 `BkAudSourceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `104478395599085`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceShared`

### `BkAudSourceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceDeterministic`
- [ ] `ComponentKind` 等于 `BkAudSourceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `87683148197865`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceDeterministic`

### `BkAudSourceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceIncremental`
- [ ] `ComponentKind` 等于 `BkAudSourceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `230183715837265`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceIncremental`

### `BkAudSourceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSourceVerified`
- [ ] `ComponentKind` 等于 `BkAudSourceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `258986385017733`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SourceVerified`

### `BkAudListenerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerCompact`
- [ ] `ComponentKind` 等于 `BkAudListenerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `157181927505258`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerCompact`

### `BkAudListenerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerFast`
- [ ] `ComponentKind` 等于 `BkAudListenerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `264923103441284`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerFast`

### `BkAudListenerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerPooled`
- [ ] `ComponentKind` 等于 `BkAudListenerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `270752996159188`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerPooled`

### `BkAudListenerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerBatched`
- [ ] `ComponentKind` 等于 `BkAudListenerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `45260490778366`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerBatched`

### `BkAudListenerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerCached`
- [ ] `ComponentKind` 等于 `BkAudListenerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `51674080201318`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerCached`

### `BkAudListenerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerStreamed`
- [ ] `ComponentKind` 等于 `BkAudListenerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `155575676464221`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerStreamed`

### `BkAudListenerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerShared`
- [ ] `ComponentKind` 等于 `BkAudListenerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `128034094095181`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerShared`

### `BkAudListenerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerDeterministic`
- [ ] `ComponentKind` 等于 `BkAudListenerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `248744360051189`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerDeterministic`

### `BkAudListenerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerIncremental`
- [ ] `ComponentKind` 等于 `BkAudListenerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `269736918275781`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerIncremental`

### `BkAudListenerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudListenerVerified`
- [ ] `ComponentKind` 等于 `BkAudListenerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `113138457397180`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ListenerVerified`

### `BkAudMixerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerCompact`
- [ ] `ComponentKind` 等于 `BkAudMixerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `233089066198084`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerCompact`

### `BkAudMixerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerFast`
- [ ] `ComponentKind` 等于 `BkAudMixerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `42525261008737`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerFast`

### `BkAudMixerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerPooled`
- [ ] `ComponentKind` 等于 `BkAudMixerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `109453213991401`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerPooled`

### `BkAudMixerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerBatched`
- [ ] `ComponentKind` 等于 `BkAudMixerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `60113281308383`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerBatched`

### `BkAudMixerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerCached`
- [ ] `ComponentKind` 等于 `BkAudMixerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `127430184453499`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerCached`

### `BkAudMixerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerStreamed`
- [ ] `ComponentKind` 等于 `BkAudMixerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `22379954416693`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerStreamed`

### `BkAudMixerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerShared`
- [ ] `ComponentKind` 等于 `BkAudMixerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `23505908934524`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerShared`

### `BkAudMixerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerDeterministic`
- [ ] `ComponentKind` 等于 `BkAudMixerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `177857289711400`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerDeterministic`

### `BkAudMixerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerIncremental`
- [ ] `ComponentKind` 等于 `BkAudMixerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `23037450313200`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerIncremental`

### `BkAudMixerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudMixerVerified`
- [ ] `ComponentKind` 等于 `BkAudMixerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `71529047996769`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `MixerVerified`

### `BkAudBusCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusCompact`
- [ ] `ComponentKind` 等于 `BkAudBusCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `160928154426858`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusCompact`

### `BkAudBusFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusFast`
- [ ] `ComponentKind` 等于 `BkAudBusFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `75607199639171`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusFast`

### `BkAudBusPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusPooled`
- [ ] `ComponentKind` 等于 `BkAudBusPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `126262684254394`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusPooled`

### `BkAudBusBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusBatched`
- [ ] `ComponentKind` 等于 `BkAudBusBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `25382122281442`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusBatched`

### `BkAudBusCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusCached`
- [ ] `ComponentKind` 等于 `BkAudBusCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `268109679176925`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusCached`

### `BkAudBusStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusStreamed`
- [ ] `ComponentKind` 等于 `BkAudBusStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `19650452278828`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusStreamed`

### `BkAudBusShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusShared`
- [ ] `ComponentKind` 等于 `BkAudBusShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `268946925592623`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusShared`

### `BkAudBusDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusDeterministic`
- [ ] `ComponentKind` 等于 `BkAudBusDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `169839162653423`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusDeterministic`

### `BkAudBusIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusIncremental`
- [ ] `ComponentKind` 等于 `BkAudBusIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `10852588282086`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusIncremental`

### `BkAudBusVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudBusVerified`
- [ ] `ComponentKind` 等于 `BkAudBusVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `188991410031103`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `BusVerified`

### `BkAudFilterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterCompact`
- [ ] `ComponentKind` 等于 `BkAudFilterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `56696582254700`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterCompact`

### `BkAudFilterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterFast`
- [ ] `ComponentKind` 等于 `BkAudFilterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `117345301933114`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterFast`

### `BkAudFilterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterPooled`
- [ ] `ComponentKind` 等于 `BkAudFilterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `208111711888185`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterPooled`

### `BkAudFilterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterBatched`
- [ ] `ComponentKind` 等于 `BkAudFilterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `157988223234296`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterBatched`

### `BkAudFilterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterCached`
- [ ] `ComponentKind` 等于 `BkAudFilterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `86688245142221`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterCached`

### `BkAudFilterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterStreamed`
- [ ] `ComponentKind` 等于 `BkAudFilterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `91625698067185`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterStreamed`

### `BkAudFilterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterShared`
- [ ] `ComponentKind` 等于 `BkAudFilterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `281087962295522`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterShared`

### `BkAudFilterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterDeterministic`
- [ ] `ComponentKind` 等于 `BkAudFilterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `200324690912067`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterDeterministic`

### `BkAudFilterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterIncremental`
- [ ] `ComponentKind` 等于 `BkAudFilterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `68591652600971`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterIncremental`

### `BkAudFilterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudFilterVerified`
- [ ] `ComponentKind` 等于 `BkAudFilterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `56752542091912`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `FilterVerified`

### `BkAudReverbCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbCompact`
- [ ] `ComponentKind` 等于 `BkAudReverbCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `18777321398165`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbCompact`

### `BkAudReverbFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbFast`
- [ ] `ComponentKind` 等于 `BkAudReverbFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `107157085667120`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbFast`

### `BkAudReverbPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbPooled`
- [ ] `ComponentKind` 等于 `BkAudReverbPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `268676124449058`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbPooled`

### `BkAudReverbBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbBatched`
- [ ] `ComponentKind` 等于 `BkAudReverbBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `60189768124218`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbBatched`

### `BkAudReverbCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbCached`
- [ ] `ComponentKind` 等于 `BkAudReverbCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `80633207383441`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbCached`

### `BkAudReverbStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbStreamed`
- [ ] `ComponentKind` 等于 `BkAudReverbStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `243603229277632`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbStreamed`

### `BkAudReverbShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbShared`
- [ ] `ComponentKind` 等于 `BkAudReverbShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `125719019538446`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbShared`

### `BkAudReverbDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbDeterministic`
- [ ] `ComponentKind` 等于 `BkAudReverbDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `257114159644979`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbDeterministic`

### `BkAudReverbIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbIncremental`
- [ ] `ComponentKind` 等于 `BkAudReverbIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `58972922657759`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbIncremental`

### `BkAudReverbVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudReverbVerified`
- [ ] `ComponentKind` 等于 `BkAudReverbVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `51663418296329`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ReverbVerified`

### `BkAudEchoCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoCompact`
- [ ] `ComponentKind` 等于 `BkAudEchoCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `93066100075046`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoCompact`

### `BkAudEchoFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoFast`
- [ ] `ComponentKind` 等于 `BkAudEchoFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `219152382944793`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoFast`

### `BkAudEchoPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoPooled`
- [ ] `ComponentKind` 等于 `BkAudEchoPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `71870581802235`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoPooled`

### `BkAudEchoBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoBatched`
- [ ] `ComponentKind` 等于 `BkAudEchoBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `114217049296820`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoBatched`

### `BkAudEchoCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoCached`
- [ ] `ComponentKind` 等于 `BkAudEchoCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `251297579165245`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoCached`

### `BkAudEchoStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoStreamed`
- [ ] `ComponentKind` 等于 `BkAudEchoStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `89312052916956`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoStreamed`

### `BkAudEchoShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoShared`
- [ ] `ComponentKind` 等于 `BkAudEchoShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `146336987440208`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoShared`

### `BkAudEchoDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoDeterministic`
- [ ] `ComponentKind` 等于 `BkAudEchoDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `281016491726955`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoDeterministic`

### `BkAudEchoIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoIncremental`
- [ ] `ComponentKind` 等于 `BkAudEchoIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `4215876766089`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoIncremental`

### `BkAudEchoVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudEchoVerified`
- [ ] `ComponentKind` 等于 `BkAudEchoVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `83040713936930`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `EchoVerified`

### `BkAudCompressorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorCompact`
- [ ] `ComponentKind` 等于 `BkAudCompressorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `77286211371753`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorCompact`

### `BkAudCompressorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorFast`
- [ ] `ComponentKind` 等于 `BkAudCompressorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `6037180574017`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorFast`

### `BkAudCompressorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorPooled`
- [ ] `ComponentKind` 等于 `BkAudCompressorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `261269207685003`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorPooled`

### `BkAudCompressorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorBatched`
- [ ] `ComponentKind` 等于 `BkAudCompressorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `252892412349805`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorBatched`

### `BkAudCompressorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorCached`
- [ ] `ComponentKind` 等于 `BkAudCompressorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `121256552935579`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorCached`

### `BkAudCompressorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorStreamed`
- [ ] `ComponentKind` 等于 `BkAudCompressorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `82519194009104`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorStreamed`

### `BkAudCompressorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorShared`
- [ ] `ComponentKind` 等于 `BkAudCompressorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `257127028707872`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorShared`

### `BkAudCompressorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorDeterministic`
- [ ] `ComponentKind` 等于 `BkAudCompressorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `141252825474259`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorDeterministic`

### `BkAudCompressorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorIncremental`
- [ ] `ComponentKind` 等于 `BkAudCompressorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `111729229056683`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorIncremental`

### `BkAudCompressorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudCompressorVerified`
- [ ] `ComponentKind` 等于 `BkAudCompressorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `162371566086985`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `CompressorVerified`

### `BkAudLimiterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterCompact`
- [ ] `ComponentKind` 等于 `BkAudLimiterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `268149090106764`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterCompact`

### `BkAudLimiterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterFast`
- [ ] `ComponentKind` 等于 `BkAudLimiterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `18054410243736`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterFast`

### `BkAudLimiterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterPooled`
- [ ] `ComponentKind` 等于 `BkAudLimiterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `74225239690306`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterPooled`

### `BkAudLimiterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterBatched`
- [ ] `ComponentKind` 等于 `BkAudLimiterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `27960376325303`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterBatched`

### `BkAudLimiterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterCached`
- [ ] `ComponentKind` 等于 `BkAudLimiterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `184393954510813`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterCached`

### `BkAudLimiterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterStreamed`
- [ ] `ComponentKind` 等于 `BkAudLimiterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `232204599636325`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterStreamed`

### `BkAudLimiterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterShared`
- [ ] `ComponentKind` 等于 `BkAudLimiterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `80539816406422`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterShared`

### `BkAudLimiterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterDeterministic`
- [ ] `ComponentKind` 等于 `BkAudLimiterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `195633466574649`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterDeterministic`

### `BkAudLimiterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterIncremental`
- [ ] `ComponentKind` 等于 `BkAudLimiterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `142601030415171`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterIncremental`

### `BkAudLimiterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudLimiterVerified`
- [ ] `ComponentKind` 等于 `BkAudLimiterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `147907794846276`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `LimiterVerified`

### `BkAudSpatialCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialCompact`
- [ ] `ComponentKind` 等于 `BkAudSpatialCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `228226928648232`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialCompact`

### `BkAudSpatialFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialFast`
- [ ] `ComponentKind` 等于 `BkAudSpatialFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `265212496967914`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialFast`

### `BkAudSpatialPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialPooled`
- [ ] `ComponentKind` 等于 `BkAudSpatialPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `233777811539794`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialPooled`

### `BkAudSpatialBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialBatched`
- [ ] `ComponentKind` 等于 `BkAudSpatialBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `223206532714886`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialBatched`

### `BkAudSpatialCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialCached`
- [ ] `ComponentKind` 等于 `BkAudSpatialCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `269621933441208`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialCached`

### `BkAudSpatialStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialStreamed`
- [ ] `ComponentKind` 等于 `BkAudSpatialStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `64716464809921`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialStreamed`

### `BkAudSpatialShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialShared`
- [ ] `ComponentKind` 等于 `BkAudSpatialShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `133388536748102`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialShared`

### `BkAudSpatialDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialDeterministic`
- [ ] `ComponentKind` 等于 `BkAudSpatialDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `185319312869800`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialDeterministic`

### `BkAudSpatialIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialIncremental`
- [ ] `ComponentKind` 等于 `BkAudSpatialIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `139437834333506`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialIncremental`

### `BkAudSpatialVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSpatialVerified`
- [ ] `ComponentKind` 等于 `BkAudSpatialVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `30342995095153`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SpatialVerified`

### `BkAudOcclusionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionCompact`
- [ ] `ComponentKind` 等于 `BkAudOcclusionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `253051176590119`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionCompact`

### `BkAudOcclusionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionFast`
- [ ] `ComponentKind` 等于 `BkAudOcclusionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `56828271777287`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionFast`

### `BkAudOcclusionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionPooled`
- [ ] `ComponentKind` 等于 `BkAudOcclusionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `240628959395865`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionPooled`

### `BkAudOcclusionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionBatched`
- [ ] `ComponentKind` 等于 `BkAudOcclusionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `174928072994315`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionBatched`

### `BkAudOcclusionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionCached`
- [ ] `ComponentKind` 等于 `BkAudOcclusionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `86258828594175`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionCached`

### `BkAudOcclusionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionStreamed`
- [ ] `ComponentKind` 等于 `BkAudOcclusionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `151835426375081`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionStreamed`

### `BkAudOcclusionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionShared`
- [ ] `ComponentKind` 等于 `BkAudOcclusionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `190796632658283`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionShared`

### `BkAudOcclusionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic`
- [ ] `ComponentKind` 等于 `BkAudOcclusionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `215325323172570`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionDeterministic`

### `BkAudOcclusionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionIncremental`
- [ ] `ComponentKind` 等于 `BkAudOcclusionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `56044621520010`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionIncremental`

### `BkAudOcclusionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudOcclusionVerified`
- [ ] `ComponentKind` 等于 `BkAudOcclusionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `260402693489153`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `OcclusionVerified`

### `BkAudDopplerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerCompact`
- [ ] `ComponentKind` 等于 `BkAudDopplerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `80812297590502`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerCompact`

### `BkAudDopplerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerFast`
- [ ] `ComponentKind` 等于 `BkAudDopplerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `6581833256139`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerFast`

### `BkAudDopplerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerPooled`
- [ ] `ComponentKind` 等于 `BkAudDopplerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `75417513461563`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerPooled`

### `BkAudDopplerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerBatched`
- [ ] `ComponentKind` 等于 `BkAudDopplerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `12548679691755`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerBatched`

### `BkAudDopplerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerCached`
- [ ] `ComponentKind` 等于 `BkAudDopplerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `204121086959183`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerCached`

### `BkAudDopplerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerStreamed`
- [ ] `ComponentKind` 等于 `BkAudDopplerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `208894154425163`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerStreamed`

### `BkAudDopplerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerShared`
- [ ] `ComponentKind` 等于 `BkAudDopplerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `162796246639050`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerShared`

### `BkAudDopplerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerDeterministic`
- [ ] `ComponentKind` 等于 `BkAudDopplerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `152904278392034`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerDeterministic`

### `BkAudDopplerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerIncremental`
- [ ] `ComponentKind` 等于 `BkAudDopplerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `190429824706936`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerIncremental`

### `BkAudDopplerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudDopplerVerified`
- [ ] `ComponentKind` 等于 `BkAudDopplerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `252111675671426`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `DopplerVerified`

### `BkAudAttenuationCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationCompact`
- [ ] `ComponentKind` 等于 `BkAudAttenuationCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `107764680102164`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationCompact`

### `BkAudAttenuationFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationFast`
- [ ] `ComponentKind` 等于 `BkAudAttenuationFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `171798974186110`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationFast`

### `BkAudAttenuationPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationPooled`
- [ ] `ComponentKind` 等于 `BkAudAttenuationPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `232904362057240`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationPooled`

### `BkAudAttenuationBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationBatched`
- [ ] `ComponentKind` 等于 `BkAudAttenuationBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `175504507951382`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationBatched`

### `BkAudAttenuationCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationCached`
- [ ] `ComponentKind` 等于 `BkAudAttenuationCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `244173301578609`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationCached`

### `BkAudAttenuationStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationStreamed`
- [ ] `ComponentKind` 等于 `BkAudAttenuationStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `110598568671482`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationStreamed`

### `BkAudAttenuationShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationShared`
- [ ] `ComponentKind` 等于 `BkAudAttenuationShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `194287874735813`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationShared`

### `BkAudAttenuationDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic`
- [ ] `ComponentKind` 等于 `BkAudAttenuationDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `128534545910497`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationDeterministic`

### `BkAudAttenuationIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationIncremental`
- [ ] `ComponentKind` 等于 `BkAudAttenuationIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `201394002175593`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationIncremental`

### `BkAudAttenuationVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudAttenuationVerified`
- [ ] `ComponentKind` 等于 `BkAudAttenuationVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `73135179179105`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `AttenuationVerified`

### `BkAudStreamCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamCompact`
- [ ] `ComponentKind` 等于 `BkAudStreamCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `201932158588429`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamCompact`

### `BkAudStreamFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamFast`
- [ ] `ComponentKind` 等于 `BkAudStreamFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `128816037618608`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamFast`

### `BkAudStreamPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamPooled`
- [ ] `ComponentKind` 等于 `BkAudStreamPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `159771596221519`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamPooled`

### `BkAudStreamBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamBatched`
- [ ] `ComponentKind` 等于 `BkAudStreamBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `65073039797221`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamBatched`

### `BkAudStreamCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamCached`
- [ ] `ComponentKind` 等于 `BkAudStreamCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `24028459665026`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamCached`

### `BkAudStreamStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamStreamed`
- [ ] `ComponentKind` 等于 `BkAudStreamStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `157522146222981`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamStreamed`

### `BkAudStreamShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamShared`
- [ ] `ComponentKind` 等于 `BkAudStreamShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `270601269192737`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamShared`

### `BkAudStreamDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamDeterministic`
- [ ] `ComponentKind` 等于 `BkAudStreamDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `265892613175526`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamDeterministic`

### `BkAudStreamIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamIncremental`
- [ ] `ComponentKind` 等于 `BkAudStreamIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `196262829798422`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamIncremental`

### `BkAudStreamVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudStreamVerified`
- [ ] `ComponentKind` 等于 `BkAudStreamVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `171035489933957`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `StreamVerified`

### `BkAudClipCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipCompact`
- [ ] `ComponentKind` 等于 `BkAudClipCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `21269876147036`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipCompact`

### `BkAudClipFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipFast`
- [ ] `ComponentKind` 等于 `BkAudClipFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `262841144550703`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipFast`

### `BkAudClipPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipPooled`
- [ ] `ComponentKind` 等于 `BkAudClipPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `159484670453405`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipPooled`

### `BkAudClipBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipBatched`
- [ ] `ComponentKind` 等于 `BkAudClipBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `68608276433665`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipBatched`

### `BkAudClipCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipCached`
- [ ] `ComponentKind` 等于 `BkAudClipCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `31100575677217`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipCached`

### `BkAudClipStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipStreamed`
- [ ] `ComponentKind` 等于 `BkAudClipStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `101205580001010`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipStreamed`

### `BkAudClipShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipShared`
- [ ] `ComponentKind` 等于 `BkAudClipShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `114642588166297`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipShared`

### `BkAudClipDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipDeterministic`
- [ ] `ComponentKind` 等于 `BkAudClipDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `279299339553803`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipDeterministic`

### `BkAudClipIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipIncremental`
- [ ] `ComponentKind` 等于 `BkAudClipIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `181228475100056`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipIncremental`

### `BkAudClipVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudClipVerified`
- [ ] `ComponentKind` 等于 `BkAudClipVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `51266870465183`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `ClipVerified`

### `BkAudVoiceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceCompact`
- [ ] `ComponentKind` 等于 `BkAudVoiceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `197858796750998`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceCompact`

### `BkAudVoiceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceFast`
- [ ] `ComponentKind` 等于 `BkAudVoiceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `139044685744574`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceFast`

### `BkAudVoicePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoicePooled`
- [ ] `ComponentKind` 等于 `BkAudVoicePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `30537496595924`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoicePooled`

### `BkAudVoiceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceBatched`
- [ ] `ComponentKind` 等于 `BkAudVoiceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `146406011884869`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceBatched`

### `BkAudVoiceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceCached`
- [ ] `ComponentKind` 等于 `BkAudVoiceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `132444551898429`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceCached`

### `BkAudVoiceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceStreamed`
- [ ] `ComponentKind` 等于 `BkAudVoiceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `195172424905407`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceStreamed`

### `BkAudVoiceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceShared`
- [ ] `ComponentKind` 等于 `BkAudVoiceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `59537707660040`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceShared`

### `BkAudVoiceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceDeterministic`
- [ ] `ComponentKind` 等于 `BkAudVoiceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `262570842118211`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceDeterministic`

### `BkAudVoiceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceIncremental`
- [ ] `ComponentKind` 等于 `BkAudVoiceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `247135729292882`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceIncremental`

### `BkAudVoiceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudVoiceVerified`
- [ ] `ComponentKind` 等于 `BkAudVoiceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `151409919702451`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `VoiceVerified`

### `BkAudGroupCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupCompact`
- [ ] `ComponentKind` 等于 `BkAudGroupCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `88014943510761`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupCompact`

### `BkAudGroupFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupFast`
- [ ] `ComponentKind` 等于 `BkAudGroupFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `115584139185823`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupFast`

### `BkAudGroupPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupPooled`
- [ ] `ComponentKind` 等于 `BkAudGroupPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `33637952843971`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupPooled`

### `BkAudGroupBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupBatched`
- [ ] `ComponentKind` 等于 `BkAudGroupBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `158429235754039`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupBatched`

### `BkAudGroupCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupCached`
- [ ] `ComponentKind` 等于 `BkAudGroupCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `231119539300892`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupCached`

### `BkAudGroupStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupStreamed`
- [ ] `ComponentKind` 等于 `BkAudGroupStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `262244085119372`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupStreamed`

### `BkAudGroupShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupShared`
- [ ] `ComponentKind` 等于 `BkAudGroupShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `109938088742465`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupShared`

### `BkAudGroupDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupDeterministic`
- [ ] `ComponentKind` 等于 `BkAudGroupDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `66629284846613`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupDeterministic`

### `BkAudGroupIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupIncremental`
- [ ] `ComponentKind` 等于 `BkAudGroupIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `267382098587101`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupIncremental`

### `BkAudGroupVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGroupVerified`
- [ ] `ComponentKind` 等于 `BkAudGroupVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `202036753816490`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GroupVerified`

### `BkAudSnapshotCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotCompact`
- [ ] `ComponentKind` 等于 `BkAudSnapshotCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `172465903921406`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotCompact`

### `BkAudSnapshotFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotFast`
- [ ] `ComponentKind` 等于 `BkAudSnapshotFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `204873506268387`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotFast`

### `BkAudSnapshotPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotPooled`
- [ ] `ComponentKind` 等于 `BkAudSnapshotPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `279931637041977`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotPooled`

### `BkAudSnapshotBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotBatched`
- [ ] `ComponentKind` 等于 `BkAudSnapshotBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `264367734030170`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotBatched`

### `BkAudSnapshotCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotCached`
- [ ] `ComponentKind` 等于 `BkAudSnapshotCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `70475368498349`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotCached`

### `BkAudSnapshotStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotStreamed`
- [ ] `ComponentKind` 等于 `BkAudSnapshotStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `62113404496763`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotStreamed`

### `BkAudSnapshotShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotShared`
- [ ] `ComponentKind` 等于 `BkAudSnapshotShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `200677987656112`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotShared`

### `BkAudSnapshotDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic`
- [ ] `ComponentKind` 等于 `BkAudSnapshotDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `47686242047829`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotDeterministic`

### `BkAudSnapshotIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotIncremental`
- [ ] `ComponentKind` 等于 `BkAudSnapshotIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `142383704037455`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotIncremental`

### `BkAudSnapshotVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudSnapshotVerified`
- [ ] `ComponentKind` 等于 `BkAudSnapshotVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `49668126694232`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `SnapshotVerified`

### `BkAudPanningCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningCompact`
- [ ] `ComponentKind` 等于 `BkAudPanningCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `218428219324883`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningCompact`

### `BkAudPanningFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningFast`
- [ ] `ComponentKind` 等于 `BkAudPanningFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `92961542050371`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningFast`

### `BkAudPanningPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningPooled`
- [ ] `ComponentKind` 等于 `BkAudPanningPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `228508411968045`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningPooled`

### `BkAudPanningBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningBatched`
- [ ] `ComponentKind` 等于 `BkAudPanningBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `251486244488232`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningBatched`

### `BkAudPanningCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningCached`
- [ ] `ComponentKind` 等于 `BkAudPanningCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `173942088694122`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningCached`

### `BkAudPanningStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningStreamed`
- [ ] `ComponentKind` 等于 `BkAudPanningStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `272272492831149`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningStreamed`

### `BkAudPanningShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningShared`
- [ ] `ComponentKind` 等于 `BkAudPanningShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `236995817046202`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningShared`

### `BkAudPanningDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningDeterministic`
- [ ] `ComponentKind` 等于 `BkAudPanningDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `162796487668457`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningDeterministic`

### `BkAudPanningIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningIncremental`
- [ ] `ComponentKind` 等于 `BkAudPanningIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `152929088382317`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningIncremental`

### `BkAudPanningVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudPanningVerified`
- [ ] `ComponentKind` 等于 `BkAudPanningVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `242311475808331`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `PanningVerified`

### `BkAudGainCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainCompact`
- [ ] `ComponentKind` 等于 `BkAudGainCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `101636800543854`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainCompact`

### `BkAudGainFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainFast`
- [ ] `ComponentKind` 等于 `BkAudGainFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `63/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `10f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `83955998795513`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 63
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainFast`

### `BkAudGainPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainPooled`
- [ ] `ComponentKind` 等于 `BkAudGainPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `80/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `218398047381902`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 80
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainPooled`

### `BkAudGainBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainBatched`
- [ ] `ComponentKind` 等于 `BkAudGainBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `65/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Pan` 的默认值为 `0f`，校验范围 -1f .. 1f
- [ ] 序列化键 `Voices` 的默认值为 `16`，校验范围 1 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `81404688096968`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 65
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainBatched`

### `BkAudGainCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainCached`
- [ ] `ComponentKind` 等于 `BkAudGainCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `107230941408995`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainCached`

### `BkAudGainStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainStreamed`
- [ ] `ComponentKind` 等于 `BkAudGainStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `106/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `204062088882263`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 106
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainStreamed`

### `BkAudGainShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainShared`
- [ ] `ComponentKind` 等于 `BkAudGainShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `67/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Attack` 的默认值为 `0.01f`，校验范围 0f .. 10f
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `251847601722676`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 67
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainShared`

### `BkAudGainDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainDeterministic`
- [ ] `ComponentKind` 等于 `BkAudGainDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Gain` 的默认值为 `1f`，校验范围 0f .. 8f
- [ ] 序列化键 `Release` 的默认值为 `0.1f`，校验范围 0f .. 10f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `115421896730556`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainDeterministic`

### `BkAudGainIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainIncremental`
- [ ] `ComponentKind` 等于 `BkAudGainIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `79/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `278631128639337`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 79
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainIncremental`

### `BkAudGainVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/AudioBricks*.cs`，类型 `YamaEngine.Bricks.Audio.BkAudGainVerified`
- [ ] `ComponentKind` 等于 `BkAudGainVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Pitch` 的默认值为 `1f`，校验范围 0.1f .. 4f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `230700063007785`
- [ ] `docs/brick-kit/budget/Audio.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/Audio.md` 中存在场景 `GainVerified`

