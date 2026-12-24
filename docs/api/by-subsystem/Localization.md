# API 参考 · Localization

> 源码目录 `Localization` 下 8 个 C# 文件、77 个类型声明、544 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 77 |
| 公开/受保护成员 | 544 |
| 带 XML/行注释的类型 | 69 |
| 源码行数（含注释与空行） | 5968 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Localization` — 77 个类型

## 类型与成员

### 源文件 `YamaEngine/Localization/AdvancedLocalizationSystem.cs`

该文件 623 行；下列 12 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.RegularExpressions`, `System.Xml.Linq`

#### `YamaEngine.Localization.TextDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`

#### `YamaEngine.Localization.PluralCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`

#### `YamaEngine.Localization.PluralRules`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / ICU 兼容的复数规则。支持中文(仅Other)、英文(One/Other)、阿拉伯语(Zero/One/Two/Few/Many/Other)等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate PluralCategory PluralRuleDelegate(decimal n, int digits)` | 37 |  |
| `static PluralCategory Select(string culture, decimal n)` | 55 |  |
| `static PluralCategory ChineseRule(decimal n, int digits)` | 70 |  |
| `static PluralCategory EnglishRule(decimal n, int digits)` | 75 |  |
| `static PluralCategory FrenchRule(decimal n, int digits)` | 81 |  |
| `static PluralCategory ArabicRule(decimal n, int digits)` | 87 |  |
| `static PluralCategory RussianRule(decimal n, int digits)` | 100 |  |
| `static PluralCategory PolishRule(decimal n, int digits)` | 110 |  |

#### `YamaEngine.Localization.FormatString`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / ICU 兼容的格式化字符串解析器。支持：{0}, {name}, {count:plural} / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Format(string pattern, params object[] args)` | 133 |  |
| `static string FormatNamed(string pattern, IReadOnlyDictionary<string, object> values, string culture = "en")` | 142 |  |

#### `YamaEngine.Localization.TranslationStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`

#### `YamaEngine.Localization.TranslationEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Localization`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 224 |  |
| `string SourceText` | 225 |  |
| `string TranslatedText` | 226 |  |
| `string? Context` | 227 |  |
| `TranslationStatus Status` | 228 |  |
| `string? Comment` | 229 |  |
| `DateTime LastModified` | 230 |  |
| `string? Author` | 231 |  |

#### `YamaEngine.Localization.FontFallbackChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Localization`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> FontNames` | 242 |  |
| `string ResolveGlyph(char c)` | 243 |  |

#### `YamaEngine.Localization.LocaleCultureInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Localization`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 258 |  |
| `string DisplayName` | 259 |  |
| `string NativeName` | 260 |  |
| `TextDirection Direction` | 261 |  |
| `string DateFormat` | 262 |  |
| `string TimeFormat` | 263 |  |
| `string NumberDecimalSeparator` | 264 |  |
| `string NumberGroupSeparator` | 265 |  |
| `string CurrencySymbol` | 266 |  |
| `string CurrencyFormat` | 267 |  |
| `FontFallbackChain Fonts` | 268 |  |
| `Dictionary<string, string> Metadata` | 269 |  |
| `string FormatDateTime(DateTime dt)` | 271 |  |
| `string FormatNumber(decimal n)` | 272 |  |
| `string FormatCurrency(decimal n)` | 273 |  |

#### `YamaEngine.Localization.LocaleData`

- 类别：`public class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Locale` | 281 |  |
| `StringTable Strings` | 282 |  |
| `TranslationMemory Memory` | 283 |  |
| `LocaleCultureInfo Culture` | 284 |  |
| `string GetString(string key, string? fallback = null)` | 286 |  |
| `string GetFormattedString(string key, IReadOnlyDictionary<string, object> args, string? fallback = null)` | 295 |  |

#### `YamaEngine.Localization.ImportFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`

#### `YamaEngine.Localization.LocaleAssetImporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:314`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / CSV/XLIFF/GetText(.po) 导入导出器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LocaleData ImportCSV(string filePath, string locale, string keyColumn = "Key", string valueColumn = "Value", string contextColumn = "Context")` | 316 |  |
| `static void ExportCSV(LocaleData data, string filePath)` | 348 |  |
| `static LocaleData ImportXLIFF(string filePath, string locale)` | 362 |  |
| `static void ExportXLIFF(LocaleData data, string filePath, string sourceLocale = "en")` | 391 |  |
| `static LocaleData ImportPO(string filePath, string locale)` | 414 |  |
| `static void ExportPO(LocaleData data, string filePath)` | 485 |  |

#### `YamaEngine.Localization.LocalizationLivePreview`

- 类别：`public class`
- 声明位置：`YamaEngine/Localization/AdvancedLocalizationSystem.cs:573`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 编辑器实时语言切换预览系统。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LocalizationLivePreview(LocalizationManager manager)` | 580 |  |
| `bool IsPreviewActive` | 585 |  |
| `string? PreviewLocale` | 586 |  |
| `void BeginPreview(string locale)` | 588 |  |
| `void EndPreview()` | 597 |  |
| `void TogglePreview(string locale)` | 607 |  |
| `void RefreshPreview()` | 615 |  |

### 源文件 `YamaEngine/Localization/LocalizationAssetSystem.cs`

该文件 679 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`

#### `YamaEngine.Localization.LocalizationAssetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化资产类型枚举。 / /summary>

#### `YamaEngine.Localization.AssetFallbackStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化资产回退策略。 / /summary>

#### `YamaEngine.Localization.LocalizationAsset`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化资产基类。定义 Key → 资源路径的映射， / 支持按语言选择不同的资源版本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetId` | 60 | summary>资产唯一标识</summary> |
| `abstract LocalizationAssetType AssetType` | 63 | summary>资产类型</summary> |
| `string DisplayName` | 66 | summary>资产显示名称</summary> |
| `string? Description` | 69 | summary>资产描述</summary> |
| `string RootPath` | 72 | summary>资产根目录（资源的基础路径）</summary> |
| `AssetFallbackStrategy FallbackStrategy` | 75 | summary>回退策略</summary> |
| `LocalizationAsset(string assetId)` | 77 |  |
| `abstract string? GetAssetPath(string localeTag)` | 85 | summary> |
| `abstract bool HasAssetForLocale(string localeTag)` | 90 | summary> |
| `abstract IEnumerable<string> GetRegisteredLocales()` | 93 | summary>获取所有已注册资源的语言标签</summary> |

