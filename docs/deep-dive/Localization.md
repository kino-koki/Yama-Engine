# 深度说明 · Localization

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 77 |
| 公开/受保护成员 | 544 |
| 源码行数 | 5968 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 10 |
| 平均成员/类型 | 7.06 |

---

## 结构画像

本组共 77 个类型声明，类型形态分布：`class` 56、`enum` 20、`interface` 1。
公开/受保护成员 544 个，平均每个类型 7.06 个。
命名空间分布：`YamaEngine.Localization` 77。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Localization/StringTableSystem.cs` | 1046 | 7 | 100 |
| `YamaEngine/Localization/LocalizationCoreSystem.cs` | 937 | 10 | 76 |
| `YamaEngine/Localization/LocalizationEditorSystem.cs` | 888 | 17 | 119 |
| `YamaEngine/Localization/LocalizationAssetSystem.cs` | 679 | 10 | 95 |
| `YamaEngine/Localization/PluralRulesSystem.cs` | 639 | 5 | 27 |
| `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 623 | 12 | 54 |
| `YamaEngine/Localization/RTLTextSystem.cs` | 616 | 12 | 45 |
| `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 540 | 4 | 28 |

## 行数最高的十个文件

- `YamaEngine/Localization/StringTableSystem.cs` — 1046 行
- `YamaEngine/Localization/LocalizationCoreSystem.cs` — 937 行
- `YamaEngine/Localization/LocalizationEditorSystem.cs` — 888 行
- `YamaEngine/Localization/LocalizationAssetSystem.cs` — 679 行
- `YamaEngine/Localization/PluralRulesSystem.cs` — 639 行
- `YamaEngine/Localization/AdvancedLocalizationSystem.cs` — 623 行
- `YamaEngine/Localization/RTLTextSystem.cs` — 616 行
- `YamaEngine/Localization/LocalizationBuildPipeline.cs` — 540 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 77 |
| `System.Linq` | 77 |
| `System.Text` | 35 |
| `System.IO` | 33 |
| `System.Globalization` | 22 |
| `System.Text.RegularExpressions` | 19 |
| `System.Xml.Linq` | 12 |
| `System.Numerics` | 12 |
| `System.Text.Json` | 11 |
| `System.Threading` | 10 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Localization.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `TextDirection` | `enum` | 0 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 14 |
| `PluralCategory` | `enum` | 0 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 22 |
| `PluralRules` | `class` | 8 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 35 |
| `FormatString` | `class` | 2 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 127 |
| `TranslationStatus` | `enum` | 0 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 214 |
| `TranslationEntry` | `class` | 8 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 222 |
| `FontFallbackChain` | `class` | 2 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 240 |
| `LocaleCultureInfo` | `class` | 15 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 256 |
| `LocaleData` | `class` | 6 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 279 |
| `ImportFormat` | `enum` | 0 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 304 |
| `LocaleAssetImporter` | `class` | 6 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 314 |
| `LocalizationLivePreview` | `class` | 7 | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 573 |
| `LocalizationAssetType` | `enum` | 0 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 24 |
| `AssetFallbackStrategy` | `enum` | 0 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 43 |
| `LocalizationAsset` | `class` | 10 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 57 |
| `LocalizedTextAsset` | `class` | 13 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 104 |
| `LocalizedAudioAsset` | `class` | 11 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 204 |
| `LocalizedImageAsset` | `class` | 10 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 263 |
| `LocalizedVideoAsset` | `class` | 11 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 314 |
| `LocalizedFontAsset` | `class` | 11 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 367 |
| `FontConfig` | `class` | 10 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 438 |
| `LocalizationAssetRegistry` | `class` | 19 | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 483 |
| `LocalizationBuildResult` | `enum` | 0 | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 25 |
| `LocalizationBuildConfig` | `class` | 10 | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 38 |
| `LocalizationBuildPipeline` | `class` | 4 | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 79 |
| `LocalizationBuildReport` | `class` | 14 | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 486 |
| `TextDirectionType` | `enum` | 0 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 25 |
| `LanguageSwitchStrategy` | `enum` | 0 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 38 |
| `LocalizationPriority` | `enum` | 0 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 51 |
| `Locale` | `class` | 19 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 67 |
| `LanguageDetectionPriority` | `enum` | 0 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 158 |
| `HotReloadState` | `enum` | 0 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 171 |
| `LanguageChangedEventArgs` | `class` | 5 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 190 |
| `HotReloadStateChangedEventArgs` | `class` | 5 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 215 |
| `LocalizationManager` | `class` | 38 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 250 |
| `LocalizationManagerStats` | `class` | 9 | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 922 |
| `ApprovalState` | `enum` | 0 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 22 |
| `LocalizationDashboard` | `class` | 10 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 45 |
| `LocaleOverview` | `class` | 8 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 145 |
| `TranslationWorkspace` | `class` | 14 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 167 |
| `TranslationFilter` | `class` | 5 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 307 |
| `TranslationMemory` | `class` | 13 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 334 |
| `TranslationMemoryEntry` | `class` | 6 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 505 |
| `TranslationMemorySuggestion` | `class` | 7 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 516 |
| `IMachineTranslator` | `interface` | 0 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 537 |
| `PlaceholderTranslator` | `class` | 5 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 559 |
| `Glossary` | `class` | 11 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 588 |
| `GlossaryTerm` | `class` | 6 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 717 |
| `GlossaryMatch` | `class` | 4 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 739 |
| `GlossaryConsistencyIssue` | `class` | 4 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 748 |
| `GlossaryIssueType` | `enum` | 0 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 758 |
| `TranslationApproval` | `class` | 10 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 775 |
| `ApprovalRecord` | `class` | 16 | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 869 |
| `PluralForm` | `enum` | 0 | `YamaEngine/Localization/PluralRulesSystem.cs` | 22 |
| `PluralRule` | `class` | 6 | `YamaEngine/Localization/PluralRulesSystem.cs` | 47 |
| `PluralRuleSet` | `class` | 7 | `YamaEngine/Localization/PluralRulesSystem.cs` | 88 |
| `PluralRulesRegistry` | `class` | 8 | `YamaEngine/Localization/PluralRulesSystem.cs` | 156 |
| `PluralFormatter` | `class` | 6 | `YamaEngine/Localization/PluralRulesSystem.cs` | 571 |
| `ParagraphDirection` | `enum` | 0 | `YamaEngine/Localization/RTLTextSystem.cs` | 24 |
| `NumberSystem` | `enum` | 0 | `YamaEngine/Localization/RTLTextSystem.cs` | 37 |
| `BidiCharacterType` | `enum` | 0 | `YamaEngine/Localization/RTLTextSystem.cs` | 56 |
| `BidiCharacterClassifier` | `class` | 10 | `YamaEngine/Localization/RTLTextSystem.cs` | 86 |
| `BidiTextAnalyzer` | `class` | 6 | `YamaEngine/Localization/RTLTextSystem.cs` | 191 |
| `BidiRun` | `class` | 4 | `YamaEngine/Localization/RTLTextSystem.cs` | 313 |
| `NumberConverter` | `class` | 3 | `YamaEngine/Localization/RTLTextSystem.cs` | 333 |
| `RTLLayoutHelper` | `class` | 6 | `YamaEngine/Localization/RTLTextSystem.cs` | 410 |
| `HorizontalAlignment` | `enum` | 0 | `YamaEngine/Localization/RTLTextSystem.cs` | 469 |
| `Thickness` | `class` | 4 | `YamaEngine/Localization/RTLTextSystem.cs` | 478 |
| `RTLTextProcessor` | `class` | 8 | `YamaEngine/Localization/RTLTextSystem.cs` | 493 |
| `RTLLayoutAdjustment` | `class` | 4 | `YamaEngine/Localization/RTLTextSystem.cs` | 602 |
| `StringEntryState` | `enum` | 0 | `YamaEngine/Localization/StringTableSystem.cs` | 28 |
| `StringTableEntry` | `class` | 16 | `YamaEngine/Localization/StringTableSystem.cs` | 48 |
| `StringTable` | `class` | 26 | `YamaEngine/Localization/StringTableSystem.cs` | 103 |
| `StringTableCollection` | `class` | 29 | `YamaEngine/Localization/StringTableSystem.cs` | 288 |
| `CoverageReport` | `class` | 12 | `YamaEngine/Localization/StringTableSystem.cs` | 698 |
| `StringTableRegistry` | `class` | 15 | `YamaEngine/Localization/StringTableSystem.cs` | 754 |
| `StringFormatter` | `class` | 2 | `YamaEngine/Localization/StringTableSystem.cs` | 939 |
