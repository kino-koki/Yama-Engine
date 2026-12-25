# 组件目录 · UI

> 200 个组件，命名空间 `YamaEngine.Bricks.UI`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkUIxPanelCompact` | Panel | 紧凑布局 | 74 |
| 2 | `BkUIxPanelFast` | Panel | 热路径优先 | 75 |
| 3 | `BkUIxPanelPooled` | Panel | 池化复用 | 78 |
| 4 | `BkUIxPanelBatched` | Panel | 批处理 | 73 |
| 5 | `BkUIxPanelCached` | Panel | 缓存结果 | 93 |
| 6 | `BkUIxPanelStreamed` | Panel | 流式加载 | 105 |
| 7 | `BkUIxPanelShared` | Panel | 共享配置 | 69 |
| 8 | `BkUIxPanelDeterministic` | Panel | 确定性 | 77 |
| 9 | `BkUIxPanelIncremental` | Panel | 增量更新 | 80 |
| 10 | `BkUIxPanelVerified` | Panel | 强校验 | 117 |
| 11 | `BkUIxLabelCompact` | Label | 紧凑布局 | 74 |
| 12 | `BkUIxLabelFast` | Label | 热路径优先 | 75 |
| 13 | `BkUIxLabelPooled` | Label | 池化复用 | 78 |
| 14 | `BkUIxLabelBatched` | Label | 批处理 | 73 |
| 15 | `BkUIxLabelCached` | Label | 缓存结果 | 93 |
| 16 | `BkUIxLabelStreamed` | Label | 流式加载 | 105 |
| 17 | `BkUIxLabelShared` | Label | 共享配置 | 69 |
| 18 | `BkUIxLabelDeterministic` | Label | 确定性 | 77 |
| 19 | `BkUIxLabelIncremental` | Label | 增量更新 | 80 |
| 20 | `BkUIxLabelVerified` | Label | 强校验 | 117 |
| 21 | `BkUIxButtonCompact` | Button | 紧凑布局 | 74 |
| 22 | `BkUIxButtonFast` | Button | 热路径优先 | 75 |
| 23 | `BkUIxButtonPooled` | Button | 池化复用 | 78 |
| 24 | `BkUIxButtonBatched` | Button | 批处理 | 73 |
| 25 | `BkUIxButtonCached` | Button | 缓存结果 | 93 |
| 26 | `BkUIxButtonStreamed` | Button | 流式加载 | 105 |
| 27 | `BkUIxButtonShared` | Button | 共享配置 | 69 |
| 28 | `BkUIxButtonDeterministic` | Button | 确定性 | 77 |
| 29 | `BkUIxButtonIncremental` | Button | 增量更新 | 80 |
| 30 | `BkUIxButtonVerified` | Button | 强校验 | 117 |
| 31 | `BkUIxSliderCompact` | Slider | 紧凑布局 | 74 |
| 32 | `BkUIxSliderFast` | Slider | 热路径优先 | 75 |
| 33 | `BkUIxSliderPooled` | Slider | 池化复用 | 78 |
| 34 | `BkUIxSliderBatched` | Slider | 批处理 | 73 |
| 35 | `BkUIxSliderCached` | Slider | 缓存结果 | 93 |
| 36 | `BkUIxSliderStreamed` | Slider | 流式加载 | 105 |
| 37 | `BkUIxSliderShared` | Slider | 共享配置 | 69 |
| 38 | `BkUIxSliderDeterministic` | Slider | 确定性 | 77 |
| 39 | `BkUIxSliderIncremental` | Slider | 增量更新 | 80 |
| 40 | `BkUIxSliderVerified` | Slider | 强校验 | 117 |
| 41 | `BkUIxCanvasCompact` | Canvas | 紧凑布局 | 74 |
| 42 | `BkUIxCanvasFast` | Canvas | 热路径优先 | 75 |
| 43 | `BkUIxCanvasPooled` | Canvas | 池化复用 | 78 |
| 44 | `BkUIxCanvasBatched` | Canvas | 批处理 | 73 |
| 45 | `BkUIxCanvasCached` | Canvas | 缓存结果 | 93 |
| 46 | `BkUIxCanvasStreamed` | Canvas | 流式加载 | 105 |
| 47 | `BkUIxCanvasShared` | Canvas | 共享配置 | 69 |
| 48 | `BkUIxCanvasDeterministic` | Canvas | 确定性 | 77 |
| 49 | `BkUIxCanvasIncremental` | Canvas | 增量更新 | 80 |
| 50 | `BkUIxCanvasVerified` | Canvas | 强校验 | 117 |
| 51 | `BkUIxLayoutCompact` | Layout | 紧凑布局 | 74 |
| 52 | `BkUIxLayoutFast` | Layout | 热路径优先 | 75 |
| 53 | `BkUIxLayoutPooled` | Layout | 池化复用 | 78 |
| 54 | `BkUIxLayoutBatched` | Layout | 批处理 | 73 |
| 55 | `BkUIxLayoutCached` | Layout | 缓存结果 | 93 |
| 56 | `BkUIxLayoutStreamed` | Layout | 流式加载 | 105 |
| 57 | `BkUIxLayoutShared` | Layout | 共享配置 | 69 |
| 58 | `BkUIxLayoutDeterministic` | Layout | 确定性 | 77 |
| 59 | `BkUIxLayoutIncremental` | Layout | 增量更新 | 80 |
| 60 | `BkUIxLayoutVerified` | Layout | 强校验 | 117 |
| 61 | `BkUIxAnchorCompact` | Anchor | 紧凑布局 | 74 |
| 62 | `BkUIxAnchorFast` | Anchor | 热路径优先 | 75 |
| 63 | `BkUIxAnchorPooled` | Anchor | 池化复用 | 78 |
| 64 | `BkUIxAnchorBatched` | Anchor | 批处理 | 73 |
| 65 | `BkUIxAnchorCached` | Anchor | 缓存结果 | 93 |
| 66 | `BkUIxAnchorStreamed` | Anchor | 流式加载 | 105 |
| 67 | `BkUIxAnchorShared` | Anchor | 共享配置 | 69 |
| 68 | `BkUIxAnchorDeterministic` | Anchor | 确定性 | 77 |
| 69 | `BkUIxAnchorIncremental` | Anchor | 增量更新 | 80 |
| 70 | `BkUIxAnchorVerified` | Anchor | 强校验 | 117 |
| 71 | `BkUIxPaddingCompact` | Padding | 紧凑布局 | 74 |
| 72 | `BkUIxPaddingFast` | Padding | 热路径优先 | 75 |
| 73 | `BkUIxPaddingPooled` | Padding | 池化复用 | 78 |
| 74 | `BkUIxPaddingBatched` | Padding | 批处理 | 73 |
| 75 | `BkUIxPaddingCached` | Padding | 缓存结果 | 93 |
| 76 | `BkUIxPaddingStreamed` | Padding | 流式加载 | 105 |
| 77 | `BkUIxPaddingShared` | Padding | 共享配置 | 69 |
| 78 | `BkUIxPaddingDeterministic` | Padding | 确定性 | 77 |
| 79 | `BkUIxPaddingIncremental` | Padding | 增量更新 | 80 |
| 80 | `BkUIxPaddingVerified` | Padding | 强校验 | 117 |
| 81 | `BkUIxScrollCompact` | Scroll | 紧凑布局 | 74 |
| 82 | `BkUIxScrollFast` | Scroll | 热路径优先 | 75 |
| 83 | `BkUIxScrollPooled` | Scroll | 池化复用 | 78 |
| 84 | `BkUIxScrollBatched` | Scroll | 批处理 | 73 |
| 85 | `BkUIxScrollCached` | Scroll | 缓存结果 | 93 |
| 86 | `BkUIxScrollStreamed` | Scroll | 流式加载 | 105 |
| 87 | `BkUIxScrollShared` | Scroll | 共享配置 | 69 |
| 88 | `BkUIxScrollDeterministic` | Scroll | 确定性 | 77 |
| 89 | `BkUIxScrollIncremental` | Scroll | 增量更新 | 80 |
| 90 | `BkUIxScrollVerified` | Scroll | 强校验 | 117 |
| 91 | `BkUIxTooltipCompact` | Tooltip | 紧凑布局 | 74 |
| 92 | `BkUIxTooltipFast` | Tooltip | 热路径优先 | 75 |
| 93 | `BkUIxTooltipPooled` | Tooltip | 池化复用 | 78 |
| 94 | `BkUIxTooltipBatched` | Tooltip | 批处理 | 73 |
| 95 | `BkUIxTooltipCached` | Tooltip | 缓存结果 | 93 |
| 96 | `BkUIxTooltipStreamed` | Tooltip | 流式加载 | 105 |
| 97 | `BkUIxTooltipShared` | Tooltip | 共享配置 | 69 |
| 98 | `BkUIxTooltipDeterministic` | Tooltip | 确定性 | 77 |
| 99 | `BkUIxTooltipIncremental` | Tooltip | 增量更新 | 80 |
| 100 | `BkUIxTooltipVerified` | Tooltip | 强校验 | 117 |
| 101 | `BkUIxInputFieldCompact` | InputField | 紧凑布局 | 74 |
| 102 | `BkUIxInputFieldFast` | InputField | 热路径优先 | 75 |
| 103 | `BkUIxInputFieldPooled` | InputField | 池化复用 | 78 |
| 104 | `BkUIxInputFieldBatched` | InputField | 批处理 | 73 |
| 105 | `BkUIxInputFieldCached` | InputField | 缓存结果 | 93 |
| 106 | `BkUIxInputFieldStreamed` | InputField | 流式加载 | 105 |
| 107 | `BkUIxInputFieldShared` | InputField | 共享配置 | 69 |
| 108 | `BkUIxInputFieldDeterministic` | InputField | 确定性 | 77 |
| 109 | `BkUIxInputFieldIncremental` | InputField | 增量更新 | 80 |
| 110 | `BkUIxInputFieldVerified` | InputField | 强校验 | 117 |
| 111 | `BkUIxImageCompact` | Image | 紧凑布局 | 74 |
| 112 | `BkUIxImageFast` | Image | 热路径优先 | 75 |
| 113 | `BkUIxImagePooled` | Image | 池化复用 | 78 |
| 114 | `BkUIxImageBatched` | Image | 批处理 | 73 |
| 115 | `BkUIxImageCached` | Image | 缓存结果 | 93 |
| 116 | `BkUIxImageStreamed` | Image | 流式加载 | 105 |
| 117 | `BkUIxImageShared` | Image | 共享配置 | 69 |
| 118 | `BkUIxImageDeterministic` | Image | 确定性 | 77 |
| 119 | `BkUIxImageIncremental` | Image | 增量更新 | 80 |
| 120 | `BkUIxImageVerified` | Image | 强校验 | 117 |
| 121 | `BkUIxToggleCompact` | Toggle | 紧凑布局 | 74 |
| 122 | `BkUIxToggleFast` | Toggle | 热路径优先 | 75 |
| 123 | `BkUIxTogglePooled` | Toggle | 池化复用 | 78 |
| 124 | `BkUIxToggleBatched` | Toggle | 批处理 | 73 |
| 125 | `BkUIxToggleCached` | Toggle | 缓存结果 | 93 |
| 126 | `BkUIxToggleStreamed` | Toggle | 流式加载 | 105 |
| 127 | `BkUIxToggleShared` | Toggle | 共享配置 | 69 |
| 128 | `BkUIxToggleDeterministic` | Toggle | 确定性 | 77 |
| 129 | `BkUIxToggleIncremental` | Toggle | 增量更新 | 80 |
| 130 | `BkUIxToggleVerified` | Toggle | 强校验 | 117 |
| 131 | `BkUIxDropdownCompact` | Dropdown | 紧凑布局 | 74 |
| 132 | `BkUIxDropdownFast` | Dropdown | 热路径优先 | 75 |
| 133 | `BkUIxDropdownPooled` | Dropdown | 池化复用 | 78 |
| 134 | `BkUIxDropdownBatched` | Dropdown | 批处理 | 73 |
| 135 | `BkUIxDropdownCached` | Dropdown | 缓存结果 | 93 |
| 136 | `BkUIxDropdownStreamed` | Dropdown | 流式加载 | 105 |
| 137 | `BkUIxDropdownShared` | Dropdown | 共享配置 | 69 |
| 138 | `BkUIxDropdownDeterministic` | Dropdown | 确定性 | 77 |
| 139 | `BkUIxDropdownIncremental` | Dropdown | 增量更新 | 80 |
| 140 | `BkUIxDropdownVerified` | Dropdown | 强校验 | 117 |
| 141 | `BkUIxCursorCompact` | Cursor | 紧凑布局 | 74 |
| 142 | `BkUIxCursorFast` | Cursor | 热路径优先 | 75 |
| 143 | `BkUIxCursorPooled` | Cursor | 池化复用 | 78 |
| 144 | `BkUIxCursorBatched` | Cursor | 批处理 | 73 |
| 145 | `BkUIxCursorCached` | Cursor | 缓存结果 | 93 |
| 146 | `BkUIxCursorStreamed` | Cursor | 流式加载 | 105 |
| 147 | `BkUIxCursorShared` | Cursor | 共享配置 | 69 |
| 148 | `BkUIxCursorDeterministic` | Cursor | 确定性 | 77 |
| 149 | `BkUIxCursorIncremental` | Cursor | 增量更新 | 80 |
| 150 | `BkUIxCursorVerified` | Cursor | 强校验 | 117 |
| 151 | `BkUIxThemeCompact` | Theme | 紧凑布局 | 74 |
| 152 | `BkUIxThemeFast` | Theme | 热路径优先 | 75 |
| 153 | `BkUIxThemePooled` | Theme | 池化复用 | 78 |
| 154 | `BkUIxThemeBatched` | Theme | 批处理 | 73 |
| 155 | `BkUIxThemeCached` | Theme | 缓存结果 | 93 |
| 156 | `BkUIxThemeStreamed` | Theme | 流式加载 | 105 |
| 157 | `BkUIxThemeShared` | Theme | 共享配置 | 69 |
| 158 | `BkUIxThemeDeterministic` | Theme | 确定性 | 77 |
| 159 | `BkUIxThemeIncremental` | Theme | 增量更新 | 80 |
| 160 | `BkUIxThemeVerified` | Theme | 强校验 | 117 |
| 161 | `BkUIxTransitionCompact` | Transition | 紧凑布局 | 74 |
| 162 | `BkUIxTransitionFast` | Transition | 热路径优先 | 75 |
| 163 | `BkUIxTransitionPooled` | Transition | 池化复用 | 78 |
| 164 | `BkUIxTransitionBatched` | Transition | 批处理 | 73 |
| 165 | `BkUIxTransitionCached` | Transition | 缓存结果 | 93 |
| 166 | `BkUIxTransitionStreamed` | Transition | 流式加载 | 105 |
| 167 | `BkUIxTransitionShared` | Transition | 共享配置 | 69 |
| 168 | `BkUIxTransitionDeterministic` | Transition | 确定性 | 77 |
| 169 | `BkUIxTransitionIncremental` | Transition | 增量更新 | 80 |
| 170 | `BkUIxTransitionVerified` | Transition | 强校验 | 117 |
| 171 | `BkUIxModalCompact` | Modal | 紧凑布局 | 74 |
| 172 | `BkUIxModalFast` | Modal | 热路径优先 | 75 |
| 173 | `BkUIxModalPooled` | Modal | 池化复用 | 78 |
| 174 | `BkUIxModalBatched` | Modal | 批处理 | 73 |
| 175 | `BkUIxModalCached` | Modal | 缓存结果 | 93 |
| 176 | `BkUIxModalStreamed` | Modal | 流式加载 | 105 |
| 177 | `BkUIxModalShared` | Modal | 共享配置 | 69 |
| 178 | `BkUIxModalDeterministic` | Modal | 确定性 | 77 |
| 179 | `BkUIxModalIncremental` | Modal | 增量更新 | 80 |
| 180 | `BkUIxModalVerified` | Modal | 强校验 | 117 |
| 181 | `BkUIxBindingCompact` | Binding | 紧凑布局 | 74 |
| 182 | `BkUIxBindingFast` | Binding | 热路径优先 | 75 |
| 183 | `BkUIxBindingPooled` | Binding | 池化复用 | 78 |
| 184 | `BkUIxBindingBatched` | Binding | 批处理 | 73 |
| 185 | `BkUIxBindingCached` | Binding | 缓存结果 | 93 |
| 186 | `BkUIxBindingStreamed` | Binding | 流式加载 | 105 |
| 187 | `BkUIxBindingShared` | Binding | 共享配置 | 69 |
| 188 | `BkUIxBindingDeterministic` | Binding | 确定性 | 77 |
| 189 | `BkUIxBindingIncremental` | Binding | 增量更新 | 80 |
| 190 | `BkUIxBindingVerified` | Binding | 强校验 | 117 |
| 191 | `BkUIxFocusCompact` | Focus | 紧凑布局 | 74 |
| 192 | `BkUIxFocusFast` | Focus | 热路径优先 | 75 |
| 193 | `BkUIxFocusPooled` | Focus | 池化复用 | 78 |
| 194 | `BkUIxFocusBatched` | Focus | 批处理 | 73 |
| 195 | `BkUIxFocusCached` | Focus | 缓存结果 | 93 |
| 196 | `BkUIxFocusStreamed` | Focus | 流式加载 | 105 |
| 197 | `BkUIxFocusShared` | Focus | 共享配置 | 69 |
| 198 | `BkUIxFocusDeterministic` | Focus | 确定性 | 77 |
| 199 | `BkUIxFocusIncremental` | Focus | 增量更新 | 80 |
| 200 | `BkUIxFocusVerified` | Focus | 强校验 | 117 |

## 逐组件规格

### `BkUIxPanelCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267066082247822`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelCompact
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62240178841869`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelFast
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233908070021050`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelPooled
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188308763006147`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131989254037934`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272507771973424`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`254612692587149`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelShared
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154559605011923`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268157606862831`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPanelVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Panel / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88764440748398`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPanelVerified
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255753801809079`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73721318336713`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelFast
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243384981481591`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelPooled
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`120836699102830`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelBatched
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1438417314160`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelCached
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47260709008062`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243324509843685`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelShared
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129816207206842`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelDeterministic
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69041424989403`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLabelVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Label / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61472894244158`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLabelVerified
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268609184443689`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonCompact
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66281454531794`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonFast
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49308648024964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonPooled
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`105268542515364`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonBatched
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14740605633303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonCached
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153687213937787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonStreamed
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5710463361879`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonShared
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104639491712545`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonDeterministic
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203662215562260`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxButtonVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Button / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89773191307919`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxButtonVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149169157965477`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderCompact
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35818394722951`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101410591040235`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderPooled
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126440114617803`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21857344493346`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderCached
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243528660148826`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91730155754553`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderShared
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69722689118004`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85131088003021`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxSliderVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Slider / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139176773131962`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxSliderVerified
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186058020952211`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168969129072804`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasFast
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41903943681301`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18632685072855`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71342317140122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209832624794842`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100011322164726`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56089455841697`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115803216806788`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasIncremental
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCanvasVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Canvas / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203178609391247`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCanvasVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`179217669504080`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutCompact
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`143994143956614`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138123552589238`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutPooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243366554925435`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutBatched
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238602707611323`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutCached
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204616397447695`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutStreamed
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116728916095228`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutShared
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225853357988464`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutDeterministic
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`252376850107332`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxLayoutVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Layout / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22286738390629`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxLayoutVerified
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78243691743511`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorCompact
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138778440186316`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`193683564466813`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163082188572931`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorBatched
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185044797603488`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25672153878942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199388058661292`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorShared
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13891029922806`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorDeterministic
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`120867891170948`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorIncremental
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxAnchorVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Anchor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139278361452163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxAnchorVerified
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23036159856448`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingCompact
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149808992764163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingFast
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218417248667959`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingPooled
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271301639662533`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingBatched
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`148464275540301`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingCached
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18502688702194`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132485815157573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingShared
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235512490952198`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingDeterministic
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99212025956621`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxPaddingVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Padding / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248032271986281`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxPaddingVerified
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267034501574677`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollCompact
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`266396718891813`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollFast
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272114661378834`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132572829150366`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollBatched
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242040278718844`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollCached
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221882069271258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233234871512271`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollShared
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245509419610400`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollDeterministic
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136637488381308`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollIncremental
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxScrollVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Scroll / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119116130084523`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxScrollVerified
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27800605993956`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipCompact
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178593083180894`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipFast
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101009230568207`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipPooled
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230485519184058`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipBatched
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36342043586882`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126951052504156`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56335625452644`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`123794353281911`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170425860351511`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipIncremental
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTooltipVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Tooltip / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272778341179853`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTooltipVerified
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2787356124486`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldCompact
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174287252473936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203822758883584`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldPooled
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172530763446650`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251432728725644`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10558614477400`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldStreamed
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251555766696306`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74545444313627`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112487402236063`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldIncremental
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxInputFieldVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：InputField / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90908337366737`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxInputFieldVerified
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198807681583541`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageCompact
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218152312417420`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageFast
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImagePooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236025208410267`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImagePooled
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192701781623932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264459857663131`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageCached
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35106731457437`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageStreamed
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29512081532102`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageShared
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160419373579392`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2652638700039`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxImageVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Image / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147841098403629`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxImageVerified
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177317878873523`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204307660609710`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTogglePooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221412187499448`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTogglePooled
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`281250198219551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`4511261568269`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleCached
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146898329102678`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80503971723614`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleShared
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236495280391526`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleDeterministic
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78154889789608`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleIncremental
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxToggleVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Toggle / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215706806636620`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxToggleVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98270262802200`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownCompact
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`102584929558891`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165371507548784`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownPooled
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250502460261182`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43743690610918`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownCached
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40216298886271`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownStreamed
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267173077721377`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownShared
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240663375780457`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownDeterministic
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38715139459453`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxDropdownVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Dropdown / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`669046395379`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxDropdownVerified
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92845335699711`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104190049508878`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorFast
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139236510242610`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`1215605578389`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorBatched
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41186730630537`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorCached
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28568905597421`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorStreamed
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130966881984358`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorShared
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`280780749835716`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorDeterministic
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106146386550339`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorIncremental
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxCursorVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Cursor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259029628102168`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxCursorVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233907807161067`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeCompact
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54169340056296`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeFast
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemePooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86214534772490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemePooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42853259509490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeBatched
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`32367430521430`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeCached
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98468812902878`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeStreamed
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273860295989232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250195344754721`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38613129061398`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeIncremental
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxThemeVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Theme / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96864839258161`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxThemeVerified
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84448190057231`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33420244039205`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionFast
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226830411566310`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionPooled
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243550202209576`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191273567167673`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionCached
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113783014461142`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionStreamed
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140126415763698`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98623050917607`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionDeterministic
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14367375759605`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxTransitionVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Transition / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74908138025555`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxTransitionVerified
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9784291283192`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalCompact
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249448148196382`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalFast
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267589168608251`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalPooled
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183906662620801`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalBatched
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141599852631308`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202510191763053`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalStreamed
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61112897908571`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalShared
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104404167592685`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalDeterministic
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110108418316877`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxModalVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Modal / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46540879595734`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxModalVerified
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154330525590`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingCompact
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`220802510164602`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingFast
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`231131740604689`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingPooled
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236943920590936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingBatched
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24409192616858`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingCached
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139849207119066`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingStreamed
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251341744149096`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingShared
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14250431627639`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194424122167901`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingIncremental
Duration=0.2f
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxBindingVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Binding / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163111609153372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxBindingVerified
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusCompact`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`222148301948507`（用于校验目录与实现同源）
- 登记预算：CPU ticks `74`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.444%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusCompact
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `74/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusFast`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185960257802263`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusFast
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
Interactive=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusPooled`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17063511295862`（用于校验目录与实现同源）
- 登记预算：CPU ticks `78`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.468%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `Duration` | `float` | `0.2f` | s | 0f .. 10f | Dynamics | 过渡时长 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Duration`：默认值 `0.2f`，序列化键 `Duration`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusPooled
Opacity=1f
Quality=2
Width=100f
Duration=0.2f
Version=1
Padding=4f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `78/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusBatched`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17474236741259`（用于校验目录与实现同源）
- 登记预算：CPU ticks `73`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.438%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusBatched
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `73/88/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusCached`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36845165057180`（用于校验目录与实现同源）
- 登记预算：CPU ticks `93`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.558%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusCached
Interactive=true
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `93/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusStreamed`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167532111194267`（用于校验目录与实现同源）
- 登记预算：CPU ticks `105`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.63%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusStreamed
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `105/88/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusShared`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121212491456502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusShared
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusDeterministic`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`207800573903603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Width` | `float` | `100f` | px | 0f .. 8192f | Layout | 宽度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Width`：默认值 `100f`，序列化键 `Width`，校验规则 范围 0f .. 8192f，分组 Layout。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusDeterministic
Tag=""
Order=0
Value=0f
Opacity=1f
Quality=2
Width=100f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusIncremental`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`118414655670133`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Order` | `int` | `0` | - | 0 .. 65535 | Scheduling | 绘制顺序 |
| `Value` | `float` | `0f` | - | 0f .. 1f | Data | 归一化取值 |
| `Opacity` | `float` | `1f` | - | 0f .. 1f | Style | 不透明度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Order`：默认值 `0`，序列化键 `Order`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Value`：默认值 `0f`，序列化键 `Value`，校验规则 范围 0f .. 1f，分组 Data。
- `Opacity`：默认值 `1f`，序列化键 `Opacity`，校验规则 范围 0f .. 1f，分组 Style。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusIncremental
Height=40f
Priority=0
Tag=""
Order=0
Value=0f
Opacity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `80/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkUIxFocusVerified`

- 命名空间：`YamaEngine.Bricks.UI`
- 概念 / 变体：Focus / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`UIBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194947929724618`（用于校验目录与实现同源）
- 登记预算：CPU ticks `117`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.702%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Padding` | `float` | `4f` | px | 0f .. 256f | Layout | 内边距 |
| `Interactive` | `bool` | `true` | - | 0 .. 0 | Data | 可交互 |
| `Height` | `float` | `40f` | px | 0f .. 8192f | Layout | 高度 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 输入优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Padding`：默认值 `4f`，序列化键 `Padding`，校验规则 范围 0f .. 256f，分组 Layout。
- `Interactive`：默认值 `true`，序列化键 `Interactive`，校验规则 无范围约束，分组 Data。
- `Height`：默认值 `40f`，序列化键 `Height`，校验规则 范围 0f .. 8192f，分组 Layout。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkUIxFocusVerified
Version=1
Padding=4f
Interactive=true
Height=40f
Priority=0
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `117/80/24`。
- 对应回归用例：`TestBrick_UI_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