#### `YamaEngine.Localization.LocalizedTextAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:104`
- 继承/泛型尾缀：`: LocalizationAsset`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化文本资产。支持富文本和 Markdown 格式的长文本内容， / 如书籍、对话文本、教程说明等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LocalizationAssetType AssetType` | 106 |  |
| `bool SupportsRichText` | 109 | summary>是否支持富文本</summary> |
| `bool SupportsMarkdown` | 112 | summary>是否支持 Markdown</summary> |
| `string Encoding` | 115 | summary>文本编码（默认 UTF-8）</summary> |
| `bool CacheEnabled` | 126 | summary>是否启用缓存</summary> |
| `LocalizedTextAsset(string assetId, bool richText = false,` | 128 |  |
| `void SetTextPath(string localeTag, string filePath)` | 137 | summary>注册某语言的文本文件路径</summary> |
| `void SetTextContent(string localeTag, string content)` | 144 | summary>注册某语言的文本内容（内存）</summary> |
| `override string? GetAssetPath(string localeTag)` | 153 |  |
| `string? GetTextContent(string localeTag)` | 160 | summary>获取指定语言的文本内容</summary> |
| `override bool HasAssetForLocale(string localeTag)` | 189 |  |
| `override IEnumerable<string> GetRegisteredLocales()` | 191 |  |
| `void ClearCache()` | 194 | summary>清除缓存</summary> |

#### `YamaEngine.Localization.LocalizedAudioAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:204`
- 继承/泛型尾缀：`: LocalizationAsset`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化音频资产。管理配音、旁白、音效等按语言分版本的多媒体资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LocalizationAssetType AssetType` | 206 |  |
| `string Format` | 209 | summary>音频格式（wav/mp3/ogg 等）</summary> |
| `float Duration` | 212 | summary>音频时长（秒）</summary> |
| `int SampleRate` | 215 | summary>采样率</summary> |
| `LocalizedAudioAsset(string assetId) : base(assetId)` | 221 |  |
| `void SetAudioPath(string localeTag, string filePath)` | 224 | summary>注册某语言的音频文件路径</summary> |
| `override string? GetAssetPath(string localeTag)` | 230 |  |
| `string? GetFullPath(string localeTag)` | 237 | summary>获取完整文件路径</summary> |
| `bool FileExists(string localeTag)` | 244 | summary>检查文件是否存在</summary> |
| `override bool HasAssetForLocale(string localeTag)` | 250 |  |
| `override IEnumerable<string> GetRegisteredLocales()` | 252 |  |

#### `YamaEngine.Localization.LocalizedImageAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:263`
- 继承/泛型尾缀：`: LocalizationAsset`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化图像资产。管理按语言分版本的图片资源， / 如本地化的 Logo、截图、教程图片等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LocalizationAssetType AssetType` | 265 |  |
| `int Width` | 268 | summary>图像宽度</summary> |
| `int Height` | 271 | summary>图像高度</summary> |
| `string Format` | 274 | summary>图像格式（png/jpg/webp 等）</summary> |
| `LocalizedImageAsset(string assetId) : base(assetId)` | 280 |  |
| `void SetImagePath(string localeTag, string filePath)` | 283 | summary>注册某语言的图像文件路径</summary> |
| `override string? GetAssetPath(string localeTag)` | 289 |  |
| `string? GetFullPath(string localeTag)` | 296 | summary>获取完整文件路径</summary> |
| `override bool HasAssetForLocale(string localeTag)` | 302 |  |
| `override IEnumerable<string> GetRegisteredLocales()` | 304 |  |

#### `YamaEngine.Localization.LocalizedVideoAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:314`
- 继承/泛型尾缀：`: LocalizationAsset`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化视频资产。管理本地化的过场动画、教程视频等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LocalizationAssetType AssetType` | 316 |  |
| `string Format` | 319 | summary>视频格式（mp4/webm 等）</summary> |
| `float Duration` | 322 | summary>视频时长（秒）</summary> |
| `int ResolutionWidth` | 325 | summary>视频分辨率宽度</summary> |
| `int ResolutionHeight` | 328 | summary>视频分辨率高度</summary> |
| `LocalizedVideoAsset(string assetId) : base(assetId)` | 333 |  |
| `void SetVideoPath(string localeTag, string filePath)` | 335 |  |
| `override string? GetAssetPath(string localeTag)` | 341 |  |
| `string? GetFullPath(string localeTag)` | 347 |  |
| `override bool HasAssetForLocale(string localeTag)` | 353 |  |
| `override IEnumerable<string> GetRegisteredLocales()` | 355 |  |

#### `YamaEngine.Localization.LocalizedFontAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:367`
- 继承/泛型尾缀：`: LocalizationAsset`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化字体资产。为每种语言指定字体文件和字号调整系数。 / 不同语言可能需要不同字体（如 CJK 语言需要中日韩字体），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LocalizationAssetType AssetType` | 369 |  |
| `LocalizedFontAsset(string assetId) : base(assetId)` | 375 |  |
| `void SetFontConfig(string localeTag, FontConfig config)` | 378 | summary>为指定语言设置字体配置</summary> |
| `void SetFont(string localeTag, string fontPath,` | 385 | summary>为指定语言设置字体（简化版）</summary> |
| `FontConfig? GetFontConfig(string localeTag)` | 397 | summary>获取指定语言的字体配置</summary> |
| `string? GetFontPath(string localeTag)` | 404 | summary>获取字体文件完整路径</summary> |
| `float GetSizeScale(string localeTag)` | 412 | summary>获取字号缩放系数</summary> |
| `float GetScaledSize(string localeTag, float baseSize)` | 420 | summary>根据缩放系数计算最终字号</summary> |
| `override string? GetAssetPath(string localeTag)` | 425 |  |
| `override bool HasAssetForLocale(string localeTag)` | 430 |  |
| `override IEnumerable<string> GetRegisteredLocales()` | 432 |  |

#### `YamaEngine.Localization.FontConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字体配置。描述某种语言使用的字体文件及其属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FontPath` | 441 | summary>字体文件路径（相对或绝对）</summary> |
| `string FamilyName` | 444 | summary>字体族名称（如 "NotoSansSC"）</summary> |
| `float SizeScale` | 447 | summary>字号缩放系数（1.0 = 不缩放）</summary> |
| `string? FallbackFont` | 450 | summary>回退字体（当首选字体缺少字形时使用）</summary> |
| `int Weight` | 453 | summary>字体粗细（100-900）</summary> |
| `string Style` | 456 | summary>字体样式（Normal/Bold/Italic）</summary> |
| `float LineHeightMultiplier` | 459 | summary>行高倍数</summary> |
| `float CharacterSpacing` | 462 | summary>字符间距（像素）</summary> |
| `float WordSpacing` | 465 | summary>单词间距（像素）</summary> |
| `string GetFullPath(string rootPath)` | 468 | summary>获取完整路径</summary> |

#### `YamaEngine.Localization.LocalizationAssetRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationAssetSystem.cs:483`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化资产注册中心。管理所有类型本地化资产的注册与查找。 / 运行时根据当前语言自动选择正确的资产版本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LocalizationAssetRegistry Instance` | 489 | summary>全局单例</summary> |
| `string DefaultFallbackLocale` | 496 | summary>默认回退语言标签</summary> |
| `event EventHandler<LocalizationAsset>? AssetRegistered` | 499 | summary>资产注册事件</summary> |
| `event EventHandler<string>? AssetUnregistered` | 500 |  |
| `void RegisterAsset(LocalizationAsset asset)` | 507 | summary>注册一个本地化资产</summary> |
| `bool UnregisterAsset(string assetId)` | 515 | summary>取消注册一个本地化资产</summary> |
| `LocalizationAsset? GetAsset(string assetId)` | 526 | summary>获取指定资产</summary> |
| `bool HasAsset(string assetId)` | 533 | summary>是否存在指定资产</summary> |
| `IEnumerable<LocalizationAsset> GetAllAssets()` | 536 | summary>获取所有资产</summary> |
| `IEnumerable<LocalizationAsset> GetAssetsByType(LocalizationAssetType type)` | 539 | summary>按类型获取资产</summary> |
| `int AssetCount` | 545 | summary>资产数量</summary> |
| `string? ResolveAssetPath(string assetId, string currentLocale,` | 553 | summary> |
| `string? ResolveTextContent(string assetId, string currentLocale,` | 583 | summary> |
| `FontConfig? ResolveFontConfig(string assetId, string currentLocale,` | 612 | summary> |
| `LocalizedTextAsset CreateTextAsset(string assetId,` | 638 | summary>创建并注册文本资产</summary> |
| `LocalizedAudioAsset CreateAudioAsset(string assetId)` | 648 | summary>创建并注册音频资产</summary> |
| `LocalizedImageAsset CreateImageAsset(string assetId)` | 656 | summary>创建并注册图像资产</summary> |
| `LocalizedVideoAsset CreateVideoAsset(string assetId)` | 664 | summary>创建并注册视频资产</summary> |
| `LocalizedFontAsset CreateFontAsset(string assetId)` | 672 | summary>创建并注册字体资产</summary> |

### 源文件 `YamaEngine/Localization/LocalizationBuildPipeline.cs`

该文件 540 行；下列 4 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Localization.LocalizationBuildResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationBuildPipeline.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 构建验证结果。 / /summary>

#### `YamaEngine.Localization.LocalizationBuildConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationBuildPipeline.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化构建配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string>? TargetLocales` | 41 | summary>目标语言标签列表（null = 构建所有已注册语言）</summary> |
| `string SourceLocale` | 44 | summary>源语言标签</summary> |
| `float MinimumCoverageThreshold` | 47 | summary>最低覆盖率阈值（0.0 - 1.0），低于此值则构建警告</summary> |
| `bool RequireCriticalStrings` | 50 | summary>关键字符串必须全部翻译，否则构建失败</summary> |
| `bool GenerateHotUpdatePatches` | 53 | summary>是否生成热更新差异包</summary> |
| `bool EnableFontSubsetting` | 56 | summary>是否执行字体子集化</summary> |
| `string OutputDirectory` | 59 | summary>输出目录</summary> |
| `bool GenerateMultilingualCsv` | 62 | summary>是否生成多语言对照 CSV</summary> |
| `bool GenerateReport` | 65 | summary>是否生成统计报告</summary> |
| `bool CompressPackages` | 68 | summary>是否压缩资源包</summary> |

#### `YamaEngine.Localization.LocalizationBuildPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationBuildPipeline.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化构建管线。在项目构建时执行本地化相关的处理步骤。 / 集成到引擎主 BuildPipeline 中，作为构建流程的一部分。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<string>? BuildProgress` | 82 | summary>构建进度事件</summary> |
| `event EventHandler<LocalizationBuildReport>? BuildCompleted` | 85 | summary>构建完成事件</summary> |
| `LocalizationBuildReport? CurrentReport` | 90 |  |
| `LocalizationBuildResult Build(LocalizationBuildConfig config)` | 96 | summary> |

#### `YamaEngine.Localization.LocalizationBuildReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationBuildPipeline.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化构建报告。记录构建过程中的所有信息、警告和错误。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LocalizationBuildConfig Config` | 489 | summary>构建配置</summary> |
| `LocalizationBuildResult Result` | 492 | summary>构建结果</summary> |
| `DateTime StartTime` | 495 | summary>构建开始时间</summary> |
| `DateTime EndTime` | 498 | summary>构建结束时间</summary> |
| `double Duration` | 501 | summary>构建耗时（毫秒）</summary> |
| `int TotalCollections` | 504 | summary>处理的总集合数</summary> |
| `int TotalUniqueKeys` | 507 | summary>合并后的唯一 Key 数</summary> |
| `int GeneratedLanguages` | 510 | summary>生成的语言数</summary> |
| `List<string> GeneratedFiles` | 513 | summary>生成的文件列表</summary> |
| `List<string> Warnings` | 516 | summary>警告列表</summary> |
| `List<string> Errors` | 519 | summary>错误列表</summary> |
| `bool HasErrors` | 522 | summary>是否有错误</summary> |
| `bool HasWarnings` | 525 | summary>是否有警告</summary> |
| `override string ToString()` | 527 |  |

### 源文件 `YamaEngine/Localization/LocalizationCoreSystem.cs`

该文件 937 行；下列 10 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Threading`

#### `YamaEngine.Localization.TextDirectionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 文本方向枚举。用于 UI 布局和文本渲染方向控制。 / /summary>

#### `YamaEngine.Localization.LanguageSwitchStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 语言切换策略。控制切换语言后的行为模式。 / /summary>

#### `YamaEngine.Localization.LocalizationPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化查找优先级。当同一 Key 在多个来源中存在时的选择顺序。 / /summary>

#### `YamaEngine.Localization.Locale`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:67`
- 继承/泛型尾缀：`: IEquatable<Locale>, IComparable<Locale>`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / Locale 类：完整描述一种语言/地区组合。 / 包含 BCP-47 标签、ISO 语言码/地区码、显示名、原生名、文本方向、排序规则等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Tag` | 70 | summary>BCP-47 语言标签，如 "en-US"、"zh-CN"、"ja-JP"</summary> |
| `string LanguageCode` | 73 | summary>ISO 639-1 两字母语言码，如 "en"、"zh"、"ja"</summary> |
| `string RegionCode` | 76 | summary>ISO 3166-1 两字母地区码，如 "US"、"CN"、"JP"。可为空。</summary> |
| `string DisplayName` | 79 | summary>英文显示名称，如 "Chinese (Simplified)"</summary> |
| `string NativeName` | 82 | summary>本地化原生名称，如 "简体中文"</summary> |
| `TextDirectionType Direction` | 85 | summary>文本方向（LTR/RTL）</summary> |
| `string SortRuleName` | 88 | summary>排序规则名称（用于字符串比较排序）</summary> |
| `CultureInfo? Culture` | 91 | summary>对应的 CultureInfo（用于数字/日期格式化，可为 null）</summary> |
| `bool IsBuiltIn` | 94 | summary>该语言是否是内置支持的语言</summary> |
| `Locale(string tag, string languageCode, string? regionCode,` | 96 |  |
| `string LanguageOnly` | 115 | summary>语言代码部分（不含地区），如 "en" from "en-US"</summary> |
| `bool IsRTL` | 118 | summary>是否是 RTL 语言</summary> |
| `StringComparer GetComparer()` | 121 | summary>获取用于字符串比较的 StringComparer</summary> |
| `bool Equals(Locale? other)` | 128 |  |
| `override bool Equals(object? obj)` | 134 |  |
| `override int GetHashCode()` | 136 |  |
| `int CompareTo(Locale? other)` | 138 |  |
| `override string ToString()` | 144 |  |
| `bool MatchesTag(string tag)` | 147 | summary>判断此 Locale 是否与目标标签匹配（支持语言代码级别匹配）</summary> |

#### `YamaEngine.Localization.LanguageDetectionPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 语言检测优先级。定义自动检测语言时的来源优先级。 / /summary>

#### `YamaEngine.Localization.HotReloadState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 热重载状态。跟踪语言包热重载过程。 / /summary>

#### `YamaEngine.Localization.LanguageChangedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:190`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 语言切换事件参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Locale OldLocale` | 193 | summary>切换前的语言</summary> |
| `Locale NewLocale` | 195 | summary>切换后的语言</summary> |
| `LanguageSwitchStrategy Strategy` | 197 | summary>切换策略</summary> |
| `bool RequiresRestart` | 199 | summary>是否需要重启才完全生效</summary> |
| `LanguageChangedEventArgs(Locale oldLocale, Locale newLocale,` | 201 |  |

#### `YamaEngine.Localization.HotReloadStateChangedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:215`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 热重载状态变化事件参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LocaleTag` | 218 | summary>重载中的目标语言标签</summary> |
| `HotReloadState State` | 220 | summary>当前状态</summary> |
| `string? Error` | 222 | summary>错误信息（仅 Failed 状态时有值）</summary> |
| `float Progress` | 224 | summary>重载进度（0.0 - 1.0）</summary> |
| `HotReloadStateChangedEventArgs(string localeTag, HotReloadState state,` | 226 |  |

#### `YamaEngine.Localization.LocalizationManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:250`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化管理器（LocalizationManager）—— yama引擎本地化系统的全局单例核心。 / 职责：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LocalizationManager Instance` | 257 | summary>全局单例实例</summary> |
| `Locale CurrentLocale` | 286 | summary>当前激活语言</summary> |
| `Locale DefaultLocale` | 289 | summary>引擎默认语言</summary> |
| `Locale? FallbackLocale` | 292 | summary>回退语言（当前语言缺失翻译时使用）</summary> |
| `LanguageSwitchStrategy SwitchStrategy` | 299 | summary>语言切换策略</summary> |
| `HotReloadState HotReloadState` | 306 | summary>热重载当前状态</summary> |
| `IReadOnlyCollection<Locale> RegisteredLocales` | 309 | summary>所有已注册的语言</summary> |
| `bool IsInitialized` | 312 | summary>是否已初始化</summary> |
| `event EventHandler<LanguageChangedEventArgs>? LanguageChanged` | 317 | summary>语言切换事件</summary> |
| `event EventHandler<HotReloadStateChangedEventArgs>? HotReloadStateChanged` | 320 | summary>热重载状态变化事件</summary> |
| `event EventHandler<Locale>? LocaleRegistered` | 323 | summary>语言注册事件</summary> |
| `event EventHandler<Locale>? LocaleUnregistered` | 326 | summary>语言卸载事件</summary> |
| `void Initialize(string? userSettingLanguage = null,` | 532 | summary> |
| `void Reset()` | 558 | summary> |
| `void RegisterLocale(Locale locale)` | 572 | summary>注册一个新语言到系统中</summary> |
| `bool UnregisterLocale(string tag)` | 580 | summary>注销一个语言</summary> |
| `Locale? GetLocale(string tag)` | 597 | summary>根据标签获取语言（精确匹配）</summary> |
| `bool TryGetLocale(string tag, out Locale locale)` | 604 | summary>尝试获取语言</summary> |
| `Locale? GetLocaleByLanguageCode(string languageCode)` | 610 | summary>根据语言代码（不含地区）获取第一个匹配的语言</summary> |
| `bool IsLocaleRegistered(string tag)` | 617 | summary>检查某语言是否已注册</summary> |
| `IEnumerable<string> GetAllLocaleTags()` | 623 | summary>获取所有已注册语言标签</summary> |
| `IEnumerable<Locale> GetLTRLocales()` | 629 | summary>获取 LTR 语言列表</summary> |
| `IEnumerable<Locale> GetRTLLocales()` | 635 | summary>获取 RTL 语言列表</summary> |
| `int LocaleCount` | 641 | summary>获取已注册语言数量</summary> |
| `Locale DetectLanguage()` | 651 | summary> |
| `void SetDetectionOrder(params LanguageDetectionPriority[] order)` | 708 | summary>设置语言检测优先级顺序</summary> |
| `void SetUserLanguage(string localeTag)` | 716 | summary>设置用户语言偏好（优先级最高）</summary> |
| `bool SwitchLanguage(string localeTag)` | 733 | summary> |
| `bool SwitchLanguage(Locale targetLocale)` | 746 | summary>切换当前语言（传入 Locale 对象）</summary> |
| `bool SetLocale(string localeTag)` | 783 | summary> |
| `string Localize(string key)` | 806 | summary> |
| `string Localize(string key, params object[] args)` | 823 | summary> |
| `void SetCodeOverride(string key, string value)` | 844 | summary>设置代码级别的翻译覆盖</summary> |
| `bool RemoveCodeOverride(string key)` | 851 | summary>移除代码覆盖</summary> |
| `void ClearCodeOverrides()` | 854 | summary>清空所有代码覆盖</summary> |
| `void HotReload(string? localeTag = null)` | 865 | summary> |
| `void ResetHotReloadState()` | 887 | summary>重置热重载状态到 Idle</summary> |
| `LocalizationManagerStats GetStats()` | 905 | summary>获取本地化管理器状态摘要</summary> |

#### `YamaEngine.Localization.LocalizationManagerStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationCoreSystem.cs:922`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>本地化管理器统计信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 924 |  |
| `string CurrentLocaleTag` | 925 |  |
| `string DefaultLocaleTag` | 926 |  |
| `string FallbackLocaleTag` | 927 |  |
| `int RegisteredLocaleCount` | 928 |  |
| `string SwitchStrategy` | 929 |  |
| `string HotReloadState` | 930 |  |
| `int CodeOverrideCount` | 931 |  |
| `override string ToString()` | 933 |  |

### 源文件 `YamaEngine/Localization/LocalizationEditorSystem.cs`

该文件 888 行；下列 17 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Localization.ApprovalState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 审批状态枚举。 / /summary>

#### `YamaEngine.Localization.LocalizationDashboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 本地化总览面板。显示项目本地化的整体状态， / 包括语言列表、翻译进度、覆盖率、缺失字符串等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler? DataRefreshed` | 48 | summary>仪表板数据刷新事件</summary> |
| `IReadOnlyList<LocaleOverview> LocaleOverviews` | 54 | summary>所有语言概览</summary> |
| `int TotalStringCount` | 57 | summary>项目总字符串数（以源语言表为基准）</summary> |
| `int SupportedLanguageCount` | 60 | summary>项目支持的语言数</summary> |
| `float OverallCoverage` | 63 | summary>项目整体覆盖率（所有语言的加权平均）</summary> |
| `int TotalMissingStrings` | 66 | summary>总缺失字符串数（跨所有语言）</summary> |
| `int TotalCriticalMissing` | 69 | summary>总关键缺失字符串数</summary> |
| `void Refresh()` | 75 | summary> |
| `LocaleOverview? GetLowestCoverageLocale()` | 132 | summary>获取覆盖率最低的语言</summary> |
| `IEnumerable<LocaleOverview> GetLocalesWithCriticalMissing()` | 138 | summary>获取缺少关键字符串的语言列表</summary> |

#### `YamaEngine.Localization.LocaleOverview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>语言概览数据</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LocaleTag` | 147 |  |
| `int TotalKeys` | 148 |  |
| `int TranslatedCount` | 149 |  |
| `int MissingCount` | 150 |  |
| `int CriticalMissingCount` | 151 |  |
| `float Coverage` | 152 |  |
| `float CoveragePercent` | 153 |  |
| `override string ToString()` | 155 |  |

#### `YamaEngine.Localization.TranslationWorkspace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 翻译工作区。提供逐条翻译的工作环境， / 支持筛选未翻译、搜索、批量操作等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetLocale` | 170 | summary>当前翻译的语言标签</summary> |
| `StringTableCollection? CurrentCollection` | 173 | summary>当前工作的字符串集合</summary> |
| `TranslationFilter Filter` | 182 | summary>筛选器</summary> |
| `event EventHandler<(string Key, string NewValue)>? TranslationChanged` | 185 | summary>翻译修改事件</summary> |
| `TranslationWorkspace(string targetLocale)` | 187 |  |
| `void LoadCollection(StringTableCollection collection)` | 193 | summary>加载字符串集合</summary> |
| `void ApplyFilter()` | 200 | summary>应用筛选器</summary> |
| `int FilteredCount` | 239 | summary>筛选后条目数量</summary> |
| `bool MoveNext()` | 242 | summary>导航到下一条</summary> |
| `bool MovePrevious()` | 253 | summary>导航到上一条</summary> |
| `StringTableEntry? CurrentEntry` | 264 | summary>获取当前条目</summary> |
| `string? GetSourceText(string key)` | 270 | summary>获取源语言文本（用于参考对照）</summary> |
| `void SetTranslation(string value, string? translator = null)` | 277 | summary>设置当前条目的翻译</summary> |
| `bool JumpTo(int index)` | 295 | summary>跳转到指定索引</summary> |

#### `YamaEngine.Localization.TranslationFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>翻译筛选器</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StringEntryState? StateFilter` | 310 | summary>按状态筛选（null = 不过滤）</summary> |
| `bool UntranslatedOnly` | 313 | summary>仅显示未翻译</summary> |
| `bool CriticalOnly` | 316 | summary>仅显示关键字符串</summary> |
| `string? SearchPattern` | 319 | summary>搜索关键词</summary> |
| `string? KeyPrefix` | 322 | summary>按 Key 前缀筛选</summary> |

#### `YamaEngine.Localization.TranslationMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 翻译记忆库（Translation Memory, TM）。 / 缓存已翻译的短语对（源语言→目标语言），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TranslationMemory Instance` | 340 | summary>全局单例</summary> |
| `float MinSimilarityThreshold` | 343 | summary>最小匹配相似度阈值（0.0 - 1.0）</summary> |
| `int MaxSuggestions` | 346 | summary>最大返回建议数</summary> |
| `int Count` | 356 | summary>总条目数</summary> |
| `TranslationMemory()` | 359 | summary>公开构造（供资产加载/编辑器以独立实例构建；单例仍经 <see cref="Instance"/> 获取）。</summary> |
| `void AddEntry(string sourceText, string translatedText,` | 362 | summary>添加一条翻译记忆</summary> |
| `List<TranslationMemorySuggestion> FindSuggestions(` | 381 | summary> |
| `string? FindExactMatch(string sourceText, string sourceLocale, string targetLocale)` | 411 | summary>精确匹配</summary> |
| `string? Translate(string key, string? fallback = null)` | 422 | summary> |
| `void AddOrUpdate(TranslationEntry entry)` | 430 | summary>添加或更新一个键控翻译条目（与底层模糊匹配结构同步）。</summary> |
| `TranslationEntry? GetByKey(string key)` | 439 | summary>按键获取翻译条目。</summary> |
| `IEnumerable<TranslationEntry> GetAll()` | 446 | summary>获取所有键控翻译条目。</summary> |
| `void ImportFromStringTableCollection(StringTableCollection collection,` | 449 | summary>从字符串集合批量导入翻译记忆</summary> |

#### `YamaEngine.Localization.TranslationMemoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:505`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>翻译记忆条目</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceText` | 507 |  |
| `string TranslatedText` | 508 |  |
| `string SourceLocale` | 509 |  |
| `string TargetLocale` | 510 |  |
| `string? Context` | 511 |  |
| `DateTime Timestamp` | 512 |  |

#### `YamaEngine.Localization.TranslationMemorySuggestion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:516`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>翻译记忆建议</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceText` | 518 |  |
| `string TranslatedText` | 519 |  |
| `float Similarity` | 520 |  |
| `string? Context` | 521 |  |
| `DateTime Timestamp` | 522 |  |
| `float SimilarityPercent` | 523 |  |
| `override string ToString()` | 525 |  |

#### `YamaEngine.Localization.IMachineTranslator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 机器翻译接口。预留翻译服务接口， / 支持 Google Translate、DeepL、本地模型等多种后端。

#### `YamaEngine.Localization.PlaceholderTranslator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:559`
- 继承/泛型尾缀：`: IMachineTranslator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 内置占位机器翻译器（用于编辑器原型测试）。 / 直接返回源文本 + 语言标签作为占位。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 561 |  |
| `bool IsAvailable` | 562 |  |
| `string Translate(string text, string sourceLocale, string targetLocale)` | 564 |  |
| `List<string> TranslateBatch(List<string> texts, string sourceLocale, string targetLocale)` | 569 |  |
| `string DetectLanguage(string text)` | 574 |  |

#### `YamaEngine.Localization.Glossary`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:588`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 术语表（Glossary）。定义项目中专有名词的强制翻译， / 确保一致性和正确性。例如角色名、地名、技能名等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Glossary Instance` | 594 | summary>全局单例</summary> |
| `int Count` | 601 | summary>术语数量</summary> |
| `event EventHandler<GlossaryTerm>? TermAdded` | 604 | summary>术语添加事件</summary> |
| `event EventHandler<GlossaryTerm>? TermRemoved` | 605 |  |
| `void AddTerm(GlossaryTerm term)` | 610 | summary>添加术语</summary> |
| `bool RemoveTerm(string sourceTerm)` | 619 | summary>移除术语</summary> |
| `GlossaryTerm? GetTerm(string sourceTerm)` | 630 | summary>获取术语</summary> |
| `string? GetTranslation(string sourceTerm, string targetLocale)` | 639 | summary> |
| `IEnumerable<GlossaryTerm> GetAllTerms()` | 650 | summary>获取所有术语</summary> |
| `IEnumerable<GlossaryMatch> FindTermsInText(string text, string targetLocale)` | 653 | summary>检查文本中是否包含术语</summary> |
| `List<GlossaryConsistencyIssue> CheckConsistency(` | 679 | summary>一致性检查：检查翻译中术语是否被正确使用</summary> |

#### `YamaEngine.Localization.GlossaryTerm`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:717`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>术语条目</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceTerm` | 720 | summary>原词（源语言）</summary> |
| `Dictionary<string, string> Translations` | 723 | summary>各语言翻译：localeTag → 翻译</summary> |
| `string Category` | 726 | summary>术语类别（角色名/地名/技能名/UI术语等）</summary> |
| `string? Description` | 729 | summary>术语说明（供译者参考）</summary> |
| `bool IsMandatory` | 732 | summary>是否为强制术语（必须在翻译中一致使用）</summary> |
| `bool CaseSensitive` | 735 | summary>是否区分大小写</summary> |

#### `YamaEngine.Localization.GlossaryMatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:739`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>术语匹配结果</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GlossaryTerm Term` | 741 |  |
| `int Position` | 742 |  |
| `int Length` | 743 |  |
| `string? SuggestedTranslation` | 744 |  |

#### `YamaEngine.Localization.GlossaryConsistencyIssue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:748`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>术语一致性检查问题</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Term` | 750 |  |
| `GlossaryIssueType IssueType` | 751 |  |
| `string Description` | 752 |  |
| `override string ToString()` | 754 |  |

#### `YamaEngine.Localization.GlossaryIssueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:758`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>术语问题类型</summary>

#### `YamaEngine.Localization.TranslationApproval`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:775`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 审批流程管理。实现翻译→审核→批准→发布的完整工作流。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<ApprovalRecord>? TranslationSubmitted` | 781 | summary>翻译提交事件</summary> |
| `event EventHandler<ApprovalRecord>? ReviewCompleted` | 783 | summary>审核事件</summary> |
| `event EventHandler<ApprovalRecord>? ApprovalCompleted` | 785 | summary>批准事件</summary> |
| `event EventHandler<ApprovalRecord>? Rejected` | 787 | summary>拒绝事件</summary> |
| `ApprovalRecord SubmitTranslation(string collectionId, string key,` | 790 | summary>提交翻译（进入 PendingReview 状态）</summary> |
| `ApprovalRecord Review(string recordId, string reviewer,` | 811 | summary>审核翻译（通过 → PendingApproval）</summary> |
| `ApprovalRecord Approve(string recordId, string approver,` | 837 | summary>批准翻译（可发布）</summary> |
| `IEnumerable<ApprovalRecord> GetPendingReviews()` | 853 | summary>获取所有待审核的记录</summary> |
| `IEnumerable<ApprovalRecord> GetPendingApprovals()` | 859 | summary>获取所有待批准的记录</summary> |
| `IReadOnlyList<ApprovalRecord> GetAllRecords()` | 865 | summary>获取所有记录</summary> |

#### `YamaEngine.Localization.ApprovalRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/LocalizationEditorSystem.cs:869`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>审批记录</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RecordId` | 871 |  |
| `string CollectionId` | 872 |  |
| `string Key` | 873 |  |
| `string LocaleTag` | 874 |  |
| `string Translation` | 875 |  |
| `string Translator` | 876 |  |
| `string? Reviewer` | 877 |  |
| `string? Approver` | 878 |  |
| `ApprovalState State` | 879 |  |
| `DateTime SubmittedAt` | 880 |  |
| `DateTime? ReviewedAt` | 881 |  |
| `DateTime? ApprovedAt` | 882 |  |
| `string? Comment` | 883 |  |
| `string? ReviewComment` | 884 |  |
| `string? ApprovalComment` | 885 |  |
| `string? RejectionReason` | 886 |  |

### 源文件 `YamaEngine/Localization/PluralRulesSystem.cs`

该文件 639 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Localization.PluralForm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/PluralRulesSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / CLDR 复数形式枚举。 / 不同语言有不同数量的复数类别，此枚举覆盖所有可能的类别。

#### `YamaEngine.Localization.PluralRule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/PluralRulesSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 复数规则。根据数值判断应使用的复数形式。 / 每条规则关联一个 PluralForm 和一个条件判断函数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PluralForm Form` | 50 | summary>该规则对应的复数形式</summary> |
| `string RuleExpression` | 53 | summary>CLDR 规则表达式（如 "i = 1 and v = 0"）</summary> |
| `bool UsesExpression` | 59 | summary>是否使用 CLDR 表达式（用于序列化/调试）</summary> |
| `PluralRule(PluralForm form, Func<decimal, bool> condition,` | 64 | summary> |
| `bool Matches(decimal number)` | 74 | summary>判断给定数值是否匹配此复数形式</summary> |
| `override string ToString()` | 77 | summary>获取所有 CLDR 标准规则</summary> |

#### `YamaEngine.Localization.PluralRuleSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/PluralRulesSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 复数规则集。一种语言的所有复数形式规则组合。 / 根据数值按优先级逐一检查规则，返回第一个匹配的 PluralForm。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LanguageCode` | 91 | summary>语言代码（如 "en"、"zh"、"ru"、"ar"）</summary> |
| `int FormCount` | 94 | summary>该语言支持的复数形式数量</summary> |
| `IReadOnlyList<PluralRule> Rules` | 97 | summary>所有规则</summary> |
| `PluralRuleSet(string languageCode)` | 102 |  |
| `void AddRule(PluralRule rule)` | 108 | summary>添加规则（自动按优先级排序：Other 总是最后）</summary> |
| `PluralForm GetPluralForm(decimal number)` | 120 | summary> |
| `PluralRule? GetRule(PluralForm form)` | 131 | summary>获取指定复数形式的规则</summary> |

#### `YamaEngine.Localization.PluralRulesRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/PluralRulesSystem.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 复数规则注册中心。管理所有语言的复数规则集。 / 内置 CLDR 标准的 30+ 种语言规则。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PluralRulesRegistry Instance` | 162 | summary>全局单例</summary> |
| `int RegisteredCount` | 169 | summary>已注册的语言数量</summary> |
| `void RegisterRuleSet(PluralRuleSet ruleSet)` | 525 | summary>注册自定义复数规则集</summary> |
| `PluralRuleSet? GetRuleSet(string languageCode)` | 532 | summary>获取指定语言的复数规则集</summary> |
| `bool HasRuleSet(string languageCode)` | 539 | summary>判断某语言是否已注册复数规则</summary> |
| `PluralForm GetPluralForm(string languageCode, decimal number)` | 544 | summary> |
| `IEnumerable<string> GetRegisteredLanguages()` | 554 | summary>获取所有已注册的语言代码</summary> |
| `IEnumerable<PluralRuleSet> GetAllRuleSets()` | 557 | summary>获取所有已注册的规则集</summary> |

#### `YamaEngine.Localization.PluralFormatter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/PluralRulesSystem.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 复数字符串格式化器。根据数量和语言自动选择正确的复数形式文本。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Set(PluralForm form, string template)` | 577 | summary>设置指定复数形式的模板</summary> |
| `void SetOther(string template)` | 584 | summary>设置 Other 形式模板</summary> |
| `void SetOne(string template)` | 587 | summary>设置 One 形式模板</summary> |
| `string Format(decimal count, string languageCode,` | 594 | summary> |
| `void SetTemplates(Dictionary<string, string> templates)` | 624 | summary>从字典批量设置模板</summary> |
| `IReadOnlyDictionary<PluralForm, string> GetTemplates()` | 637 | summary>获取所有已设置的模板</summary> |

### 源文件 `YamaEngine/Localization/RTLTextSystem.cs`

该文件 616 行；下列 12 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text`

#### `YamaEngine.Localization.ParagraphDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 段落方向枚举。控制整个段落/文本块的方向。 / /summary>

#### `YamaEngine.Localization.NumberSystem`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 数字系统枚举。 / /summary>

#### `YamaEngine.Localization.BidiCharacterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / Unicode 双向类型（简化版）。 / /summary>

#### `YamaEngine.Localization.BidiCharacterClassifier`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / Unicode 双向字符分类器。根据字符的 Unicode 码位判断其双向类型。 / 简化实现，覆盖最常用的 RTL 字符范围。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static BidiCharacterType Classify(char c)` | 89 | summary>判断字符的双向类型</summary> |
| `static bool IsRightToLeft(char c)` | 130 | summary>判断字符是否是强 RTL 字符</summary> |
| `static bool IsLeftToRight(char c)` | 136 | summary>判断字符是否是强 LTR 字符</summary> |
| `static bool IsArabicCharacter(char c)` | 142 | summary>阿拉伯语字符范围</summary> |
| `static bool IsHebrewCharacter(char c)` | 150 | summary>希伯来语字符范围</summary> |
| `static bool IsLatinCharacter(char c)` | 155 | summary>拉丁语字符范围</summary> |
| `static bool IsCJKCharacter(char c)` | 161 | summary>CJK 字符范围</summary> |
| `static bool IsCyrillicCharacter(char c)` | 169 | summary>西里尔语字符范围</summary> |
| `static bool IsGreekCharacter(char c)` | 174 | summary>希腊语字符范围</summary> |
| `static bool IsThaiCharacter(char c)` | 179 | summary>泰语字符范围</summary> |

#### `YamaEngine.Localization.BidiTextAnalyzer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 双向文本分析器。检测文本的基线方向， / 实现 Unicode 双向算法的简化版本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TextDirectionType DetectDirection(string text)` | 197 | summary> |
| `static List<BidiRun> AnalyzeRuns(string text, TextDirectionType baseDirection)` | 217 | summary> |
| `static string ReorderVisual(string text, TextDirectionType baseDirection)` | 274 | summary> |
| `static bool ContainsRTL(string text)` | 287 | summary>检查文本是否包含 RTL 字符</summary> |
| `static bool ContainsLTR(string text)` | 294 | summary>检查文本是否包含 LTR 字符</summary> |
| `static bool IsPureRTL(string text)` | 301 | summary>检查文本是否为纯 RTL</summary> |

#### `YamaEngine.Localization.BidiRun`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>双向文本运行（一段连续同方向文本）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 316 | summary>文本内容</summary> |
| `TextDirectionType Direction` | 318 | summary>方向</summary> |
| `int StartIndex` | 320 | summary>在原文中的起始索引</summary> |
| `int Length` | 322 | summary>长度</summary> |

#### `YamaEngine.Localization.NumberConverter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 数字系统转换器。在西方阿拉伯数字、印度-阿拉伯数字、 / 波斯数字、天城文数字、泰文数字之间转换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NumberSystem GetSystemForLocale(string localeTag)` | 354 | summary>根据语言代码获取默认数字系统</summary> |
| `static string ConvertDigits(string text, NumberSystem targetSystem)` | 369 | summary>转换数字字符串到指定系统</summary> |
| `static string ConvertDigitsForLocale(string text, string localeTag)` | 395 | summary>转换数字到语言对应的数字系统</summary> |

#### `YamaEngine.Localization.RTLLayoutHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / RTL 布局辅助工具。在 RTL 模式下翻转 UI 坐标和布局。 / 用于 Widget 对齐、间距、位置镜像等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float MirrorX(float x, float containerWidth)` | 413 | summary>水平镜像 X 坐标（在指定容器宽度内）</summary> |
| `static System.Numerics.Vector4 MirrorRect(` | 419 | summary>水平镜像矩形</summary> |
| `static HorizontalAlignment MirrorAlignment(HorizontalAlignment alignment)` | 431 | summary>镜像对齐方式</summary> |
| `static Thickness MirrorThickness(Thickness thickness)` | 444 | summary>镜像边距</summary> |
| `static Vector4 MirrorMargin(Vector4 margin)` | 456 | summary>镜像边距（Vector4 版本：Left, Top, Right, Bottom）</summary> |
| `static float MirrorOffset(float offset, float elementWidth)` | 462 | summary>镜像水平偏移</summary> |

#### `YamaEngine.Localization.HorizontalAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>水平对齐枚举</summary>

#### `YamaEngine.Localization.Thickness`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:478`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>边距（四方向独立）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Left` | 480 |  |
| `float Top` | 481 |  |
| `float Right` | 482 |  |
| `float Bottom` | 483 |  |

#### `YamaEngine.Localization.RTLTextProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:493`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / RTL 文本处理器。提供文本方向处理、数字转换、布局提示等完整功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RTLTextProcessor Instance` | 499 | summary>全局单例</summary> |
| `bool RTLEnabled` | 502 | summary>是否启用 RTL 处理</summary> |
| `TextDirectionType CurrentDirection` | 505 | summary>当前文本方向</summary> |
| `void UpdateDirection(string localeTag)` | 510 | summary>更新当前方向（根据语言自动检测）</summary> |
| `string ProcessText(string text, string localeTag,` | 522 | summary>处理文本：方向转换 + 数字转换</summary> |
| `TextDirectionType DetectTextDirection(string text, string localeTag)` | 547 | summary>检测文本方向（结合语言设置和文本内容）</summary> |
| `ParagraphDirection GetParagraphDirection(string text, string localeTag)` | 565 | summary>获取段落方向</summary> |
| `RTLLayoutAdjustment ComputeLayoutAdjustment(` | 581 | summary>为 UI Widget 应用 RTL 调整</summary> |

#### `YamaEngine.Localization.RTLLayoutAdjustment`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/RTLTextSystem.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / RTL 布局调整信息。UI 系统根据此信息自动调整 Widget 位置和大小。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRTL` | 605 | summary>是否处于 RTL 模式</summary> |
| `float ContainerWidth` | 608 | summary>容器宽度（用于坐标镜像）</summary> |
| `TextDirectionType TextDirection` | 611 | summary>文本方向</summary> |
| `NumberSystem NumberSystem` | 614 | summary>数字系统</summary> |

### 源文件 `YamaEngine/Localization/StringTableSystem.cs`

该文件 1046 行；下列 7 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Text.RegularExpressions`

#### `YamaEngine.Localization.StringEntryState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字符串表条目状态（用于翻译工作流跟踪）。 / /summary>

#### `YamaEngine.Localization.StringTableEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字符串表条目。包含 Key、翻译文本、复数形式、性别变体、 / 译者备注、状态等完整信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 51 | summary>字符串键（唯一标识符，如 "UI.MainMenu.Start"）</summary> |
| `string Value` | 54 | summary>翻译文本（主文本 / 默认形式）</summary> |
| `Dictionary<int, string> PluralForms` | 57 | summary>复数形式文本。索引映射到 PluralForm 枚举。</summary> |
| `string? MasculineValue` | 60 | summary>男性变体文本</summary> |
| `string? FeminineValue` | 63 | summary>女性变体文本</summary> |
| `string? NeutralValue` | 66 | summary>中性变体文本</summary> |
| `string? Comment` | 69 | summary>译者备注（不显示给玩家）</summary> |
| `StringEntryState State` | 72 | summary>条目状态</summary> |
| `string? Context` | 75 | summary>上下文信息（帮助译者理解上下文）</summary> |
| `DateTime LastModified` | 78 | summary>最后修改时间</summary> |
| `string? ModifiedBy` | 81 | summary>最后修改者</summary> |
| `bool IsCritical` | 84 | summary>是否已标记为关键字符串（必须翻译）</summary> |
| `bool IsRichText` | 87 | summary>是否支持富文本/Markdown</summary> |
| `string? Source` | 90 | summary>字符串来源（代码/蓝图/资产等）</summary> |
| `string Template` | 93 | summary>获取用于格式化前的原始模板文本</summary> |
| `override string ToString()` | 95 |  |

#### `YamaEngine.Localization.StringTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字符串表。保存某种语言下的所有本地化条目， / 以 Key → StringTableEntry 的映射存储。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TableId` | 106 | summary>字符串表唯一标识</summary> |
| `string LocaleTag` | 109 | summary>所属语言标签</summary> |
| `string DisplayName` | 112 | summary>字符串表显示名称</summary> |
| `string? Description` | 115 | summary>字符串表描述</summary> |
| `int Count` | 118 | summary>条目数量</summary> |
| `IEnumerable<string> Keys` | 121 | summary>所有键</summary> |
| `IEnumerable<StringTableEntry> Entries` | 124 | summary>所有条目</summary> |
| `event EventHandler<StringTableEntry>? EntryAdded` | 130 | summary>字符串表修改事件</summary> |
| `event EventHandler<(string Key, StringTableEntry Entry)>? EntryModified` | 131 |  |
| `event EventHandler<string>? EntryRemoved` | 132 |  |
| `StringTable(string tableId, string localeTag,` | 134 |  |
| `StringTable() : this("default", "en")` | 144 | summary>默认字符串表（供简化/资产加载路径使用，使用 "default" 表与 "en" 语言）。</summary> |
| `string this[string key]` | 149 | summary>按键索引访问字符串（读写便捷入口，底层委托 <see cref="Set(string, string, string?)"/> 与 <see cref="Get(string)"/>）。</summary> |
| `IEnumerable<KeyValuePair<string, string>> GetAll()` | 156 | summary>获取所有键值对（<see cref="KeyValuePair{TKey,TValue}"/> 形式，便于资产导出遍历）。</summary> |
| `void Set(string key, string value, string? comment = null)` | 162 | summary>添加或更新一条字符串</summary> |
| `void Set(StringTableEntry entry)` | 183 | summary>添加或更新一条完整条目</summary> |
| `string? Get(string key)` | 198 | summary>获取一条字符串</summary> |
| `bool TryGet(string key, out StringTableEntry? entry)` | 206 | summary>尝试获取完整条目</summary> |
| `bool Contains(string key)` | 212 | summary>是否存在某键</summary> |
| `bool Remove(string key)` | 215 | summary>移除一条字符串</summary> |
| `void Clear()` | 226 | summary>清空所有条目</summary> |
| `IEnumerable<StringTableEntry> SearchByKey(string pattern)` | 234 | summary>按键搜索（支持通配符 * 和 ?）</summary> |
| `IEnumerable<StringTableEntry> SearchByValue(string pattern)` | 244 | summary>按值搜索</summary> |
| `IEnumerable<StringTableEntry> FilterByState(StringEntryState state)` | 254 | summary>按状态筛选</summary> |
| `IEnumerable<StringTableEntry> GetUntranslated()` | 260 | summary>获取未翻译的条目</summary> |
| `IReadOnlyDictionary<string, StringTableEntry> GetAllEntries()` | 268 | summary>获取所有条目的只读字典视图</summary> |

#### `YamaEngine.Localization.StringTableCollection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字符串表集合。管理同一组 Key 在不同语言下的翻译。 / 类似 UE 的 String Table Collection / Unity 的 String Table Collection。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CollectionId` | 291 | summary>集合唯一标识</summary> |
| `string DisplayName` | 294 | summary>集合显示名称</summary> |
| `string? Description` | 297 | summary>集合描述</summary> |
| `string SourceLocaleTag` | 300 | summary>源语言（Key 的原始语言）</summary> |
| `IEnumerable<string> LoadedLocaleTags` | 303 | summary>集合中已加载的语言标签</summary> |
| `int LoadedLocaleCount` | 306 | summary>已加载语言数量</summary> |
| `IEnumerable<string> BaseKeys` | 309 | summary>基础语言表的 Key 集合（用于覆盖率计算）</summary> |
| `IEnumerable<string> AllKeys` | 315 | summary>所有 Key（取所有语言的并集）</summary> |
| `event EventHandler<(string LocaleTag, StringTable Table)>? TableLoaded` | 330 | summary>字符串表加载/变更事件</summary> |
| `event EventHandler<string>? TableUnloaded` | 331 |  |
| `event EventHandler? CollectionModified` | 332 |  |
| `StringTableCollection(string collectionId,` | 338 |  |
| `void AddTable(StringTable table)` | 350 | summary>添加一个语言的字符串表到集合</summary> |
| `StringTable? GetTable(string localeTag)` | 359 | summary>获取指定语言的字符串表</summary> |
| `bool RemoveTable(string localeTag)` | 366 | summary>移除一个语言的字符串表</summary> |
| `bool HasTable(string localeTag)` | 378 | summary>是否存在某语言的字符串表</summary> |
| `IEnumerable<StringTable> GetAllTables()` | 381 | summary>获取所有字符串表</summary> |
| `string GetLocalizedString(string localeTag, string key)` | 389 | summary> |
| `string GetLocalizedString(string localeTag, string key,` | 407 | summary>带参数的本地化字符串查找</summary> |
| `string GetLocalizedStringFormatted(string localeTag, string key,` | 424 | summary>带命名参数的本地化字符串查找</summary> |
| `IEnumerable<string> GetMissingKeys(string localeTag)` | 443 | summary> |
| `IEnumerable<string> GetExtraKeys(string localeTag)` | 454 | summary> |
| `CoverageReport GetCoverageReport(string localeTag)` | 466 | summary> |
| `IEnumerable<CoverageReport> GetAllCoverageReports()` | 514 | summary>获取所有语言的覆盖率报告</summary> |
| `int ImportFromCsv(string localeTag, string csvContent,` | 522 | summary>从 CSV 批量导入字符串到指定语言表</summary> |
| `int ImportFromJson(string localeTag, string jsonContent,` | 547 | summary>从 JSON 批量导入字符串到指定语言表</summary> |
| `string ExportToCsv(string localeTag)` | 568 | summary>导出指定语言表为 CSV 格式</summary> |
| `string ExportToJson(string localeTag, bool indent = true)` | 588 | summary>导出指定语言表为 JSON 格式</summary> |
| `string ExportMultilingualCsv()` | 609 | summary>导出为多语言对照 CSV（每种语言一列）</summary> |

#### `YamaEngine.Localization.CoverageReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:698`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary>翻译覆盖率报告</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LocaleTag` | 701 | summary>语言标签</summary> |
| `int TotalKeys` | 704 | summary>总 Key 数（以源语言表为基准）</summary> |
| `int TranslatedCount` | 707 | summary>已翻译 Key 数</summary> |
| `int MissingCount` | 710 | summary>缺失 Key 数</summary> |
| `int CriticalMissingCount` | 713 | summary>关键字符串缺失数</summary> |
| `float CoverageRatio` | 716 | summary>覆盖率（0.0 - 1.0）</summary> |
| `int DraftCount` | 719 | summary>草稿数量</summary> |
| `int ReviewedCount` | 722 | summary>已审核数量</summary> |
| `int ApprovedCount` | 725 | summary>已批准数量</summary> |
| `float CoveragePercent` | 728 | summary>覆盖率百分比</summary> |
| `CoverageReport(string localeTag, int totalKeys, int translatedCount,` | 730 |  |
| `override string ToString()` | 741 |  |

#### `YamaEngine.Localization.StringTableRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:754`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 字符串表注册中心。管理所有 StringTableCollection 的注册与查找。 / 提供 GetLocalizedString(tableId, localeTag, key) 的统一入口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static StringTableRegistry Instance` | 760 | summary>全局单例</summary> |
| `event EventHandler<StringTableCollection>? CollectionRegistered` | 767 | summary>字符串集合添加事件</summary> |
| `event EventHandler<string>? CollectionRemoved` | 768 |  |
| `void RegisterCollection(StringTableCollection collection)` | 775 | summary>注册一个字符串集合</summary> |
| `bool UnregisterCollection(string collectionId)` | 783 | summary>取消注册一个字符串集合</summary> |
| `StringTableCollection? GetCollection(string collectionId)` | 794 | summary>获取指定集合</summary> |
| `bool HasCollection(string collectionId)` | 801 | summary>是否存在指定集合</summary> |
| `IEnumerable<StringTableCollection> GetAllCollections()` | 804 | summary>获取所有集合</summary> |
| `int CollectionCount` | 807 | summary>集合数量</summary> |
| `string GetLocalizedString(string collectionId, string localeTag, string key)` | 815 | summary> |
| `string GetLocalizedString(string collectionId, string localeTag,` | 824 | summary>带参数的全局字符串查找</summary> |
| `static StringTable FromResx(string resxContent, string tableId, string localeTag)` | 843 | summary> |
| `static StringTable FromResxFile(string path, string tableId, string localeTag)` | 863 | summary>从 RESX 文件加载</summary> |
| `static StringTable FromPo(string poContent, string tableId, string localeTag)` | 873 | summary> |
| `static StringTable FromPoFile(string path, string tableId, string localeTag)` | 917 | summary>从 PO 文件加载</summary> |

#### `YamaEngine.Localization.StringFormatter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Localization/StringTableSystem.cs:939`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Localization`
- 源码注释摘要：summary> / 高级字符串格式化器。支持位置参数、命名参数、复数形式、性别变体的组合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Format(string template,` | 955 | summary> |
| `static string FormatPlural(string template, int count,` | 996 | summary> |

