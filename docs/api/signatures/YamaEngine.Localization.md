# 签名倒排索引 · `YamaEngine.Localization`

> 544 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 544 |
| 不同成员名 | 438 |
| 涉及类型 | 56 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddEntry` | `TranslationMemory` | `void AddEntry(string sourceText, string translatedText,` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 362 |
| `AddOrUpdate` | `TranslationMemory` | `void AddOrUpdate(TranslationEntry entry)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 430 |
| `AddRule` | `PluralRuleSet` | `void AddRule(PluralRule rule)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 108 |
| `AddTable` | `StringTableCollection` | `void AddTable(StringTable table)` | `YamaEngine/Localization/StringTableSystem.cs` | 350 |
| `AddTerm` | `Glossary` | `void AddTerm(GlossaryTerm term)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 610 |
| `AllKeys` | `StringTableCollection` | `IEnumerable<string> AllKeys` | `YamaEngine/Localization/StringTableSystem.cs` | 315 |
| `AnalyzeRuns` | `BidiTextAnalyzer` | `static List<BidiRun> AnalyzeRuns(string text, TextDirectionType baseDirection)` | `YamaEngine/Localization/RTLTextSystem.cs` | 217 |
| `ApplyFilter` | `TranslationWorkspace` | `void ApplyFilter()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 200 |
| `ApprovalComment` | `ApprovalRecord` | `string? ApprovalComment` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 885 |
| `ApprovalCompleted` | `TranslationApproval` | `event EventHandler<ApprovalRecord>? ApprovalCompleted` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 785 |
| `Approve` | `TranslationApproval` | `ApprovalRecord Approve(string recordId, string approver,` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 837 |
| `ApprovedAt` | `ApprovalRecord` | `DateTime? ApprovedAt` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 882 |
| `ApprovedCount` | `CoverageReport` | `int ApprovedCount` | `YamaEngine/Localization/StringTableSystem.cs` | 725 |
| `Approver` | `ApprovalRecord` | `string? Approver` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 878 |
| `ArabicRule` | `PluralRules` | `static PluralCategory ArabicRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 87 |
| `AssetCount` | `LocalizationAssetRegistry` | `int AssetCount` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 545 |
| `AssetId` | `LocalizationAsset` | `string AssetId` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 60 |
| `AssetRegistered` | `LocalizationAssetRegistry` | `event EventHandler<LocalizationAsset>? AssetRegistered` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 499 |
| `AssetType` | `LocalizationAsset` | `abstract LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 63 |
| `AssetType` | `LocalizedAudioAsset` | `override LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 206 |
| `AssetType` | `LocalizedFontAsset` | `override LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 369 |
| `AssetType` | `LocalizedImageAsset` | `override LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 265 |
| `AssetType` | `LocalizedTextAsset` | `override LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 106 |
| `AssetType` | `LocalizedVideoAsset` | `override LocalizationAssetType AssetType` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 316 |
| `AssetUnregistered` | `LocalizationAssetRegistry` | `event EventHandler<string>? AssetUnregistered` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 500 |
| `Author` | `TranslationEntry` | `string? Author` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 231 |
| `BaseKeys` | `StringTableCollection` | `IEnumerable<string> BaseKeys` | `YamaEngine/Localization/StringTableSystem.cs` | 309 |
| `BeginPreview` | `LocalizationLivePreview` | `void BeginPreview(string locale)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 588 |
| `Bottom` | `Thickness` | `float Bottom` | `YamaEngine/Localization/RTLTextSystem.cs` | 483 |
| `Build` | `LocalizationBuildPipeline` | `LocalizationBuildResult Build(LocalizationBuildConfig config)` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 96 |
| `BuildCompleted` | `LocalizationBuildPipeline` | `event EventHandler<LocalizationBuildReport>? BuildCompleted` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 85 |
| `BuildProgress` | `LocalizationBuildPipeline` | `event EventHandler<string>? BuildProgress` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 82 |
| `CacheEnabled` | `LocalizedTextAsset` | `bool CacheEnabled` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 126 |
| `CaseSensitive` | `GlossaryTerm` | `bool CaseSensitive` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 735 |
| `Category` | `GlossaryTerm` | `string Category` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 726 |
| `CharacterSpacing` | `FontConfig` | `float CharacterSpacing` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 462 |
| `CheckConsistency` | `Glossary` | `List<GlossaryConsistencyIssue> CheckConsistency(` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 679 |
| `ChineseRule` | `PluralRules` | `static PluralCategory ChineseRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 70 |
| `Classify` | `BidiCharacterClassifier` | `static BidiCharacterType Classify(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 89 |
| `Clear` | `StringTable` | `void Clear()` | `YamaEngine/Localization/StringTableSystem.cs` | 226 |
| `ClearCache` | `LocalizedTextAsset` | `void ClearCache()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 194 |
| `ClearCodeOverrides` | `LocalizationManager` | `void ClearCodeOverrides()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 854 |
| `CodeOverrideCount` | `LocalizationManagerStats` | `int CodeOverrideCount` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 931 |
| `CollectionCount` | `StringTableRegistry` | `int CollectionCount` | `YamaEngine/Localization/StringTableSystem.cs` | 807 |
| `CollectionId` | `ApprovalRecord` | `string CollectionId` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 872 |
| `CollectionId` | `StringTableCollection` | `string CollectionId` | `YamaEngine/Localization/StringTableSystem.cs` | 291 |
| `CollectionModified` | `StringTableCollection` | `event EventHandler? CollectionModified` | `YamaEngine/Localization/StringTableSystem.cs` | 332 |
| `CollectionRegistered` | `StringTableRegistry` | `event EventHandler<StringTableCollection>? CollectionRegistered` | `YamaEngine/Localization/StringTableSystem.cs` | 767 |
| `CollectionRemoved` | `StringTableRegistry` | `event EventHandler<string>? CollectionRemoved` | `YamaEngine/Localization/StringTableSystem.cs` | 768 |
| `Comment` | `ApprovalRecord` | `string? Comment` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 883 |
| `Comment` | `StringTableEntry` | `string? Comment` | `YamaEngine/Localization/StringTableSystem.cs` | 69 |
| `Comment` | `TranslationEntry` | `string? Comment` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 229 |
| `CompareTo` | `Locale` | `int CompareTo(Locale? other)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 138 |
| `CompressPackages` | `LocalizationBuildConfig` | `bool CompressPackages` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 68 |
| `ComputeLayoutAdjustment` | `RTLTextProcessor` | `RTLLayoutAdjustment ComputeLayoutAdjustment(` | `YamaEngine/Localization/RTLTextSystem.cs` | 581 |
| `Config` | `LocalizationBuildReport` | `LocalizationBuildConfig Config` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 489 |
| `ContainerWidth` | `RTLLayoutAdjustment` | `float ContainerWidth` | `YamaEngine/Localization/RTLTextSystem.cs` | 608 |
| `Contains` | `StringTable` | `bool Contains(string key)` | `YamaEngine/Localization/StringTableSystem.cs` | 212 |
| `ContainsLTR` | `BidiTextAnalyzer` | `static bool ContainsLTR(string text)` | `YamaEngine/Localization/RTLTextSystem.cs` | 294 |
| `ContainsRTL` | `BidiTextAnalyzer` | `static bool ContainsRTL(string text)` | `YamaEngine/Localization/RTLTextSystem.cs` | 287 |
| `Context` | `StringTableEntry` | `string? Context` | `YamaEngine/Localization/StringTableSystem.cs` | 75 |
| `Context` | `TranslationEntry` | `string? Context` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 227 |
| `Context` | `TranslationMemoryEntry` | `string? Context` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 511 |
| `Context` | `TranslationMemorySuggestion` | `string? Context` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 521 |
| `ConvertDigits` | `NumberConverter` | `static string ConvertDigits(string text, NumberSystem targetSystem)` | `YamaEngine/Localization/RTLTextSystem.cs` | 369 |
| `ConvertDigitsForLocale` | `NumberConverter` | `static string ConvertDigitsForLocale(string text, string localeTag)` | `YamaEngine/Localization/RTLTextSystem.cs` | 395 |
| `Count` | `Glossary` | `int Count` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 601 |
| `Count` | `StringTable` | `int Count` | `YamaEngine/Localization/StringTableSystem.cs` | 118 |
| `Count` | `TranslationMemory` | `int Count` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 356 |
| `Coverage` | `LocaleOverview` | `float Coverage` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 152 |
| `CoveragePercent` | `CoverageReport` | `float CoveragePercent` | `YamaEngine/Localization/StringTableSystem.cs` | 728 |
| `CoveragePercent` | `LocaleOverview` | `float CoveragePercent` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 153 |
| `CoverageRatio` | `CoverageReport` | `float CoverageRatio` | `YamaEngine/Localization/StringTableSystem.cs` | 716 |
| `CoverageReport` | `CoverageReport` | `CoverageReport(string localeTag, int totalKeys, int translatedCount,` | `YamaEngine/Localization/StringTableSystem.cs` | 730 |
| `CreateAudioAsset` | `LocalizationAssetRegistry` | `LocalizedAudioAsset CreateAudioAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 648 |
| `CreateFontAsset` | `LocalizationAssetRegistry` | `LocalizedFontAsset CreateFontAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 672 |
| `CreateImageAsset` | `LocalizationAssetRegistry` | `LocalizedImageAsset CreateImageAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 656 |
| `CreateTextAsset` | `LocalizationAssetRegistry` | `LocalizedTextAsset CreateTextAsset(string assetId,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 638 |
| `CreateVideoAsset` | `LocalizationAssetRegistry` | `LocalizedVideoAsset CreateVideoAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 664 |
| `CriticalMissingCount` | `CoverageReport` | `int CriticalMissingCount` | `YamaEngine/Localization/StringTableSystem.cs` | 713 |
| `CriticalMissingCount` | `LocaleOverview` | `int CriticalMissingCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 151 |
| `CriticalOnly` | `TranslationFilter` | `bool CriticalOnly` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 316 |
| `Culture` | `Locale` | `CultureInfo? Culture` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 91 |
| `Culture` | `LocaleData` | `LocaleCultureInfo Culture` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 284 |
| `CurrencyFormat` | `LocaleCultureInfo` | `string CurrencyFormat` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 267 |
| `CurrencySymbol` | `LocaleCultureInfo` | `string CurrencySymbol` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 266 |
| `CurrentCollection` | `TranslationWorkspace` | `StringTableCollection? CurrentCollection` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 173 |
| `CurrentDirection` | `RTLTextProcessor` | `TextDirectionType CurrentDirection` | `YamaEngine/Localization/RTLTextSystem.cs` | 505 |
| `CurrentEntry` | `TranslationWorkspace` | `StringTableEntry? CurrentEntry` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 264 |
| `CurrentLocale` | `LocalizationManager` | `Locale CurrentLocale` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 286 |
| `CurrentLocaleTag` | `LocalizationManagerStats` | `string CurrentLocaleTag` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 925 |
| `CurrentReport` | `LocalizationBuildPipeline` | `LocalizationBuildReport? CurrentReport` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 90 |
| `DataRefreshed` | `LocalizationDashboard` | `event EventHandler? DataRefreshed` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 48 |
| `DateFormat` | `LocaleCultureInfo` | `string DateFormat` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 262 |
| `DefaultFallbackLocale` | `LocalizationAssetRegistry` | `string DefaultFallbackLocale` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 496 |
| `DefaultLocale` | `LocalizationManager` | `Locale DefaultLocale` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 289 |
| `DefaultLocaleTag` | `LocalizationManagerStats` | `string DefaultLocaleTag` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 926 |
| `Description` | `GlossaryConsistencyIssue` | `string Description` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 752 |
| `Description` | `GlossaryTerm` | `string? Description` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 729 |
| `Description` | `LocalizationAsset` | `string? Description` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 69 |
| `Description` | `StringTable` | `string? Description` | `YamaEngine/Localization/StringTableSystem.cs` | 115 |
| `Description` | `StringTableCollection` | `string? Description` | `YamaEngine/Localization/StringTableSystem.cs` | 297 |
| `DetectDirection` | `BidiTextAnalyzer` | `static TextDirectionType DetectDirection(string text)` | `YamaEngine/Localization/RTLTextSystem.cs` | 197 |
| `DetectLanguage` | `LocalizationManager` | `Locale DetectLanguage()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 651 |
| `DetectLanguage` | `PlaceholderTranslator` | `string DetectLanguage(string text)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 574 |
| `DetectTextDirection` | `RTLTextProcessor` | `TextDirectionType DetectTextDirection(string text, string localeTag)` | `YamaEngine/Localization/RTLTextSystem.cs` | 547 |
| `Direction` | `BidiRun` | `TextDirectionType Direction` | `YamaEngine/Localization/RTLTextSystem.cs` | 318 |
| `Direction` | `Locale` | `TextDirectionType Direction` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 85 |
| `Direction` | `LocaleCultureInfo` | `TextDirection Direction` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 261 |
| `DisplayName` | `Locale` | `string DisplayName` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 79 |
| `DisplayName` | `LocaleCultureInfo` | `string DisplayName` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 259 |
| `DisplayName` | `LocalizationAsset` | `string DisplayName` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 66 |
| `DisplayName` | `StringTable` | `string DisplayName` | `YamaEngine/Localization/StringTableSystem.cs` | 112 |
| `DisplayName` | `StringTableCollection` | `string DisplayName` | `YamaEngine/Localization/StringTableSystem.cs` | 294 |
| `DraftCount` | `CoverageReport` | `int DraftCount` | `YamaEngine/Localization/StringTableSystem.cs` | 719 |
| `Duration` | `LocalizationBuildReport` | `double Duration` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 501 |
| `Duration` | `LocalizedAudioAsset` | `float Duration` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 212 |
| `Duration` | `LocalizedVideoAsset` | `float Duration` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 322 |
| `EnableFontSubsetting` | `LocalizationBuildConfig` | `bool EnableFontSubsetting` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 56 |
| `Encoding` | `LocalizedTextAsset` | `string Encoding` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 115 |
| `EndPreview` | `LocalizationLivePreview` | `void EndPreview()` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 597 |
| `EndTime` | `LocalizationBuildReport` | `DateTime EndTime` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 498 |
| `EnglishRule` | `PluralRules` | `static PluralCategory EnglishRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 75 |
| `Entries` | `StringTable` | `IEnumerable<StringTableEntry> Entries` | `YamaEngine/Localization/StringTableSystem.cs` | 124 |
| `EntryAdded` | `StringTable` | `event EventHandler<StringTableEntry>? EntryAdded` | `YamaEngine/Localization/StringTableSystem.cs` | 130 |
| `EntryModified` | `StringTable` | `event EventHandler<(string Key, StringTableEntry Entry)>? EntryModified` | `YamaEngine/Localization/StringTableSystem.cs` | 131 |
| `EntryRemoved` | `StringTable` | `event EventHandler<string>? EntryRemoved` | `YamaEngine/Localization/StringTableSystem.cs` | 132 |
| `Equals` | `Locale` | `bool Equals(Locale? other)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 128 |
| `Equals` | `Locale` | `override bool Equals(object? obj)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 134 |
| `Error` | `HotReloadStateChangedEventArgs` | `string? Error` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 222 |
| `Errors` | `LocalizationBuildReport` | `List<string> Errors` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 519 |
| `ExportCSV` | `LocaleAssetImporter` | `static void ExportCSV(LocaleData data, string filePath)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 348 |
| `ExportMultilingualCsv` | `StringTableCollection` | `string ExportMultilingualCsv()` | `YamaEngine/Localization/StringTableSystem.cs` | 609 |
| `ExportPO` | `LocaleAssetImporter` | `static void ExportPO(LocaleData data, string filePath)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 485 |
| `ExportToCsv` | `StringTableCollection` | `string ExportToCsv(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 568 |
| `ExportToJson` | `StringTableCollection` | `string ExportToJson(string localeTag, bool indent = true)` | `YamaEngine/Localization/StringTableSystem.cs` | 588 |
| `ExportXLIFF` | `LocaleAssetImporter` | `static void ExportXLIFF(LocaleData data, string filePath, string sourceLocale = "en")` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 391 |
| `FallbackFont` | `FontConfig` | `string? FallbackFont` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 450 |
| `FallbackLocale` | `LocalizationManager` | `Locale? FallbackLocale` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 292 |
| `FallbackLocaleTag` | `LocalizationManagerStats` | `string FallbackLocaleTag` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 927 |
| `FallbackStrategy` | `LocalizationAsset` | `AssetFallbackStrategy FallbackStrategy` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 75 |
| `FamilyName` | `FontConfig` | `string FamilyName` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 444 |
| `FeminineValue` | `StringTableEntry` | `string? FeminineValue` | `YamaEngine/Localization/StringTableSystem.cs` | 63 |
| `FileExists` | `LocalizedAudioAsset` | `bool FileExists(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 244 |
| `Filter` | `TranslationWorkspace` | `TranslationFilter Filter` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 182 |
| `FilterByState` | `StringTable` | `IEnumerable<StringTableEntry> FilterByState(StringEntryState state)` | `YamaEngine/Localization/StringTableSystem.cs` | 254 |
| `FilteredCount` | `TranslationWorkspace` | `int FilteredCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 239 |
| `FindExactMatch` | `TranslationMemory` | `string? FindExactMatch(string sourceText, string sourceLocale, string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 411 |
| `FindSuggestions` | `TranslationMemory` | `List<TranslationMemorySuggestion> FindSuggestions(` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 381 |
| `FindTermsInText` | `Glossary` | `IEnumerable<GlossaryMatch> FindTermsInText(string text, string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 653 |
| `FontNames` | `FontFallbackChain` | `List<string> FontNames` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 242 |
| `FontPath` | `FontConfig` | `string FontPath` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 441 |
| `Fonts` | `LocaleCultureInfo` | `FontFallbackChain Fonts` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 268 |
| `Form` | `PluralRule` | `PluralForm Form` | `YamaEngine/Localization/PluralRulesSystem.cs` | 50 |
| `FormCount` | `PluralRuleSet` | `int FormCount` | `YamaEngine/Localization/PluralRulesSystem.cs` | 94 |
| `Format` | `FormatString` | `static string Format(string pattern, params object[] args)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 133 |
| `Format` | `LocalizedAudioAsset` | `string Format` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 209 |
| `Format` | `LocalizedImageAsset` | `string Format` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 274 |
| `Format` | `LocalizedVideoAsset` | `string Format` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 319 |
| `Format` | `PluralFormatter` | `string Format(decimal count, string languageCode,` | `YamaEngine/Localization/PluralRulesSystem.cs` | 594 |
| `Format` | `StringFormatter` | `static string Format(string template,` | `YamaEngine/Localization/StringTableSystem.cs` | 955 |
| `FormatCurrency` | `LocaleCultureInfo` | `string FormatCurrency(decimal n)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 273 |
| `FormatDateTime` | `LocaleCultureInfo` | `string FormatDateTime(DateTime dt)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 271 |
| `FormatNamed` | `FormatString` | `static string FormatNamed(string pattern, IReadOnlyDictionary<string, object> values, string culture = "en")` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 142 |
| `FormatNumber` | `LocaleCultureInfo` | `string FormatNumber(decimal n)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 272 |
| `FormatPlural` | `StringFormatter` | `static string FormatPlural(string template, int count,` | `YamaEngine/Localization/StringTableSystem.cs` | 996 |
| `FrenchRule` | `PluralRules` | `static PluralCategory FrenchRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 81 |
| `FromPo` | `StringTableRegistry` | `static StringTable FromPo(string poContent, string tableId, string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 873 |
| `FromPoFile` | `StringTableRegistry` | `static StringTable FromPoFile(string path, string tableId, string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 917 |
| `FromResx` | `StringTableRegistry` | `static StringTable FromResx(string resxContent, string tableId, string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 843 |
| `FromResxFile` | `StringTableRegistry` | `static StringTable FromResxFile(string path, string tableId, string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 863 |
| `GenerateHotUpdatePatches` | `LocalizationBuildConfig` | `bool GenerateHotUpdatePatches` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 53 |
| `GenerateMultilingualCsv` | `LocalizationBuildConfig` | `bool GenerateMultilingualCsv` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 62 |
| `GenerateReport` | `LocalizationBuildConfig` | `bool GenerateReport` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 65 |
| `GeneratedFiles` | `LocalizationBuildReport` | `List<string> GeneratedFiles` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 513 |
| `GeneratedLanguages` | `LocalizationBuildReport` | `int GeneratedLanguages` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 510 |
| `Get` | `StringTable` | `string? Get(string key)` | `YamaEngine/Localization/StringTableSystem.cs` | 198 |
| `GetAll` | `StringTable` | `IEnumerable<KeyValuePair<string, string>> GetAll()` | `YamaEngine/Localization/StringTableSystem.cs` | 156 |
| `GetAll` | `TranslationMemory` | `IEnumerable<TranslationEntry> GetAll()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 446 |
| `GetAllAssets` | `LocalizationAssetRegistry` | `IEnumerable<LocalizationAsset> GetAllAssets()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 536 |
| `GetAllCollections` | `StringTableRegistry` | `IEnumerable<StringTableCollection> GetAllCollections()` | `YamaEngine/Localization/StringTableSystem.cs` | 804 |
| `GetAllCoverageReports` | `StringTableCollection` | `IEnumerable<CoverageReport> GetAllCoverageReports()` | `YamaEngine/Localization/StringTableSystem.cs` | 514 |
| `GetAllEntries` | `StringTable` | `IReadOnlyDictionary<string, StringTableEntry> GetAllEntries()` | `YamaEngine/Localization/StringTableSystem.cs` | 268 |
| `GetAllLocaleTags` | `LocalizationManager` | `IEnumerable<string> GetAllLocaleTags()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 623 |
| `GetAllRecords` | `TranslationApproval` | `IReadOnlyList<ApprovalRecord> GetAllRecords()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 865 |
| `GetAllRuleSets` | `PluralRulesRegistry` | `IEnumerable<PluralRuleSet> GetAllRuleSets()` | `YamaEngine/Localization/PluralRulesSystem.cs` | 557 |
| `GetAllTables` | `StringTableCollection` | `IEnumerable<StringTable> GetAllTables()` | `YamaEngine/Localization/StringTableSystem.cs` | 381 |
| `GetAllTerms` | `Glossary` | `IEnumerable<GlossaryTerm> GetAllTerms()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 650 |
| `GetAsset` | `LocalizationAssetRegistry` | `LocalizationAsset? GetAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 526 |
| `GetAssetPath` | `LocalizationAsset` | `abstract string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 85 |
| `GetAssetPath` | `LocalizedAudioAsset` | `override string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 230 |
| `GetAssetPath` | `LocalizedFontAsset` | `override string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 425 |
| `GetAssetPath` | `LocalizedImageAsset` | `override string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 289 |
| `GetAssetPath` | `LocalizedTextAsset` | `override string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 153 |
| `GetAssetPath` | `LocalizedVideoAsset` | `override string? GetAssetPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 341 |
| `GetAssetsByType` | `LocalizationAssetRegistry` | `IEnumerable<LocalizationAsset> GetAssetsByType(LocalizationAssetType type)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 539 |
| `GetByKey` | `TranslationMemory` | `TranslationEntry? GetByKey(string key)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 439 |
| `GetCollection` | `StringTableRegistry` | `StringTableCollection? GetCollection(string collectionId)` | `YamaEngine/Localization/StringTableSystem.cs` | 794 |
| `GetComparer` | `Locale` | `StringComparer GetComparer()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 121 |
| `GetCoverageReport` | `StringTableCollection` | `CoverageReport GetCoverageReport(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 466 |
| `GetExtraKeys` | `StringTableCollection` | `IEnumerable<string> GetExtraKeys(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 454 |
| `GetFontConfig` | `LocalizedFontAsset` | `FontConfig? GetFontConfig(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 397 |
| `GetFontPath` | `LocalizedFontAsset` | `string? GetFontPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 404 |
| `GetFormattedString` | `LocaleData` | `string GetFormattedString(string key, IReadOnlyDictionary<string, object> args, string? fallback = null)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 295 |
| `GetFullPath` | `FontConfig` | `string GetFullPath(string rootPath)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 468 |
| `GetFullPath` | `LocalizedAudioAsset` | `string? GetFullPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 237 |
| `GetFullPath` | `LocalizedImageAsset` | `string? GetFullPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 296 |
| `GetFullPath` | `LocalizedVideoAsset` | `string? GetFullPath(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 347 |
| `GetHashCode` | `Locale` | `override int GetHashCode()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 136 |
| `GetLTRLocales` | `LocalizationManager` | `IEnumerable<Locale> GetLTRLocales()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 629 |
| `GetLocale` | `LocalizationManager` | `Locale? GetLocale(string tag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 597 |
| `GetLocaleByLanguageCode` | `LocalizationManager` | `Locale? GetLocaleByLanguageCode(string languageCode)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 610 |
| `GetLocalesWithCriticalMissing` | `LocalizationDashboard` | `IEnumerable<LocaleOverview> GetLocalesWithCriticalMissing()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 138 |
| `GetLocalizedString` | `StringTableCollection` | `string GetLocalizedString(string localeTag, string key)` | `YamaEngine/Localization/StringTableSystem.cs` | 389 |
| `GetLocalizedString` | `StringTableCollection` | `string GetLocalizedString(string localeTag, string key,` | `YamaEngine/Localization/StringTableSystem.cs` | 407 |
| `GetLocalizedString` | `StringTableRegistry` | `string GetLocalizedString(string collectionId, string localeTag, string key)` | `YamaEngine/Localization/StringTableSystem.cs` | 815 |
| `GetLocalizedString` | `StringTableRegistry` | `string GetLocalizedString(string collectionId, string localeTag,` | `YamaEngine/Localization/StringTableSystem.cs` | 824 |
| `GetLocalizedStringFormatted` | `StringTableCollection` | `string GetLocalizedStringFormatted(string localeTag, string key,` | `YamaEngine/Localization/StringTableSystem.cs` | 424 |
| `GetLowestCoverageLocale` | `LocalizationDashboard` | `LocaleOverview? GetLowestCoverageLocale()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 132 |
| `GetMissingKeys` | `StringTableCollection` | `IEnumerable<string> GetMissingKeys(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 443 |
| `GetParagraphDirection` | `RTLTextProcessor` | `ParagraphDirection GetParagraphDirection(string text, string localeTag)` | `YamaEngine/Localization/RTLTextSystem.cs` | 565 |
| `GetPendingApprovals` | `TranslationApproval` | `IEnumerable<ApprovalRecord> GetPendingApprovals()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 859 |
| `GetPendingReviews` | `TranslationApproval` | `IEnumerable<ApprovalRecord> GetPendingReviews()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 853 |
| `GetPluralForm` | `PluralRuleSet` | `PluralForm GetPluralForm(decimal number)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 120 |
| `GetPluralForm` | `PluralRulesRegistry` | `PluralForm GetPluralForm(string languageCode, decimal number)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 544 |
| `GetRTLLocales` | `LocalizationManager` | `IEnumerable<Locale> GetRTLLocales()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 635 |
| `GetRegisteredLanguages` | `PluralRulesRegistry` | `IEnumerable<string> GetRegisteredLanguages()` | `YamaEngine/Localization/PluralRulesSystem.cs` | 554 |
| `GetRegisteredLocales` | `LocalizationAsset` | `abstract IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 93 |
| `GetRegisteredLocales` | `LocalizedAudioAsset` | `override IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 252 |
| `GetRegisteredLocales` | `LocalizedFontAsset` | `override IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 432 |
| `GetRegisteredLocales` | `LocalizedImageAsset` | `override IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 304 |
| `GetRegisteredLocales` | `LocalizedTextAsset` | `override IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 191 |
| `GetRegisteredLocales` | `LocalizedVideoAsset` | `override IEnumerable<string> GetRegisteredLocales()` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 355 |
| `GetRule` | `PluralRuleSet` | `PluralRule? GetRule(PluralForm form)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 131 |
| `GetRuleSet` | `PluralRulesRegistry` | `PluralRuleSet? GetRuleSet(string languageCode)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 532 |
| `GetScaledSize` | `LocalizedFontAsset` | `float GetScaledSize(string localeTag, float baseSize)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 420 |
| `GetSizeScale` | `LocalizedFontAsset` | `float GetSizeScale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 412 |
| `GetSourceText` | `TranslationWorkspace` | `string? GetSourceText(string key)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 270 |
| `GetStats` | `LocalizationManager` | `LocalizationManagerStats GetStats()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 905 |
| `GetString` | `LocaleData` | `string GetString(string key, string? fallback = null)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 286 |
| `GetSystemForLocale` | `NumberConverter` | `static NumberSystem GetSystemForLocale(string localeTag)` | `YamaEngine/Localization/RTLTextSystem.cs` | 354 |
| `GetTable` | `StringTableCollection` | `StringTable? GetTable(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 359 |
| `GetTemplates` | `PluralFormatter` | `IReadOnlyDictionary<PluralForm, string> GetTemplates()` | `YamaEngine/Localization/PluralRulesSystem.cs` | 637 |
| `GetTerm` | `Glossary` | `GlossaryTerm? GetTerm(string sourceTerm)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 630 |
| `GetTextContent` | `LocalizedTextAsset` | `string? GetTextContent(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 160 |
| `GetTranslation` | `Glossary` | `string? GetTranslation(string sourceTerm, string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 639 |
| `GetUntranslated` | `StringTable` | `IEnumerable<StringTableEntry> GetUntranslated()` | `YamaEngine/Localization/StringTableSystem.cs` | 260 |
| `HasAsset` | `LocalizationAssetRegistry` | `bool HasAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 533 |
| `HasAssetForLocale` | `LocalizationAsset` | `abstract bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 90 |
| `HasAssetForLocale` | `LocalizedAudioAsset` | `override bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 250 |
| `HasAssetForLocale` | `LocalizedFontAsset` | `override bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 430 |
| `HasAssetForLocale` | `LocalizedImageAsset` | `override bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 302 |
| `HasAssetForLocale` | `LocalizedTextAsset` | `override bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 189 |
| `HasAssetForLocale` | `LocalizedVideoAsset` | `override bool HasAssetForLocale(string localeTag)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 353 |
| `HasCollection` | `StringTableRegistry` | `bool HasCollection(string collectionId)` | `YamaEngine/Localization/StringTableSystem.cs` | 801 |
| `HasErrors` | `LocalizationBuildReport` | `bool HasErrors` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 522 |
| `HasRuleSet` | `PluralRulesRegistry` | `bool HasRuleSet(string languageCode)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 539 |
| `HasTable` | `StringTableCollection` | `bool HasTable(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 378 |
| `HasWarnings` | `LocalizationBuildReport` | `bool HasWarnings` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 525 |
| `Height` | `LocalizedImageAsset` | `int Height` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 271 |
| `HotReload` | `LocalizationManager` | `void HotReload(string? localeTag = null)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 865 |
| `HotReloadState` | `LocalizationManager` | `HotReloadState HotReloadState` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 306 |
| `HotReloadState` | `LocalizationManagerStats` | `string HotReloadState` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 930 |
| `HotReloadStateChanged` | `LocalizationManager` | `event EventHandler<HotReloadStateChangedEventArgs>? HotReloadStateChanged` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 320 |
| `HotReloadStateChangedEventArgs` | `HotReloadStateChangedEventArgs` | `HotReloadStateChangedEventArgs(string localeTag, HotReloadState state,` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 226 |
| `ImportCSV` | `LocaleAssetImporter` | `static LocaleData ImportCSV(string filePath, string locale, string keyColumn = "Key", string valueColumn = "Value", string contextColumn = "Context")` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 316 |
| `ImportFromCsv` | `StringTableCollection` | `int ImportFromCsv(string localeTag, string csvContent,` | `YamaEngine/Localization/StringTableSystem.cs` | 522 |
| `ImportFromJson` | `StringTableCollection` | `int ImportFromJson(string localeTag, string jsonContent,` | `YamaEngine/Localization/StringTableSystem.cs` | 547 |
| `ImportFromStringTableCollection` | `TranslationMemory` | `void ImportFromStringTableCollection(StringTableCollection collection,` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 449 |
| `ImportPO` | `LocaleAssetImporter` | `static LocaleData ImportPO(string filePath, string locale)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 414 |
| `ImportXLIFF` | `LocaleAssetImporter` | `static LocaleData ImportXLIFF(string filePath, string locale)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 362 |
| `Initialize` | `LocalizationManager` | `void Initialize(string? userSettingLanguage = null,` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 532 |
| `Instance` | `Glossary` | `static Glossary Instance` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 594 |
| `Instance` | `LocalizationAssetRegistry` | `static LocalizationAssetRegistry Instance` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 489 |
| `Instance` | `LocalizationManager` | `static LocalizationManager Instance` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 257 |
| `Instance` | `PluralRulesRegistry` | `static PluralRulesRegistry Instance` | `YamaEngine/Localization/PluralRulesSystem.cs` | 162 |
| `Instance` | `RTLTextProcessor` | `static RTLTextProcessor Instance` | `YamaEngine/Localization/RTLTextSystem.cs` | 499 |
| `Instance` | `StringTableRegistry` | `static StringTableRegistry Instance` | `YamaEngine/Localization/StringTableSystem.cs` | 760 |
| `Instance` | `TranslationMemory` | `static TranslationMemory Instance` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 340 |
| `IsArabicCharacter` | `BidiCharacterClassifier` | `static bool IsArabicCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 142 |
| `IsAvailable` | `PlaceholderTranslator` | `bool IsAvailable` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 562 |
| `IsBuiltIn` | `Locale` | `bool IsBuiltIn` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 94 |
| `IsCJKCharacter` | `BidiCharacterClassifier` | `static bool IsCJKCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 161 |
| `IsCritical` | `StringTableEntry` | `bool IsCritical` | `YamaEngine/Localization/StringTableSystem.cs` | 84 |
| `IsCyrillicCharacter` | `BidiCharacterClassifier` | `static bool IsCyrillicCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 169 |
| `IsGreekCharacter` | `BidiCharacterClassifier` | `static bool IsGreekCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 174 |
| `IsHebrewCharacter` | `BidiCharacterClassifier` | `static bool IsHebrewCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 150 |
| `IsInitialized` | `LocalizationManager` | `bool IsInitialized` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 312 |
| `IsInitialized` | `LocalizationManagerStats` | `bool IsInitialized` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 924 |
| `IsLatinCharacter` | `BidiCharacterClassifier` | `static bool IsLatinCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 155 |
| `IsLeftToRight` | `BidiCharacterClassifier` | `static bool IsLeftToRight(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 136 |
| `IsLocaleRegistered` | `LocalizationManager` | `bool IsLocaleRegistered(string tag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 617 |
| `IsMandatory` | `GlossaryTerm` | `bool IsMandatory` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 732 |
| `IsPreviewActive` | `LocalizationLivePreview` | `bool IsPreviewActive` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 585 |
| `IsPureRTL` | `BidiTextAnalyzer` | `static bool IsPureRTL(string text)` | `YamaEngine/Localization/RTLTextSystem.cs` | 301 |
| `IsRTL` | `Locale` | `bool IsRTL` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 118 |
| `IsRTL` | `RTLLayoutAdjustment` | `bool IsRTL` | `YamaEngine/Localization/RTLTextSystem.cs` | 605 |
| `IsRichText` | `StringTableEntry` | `bool IsRichText` | `YamaEngine/Localization/StringTableSystem.cs` | 87 |
| `IsRightToLeft` | `BidiCharacterClassifier` | `static bool IsRightToLeft(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 130 |
| `IsThaiCharacter` | `BidiCharacterClassifier` | `static bool IsThaiCharacter(char c)` | `YamaEngine/Localization/RTLTextSystem.cs` | 179 |
| `IssueType` | `GlossaryConsistencyIssue` | `GlossaryIssueType IssueType` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 751 |
| `JumpTo` | `TranslationWorkspace` | `bool JumpTo(int index)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 295 |
| `Key` | `ApprovalRecord` | `string Key` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 873 |
| `Key` | `StringTableEntry` | `string Key` | `YamaEngine/Localization/StringTableSystem.cs` | 51 |
| `Key` | `TranslationEntry` | `string Key` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 224 |
| `KeyPrefix` | `TranslationFilter` | `string? KeyPrefix` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 322 |
| `Keys` | `StringTable` | `IEnumerable<string> Keys` | `YamaEngine/Localization/StringTableSystem.cs` | 121 |
| `LanguageChanged` | `LocalizationManager` | `event EventHandler<LanguageChangedEventArgs>? LanguageChanged` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 317 |
| `LanguageChangedEventArgs` | `LanguageChangedEventArgs` | `LanguageChangedEventArgs(Locale oldLocale, Locale newLocale,` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 201 |
| `LanguageCode` | `Locale` | `string LanguageCode` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 73 |
| `LanguageCode` | `PluralRuleSet` | `string LanguageCode` | `YamaEngine/Localization/PluralRulesSystem.cs` | 91 |
| `LanguageOnly` | `Locale` | `string LanguageOnly` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 115 |
| `LastModified` | `StringTableEntry` | `DateTime LastModified` | `YamaEngine/Localization/StringTableSystem.cs` | 78 |
| `LastModified` | `TranslationEntry` | `DateTime LastModified` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 230 |
| `Left` | `Thickness` | `float Left` | `YamaEngine/Localization/RTLTextSystem.cs` | 480 |
| `Length` | `BidiRun` | `int Length` | `YamaEngine/Localization/RTLTextSystem.cs` | 322 |
| `Length` | `GlossaryMatch` | `int Length` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 743 |
| `LineHeightMultiplier` | `FontConfig` | `float LineHeightMultiplier` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 459 |
| `LoadCollection` | `TranslationWorkspace` | `void LoadCollection(StringTableCollection collection)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 193 |
| `LoadedLocaleCount` | `StringTableCollection` | `int LoadedLocaleCount` | `YamaEngine/Localization/StringTableSystem.cs` | 306 |
| `LoadedLocaleTags` | `StringTableCollection` | `IEnumerable<string> LoadedLocaleTags` | `YamaEngine/Localization/StringTableSystem.cs` | 303 |
| `Locale` | `Locale` | `Locale(string tag, string languageCode, string? regionCode,` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 96 |
| `Locale` | `LocaleData` | `string Locale` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 281 |
| `LocaleCount` | `LocalizationManager` | `int LocaleCount` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 641 |
| `LocaleOverviews` | `LocalizationDashboard` | `IReadOnlyList<LocaleOverview> LocaleOverviews` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 54 |
| `LocaleRegistered` | `LocalizationManager` | `event EventHandler<Locale>? LocaleRegistered` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 323 |
| `LocaleTag` | `ApprovalRecord` | `string LocaleTag` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 874 |
| `LocaleTag` | `CoverageReport` | `string LocaleTag` | `YamaEngine/Localization/StringTableSystem.cs` | 701 |
| `LocaleTag` | `HotReloadStateChangedEventArgs` | `string LocaleTag` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 218 |
| `LocaleTag` | `LocaleOverview` | `string LocaleTag` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 147 |
| `LocaleTag` | `StringTable` | `string LocaleTag` | `YamaEngine/Localization/StringTableSystem.cs` | 109 |
| `LocaleUnregistered` | `LocalizationManager` | `event EventHandler<Locale>? LocaleUnregistered` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 326 |
| `LocalizationAsset` | `LocalizationAsset` | `LocalizationAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 77 |
| `LocalizationLivePreview` | `LocalizationLivePreview` | `LocalizationLivePreview(LocalizationManager manager)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 580 |
| `Localize` | `LocalizationManager` | `string Localize(string key)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 806 |
| `Localize` | `LocalizationManager` | `string Localize(string key, params object[] args)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 823 |
| `LocalizedAudioAsset` | `LocalizedAudioAsset` | `LocalizedAudioAsset(string assetId) : base(assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 221 |
| `LocalizedFontAsset` | `LocalizedFontAsset` | `LocalizedFontAsset(string assetId) : base(assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 375 |
| `LocalizedImageAsset` | `LocalizedImageAsset` | `LocalizedImageAsset(string assetId) : base(assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 280 |
| `LocalizedTextAsset` | `LocalizedTextAsset` | `LocalizedTextAsset(string assetId, bool richText = false,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 128 |
| `LocalizedVideoAsset` | `LocalizedVideoAsset` | `LocalizedVideoAsset(string assetId) : base(assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 333 |
| `MasculineValue` | `StringTableEntry` | `string? MasculineValue` | `YamaEngine/Localization/StringTableSystem.cs` | 60 |
| `Matches` | `PluralRule` | `bool Matches(decimal number)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 74 |
| `MatchesTag` | `Locale` | `bool MatchesTag(string tag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 147 |
| `MaxSuggestions` | `TranslationMemory` | `int MaxSuggestions` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 346 |
| `Memory` | `LocaleData` | `TranslationMemory Memory` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 283 |
| `Metadata` | `LocaleCultureInfo` | `Dictionary<string, string> Metadata` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 269 |
| `MinSimilarityThreshold` | `TranslationMemory` | `float MinSimilarityThreshold` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 343 |
| `MinimumCoverageThreshold` | `LocalizationBuildConfig` | `float MinimumCoverageThreshold` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 47 |
| `MirrorAlignment` | `RTLLayoutHelper` | `static HorizontalAlignment MirrorAlignment(HorizontalAlignment alignment)` | `YamaEngine/Localization/RTLTextSystem.cs` | 431 |
| `MirrorMargin` | `RTLLayoutHelper` | `static Vector4 MirrorMargin(Vector4 margin)` | `YamaEngine/Localization/RTLTextSystem.cs` | 456 |
| `MirrorOffset` | `RTLLayoutHelper` | `static float MirrorOffset(float offset, float elementWidth)` | `YamaEngine/Localization/RTLTextSystem.cs` | 462 |
| `MirrorRect` | `RTLLayoutHelper` | `static System.Numerics.Vector4 MirrorRect(` | `YamaEngine/Localization/RTLTextSystem.cs` | 419 |
| `MirrorThickness` | `RTLLayoutHelper` | `static Thickness MirrorThickness(Thickness thickness)` | `YamaEngine/Localization/RTLTextSystem.cs` | 444 |
| `MirrorX` | `RTLLayoutHelper` | `static float MirrorX(float x, float containerWidth)` | `YamaEngine/Localization/RTLTextSystem.cs` | 413 |
| `MissingCount` | `CoverageReport` | `int MissingCount` | `YamaEngine/Localization/StringTableSystem.cs` | 710 |
| `MissingCount` | `LocaleOverview` | `int MissingCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 150 |
| `ModifiedBy` | `StringTableEntry` | `string? ModifiedBy` | `YamaEngine/Localization/StringTableSystem.cs` | 81 |
| `MoveNext` | `TranslationWorkspace` | `bool MoveNext()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 242 |
| `MovePrevious` | `TranslationWorkspace` | `bool MovePrevious()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 253 |
| `Name` | `LocaleCultureInfo` | `string Name` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 258 |
| `NativeName` | `Locale` | `string NativeName` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 82 |
| `NativeName` | `LocaleCultureInfo` | `string NativeName` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 260 |
| `NeutralValue` | `StringTableEntry` | `string? NeutralValue` | `YamaEngine/Localization/StringTableSystem.cs` | 66 |
| `NewLocale` | `LanguageChangedEventArgs` | `Locale NewLocale` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 195 |
| `NumberDecimalSeparator` | `LocaleCultureInfo` | `string NumberDecimalSeparator` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 264 |
| `NumberGroupSeparator` | `LocaleCultureInfo` | `string NumberGroupSeparator` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 265 |
| `NumberSystem` | `RTLLayoutAdjustment` | `NumberSystem NumberSystem` | `YamaEngine/Localization/RTLTextSystem.cs` | 614 |
| `OldLocale` | `LanguageChangedEventArgs` | `Locale OldLocale` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 193 |
| `OutputDirectory` | `LocalizationBuildConfig` | `string OutputDirectory` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 59 |
| `OverallCoverage` | `LocalizationDashboard` | `float OverallCoverage` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 63 |
| `PluralForms` | `StringTableEntry` | `Dictionary<int, string> PluralForms` | `YamaEngine/Localization/StringTableSystem.cs` | 57 |
| `PluralRule` | `PluralRule` | `PluralRule(PluralForm form, Func<decimal, bool> condition,` | `YamaEngine/Localization/PluralRulesSystem.cs` | 64 |
| `PluralRuleDelegate` | `PluralRules` | `delegate PluralCategory PluralRuleDelegate(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 37 |
| `PluralRuleSet` | `PluralRuleSet` | `PluralRuleSet(string languageCode)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 102 |
| `PolishRule` | `PluralRules` | `static PluralCategory PolishRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 110 |
| `Position` | `GlossaryMatch` | `int Position` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 742 |
| `PreviewLocale` | `LocalizationLivePreview` | `string? PreviewLocale` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 586 |
| `ProcessText` | `RTLTextProcessor` | `string ProcessText(string text, string localeTag,` | `YamaEngine/Localization/RTLTextSystem.cs` | 522 |
| `Progress` | `HotReloadStateChangedEventArgs` | `float Progress` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 224 |
| `RTLEnabled` | `RTLTextProcessor` | `bool RTLEnabled` | `YamaEngine/Localization/RTLTextSystem.cs` | 502 |
| `RecordId` | `ApprovalRecord` | `string RecordId` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 871 |
| `Refresh` | `LocalizationDashboard` | `void Refresh()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 75 |
| `RefreshPreview` | `LocalizationLivePreview` | `void RefreshPreview()` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 615 |
| `RegionCode` | `Locale` | `string RegionCode` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 76 |
| `RegisterAsset` | `LocalizationAssetRegistry` | `void RegisterAsset(LocalizationAsset asset)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 507 |
| `RegisterCollection` | `StringTableRegistry` | `void RegisterCollection(StringTableCollection collection)` | `YamaEngine/Localization/StringTableSystem.cs` | 775 |
| `RegisterLocale` | `LocalizationManager` | `void RegisterLocale(Locale locale)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 572 |
| `RegisterRuleSet` | `PluralRulesRegistry` | `void RegisterRuleSet(PluralRuleSet ruleSet)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 525 |
| `RegisteredCount` | `PluralRulesRegistry` | `int RegisteredCount` | `YamaEngine/Localization/PluralRulesSystem.cs` | 169 |
| `RegisteredLocaleCount` | `LocalizationManagerStats` | `int RegisteredLocaleCount` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 928 |
| `RegisteredLocales` | `LocalizationManager` | `IReadOnlyCollection<Locale> RegisteredLocales` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 309 |
| `Rejected` | `TranslationApproval` | `event EventHandler<ApprovalRecord>? Rejected` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 787 |
| `RejectionReason` | `ApprovalRecord` | `string? RejectionReason` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 886 |
| `Remove` | `StringTable` | `bool Remove(string key)` | `YamaEngine/Localization/StringTableSystem.cs` | 215 |
| `RemoveCodeOverride` | `LocalizationManager` | `bool RemoveCodeOverride(string key)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 851 |
| `RemoveTable` | `StringTableCollection` | `bool RemoveTable(string localeTag)` | `YamaEngine/Localization/StringTableSystem.cs` | 366 |
| `RemoveTerm` | `Glossary` | `bool RemoveTerm(string sourceTerm)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 619 |
| `ReorderVisual` | `BidiTextAnalyzer` | `static string ReorderVisual(string text, TextDirectionType baseDirection)` | `YamaEngine/Localization/RTLTextSystem.cs` | 274 |
| `RequireCriticalStrings` | `LocalizationBuildConfig` | `bool RequireCriticalStrings` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 50 |
| `RequiresRestart` | `LanguageChangedEventArgs` | `bool RequiresRestart` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 199 |
| `Reset` | `LocalizationManager` | `void Reset()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 558 |
| `ResetHotReloadState` | `LocalizationManager` | `void ResetHotReloadState()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 887 |
| `ResolutionHeight` | `LocalizedVideoAsset` | `int ResolutionHeight` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 328 |
| `ResolutionWidth` | `LocalizedVideoAsset` | `int ResolutionWidth` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 325 |
| `ResolveAssetPath` | `LocalizationAssetRegistry` | `string? ResolveAssetPath(string assetId, string currentLocale,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 553 |
| `ResolveFontConfig` | `LocalizationAssetRegistry` | `FontConfig? ResolveFontConfig(string assetId, string currentLocale,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 612 |
| `ResolveGlyph` | `FontFallbackChain` | `string ResolveGlyph(char c)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 243 |
| `ResolveTextContent` | `LocalizationAssetRegistry` | `string? ResolveTextContent(string assetId, string currentLocale,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 583 |
| `Result` | `LocalizationBuildReport` | `LocalizationBuildResult Result` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 492 |
| `Review` | `TranslationApproval` | `ApprovalRecord Review(string recordId, string reviewer,` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 811 |
| `ReviewComment` | `ApprovalRecord` | `string? ReviewComment` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 884 |
| `ReviewCompleted` | `TranslationApproval` | `event EventHandler<ApprovalRecord>? ReviewCompleted` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 783 |
| `ReviewedAt` | `ApprovalRecord` | `DateTime? ReviewedAt` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 881 |
| `ReviewedCount` | `CoverageReport` | `int ReviewedCount` | `YamaEngine/Localization/StringTableSystem.cs` | 722 |
| `Reviewer` | `ApprovalRecord` | `string? Reviewer` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 877 |
| `Right` | `Thickness` | `float Right` | `YamaEngine/Localization/RTLTextSystem.cs` | 482 |
| `RootPath` | `LocalizationAsset` | `string RootPath` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 72 |
| `RuleExpression` | `PluralRule` | `string RuleExpression` | `YamaEngine/Localization/PluralRulesSystem.cs` | 53 |
| `Rules` | `PluralRuleSet` | `IReadOnlyList<PluralRule> Rules` | `YamaEngine/Localization/PluralRulesSystem.cs` | 97 |
| `RussianRule` | `PluralRules` | `static PluralCategory RussianRule(decimal n, int digits)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 100 |
| `SampleRate` | `LocalizedAudioAsset` | `int SampleRate` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 215 |
| `SearchByKey` | `StringTable` | `IEnumerable<StringTableEntry> SearchByKey(string pattern)` | `YamaEngine/Localization/StringTableSystem.cs` | 234 |
| `SearchByValue` | `StringTable` | `IEnumerable<StringTableEntry> SearchByValue(string pattern)` | `YamaEngine/Localization/StringTableSystem.cs` | 244 |
| `SearchPattern` | `TranslationFilter` | `string? SearchPattern` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 319 |
| `Select` | `PluralRules` | `static PluralCategory Select(string culture, decimal n)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 55 |
| `ServiceName` | `PlaceholderTranslator` | `string ServiceName` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 561 |
| `Set` | `PluralFormatter` | `void Set(PluralForm form, string template)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 577 |
| `Set` | `StringTable` | `void Set(string key, string value, string? comment = null)` | `YamaEngine/Localization/StringTableSystem.cs` | 162 |
| `Set` | `StringTable` | `void Set(StringTableEntry entry)` | `YamaEngine/Localization/StringTableSystem.cs` | 183 |
| `SetAudioPath` | `LocalizedAudioAsset` | `void SetAudioPath(string localeTag, string filePath)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 224 |
| `SetCodeOverride` | `LocalizationManager` | `void SetCodeOverride(string key, string value)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 844 |
| `SetDetectionOrder` | `LocalizationManager` | `void SetDetectionOrder(params LanguageDetectionPriority[] order)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 708 |
| `SetFont` | `LocalizedFontAsset` | `void SetFont(string localeTag, string fontPath,` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 385 |
| `SetFontConfig` | `LocalizedFontAsset` | `void SetFontConfig(string localeTag, FontConfig config)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 378 |
| `SetImagePath` | `LocalizedImageAsset` | `void SetImagePath(string localeTag, string filePath)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 283 |
| `SetLocale` | `LocalizationManager` | `bool SetLocale(string localeTag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 783 |
| `SetOne` | `PluralFormatter` | `void SetOne(string template)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 587 |
| `SetOther` | `PluralFormatter` | `void SetOther(string template)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 584 |
| `SetTemplates` | `PluralFormatter` | `void SetTemplates(Dictionary<string, string> templates)` | `YamaEngine/Localization/PluralRulesSystem.cs` | 624 |
| `SetTextContent` | `LocalizedTextAsset` | `void SetTextContent(string localeTag, string content)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 144 |
| `SetTextPath` | `LocalizedTextAsset` | `void SetTextPath(string localeTag, string filePath)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 137 |
| `SetTranslation` | `TranslationWorkspace` | `void SetTranslation(string value, string? translator = null)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 277 |
| `SetUserLanguage` | `LocalizationManager` | `void SetUserLanguage(string localeTag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 716 |
| `SetVideoPath` | `LocalizedVideoAsset` | `void SetVideoPath(string localeTag, string filePath)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 335 |
| `Similarity` | `TranslationMemorySuggestion` | `float Similarity` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 520 |
| `SimilarityPercent` | `TranslationMemorySuggestion` | `float SimilarityPercent` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 523 |
| `SizeScale` | `FontConfig` | `float SizeScale` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 447 |
| `SortRuleName` | `Locale` | `string SortRuleName` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 88 |
| `Source` | `StringTableEntry` | `string? Source` | `YamaEngine/Localization/StringTableSystem.cs` | 90 |
| `SourceLocale` | `LocalizationBuildConfig` | `string SourceLocale` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 44 |
| `SourceLocale` | `TranslationMemoryEntry` | `string SourceLocale` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 509 |
| `SourceLocaleTag` | `StringTableCollection` | `string SourceLocaleTag` | `YamaEngine/Localization/StringTableSystem.cs` | 300 |
| `SourceTerm` | `GlossaryTerm` | `string SourceTerm` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 720 |
| `SourceText` | `TranslationEntry` | `string SourceText` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 225 |
| `SourceText` | `TranslationMemoryEntry` | `string SourceText` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 507 |
| `SourceText` | `TranslationMemorySuggestion` | `string SourceText` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 518 |
| `StartIndex` | `BidiRun` | `int StartIndex` | `YamaEngine/Localization/RTLTextSystem.cs` | 320 |
| `StartTime` | `LocalizationBuildReport` | `DateTime StartTime` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 495 |
| `State` | `ApprovalRecord` | `ApprovalState State` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 879 |
| `State` | `HotReloadStateChangedEventArgs` | `HotReloadState State` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 220 |
| `State` | `StringTableEntry` | `StringEntryState State` | `YamaEngine/Localization/StringTableSystem.cs` | 72 |
| `StateFilter` | `TranslationFilter` | `StringEntryState? StateFilter` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 310 |
| `Status` | `TranslationEntry` | `TranslationStatus Status` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 228 |
| `Strategy` | `LanguageChangedEventArgs` | `LanguageSwitchStrategy Strategy` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 197 |
| `StringTable` | `StringTable` | `StringTable(string tableId, string localeTag,` | `YamaEngine/Localization/StringTableSystem.cs` | 134 |
| `StringTable` | `StringTable` | `StringTable() : this("default", "en")` | `YamaEngine/Localization/StringTableSystem.cs` | 144 |
| `StringTableCollection` | `StringTableCollection` | `StringTableCollection(string collectionId,` | `YamaEngine/Localization/StringTableSystem.cs` | 338 |
| `Strings` | `LocaleData` | `StringTable Strings` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 282 |
| `Style` | `FontConfig` | `string Style` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 456 |
| `SubmitTranslation` | `TranslationApproval` | `ApprovalRecord SubmitTranslation(string collectionId, string key,` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 790 |
| `SubmittedAt` | `ApprovalRecord` | `DateTime SubmittedAt` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 880 |
| `SuggestedTranslation` | `GlossaryMatch` | `string? SuggestedTranslation` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 744 |
| `SupportedLanguageCount` | `LocalizationDashboard` | `int SupportedLanguageCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 60 |
| `SupportsMarkdown` | `LocalizedTextAsset` | `bool SupportsMarkdown` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 112 |
| `SupportsRichText` | `LocalizedTextAsset` | `bool SupportsRichText` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 109 |
| `SwitchLanguage` | `LocalizationManager` | `bool SwitchLanguage(string localeTag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 733 |
| `SwitchLanguage` | `LocalizationManager` | `bool SwitchLanguage(Locale targetLocale)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 746 |
| `SwitchStrategy` | `LocalizationManager` | `LanguageSwitchStrategy SwitchStrategy` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 299 |
| `SwitchStrategy` | `LocalizationManagerStats` | `string SwitchStrategy` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 929 |
| `TableId` | `StringTable` | `string TableId` | `YamaEngine/Localization/StringTableSystem.cs` | 106 |
| `TableLoaded` | `StringTableCollection` | `event EventHandler<(string LocaleTag, StringTable Table)>? TableLoaded` | `YamaEngine/Localization/StringTableSystem.cs` | 330 |
| `TableUnloaded` | `StringTableCollection` | `event EventHandler<string>? TableUnloaded` | `YamaEngine/Localization/StringTableSystem.cs` | 331 |
| `Tag` | `Locale` | `string Tag` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 70 |
| `TargetLocale` | `TranslationMemoryEntry` | `string TargetLocale` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 510 |
| `TargetLocale` | `TranslationWorkspace` | `string TargetLocale` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 170 |
| `TargetLocales` | `LocalizationBuildConfig` | `List<string>? TargetLocales` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 41 |
| `Template` | `StringTableEntry` | `string Template` | `YamaEngine/Localization/StringTableSystem.cs` | 93 |
| `Term` | `GlossaryConsistencyIssue` | `string Term` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 750 |
| `Term` | `GlossaryMatch` | `GlossaryTerm Term` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 741 |
| `TermAdded` | `Glossary` | `event EventHandler<GlossaryTerm>? TermAdded` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 604 |
| `TermRemoved` | `Glossary` | `event EventHandler<GlossaryTerm>? TermRemoved` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 605 |
| `Text` | `BidiRun` | `string Text` | `YamaEngine/Localization/RTLTextSystem.cs` | 316 |
| `TextDirection` | `RTLLayoutAdjustment` | `TextDirectionType TextDirection` | `YamaEngine/Localization/RTLTextSystem.cs` | 611 |
| `TimeFormat` | `LocaleCultureInfo` | `string TimeFormat` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 263 |
| `Timestamp` | `TranslationMemoryEntry` | `DateTime Timestamp` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 512 |
| `Timestamp` | `TranslationMemorySuggestion` | `DateTime Timestamp` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 522 |
| `ToString` | `CoverageReport` | `override string ToString()` | `YamaEngine/Localization/StringTableSystem.cs` | 741 |
| `ToString` | `GlossaryConsistencyIssue` | `override string ToString()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 754 |
| `ToString` | `Locale` | `override string ToString()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 144 |
| `ToString` | `LocaleOverview` | `override string ToString()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 155 |
| `ToString` | `LocalizationBuildReport` | `override string ToString()` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 527 |
| `ToString` | `LocalizationManagerStats` | `override string ToString()` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 933 |
| `ToString` | `PluralRule` | `override string ToString()` | `YamaEngine/Localization/PluralRulesSystem.cs` | 77 |
| `ToString` | `StringTableEntry` | `override string ToString()` | `YamaEngine/Localization/StringTableSystem.cs` | 95 |
| `ToString` | `TranslationMemorySuggestion` | `override string ToString()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 525 |
| `TogglePreview` | `LocalizationLivePreview` | `void TogglePreview(string locale)` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 607 |
| `Top` | `Thickness` | `float Top` | `YamaEngine/Localization/RTLTextSystem.cs` | 481 |
| `TotalCollections` | `LocalizationBuildReport` | `int TotalCollections` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 504 |
| `TotalCriticalMissing` | `LocalizationDashboard` | `int TotalCriticalMissing` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 69 |
| `TotalKeys` | `CoverageReport` | `int TotalKeys` | `YamaEngine/Localization/StringTableSystem.cs` | 704 |
| `TotalKeys` | `LocaleOverview` | `int TotalKeys` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 148 |
| `TotalMissingStrings` | `LocalizationDashboard` | `int TotalMissingStrings` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 66 |
| `TotalStringCount` | `LocalizationDashboard` | `int TotalStringCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 57 |
| `TotalUniqueKeys` | `LocalizationBuildReport` | `int TotalUniqueKeys` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 507 |
| `Translate` | `PlaceholderTranslator` | `string Translate(string text, string sourceLocale, string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 564 |
| `Translate` | `TranslationMemory` | `string? Translate(string key, string? fallback = null)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 422 |
| `TranslateBatch` | `PlaceholderTranslator` | `List<string> TranslateBatch(List<string> texts, string sourceLocale, string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 569 |
| `TranslatedCount` | `CoverageReport` | `int TranslatedCount` | `YamaEngine/Localization/StringTableSystem.cs` | 707 |
| `TranslatedCount` | `LocaleOverview` | `int TranslatedCount` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 149 |
| `TranslatedText` | `TranslationEntry` | `string TranslatedText` | `YamaEngine/Localization/AdvancedLocalizationSystem.cs` | 226 |
| `TranslatedText` | `TranslationMemoryEntry` | `string TranslatedText` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 508 |
| `TranslatedText` | `TranslationMemorySuggestion` | `string TranslatedText` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 519 |
| `Translation` | `ApprovalRecord` | `string Translation` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 875 |
| `TranslationChanged` | `TranslationWorkspace` | `event EventHandler<(string Key, string NewValue)>? TranslationChanged` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 185 |
| `TranslationMemory` | `TranslationMemory` | `TranslationMemory()` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 359 |
| `TranslationSubmitted` | `TranslationApproval` | `event EventHandler<ApprovalRecord>? TranslationSubmitted` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 781 |
| `TranslationWorkspace` | `TranslationWorkspace` | `TranslationWorkspace(string targetLocale)` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 187 |
| `Translations` | `GlossaryTerm` | `Dictionary<string, string> Translations` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 723 |
| `Translator` | `ApprovalRecord` | `string Translator` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 876 |
| `TryGet` | `StringTable` | `bool TryGet(string key, out StringTableEntry? entry)` | `YamaEngine/Localization/StringTableSystem.cs` | 206 |
| `TryGetLocale` | `LocalizationManager` | `bool TryGetLocale(string tag, out Locale locale)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 604 |
| `UnregisterAsset` | `LocalizationAssetRegistry` | `bool UnregisterAsset(string assetId)` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 515 |
| `UnregisterCollection` | `StringTableRegistry` | `bool UnregisterCollection(string collectionId)` | `YamaEngine/Localization/StringTableSystem.cs` | 783 |
| `UnregisterLocale` | `LocalizationManager` | `bool UnregisterLocale(string tag)` | `YamaEngine/Localization/LocalizationCoreSystem.cs` | 580 |
| `UntranslatedOnly` | `TranslationFilter` | `bool UntranslatedOnly` | `YamaEngine/Localization/LocalizationEditorSystem.cs` | 313 |
| `UpdateDirection` | `RTLTextProcessor` | `void UpdateDirection(string localeTag)` | `YamaEngine/Localization/RTLTextSystem.cs` | 510 |
| `UsesExpression` | `PluralRule` | `bool UsesExpression` | `YamaEngine/Localization/PluralRulesSystem.cs` | 59 |
| `Value` | `StringTableEntry` | `string Value` | `YamaEngine/Localization/StringTableSystem.cs` | 54 |
| `Warnings` | `LocalizationBuildReport` | `List<string> Warnings` | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 516 |
| `Weight` | `FontConfig` | `int Weight` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 453 |
| `Width` | `LocalizedImageAsset` | `int Width` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 268 |
| `WordSpacing` | `FontConfig` | `float WordSpacing` | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 465 |
| `key` | `StringTable` | `string this[string key]` | `YamaEngine/Localization/StringTableSystem.cs` | 149 |
