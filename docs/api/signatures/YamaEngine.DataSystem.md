# 签名倒排索引 · `YamaEngine.DataSystem`

> 595 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 595 |
| 不同成员名 | 412 |
| 涉及类型 | 50 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Add` | `GameplayTagContainer` | `bool Add(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 170 |
| `Add` | `GameplayTagContainer` | `bool Add(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 182 |
| `AddCurve` | `CurveTable` | `void AddCurve(string name, CurveData curve)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 260 |
| `AddError` | `DataTableValidationResult` | `void AddError(string error)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 39 |
| `AddKey` | `CurveData` | `void AddKey(CurveKeyframe key)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 75 |
| `AddKey` | `CurveData` | `void AddKey(float time, float value, CurveInterpMode mode = CurveInterpMode.Linear)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 82 |
| `AddKey` | `VectorCurveData` | `void AddKey(float time, Vector3 value, CurveInterpMode mode = CurveInterpMode.Linear)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 418 |
| `AddOrReplaceRow` | `DataTable` | `bool AddOrReplaceRow(TRow row)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 103 |
| `AddRange` | `GameplayTagContainer` | `void AddRange(params GameplayTag[] tags)` | `YamaEngine/DataSystem/TagSystem.cs` | 185 |
| `AddRange` | `GameplayTagContainer` | `void AddRange(params string[] tagNames)` | `YamaEngine/DataSystem/TagSystem.cs` | 191 |
| `AddReference` | `DataAssetManager` | `void AddReference(Guid assetId)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 396 |
| `AddRow` | `DataTable` | `bool AddRow(TRow row)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 93 |
| `AddSlot` | `SmartObjectDefinition` | `void AddSlot(SmartObjectSlot slot)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 555 |
| `AddTags` | `GameplayTagContainer` | `void AddTags(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 197 |
| `AddValidationRule` | `ConfigManager` | `void AddValidationRule(ConfigValidationRule rule)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 482 |
| `AddValidationRule` | `GameConfig` | `void AddValidationRule(ConfigValidationRule rule)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 189 |
| `AddWarning` | `DataTableValidationResult` | `void AddWarning(string warning)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 40 |
| `AllowedValues` | `ConfigValidationRule` | `List<string>? AllowedValues` | `YamaEngine/DataSystem/ConfigSystem.cs` | 57 |
| `ApplyDelta` | `DeltaSerializer` | `static void ApplyDelta(PropertySerializer target, List<DeltaChange> changes)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 884 |
| `ApproachDistance` | `SmartObjectSlot` | `float ApproachDistance` | `YamaEngine/DataSystem/DataTableSystem.cs` | 535 |
| `Arguments` | `FText` | `List<FTextArgument> Arguments` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 55 |
| `AssetCount` | `DataAssetManager` | `int AssetCount` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 337 |
| `AssetId` | `DataAsset` | `Guid AssetId` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 54 |
| `AssetName` | `DataAsset` | `string AssetName` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 57 |
| `AssetPath` | `DataAsset` | `string AssetPath` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 60 |
| `AssociatedAssetPath` | `SmartObjectDefinition` | `string? AssociatedAssetPath` | `YamaEngine/DataSystem/DataTableSystem.cs` | 550 |
| `AutoDeserialize` | `ReflectionSerializer` | `static void AutoDeserialize(object obj, PropertySerializer serializer)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 983 |
| `AutoSerialize` | `ReflectionSerializer` | `static void AutoSerialize(object obj, PropertySerializer serializer)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 949 |
| `BinaryFormatReader` | `BinaryFormatReader` | `BinaryFormatReader(byte[] data)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 134 |
| `BinaryFormatWriter` | `BinaryFormatWriter` | `BinaryFormatWriter()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 34 |
| `Category` | `CVar` | `string Category` | `YamaEngine/DataSystem/ConfigSystem.cs` | 337 |
| `Category` | `DataAsset` | `string Category` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 63 |
| `Category` | `DataAssetCategoryAttribute` | `string Category` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 23 |
| `ChangeType` | `DeltaChange` | `DeltaChangeType ChangeType` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 933 |
| `CheckCount` | `BinaryFormatReader` | `void CheckCount(int count, string what)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 231 |
| `Clear` | `CurveData` | `void Clear()` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 109 |
| `Clear` | `CurveTable` | `void Clear()` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 305 |
| `Clear` | `DataAssetRegistry` | `void Clear()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 305 |
| `Clear` | `DataTable` | `void Clear()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 134 |
| `Clear` | `GameConfig` | `void Clear()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 186 |
| `Clear` | `GameplayTagContainer` | `void Clear()` | `YamaEngine/DataSystem/TagSystem.cs` | 291 |
| `Clear` | `GameplayTagManager` | `void Clear()` | `YamaEngine/DataSystem/TagSystem.cs` | 513 |
| `Clear` | `SmartObjectSystem` | `void Clear()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 590 |
| `ColumnNames` | `DataTable` | `IReadOnlyList<string> ColumnNames` | `YamaEngine/DataSystem/DataTableSystem.cs` | 77 |
| `Comment` | `GameplayTag` | `string Comment` | `YamaEngine/DataSystem/TagSystem.cs` | 42 |
| `CompareTo` | `GameplayTag` | `int CompareTo(GameplayTag? other)` | `YamaEngine/DataSystem/TagSystem.cs` | 138 |
| `ComputeDelta` | `DeltaSerializer` | `static List<DeltaChange> ComputeDelta(PropertySerializer baseline, PropertySerializer current)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 844 |
| `ConfigManager` | `ConfigManager` | `ConfigManager()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 453 |
| `ConfigName` | `GameConfig` | `string ConfigName` | `YamaEngine/DataSystem/ConfigSystem.cs` | 119 |
| `ConfigType` | `GameConfig` | `ConfigType ConfigType` | `YamaEngine/DataSystem/ConfigSystem.cs` | 116 |
| `ConfigValidationRule` | `ConfigValidationRule` | `ConfigValidationRule(string key)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 62 |
| `Contains` | `GameplayTagContainer` | `bool Contains(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 230 |
| `Contains` | `GameplayTagContainer` | `bool Contains(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 233 |
| `Contains` | `SmartObjectSystem` | `bool Contains(string objectId)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 588 |
| `ContainsAll` | `GameplayTagContainer` | `bool ContainsAll(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 255 |
| `ContainsRow` | `DataTable` | `bool ContainsRow(string name)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 91 |
| `ContainsTagOrChild` | `GameplayTagContainer` | `bool ContainsTagOrChild(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 242 |
| `Copy` | `DataTable` | `DataTable<TRow> Copy()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 127 |
| `Count` | `CVarManager` | `int Count` | `YamaEngine/DataSystem/ConfigSystem.cs` | 399 |
| `Count` | `DataAssetRegistry` | `int Count` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 188 |
| `Count` | `GameplayTagContainer` | `int Count` | `YamaEngine/DataSystem/TagSystem.cs` | 159 |
| `Count` | `SmartEnum` | `static int Count` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 165 |
| `Count` | `SmartObjectSystem` | `int Count` | `YamaEngine/DataSystem/DataTableSystem.cs` | 577 |
| `Create` | `FTextFromString` | `static FText Create(string text)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 371 |
| `Create` | `FTextFromString` | `static FText Create(string template, params (string name, object? value)[] args)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 374 |
| `Create` | `FTextFromTable` | `static FText Create(string key, string namespaceName = "Default")` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 390 |
| `Create` | `FTextFromTable` | `static FText Create(string key, string namespaceName, params (string name, object? value)[] args)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 396 |
| `CreateDamageCurveTable` | `CurveTable` | `static CurveTable CreateDamageCurveTable(int maxLevel = 100, float baseDamage = 10f, float growth = 1.15f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 441 |
| `CreateDifficultyCurveTable` | `CurveTable` | `static CurveTable CreateDifficultyCurveTable(float maxTimeMinutes = 60f, float startDifficulty = 0.5f, float endDifficulty = 2.0f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 482 |
| `CreateDropRateCurveTable` | `CurveTable` | `static CurveTable CreateDropRateCurveTable(float maxDifficulty = 10f, float baseRate = 0.1f, float maxRate = 0.8f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 471 |
| `CreateExperienceCurveTable` | `CurveTable` | `static CurveTable CreateExperienceCurveTable(int maxLevel = 100, float baseExp = 100f, float growth = 1.2f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 456 |
| `Culture` | `FTextFormatter` | `CultureInfo Culture` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 244 |
| `CurrentUses` | `SmartObjectSlot` | `int CurrentUses` | `YamaEngine/DataSystem/DataTableSystem.cs` | 532 |
| `CurrentValue` | `CVar` | `object CurrentValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 332 |
| `CurveCount` | `CurveTable` | `int CurveCount` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 249 |
| `CurveNames` | `CurveTable` | `IReadOnlyList<string> CurveNames` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 252 |
| `CurveTable` | `CurveTable` | `CurveTable()` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 254 |
| `CustomValidator` | `ConfigValidationRule` | `Func<object?, bool>? CustomValidator` | `YamaEngine/DataSystem/ConfigSystem.cs` | 59 |
| `DataAsset` | `DataAssetManager` | `T? GetAsset<T>(Guid id) where T : DataAsset` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 384 |
| `DataAsset` | `DataAssetManager` | `T? GetAsset<T>(string name) where T : DataAsset` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 388 |
| `DataAsset` | `DataAssetRegistry` | `T? GetById<T>(Guid id) where T : DataAsset` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 260 |
| `DataAsset` | `DataAssetRegistry` | `T? GetByName<T>(string name) where T : DataAsset` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 268 |
| `DataAsset` | `DataAssetRegistry` | `List<T> GetAllOfType<T>() where T : DataAsset` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 272 |
| `DataAssetCategoryAttribute` | `DataAssetCategoryAttribute` | `DataAssetCategoryAttribute(string category)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 26 |
| `DataAssetDisplayNameAttribute` | `DataAssetDisplayNameAttribute` | `DataAssetDisplayNameAttribute(string displayName)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 41 |
| `DataAssetManager` | `DataAssetManager` | `DataAssetManager()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 346 |
| `DataType` | `CVar` | `CVarDataType DataType` | `YamaEngine/DataSystem/ConfigSystem.cs` | 330 |
| `DeepCopy` | `DataAsset` | `T DeepCopy()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 126 |
| `DefaultValue` | `CVar` | `object DefaultValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 331 |
| `DependsOn` | `ConfigValidationRule` | `string? DependsOn` | `YamaEngine/DataSystem/ConfigSystem.cs` | 58 |
| `Depth` | `GameplayTag` | `int Depth` | `YamaEngine/DataSystem/TagSystem.cs` | 36 |
| `Description` | `CVar` | `string Description` | `YamaEngine/DataSystem/ConfigSystem.cs` | 329 |
| `Description` | `DataAssetCategoryAttribute` | `string? Description` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 24 |
| `Description` | `SmartEnum` | `string Description` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 34 |
| `Description` | `SmartObjectDefinition` | `string? Description` | `YamaEngine/DataSystem/DataTableSystem.cs` | 544 |
| `DeserializeProperties` | `BinarySerializer` | `static PropertySerializer DeserializeProperties(byte[] data)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 499 |
| `DeserializeProperties` | `JsonSerializer2` | `static PropertySerializer DeserializeProperties(string json)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 799 |
| `DisplayName` | `DataAssetDisplayNameAttribute` | `string DisplayName` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 39 |
| `DisplayName` | `SmartEnum` | `string DisplayName` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 31 |
| `DisplayName` | `SmartObjectDefinition` | `string DisplayName` | `YamaEngine/DataSystem/DataTableSystem.cs` | 543 |
| `Dispose` | `BinaryFormatReader` | `void Dispose()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 240 |
| `Dispose` | `BinaryFormatWriter` | `void Dispose()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 121 |
| `Duration` | `FText` | `static FText Duration(float seconds, bool showHours = false)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 185 |
| `Duration` | `SimpleCurveData` | `float Duration` | `YamaEngine/DataSystem/DataTableSystem.cs` | 431 |
| `EditorHintPath` | `DataAssetReference` | `string? EditorHintPath` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 150 |
| `EditorIntegration` | `DataTable` | `IDataTableEditorIntegration? EditorIntegration` | `YamaEngine/DataSystem/DataTableSystem.cs` | 79 |
| `EnabledOnly` | `SmartObjectQuery` | `bool EnabledOnly` | `YamaEngine/DataSystem/DataTableSystem.cs` | 566 |
| `EndTime` | `SimpleCurveData` | `float EndTime` | `YamaEngine/DataSystem/DataTableSystem.cs` | 427 |
| `EndValue` | `SimpleCurveData` | `float EndValue` | `YamaEngine/DataSystem/DataTableSystem.cs` | 429 |
| `EnsureInitialized` | `SmartEnum` | `static void EnsureInitialized()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 78 |
| `Equals` | `GameplayTag` | `bool Equals(GameplayTag? other)` | `YamaEngine/DataSystem/TagSystem.cs` | 129 |
| `Equals` | `GameplayTag` | `override bool Equals(object? obj)` | `YamaEngine/DataSystem/TagSystem.cs` | 132 |
| `Equals` | `GameplayTagContainer` | `bool Equals(GameplayTagContainer? other)` | `YamaEngine/DataSystem/TagSystem.cs` | 327 |
| `Equals` | `GameplayTagContainer` | `override bool Equals(object? obj)` | `YamaEngine/DataSystem/TagSystem.cs` | 334 |
| `Equals` | `SmartEnum` | `override bool Equals(object? obj)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 231 |
| `Errors` | `DataTableValidationResult` | `List<string> Errors` | `YamaEngine/DataSystem/DataTableSystem.cs` | 36 |
| `Evaluate` | `CurveData` | `float Evaluate(float time)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 115 |
| `Evaluate` | `CurveTable` | `float Evaluate(string curveName, float time, float defaultValue = 0f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 283 |
| `Evaluate` | `SimpleCurveData` | `float Evaluate(float time)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 432 |
| `Evaluate` | `VectorCurveData` | `Vector3 Evaluate(float time)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 419 |
| `EvaluateDerivative` | `CurveData` | `float EvaluateDerivative(float time)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 173 |
| `EvaluateDerivative` | `CurveTable` | `float EvaluateDerivative(string curveName, float time, float defaultValue = 0f)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 291 |
| `EvaluateDerivative` | `VectorCurveData` | `Vector3 EvaluateDerivative(float time)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 420 |
| `Except` | `GameplayTagContainer` | `GameplayTagContainer Except(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 318 |
| `Exclude` | `TagQuery` | `TagQuery Exclude(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 380 |
| `Exclude` | `TagQuery` | `TagQuery Exclude(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 381 |
| `ExcludedTags` | `TagQuery` | `GameplayTagContainer ExcludedTags` | `YamaEngine/DataSystem/TagSystem.cs` | 414 |
| `ExportBinary` | `DataTable` | `byte[] ExportBinary()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 220 |
| `ExportCsv` | `CurveTable` | `string ExportCsv()` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 367 |
| `ExportCsv` | `DataTable` | `string ExportCsv()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 176 |
| `ExportCsvFile` | `CurveTable` | `bool ExportCsvFile(string filePath)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 400 |
| `ExportCsvFile` | `DataTable` | `bool ExportCsvFile(string filePath)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 187 |
| `ExportIni` | `GameConfig` | `string ExportIni()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 250 |
| `ExportJson` | `DataTable` | `string ExportJson()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 215 |
| `ExportJson` | `GameConfig` | `string ExportJson()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 262 |
| `ExportJsonFile` | `DataTable` | `bool ExportJsonFile(string filePath)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 216 |
| `Extrapolation` | `CurveData` | `CurveExtrapolation Extrapolation` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 47 |
| `FText` | `FText` | `FText(FTextMarkupType markupType, string key, string namespaceName, string sourceString)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 60 |
| `FTextArgument` | `FTextArgument` | `FTextArgument(string name, object? value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 207 |
| `FieldName` | `DeltaChange` | `string FieldName` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 932 |
| `FieldName` | `SerializedAttribute` | `string? FieldName` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 57 |
| `Filter` | `DataTable` | `DataTable<TRow> Filter(Func<TRow, bool> predicate)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 138 |
| `Filter` | `GameplayTagContainer` | `GameplayTagContainer Filter(Func<GameplayTag, bool> predicate)` | `YamaEngine/DataSystem/TagSystem.cs` | 276 |
| `FilterByTags` | `SmartEnum` | `static List<T> FilterByTags(params string[] tags)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 223 |
| `Find` | `SmartObjectSystem` | `SmartObjectDefinition? Find(string objectId)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 587 |
| `FindAllRows` | `DataTable` | `List<TRow> FindAllRows(Func<TRow, bool> predicate)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 89 |
| `FindNearest` | `SmartObjectSystem` | `SmartObjectDefinition? FindNearest(Vector3 position, float maxDistance = float.MaxValue, List<string>? requiredTags = null)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 608 |
| `FindRow` | `DataTable` | `TRow? FindRow(string name)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 87 |
| `FindRowByPredicate` | `DataTable` | `TRow? FindRowByPredicate(Func<TRow, bool> predicate)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 88 |
| `FindSlot` | `SmartObjectDefinition` | `SmartObjectSlot? FindSlot(string slotName)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 552 |
| `Format` | `FText` | `string Format()` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 119 |
| `Format` | `FText` | `string Format(FTextFormatter formatter)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 138 |
| `Format` | `FTextFormatter` | `string Format(FText text)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 254 |
| `Format` | `FTextFormatter` | `string Format(string template, params (string name, object? value)[] args)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 299 |
| `Formatted` | `JsonEngineSerializer` | `bool Formatted` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 740 |
| `FromDictionary` | `DataTableRow` | `virtual void FromDictionary(Dictionary<string, string> fields)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 29 |
| `FromDisplayName` | `SmartEnum` | `static T? FromDisplayName(string displayName)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 100 |
| `FromName` | `SmartEnum` | `static T? FromName(string name)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 93 |
| `FromNameString` | `SmartEnum` | `static T? FromNameString(string nameStr)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 204 |
| `FromValue` | `SmartEnum` | `static T? FromValue(int value)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 86 |
| `FromValueString` | `SmartEnum` | `static T? FromValueString(string valueStr)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 207 |
| `FullKey` | `FText` | `string FullKey` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 70 |
| `Gender` | `FText` | `static FText Gender(string key, string sourceString, string gender, string namespaceName = "Default")` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 180 |
| `Get` | `GameplayTag` | `static GameplayTag Get(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 56 |
| `GetAll` | `CVarManager` | `IReadOnlyList<CVar> GetAll()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 493 |
| `GetAll` | `DataAssetRegistry` | `IReadOnlyList<DataAsset> GetAll()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 301 |
| `GetAll` | `SmartEnum` | `static IReadOnlyList<T> GetAll()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 149 |
| `GetAll` | `SmartObjectSystem` | `IEnumerable<SmartObjectDefinition> GetAll()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 589 |
| `GetAllCurves` | `CurveTable` | `IReadOnlyDictionary<string, CurveData> GetAllCurves()` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 302 |
| `GetAllDisplayNames` | `SmartEnum` | `static List<string> GetAllDisplayNames()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 162 |
| `GetAllKeys` | `ConfigManager` | `IEnumerable<string> GetAllKeys()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 480 |
| `GetAllKeys` | `GameConfig` | `IEnumerable<string> GetAllKeys()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 183 |
| `GetAllMerged` | `ConfigManager` | `Dictionary<string, object?> GetAllMerged()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 502 |
| `GetAllNames` | `SmartEnum` | `static List<string> GetAllNames()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 159 |
| `GetAllTagNames` | `GameplayTagContainer` | `List<string> GetAllTagNames()` | `YamaEngine/DataSystem/TagSystem.cs` | 288 |
| `GetAllTags` | `GameplayTag` | `static IReadOnlyList<GameplayTag> GetAllTags()` | `YamaEngine/DataSystem/TagSystem.cs` | 86 |
| `GetAllTags` | `GameplayTagContainer` | `IReadOnlyList<GameplayTag> GetAllTags()` | `YamaEngine/DataSystem/TagSystem.cs` | 285 |
| `GetAllTags` | `GameplayTagManager` | `IReadOnlyList<GameplayTag> GetAllTags()` | `YamaEngine/DataSystem/TagSystem.cs` | 491 |
| `GetAllValues` | `SmartEnum` | `static List<int> GetAllValues()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 156 |
| `GetAsset` | `DataAssetManager` | `DataAsset? GetAsset(Guid id)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 392 |
| `GetAvailableSlots` | `SmartObjectDefinition` | `List<SmartObjectSlot> GetAvailableSlots()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 553 |
| `GetBool` | `GameConfig` | `bool GetBool(string key, bool defaultValue = false)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 196 |
| `GetByCategory` | `CVarManager` | `List<CVar> GetByCategory(string category)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 485 |
| `GetByCategory` | `DataAssetRegistry` | `List<DataAsset> GetByCategory(string category)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 294 |
| `GetById` | `DataAssetRegistry` | `DataAsset? GetById(Guid id)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 256 |
| `GetByName` | `DataAssetRegistry` | `DataAsset? GetByName(string name)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 264 |
| `GetByPrefix` | `CVarManager` | `List<CVar> GetByPrefix(string prefix)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 489 |
| `GetByTag` | `DataAssetRegistry` | `List<DataAsset> GetByTag(string tag)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 287 |
| `GetByTag` | `SmartEnum` | `static List<T> GetByTag(string tag)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 217 |
| `GetCVar` | `CVarManager` | `CVar? GetCVar(string name)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 467 |
| `GetCategories` | `DataAsset` | `string[] GetCategories()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 92 |
| `GetChildTags` | `GameplayTagManager` | `List<GameplayTag> GetChildTags(string parentTagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 485 |
| `GetCurve` | `CurveTable` | `CurveData? GetCurve(string name)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 279 |
| `GetDisplayName` | `DataAsset` | `virtual string GetDisplayName()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 82 |
| `GetEnumerator` | `DataTable` | `IEnumerator<TRow> GetEnumerator()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 336 |
| `GetFloat` | `GameConfig` | `float GetFloat(string key, float defaultValue = 0)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 195 |
| `GetHashCode` | `GameplayTag` | `override int GetHashCode()` | `YamaEngine/DataSystem/TagSystem.cs` | 134 |
| `GetHashCode` | `GameplayTagContainer` | `override int GetHashCode()` | `YamaEngine/DataSystem/TagSystem.cs` | 336 |
| `GetHashCode` | `SmartEnum` | `override int GetHashCode()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 237 |
| `GetInt` | `GameConfig` | `int GetInt(string key, int defaultValue = 0)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 194 |
| `GetLayer` | `ConfigManager` | `GameConfig GetLayer(ConfigLayer layer)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 483 |
| `GetLayer` | `LayeredConfigManager` | `GameConfig? GetLayer(ConfigLayer layer)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 625 |
| `GetObjectHashCode` | `YamaRuntimeHelpers` | `static int GetObjectHashCode(object obj)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 1081 |
| `GetReferenceCount` | `DataAssetManager` | `int GetReferenceCount(Guid assetId)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 424 |
| `GetRegisteredTypes` | `SmartEnumRegistry` | `static IReadOnlyList<Type> GetRegisteredTypes()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 346 |
| `GetRowAt` | `DataTable` | `TRow? GetRowAt(int index)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 90 |
| `GetRowNames` | `DataTable` | `List<string> GetRowNames()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 86 |
| `GetString` | `GameConfig` | `string GetString(string key, string defaultValue = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 197 |
| `GetTag` | `GameplayTagManager` | `GameplayTag? GetTag(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 478 |
| `GetTagHierarchy` | `GameplayTag` | `string[] GetTagHierarchy()` | `YamaEngine/DataSystem/TagSystem.cs` | 116 |
| `GetValueString` | `FTextArgument` | `string GetValueString()` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 214 |
| `GetValues` | `SmartEnumRegistry` | `static IReadOnlyList<object>? GetValues(string typeName)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 337 |
| `GetVector3` | `GameConfig` | `Vector3 GetVector3(string key, Vector3 defaultValue = default)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 198 |
| `Has` | `ConfigManager` | `bool Has(string key)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 478 |
| `Has` | `GameConfig` | `bool Has(string key)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 168 |
| `HasAny` | `GameplayTagContainer` | `bool HasAny(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 262 |
| `HasAnyMatching` | `GameplayTagContainer` | `bool HasAnyMatching(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 269 |
| `HasCurve` | `CurveTable` | `bool HasCurve(string name)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 299 |
| `HasTag` | `GameplayTagManager` | `bool HasTag(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 482 |
| `HasTag` | `SmartObjectDefinition` | `bool HasTag(string tag)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 554 |
| `ImportBinary` | `DataTable` | `bool ImportBinary(byte[] data)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 229 |
| `ImportCommandLine` | `LayeredConfigManager` | `void ImportCommandLine(string[] args)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 637 |
| `ImportCsv` | `CurveTable` | `int ImportCsv(string csv)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 319 |
| `ImportCsv` | `DataTable` | `int ImportCsv(string csv)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 150 |
| `ImportCsvFile` | `CurveTable` | `int ImportCsvFile(string filePath)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 360 |
| `ImportCsvFile` | `DataTable` | `int ImportCsvFile(string filePath)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 151 |
| `ImportFile` | `GameConfig` | `void ImportFile(string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 239 |
| `ImportIni` | `GameConfig` | `void ImportIni(string ini)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 203 |
| `ImportJson` | `DataTable` | `int ImportJson(string json)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 191 |
| `ImportJson` | `GameConfig` | `void ImportJson(string json)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 219 |
| `ImportJsonFile` | `DataTable` | `int ImportJsonFile(string filePath)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 213 |
| `ImportLayer` | `LayeredConfigManager` | `void ImportLayer(ConfigLayer layer, string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 629 |
| `InRange` | `SmartEnum` | `static bool InRange(int value, int minValue, int maxValue)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 184 |
| `IndentSize` | `JsonEngineSerializer` | `int IndentSize` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 743 |
| `Initialize` | `DataAssetManager` | `static void Initialize()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 352 |
| `Instance` | `CVarManager` | `static CVarManager Instance` | `YamaEngine/DataSystem/ConfigSystem.cs` | 393 |
| `Instance` | `DataAssetManager` | `static DataAssetManager? Instance` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 322 |
| `Instance` | `GameplayTagManager` | `static GameplayTagManager Instance` | `YamaEngine/DataSystem/TagSystem.cs` | 435 |
| `InteractionDuration` | `SmartObjectSlot` | `float InteractionDuration` | `YamaEngine/DataSystem/DataTableSystem.cs` | 530 |
| `InteractionRadius` | `SmartObjectDefinition` | `float InteractionRadius` | `YamaEngine/DataSystem/DataTableSystem.cs` | 548 |
| `InteractionType` | `SmartObjectQuery` | `SmartObjectInteractionType? InteractionType` | `YamaEngine/DataSystem/DataTableSystem.cs` | 563 |
| `InteractionType` | `SmartObjectSlot` | `SmartObjectInteractionType InteractionType` | `YamaEngine/DataSystem/DataTableSystem.cs` | 528 |
| `InterpMode` | `SimpleCurveData` | `CurveInterpMode InterpMode` | `YamaEngine/DataSystem/DataTableSystem.cs` | 430 |
| `Intersect` | `GameplayTagContainer` | `GameplayTagContainer Intersect(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 308 |
| `IsAvailable` | `SmartObjectSlot` | `bool IsAvailable` | `YamaEngine/DataSystem/DataTableSystem.cs` | 533 |
| `IsChildOf` | `GameplayTag` | `bool IsChildOf(GameplayTag parent)` | `YamaEngine/DataSystem/TagSystem.cs` | 99 |
| `IsEmpty` | `FText` | `bool IsEmpty` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 73 |
| `IsEmpty` | `GameplayTagContainer` | `bool IsEmpty` | `YamaEngine/DataSystem/TagSystem.cs` | 162 |
| `IsEnabled` | `SmartObjectDefinition` | `bool IsEnabled` | `YamaEngine/DataSystem/DataTableSystem.cs` | 549 |
| `IsLoaded` | `DataAsset` | `bool IsLoaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 69 |
| `IsLoaded` | `DataAssetReference` | `bool IsLoaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 147 |
| `IsReadOnly` | `CVar` | `bool IsReadOnly` | `YamaEngine/DataSystem/ConfigSystem.cs` | 335 |
| `IsReadOnly` | `ConfigValidationRule` | `bool IsReadOnly` | `YamaEngine/DataSystem/ConfigSystem.cs` | 60 |
| `IsTranslatable` | `FText` | `bool IsTranslatable` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 76 |
| `IsValid` | `DataAssetReference` | `bool IsValid` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 170 |
| `IsValid` | `DataTableValidationResult` | `bool IsValid` | `YamaEngine/DataSystem/DataTableSystem.cs` | 38 |
| `IsValid` | `SmartEnum` | `static bool IsValid(int value)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 170 |
| `IsValidName` | `SmartEnum` | `static bool IsValidName(string name)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 177 |
| `Key` | `ConfigValidationRule` | `string Key` | `YamaEngine/DataSystem/ConfigSystem.cs` | 54 |
| `Key` | `FText` | `string Key` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 46 |
| `KeyCount` | `CurveData` | `int KeyCount` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 72 |
| `Keys` | `CurveData` | `List<CurveKeyframe> Keys` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 44 |
| `LanguageCode` | `FTextFormatter` | `string LanguageCode` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 241 |
| `LastModified` | `DataAsset` | `DateTime LastModified` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 72 |
| `LayeredConfigManager` | `LayeredConfigManager` | `LayeredConfigManager()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 607 |
| `Length` | `CurveData` | `float Length` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 50 |
| `Length` | `VectorCurveData` | `float Length` | `YamaEngine/DataSystem/DataTableSystem.cs` | 417 |
| `Literal` | `FText` | `static FText Literal(string text)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 171 |
| `Load` | `DataAsset` | `virtual void Load()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 101 |
| `LoadAsset` | `DataAssetManager` | `void LoadAsset(DataAsset asset)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 428 |
| `LoadCommandLine` | `ConfigManager` | `void LoadCommandLine(string[] args)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 489 |
| `LoadFromFile` | `CVarManager` | `void LoadFromFile(string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 527 |
| `LoadLayer` | `ConfigManager` | `void LoadLayer(ConfigLayer layer, string filePath)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 486 |
| `LoadUserConfig` | `LayeredConfigManager` | `void LoadUserConfig(string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 687 |
| `MagicNumber` | `BinaryFormatWriter` | `const uint MagicNumber = 0x53534E45; // "SSNE" = Yama Serial Number Engine` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 32 |
| `MarkupType` | `FText` | `FTextMarkupType MarkupType` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 43 |
| `MatchMode` | `TagQuery` | `TagQueryMatchMode MatchMode` | `YamaEngine/DataSystem/TagSystem.cs` | 367 |
| `Matches` | `GameplayTag` | `bool Matches(GameplayTag other)` | `YamaEngine/DataSystem/TagSystem.cs` | 89 |
| `Matches` | `GameplayTagContainer` | `bool Matches(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 248 |
| `Matches` | `TagQuery` | `bool Matches(GameplayTagContainer container)` | `YamaEngine/DataSystem/TagSystem.cs` | 384 |
| `MaxDistance` | `SmartObjectQuery` | `float? MaxDistance` | `YamaEngine/DataSystem/DataTableSystem.cs` | 564 |
| `MaxUses` | `SmartObjectSlot` | `int MaxUses` | `YamaEngine/DataSystem/DataTableSystem.cs` | 531 |
| `MaxValue` | `CVar` | `float? MaxValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 334 |
| `MaxValue` | `ConfigValidationRule` | `float? MaxValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 56 |
| `MaxValue` | `SmartEnum` | `static int MaxValue` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 193 |
| `Merge` | `DataTable` | `void Merge(DataTable<TRow> other)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 125 |
| `MergedConfig` | `LayeredConfigManager` | `GameConfig MergedConfig` | `YamaEngine/DataSystem/ConfigSystem.cs` | 602 |
| `Metadata` | `SmartEnum` | `Dictionary<string, object> Metadata` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 40 |
| `MigrationCallback` | `VersionAttribute` | `string? MigrationCallback` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 78 |
| `MinTime` | `CurveData` | `float MinTime` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 53 |
| `MinValue` | `CVar` | `float? MinValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 333 |
| `MinValue` | `ConfigValidationRule` | `float? MinValue` | `YamaEngine/DataSystem/ConfigSystem.cs` | 55 |
| `MinValue` | `SmartEnum` | `static int MinValue` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 190 |
| `ModifyRow` | `DataTable` | `bool ModifyRow(string name, Action<TRow> modifier)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 119 |
| `Name` | `CVar` | `string Name` | `YamaEngine/DataSystem/ConfigSystem.cs` | 328 |
| `Name` | `DataTableRow` | `string Name` | `YamaEngine/DataSystem/DataTableSystem.cs` | 27 |
| `Name` | `FTextArgument` | `string Name` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 199 |
| `Name` | `SmartEnum` | `string Name` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 43 |
| `Namespace` | `FText` | `string Namespace` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 49 |
| `NewValue` | `DeltaChange` | `object? NewValue` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 935 |
| `NotifyConfigReloaded` | `GameConfig` | `void NotifyConfigReloaded()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 128 |
| `NumberFormat` | `FTextArgument` | `string? NumberFormat` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 205 |
| `ObjectId` | `SmartObjectDefinition` | `string ObjectId` | `YamaEngine/DataSystem/DataTableSystem.cs` | 542 |
| `OldValue` | `DeltaChange` | `object? OldValue` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 934 |
| `OnAssetLoaded` | `DataAssetManager` | `event Action<DataAsset>? OnAssetLoaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 340 |
| `OnAssetReloaded` | `DataAssetManager` | `event Action<DataAsset>? OnAssetReloaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 344 |
| `OnAssetUnloaded` | `DataAssetManager` | `event Action<DataAsset>? OnAssetUnloaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 342 |
| `OnCVarChanged` | `CVarManager` | `event Action<CVar, object?, object?>? OnCVarChanged` | `YamaEngine/DataSystem/ConfigSystem.cs` | 404 |
| `OnCVarRegistered` | `CVarManager` | `event Action<CVar>? OnCVarRegistered` | `YamaEngine/DataSystem/ConfigSystem.cs` | 402 |
| `OnChanged` | `CVar` | `event Action<CVar>? OnChanged` | `YamaEngine/DataSystem/ConfigSystem.cs` | 339 |
| `OnConfigChanged` | `ConfigManager` | `event Action<string, object?, object?>? OnConfigChanged` | `YamaEngine/DataSystem/DataTableSystem.cs` | 451 |
| `OnConfigChanged` | `GameConfig` | `event Action<string, object?, object?>? OnConfigChanged` | `YamaEngine/DataSystem/ConfigSystem.cs` | 122 |
| `OnConfigChanged` | `LayeredConfigManager` | `event Action<string, object?, object?>? OnConfigChanged` | `YamaEngine/DataSystem/ConfigSystem.cs` | 605 |
| `OnConfigReloaded` | `GameConfig` | `event Action? OnConfigReloaded` | `YamaEngine/DataSystem/ConfigSystem.cs` | 125 |
| `OnLoaded` | `DataAsset` | `event Action<DataAsset>? OnLoaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 75 |
| `OnObjectAdded` | `SmartObjectSystem` | `event Action<string>? OnObjectAdded` | `YamaEngine/DataSystem/DataTableSystem.cs` | 574 |
| `OnObjectRemoved` | `SmartObjectSystem` | `event Action<string>? OnObjectRemoved` | `YamaEngine/DataSystem/DataTableSystem.cs` | 575 |
| `OnRowAdded` | `DataTable` | `event Action<TRow>? OnRowAdded` | `YamaEngine/DataSystem/DataTableSystem.cs` | 81 |
| `OnRowModified` | `DataTable` | `event Action<TRow>? OnRowModified` | `YamaEngine/DataSystem/DataTableSystem.cs` | 83 |
| `OnRowRemoved` | `DataTable` | `event Action<string>? OnRowRemoved` | `YamaEngine/DataSystem/DataTableSystem.cs` | 82 |
| `OnTableCleared` | `DataTable` | `event Action? OnTableCleared` | `YamaEngine/DataSystem/DataTableSystem.cs` | 84 |
| `OnTagAdded` | `GameplayTagContainer` | `event Action<GameplayTag>? OnTagAdded` | `YamaEngine/DataSystem/TagSystem.cs` | 165 |
| `OnTagChanged` | `GameplayTagManager` | `event Action<GameplayTag>? OnTagChanged` | `YamaEngine/DataSystem/TagSystem.cs` | 443 |
| `OnTagRegistered` | `GameplayTagManager` | `event Action<GameplayTag>? OnTagRegistered` | `YamaEngine/DataSystem/TagSystem.cs` | 441 |
| `OnTagRemoved` | `GameplayTagContainer` | `event Action<GameplayTag>? OnTagRemoved` | `YamaEngine/DataSystem/TagSystem.cs` | 167 |
| `OnUnloaded` | `DataAsset` | `event Action<DataAsset>? OnUnloaded` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 76 |
| `Order` | `SerializedAttribute` | `int Order` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 58 |
| `PageCount` | `DataTable` | `int PageCount(int pageSize)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 146 |
| `Paginate` | `DataTable` | `DataTable<TRow> Paginate(int page, int pageSize)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 145 |
| `Parameters` | `SmartObjectSlot` | `Dictionary<string, object?> Parameters` | `YamaEngine/DataSystem/DataTableSystem.cs` | 536 |
| `ParentTag` | `GameplayTag` | `GameplayTag? ParentTag` | `YamaEngine/DataSystem/TagSystem.cs` | 33 |
| `Parse` | `SmartEnum` | `static T? Parse(string input)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 128 |
| `Parse` | `SmartEnumRegistry` | `static object? Parse(Type enumType, string valueStr)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 349 |
| `PersistToFile` | `CVarManager` | `bool PersistToFile(string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 502 |
| `PersistToUserConfig` | `CVar` | `bool PersistToUserConfig` | `YamaEngine/DataSystem/ConfigSystem.cs` | 336 |
| `Plural` | `FText` | `static FText Plural(string key, string sourceString, int count, string namespaceName = "Default")` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 175 |
| `Position` | `SmartObjectDefinition` | `Vector3 Position` | `YamaEngine/DataSystem/DataTableSystem.cs` | 547 |
| `PropertyNames` | `PropertySerializer` | `IEnumerable<string> PropertyNames` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 116 |
| `Query` | `GameplayTagManager` | `List<GameplayTagContainer> Query(TagQuery query, IEnumerable<GameplayTagContainer> sources)` | `YamaEngine/DataSystem/TagSystem.cs` | 504 |
| `Query` | `SmartObjectSystem` | `List<SmartObjectDefinition> Query(SmartObjectQuery query)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 593 |
| `QueryOrigin` | `SmartObjectQuery` | `Vector3 QueryOrigin` | `YamaEngine/DataSystem/DataTableSystem.cs` | 565 |
| `ReadBool` | `BinaryFormatReader` | `bool ReadBool()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 151 |
| `ReadBool` | `PropertySerializer` | `bool ReadBool(string name, bool defaultValue = false)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 206 |
| `ReadByte` | `BinaryFormatReader` | `byte ReadByte()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 150 |
| `ReadByte` | `PropertySerializer` | `byte ReadByte(string name, byte defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 196 |
| `ReadBytes` | `BinaryFormatReader` | `byte[]? ReadBytes()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 167 |
| `ReadBytes` | `PropertySerializer` | `byte[] ReadBytes(string name, byte[]? defaultValue = null)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 215 |
| `ReadDateTime` | `PropertySerializer` | `DateTime ReadDateTime(string name, DateTime defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 214 |
| `ReadDouble` | `BinaryFormatReader` | `double ReadDouble()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 159 |
| `ReadDouble` | `PropertySerializer` | `double ReadDouble(string name, double defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 205 |
| `ReadEnumValue` | `PropertySerializer` | `object? ReadEnumValue(string name, Type enumType)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 229 |
| `ReadFieldTag` | `BinaryFormatReader` | `void ReadFieldTag(out string? fieldName, out int typeIndex)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 211 |
| `ReadFloat` | `BinaryFormatReader` | `float ReadFloat()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 158 |
| `ReadGuid` | `BinaryFormatReader` | `Guid ReadGuid()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 199 |
| `ReadGuid` | `PropertySerializer` | `Guid ReadGuid(string name, Guid defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 213 |
| `ReadHeader` | `BinaryFormatReader` | `bool ReadHeader(out int version, out long typeHash, out int fieldCount)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 141 |
| `ReadInt` | `BinaryFormatReader` | `int ReadInt()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 154 |
| `ReadInt16` | `PropertySerializer` | `short ReadInt16(string name, short defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 198 |
| `ReadInt32` | `PropertySerializer` | `int ReadInt32(string name, int defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 200 |
| `ReadInt64` | `PropertySerializer` | `long ReadInt64(string name, long defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 202 |
| `ReadLong` | `BinaryFormatReader` | `long ReadLong()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 156 |
| `ReadMatrix4x4` | `BinaryFormatReader` | `Matrix4x4 ReadMatrix4x4()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 191 |
| `ReadMatrix4x4` | `PropertySerializer` | `Matrix4x4 ReadMatrix4x4(string name, Matrix4x4 defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 212 |
| `ReadNullMarker` | `BinaryFormatReader` | `bool ReadNullMarker()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 208 |
| `ReadObject` | `PropertySerializer` | `void ReadObject(string name, ISerializable obj)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 248 |
| `ReadQuaternion` | `BinaryFormatReader` | `Quaternion ReadQuaternion()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 190 |
| `ReadQuaternion` | `PropertySerializer` | `Quaternion ReadQuaternion(string name, Quaternion defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 211 |
| `ReadSByte` | `PropertySerializer` | `sbyte ReadSByte(string name, sbyte defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 197 |
| `ReadShort` | `BinaryFormatReader` | `short ReadShort()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 152 |
| `ReadSingle` | `PropertySerializer` | `float ReadSingle(string name, float defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 204 |
| `ReadString` | `BinaryFormatReader` | `string? ReadString()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 160 |
| `ReadString` | `PropertySerializer` | `string ReadString(string name, string defaultValue = "")` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 207 |
| `ReadTypeInfo` | `BinaryFormatReader` | `void ReadTypeInfo(out string? typeName, out long typeHash)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 218 |
| `ReadUInt` | `BinaryFormatReader` | `uint ReadUInt()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 155 |
| `ReadUInt16` | `PropertySerializer` | `ushort ReadUInt16(string name, ushort defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 199 |
| `ReadUInt32` | `PropertySerializer` | `uint ReadUInt32(string name, uint defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 201 |
| `ReadUInt64` | `PropertySerializer` | `ulong ReadUInt64(string name, ulong defaultValue = 0)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 203 |
| `ReadULong` | `BinaryFormatReader` | `ulong ReadULong()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 157 |
| `ReadUShort` | `BinaryFormatReader` | `ushort ReadUShort()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 153 |
| `ReadVector2` | `BinaryFormatReader` | `Vector2 ReadVector2()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 187 |
| `ReadVector2` | `PropertySerializer` | `Vector2 ReadVector2(string name, Vector2 defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 208 |
| `ReadVector3` | `BinaryFormatReader` | `Vector3 ReadVector3()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 188 |
| `ReadVector3` | `PropertySerializer` | `Vector3 ReadVector3(string name, Vector3 defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 209 |
| `ReadVector4` | `BinaryFormatReader` | `Vector4 ReadVector4()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 189 |
| `ReadVector4` | `PropertySerializer` | `Vector4 ReadVector4(string name, Vector4 defaultValue = default)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 210 |
| `Register` | `CVarManager` | `CVar Register(string name, CVarDataType type, object defaultValue, string description = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 409 |
| `Register` | `DataAssetRegistry` | `void Register(DataAsset asset)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 191 |
| `Register` | `SmartObjectSystem` | `void Register(SmartObjectDefinition obj)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 579 |
| `RegisterAsset` | `DataAssetManager` | `void RegisterAsset(DataAsset asset)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 368 |
| `RegisterBool` | `CVarManager` | `CVar RegisterBool(string name, bool defaultValue, string description = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 443 |
| `RegisterColor` | `CVarManager` | `CVar RegisterColor(string name, Vector4 defaultValue, string description = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 461 |
| `RegisterFloat` | `CVarManager` | `CVar RegisterFloat(string name, float defaultValue, string description = "",` | `YamaEngine/DataSystem/ConfigSystem.cs` | 433 |
| `RegisterInt` | `CVarManager` | `CVar RegisterInt(string name, int defaultValue, string description = "",` | `YamaEngine/DataSystem/ConfigSystem.cs` | 423 |
| `RegisterString` | `CVarManager` | `CVar RegisterString(string name, string defaultValue, string description = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 449 |
| `RegisterTag` | `GameplayTagManager` | `GameplayTag RegisterTag(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 448 |
| `RegisterTags` | `GameplayTagManager` | `void RegisterTags(params string[] tagNames)` | `YamaEngine/DataSystem/TagSystem.cs` | 472 |
| `RegisterVector3` | `CVarManager` | `CVar RegisterVector3(string name, Vector3 defaultValue, string description = "")` | `YamaEngine/DataSystem/ConfigSystem.cs` | 455 |
| `Registry` | `DataAssetManager` | `DataAssetRegistry Registry` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 334 |
| `ReleaseReference` | `DataAssetManager` | `void ReleaseReference(Guid assetId)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 403 |
| `Reload` | `GameConfig` | `virtual void Reload(string? filePath = null)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 286 |
| `ReloadAll` | `ConfigManager` | `void ReloadAll()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 514 |
| `ReloadAsset` | `DataAssetManager` | `bool ReloadAsset(Guid assetId)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 484 |
| `RemainingBytes` | `BinaryFormatReader` | `int RemainingBytes` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 225 |
| `Remove` | `ConfigManager` | `bool Remove(string key, ConfigLayer layer = ConfigLayer.Project)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 479 |
| `Remove` | `GameConfig` | `bool Remove(string key)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 171 |
| `Remove` | `GameplayTagContainer` | `bool Remove(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 204 |
| `Remove` | `GameplayTagContainer` | `bool Remove(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 215 |
| `RemoveCurve` | `CurveTable` | `bool RemoveCurve(string name)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 268 |
| `RemoveKey` | `CurveData` | `bool RemoveKey(float time)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 88 |
| `RemoveKeyAt` | `CurveData` | `void RemoveKeyAt(int index)` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 102 |
| `RemoveRow` | `DataTable` | `bool RemoveRow(string name)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 111 |
| `RemoveSlot` | `SmartObjectDefinition` | `bool RemoveSlot(string slotName)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 556 |
| `RemoveTags` | `GameplayTagContainer` | `void RemoveTags(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 223 |
| `RequestedName` | `GameplayTag` | `string RequestedName` | `YamaEngine/DataSystem/TagSystem.cs` | 39 |
| `Require` | `TagQuery` | `TagQuery Require(GameplayTag tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 376 |
| `Require` | `TagQuery` | `TagQuery Require(string tagName)` | `YamaEngine/DataSystem/TagSystem.cs` | 377 |
| `RequiredTag` | `SmartObjectSlot` | `string? RequiredTag` | `YamaEngine/DataSystem/DataTableSystem.cs` | 529 |
| `RequiredTags` | `SmartObjectQuery` | `List<string>? RequiredTags` | `YamaEngine/DataSystem/DataTableSystem.cs` | 562 |
| `RequiredTags` | `TagQuery` | `GameplayTagContainer RequiredTags` | `YamaEngine/DataSystem/TagSystem.cs` | 403 |
| `RequiresApproach` | `SmartObjectSlot` | `bool RequiresApproach` | `YamaEngine/DataSystem/DataTableSystem.cs` | 534 |
| `Reset` | `CVar` | `void Reset()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 381 |
| `ResetAll` | `CVarManager` | `void ResetAll()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 496 |
| `ResetAllUses` | `SmartObjectSystem` | `void ResetAllUses()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 633 |
| `ResetCache` | `DataAssetReference` | `void ResetCache()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 164 |
| `ResetToDefault` | `DataAsset` | `virtual void ResetToDefault()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 115 |
| `Resolve` | `DataAssetReference` | `T? Resolve()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 155 |
| `RowCount` | `DataTable` | `int RowCount` | `YamaEngine/DataSystem/DataTableSystem.cs` | 76 |
| `RowIndex` | `DataTableRow` | `int RowIndex` | `YamaEngine/DataSystem/DataTableSystem.cs` | 28 |
| `RowNames` | `DataTable` | `IEnumerable<string> RowNames` | `YamaEngine/DataSystem/DataTableSystem.cs` | 337 |
| `Rows` | `DataTable` | `IReadOnlyList<TRow> Rows` | `YamaEngine/DataSystem/DataTableSystem.cs` | 78 |
| `SaveToFile` | `DataAssetManager` | `bool SaveToFile(DataAsset asset, string filePath)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 462 |
| `SaveToFile` | `GameConfig` | `bool SaveToFile(string filePath, ConfigFormat format = ConfigFormat.Ini)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 268 |
| `SaveUserConfig` | `LayeredConfigManager` | `bool SaveUserConfig(string filePath)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 681 |
| `SearchTags` | `GameplayTagManager` | `List<GameplayTag> SearchTags(string prefix, int maxResults = 20)` | `YamaEngine/DataSystem/TagSystem.cs` | 494 |
| `SerializationVersion` | `PropertySerializer` | `int SerializationVersion` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 113 |
| `Serialize` | `BinarySerializer` | `static byte[] Serialize(ISerializable obj)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 432 |
| `SerializeDelta` | `DeltaSerializer` | `static string SerializeDelta(List<DeltaChange> changes)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 902 |
| `SerializeObject` | `EngineSerializer` | `byte[] SerializeObject(object obj)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 276 |
| `SerializeProperties` | `BinarySerializer` | `static byte[] SerializeProperties(PropertySerializer serializer)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 455 |
| `SerializeProperties` | `JsonSerializer2` | `static string SerializeProperties(PropertySerializer serializer)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 793 |
| `SerializeToJson` | `JsonEngineSerializer` | `string SerializeToJson(object obj)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 748 |
| `SerializeToJson` | `JsonSerializer2` | `static string SerializeToJson(ISerializable obj)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 770 |
| `SerializedAttribute` | `SerializedAttribute` | `SerializedAttribute()` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 60 |
| `SerializedAttribute` | `SerializedAttribute` | `SerializedAttribute(string? fieldName)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 61 |
| `Set` | `ConfigManager` | `bool Set(string key, object? value, ConfigLayer layer = ConfigLayer.Project)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 472 |
| `Set` | `GameConfig` | `bool Set(string key, object? value)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 148 |
| `Set` | `LayeredConfigManager` | `void Set(ConfigLayer layer, string key, object? value)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 614 |
| `SetCVarValue` | `CVarManager` | `bool SetCVarValue(string name, object value)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 478 |
| `SetValue` | `CVar` | `bool SetValue(object value)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 353 |
| `ShortName` | `GameplayTag` | `string ShortName` | `YamaEngine/DataSystem/TagSystem.cs` | 30 |
| `Shutdown` | `DataAssetManager` | `void Shutdown()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 358 |
| `SlotName` | `SmartObjectSlot` | `string SlotName` | `YamaEngine/DataSystem/DataTableSystem.cs` | 527 |
| `Slots` | `SmartObjectDefinition` | `Dictionary<string, SmartObjectSlot> Slots` | `YamaEngine/DataSystem/DataTableSystem.cs` | 546 |
| `SmartEnum` | `SmartEnum` | `SmartEnum(int value, string name) : this(value, name, name)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 45 |
| `SmartEnum` | `SmartEnum` | `SmartEnum(int value, string name, string displayName)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 47 |
| `Sort` | `DataTable` | `void Sort(Comparison<TRow> comparison)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 135 |
| `SortByName` | `DataTable` | `void SortByName()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 136 |
| `SourceString` | `FText` | `string SourceString` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 52 |
| `StartTime` | `SimpleCurveData` | `float StartTime` | `YamaEngine/DataSystem/DataTableSystem.cs` | 426 |
| `StartValue` | `SimpleCurveData` | `float StartValue` | `YamaEngine/DataSystem/DataTableSystem.cs` | 428 |
| `T` | `CVar` | `T GetValue<T>()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 350 |
| `T` | `SmartEnumExtensions` | `static string GetDisplayName<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 263 |
| `T` | `SmartEnumExtensions` | `static string GetDescription<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 267 |
| `T` | `SmartEnumExtensions` | `static IReadOnlyList<string> GetTags<T>(this SmartEnum<T> e) where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 271 |
| `T` | `SmartEnumExtensions` | `static bool HasTag<T>(this SmartEnum<T> e, string tag) where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 275 |
| `T` | `SmartEnumExtensions` | `static List<T> ToList<T>() where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 279 |
| `T` | `SmartEnumExtensions` | `static List<(int value, string displayName)> ToDropdownItems<T>()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 282 |
| `T` | `SmartEnumExtensions` | `static Dictionary<int, string> ToDictionary<T>()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 287 |
| `T` | `SmartEnumRegistry` | `static void RegisterEnumType<T>() where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 323 |
| `T` | `SmartEnumRegistry` | `static List<T> GetValues<T>() where T : SmartEnum<T>` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 334 |
| `TableName` | `DataTable` | `string TableName` | `YamaEngine/DataSystem/DataTableSystem.cs` | 75 |
| `TagName` | `GameplayTag` | `string TagName` | `YamaEngine/DataSystem/TagSystem.cs` | 27 |
| `Tags` | `DataAsset` | `List<string> Tags` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 66 |
| `Tags` | `SmartEnum` | `List<string> Tags` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 37 |
| `Tags` | `SmartObjectDefinition` | `List<string> Tags` | `YamaEngine/DataSystem/DataTableSystem.cs` | 545 |
| `TargetAssetId` | `DataAssetReference` | `Guid TargetAssetId` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 141 |
| `ToArray` | `BinaryFormatWriter` | `byte[] ToArray()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 115 |
| `ToDictionary` | `DataTableRow` | `virtual Dictionary<string, string> ToDictionary()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 30 |
| `ToNameString` | `SmartEnum` | `string ToNameString()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 198 |
| `ToString` | `DataTableValidationResult` | `override string ToString()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 41 |
| `ToString` | `FText` | `override string ToString()` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 190 |
| `ToString` | `GameplayTag` | `override string ToString()` | `YamaEngine/DataSystem/TagSystem.cs` | 136 |
| `ToString` | `GameplayTagContainer` | `override string ToString()` | `YamaEngine/DataSystem/TagSystem.cs` | 343 |
| `ToString` | `SmartEnum` | `override string ToString()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 239 |
| `ToValueString` | `SmartEnum` | `string ToValueString()` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 201 |
| `Translatable` | `FText` | `static FText Translatable(string key, string sourceString, string namespaceName = "Default")` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 167 |
| `TryFromDisplayName` | `SmartEnum` | `static bool TryFromDisplayName(string displayName, out T? result)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 121 |
| `TryFromName` | `SmartEnum` | `static bool TryFromName(string name, out T? result)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 114 |
| `TryFromValue` | `SmartEnum` | `static bool TryFromValue(int value, out T? result)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 107 |
| `TryGet` | `GameplayTag` | `static bool TryGet(string tagName, out GameplayTag? tag)` | `YamaEngine/DataSystem/TagSystem.cs` | 79 |
| `TryInteract` | `SmartObjectSystem` | `bool TryInteract(string objectId, string slotName, int entityId, Vector3 entityPosition)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 622 |
| `TryParse` | `SmartEnum` | `static bool TryParse(string input, out T? result)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 137 |
| `Union` | `GameplayTagContainer` | `GameplayTagContainer Union(GameplayTagContainer other)` | `YamaEngine/DataSystem/TagSystem.cs` | 299 |
| `Unload` | `DataAsset` | `virtual void Unload()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 108 |
| `UnloadAll` | `DataAssetManager` | `void UnloadAll()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 522 |
| `Unregister` | `DataAssetRegistry` | `bool Unregister(DataAsset asset)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 230 |
| `Unregister` | `SmartObjectSystem` | `bool Unregister(string objectId)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 586 |
| `UnregisterAsset` | `DataAssetManager` | `bool UnregisterAsset(DataAsset asset)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 376 |
| `Validate` | `ConfigValidationRule` | `(bool isValid, string error) Validate(object? value)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 67 |
| `Validate` | `DataTable` | `DataTableValidationResult Validate()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 307 |
| `Value` | `FTextArgument` | `object? Value` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 202 |
| `Value` | `SmartEnum` | `int Value` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 28 |
| `ValueAsString` | `CVar` | `string ValueAsString()` | `YamaEngine/DataSystem/ConfigSystem.cs` | 384 |
| `ValueRange` | `CurveData` | `(float min, float max) ValueRange` | `YamaEngine/DataSystem/CurveTableSystem.cs` | 56 |
| `Version` | `EngineSerializer` | `int Version` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 267 |
| `VersionAttribute` | `VersionAttribute` | `VersionAttribute(int version)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 80 |
| `VersionNumber` | `VersionAttribute` | `int VersionNumber` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 77 |
| `Warnings` | `DataTableValidationResult` | `List<string> Warnings` | `YamaEngine/DataSystem/DataTableSystem.cs` | 37 |
| `With` | `FText` | `FText With(string name, string value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 88 |
| `With` | `FText` | `FText With(string name, int value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 95 |
| `With` | `FText` | `FText With(string name, float value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 102 |
| `With` | `FText` | `FText With(string name, FText value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 109 |
| `WithArgument` | `FText` | `FText WithArgument(FTextArgument argument)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 81 |
| `WithGlobalArg` | `FTextFormatter` | `FTextFormatter WithGlobalArg(string name, object? value)` | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 247 |
| `Write` | `PropertySerializer` | `void Write(string name, byte value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 120 |
| `Write` | `PropertySerializer` | `void Write(string name, sbyte value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 121 |
| `Write` | `PropertySerializer` | `void Write(string name, short value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 122 |
| `Write` | `PropertySerializer` | `void Write(string name, ushort value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 123 |
| `Write` | `PropertySerializer` | `void Write(string name, int value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 124 |
| `Write` | `PropertySerializer` | `void Write(string name, uint value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 125 |
| `Write` | `PropertySerializer` | `void Write(string name, long value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 126 |
| `Write` | `PropertySerializer` | `void Write(string name, ulong value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 127 |
| `Write` | `PropertySerializer` | `void Write(string name, float value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 128 |
| `Write` | `PropertySerializer` | `void Write(string name, double value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 129 |
| `Write` | `PropertySerializer` | `void Write(string name, bool value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 130 |
| `Write` | `PropertySerializer` | `void Write(string name, string? value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 131 |
| `Write` | `PropertySerializer` | `void Write(string name, Vector2 value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 132 |
| `Write` | `PropertySerializer` | `void Write(string name, Vector3 value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 133 |
| `Write` | `PropertySerializer` | `void Write(string name, Vector4 value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 134 |
| `Write` | `PropertySerializer` | `void Write(string name, Quaternion value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 135 |
| `Write` | `PropertySerializer` | `void Write(string name, Matrix4x4 value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 136 |
| `Write` | `PropertySerializer` | `void Write(string name, Guid value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 137 |
| `Write` | `PropertySerializer` | `void Write(string name, DateTime value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 138 |
| `Write` | `PropertySerializer` | `void Write(string name, Enum value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 139 |
| `Write` | `PropertySerializer` | `void Write(string name, byte[]? value)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 140 |
| `WriteBool` | `BinaryFormatWriter` | `void WriteBool(bool value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 50 |
| `WriteByte` | `BinaryFormatWriter` | `void WriteByte(byte value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 49 |
| `WriteBytes` | `BinaryFormatWriter` | `void WriteBytes(byte[]? value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 70 |
| `WriteDouble` | `BinaryFormatWriter` | `void WriteDouble(double value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 58 |
| `WriteFieldTag` | `BinaryFormatWriter` | `void WriteFieldTag(string fieldName, int typeIndex)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 101 |
| `WriteFloat` | `BinaryFormatWriter` | `void WriteFloat(float value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 57 |
| `WriteGuid` | `BinaryFormatWriter` | `void WriteGuid(Guid value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 95 |
| `WriteHeader` | `BinaryFormatWriter` | `void WriteHeader(int version, long typeHash, int fieldCount)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 41 |
| `WriteInt` | `BinaryFormatWriter` | `void WriteInt(int value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 53 |
| `WriteLong` | `BinaryFormatWriter` | `void WriteLong(long value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 55 |
| `WriteMatrix4x4` | `BinaryFormatWriter` | `void WriteMatrix4x4(Matrix4x4 value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 88 |
| `WriteNullMarker` | `BinaryFormatWriter` | `void WriteNullMarker(bool isNull)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 98 |
| `WriteObject` | `PropertySerializer` | `void WriteObject(string name, ISerializable? obj)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 155 |
| `WriteQuaternion` | `BinaryFormatWriter` | `void WriteQuaternion(Quaternion value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 84 |
| `WriteShort` | `BinaryFormatWriter` | `void WriteShort(short value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 51 |
| `WriteString` | `BinaryFormatWriter` | `void WriteString(string? value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 59 |
| `WriteTypeInfo` | `BinaryFormatWriter` | `void WriteTypeInfo(string typeName, long typeHash)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 108 |
| `WriteUInt` | `BinaryFormatWriter` | `void WriteUInt(uint value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 54 |
| `WriteULong` | `BinaryFormatWriter` | `void WriteULong(ulong value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 56 |
| `WriteUShort` | `BinaryFormatWriter` | `void WriteUShort(ushort value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 52 |
| `WriteVector2` | `BinaryFormatWriter` | `void WriteVector2(Vector2 value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 81 |
| `WriteVector3` | `BinaryFormatWriter` | `void WriteVector3(Vector3 value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 82 |
| `WriteVector4` | `BinaryFormatWriter` | `void WriteVector4(Vector4 value)` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 83 |
| `X` | `VectorCurveData` | `CurveData X` | `YamaEngine/DataSystem/DataTableSystem.cs` | 416 |
| `bool` | `DataAssetReference` | `static implicit operator bool(DataAssetReference<T> reference)` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 172 |
| `class` | `PropertySerializer` | `void WriteObjectRef<T>(string name, T? obj) where T : class` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 143 |
| `class` | `PropertySerializer` | `T? ReadObjectRef<T>(string name, Func<int, T?> resolver) where T : class` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 240 |
| `defaultValue` | `CVarManager` | `T GetCVarValue<T>(string name, T defaultValue = default)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 471 |
| `defaultValue` | `ConfigManager` | `T? Get<T>(string key, T? defaultValue = default)` | `YamaEngine/DataSystem/DataTableSystem.cs` | 460 |
| `defaultValue` | `GameConfig` | `T? Get<T>(string key, T? defaultValue = default)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 136 |
| `defaultValue` | `LayeredConfigManager` | `T? Get<T>(string key, T? defaultValue = default)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 622 |
| `defaultValue` | `PropertySerializer` | `TEnum ReadEnum<TEnum>(string name, TEnum defaultValue = default) where TEnum : struct, Enum` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 218 |
| `dict` | `PropertySerializer` | `void WriteMap<TKey, TValue>(string name, IDictionary<TKey, TValue>? dict)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 180 |
| `entityId` | `SmartObjectSystem` | `event Action<string, string, int>? OnInteraction; // objectId, slotName, entityId` | `YamaEngine/DataSystem/DataTableSystem.cs` | 573 |
| `int` | `SmartEnum` | `static explicit operator int(SmartEnum<T> e)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 250 |
| `key` | `SmartEnumExtensions` | `static TMeta? GetMeta<T, TMeta>(this SmartEnum<T> e, string key)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 292 |
| `key` | `SmartEnumExtensions` | `static TMeta? GetMetaRef<T, TMeta>(this SmartEnum<T> e, string key)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 301 |
| `list` | `PropertySerializer` | `void WriteArray<T>(string name, IList<T>? list)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 169 |
| `name` | `PropertySerializer` | `List<T> ReadArray<T>(string name)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 258 |
| `name` | `PropertySerializer` | `Dictionary<TKey, TValue> ReadMap<TKey, TValue>(string name)` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 271 |
| `new` | `BinarySerializer` | `static T? Deserialize<T>(byte[] data) where T : ISerializable, new()` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 468 |
| `new` | `DataAssetManager` | `T? LoadFromFile<T>(string filePath) where T : DataAsset, new()` | `YamaEngine/DataSystem/DataAssetSystem.cs` | 439 |
| `new` | `DataTableExporter` | `static bool ExportToCsv<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 393 |
| `new` | `DataTableExporter` | `static bool ExportToJson<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 394 |
| `new` | `DataTableExporter` | `static bool ExportToBinary<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 395 |
| `new` | `DataTableExporter` | `static bool Export<TRow>(DataTable<TRow> table, string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 397 |
| `new` | `DataTableImporter` | `static DataTable<TRow> ImportFromCsv<TRow>(string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 347 |
| `new` | `DataTableImporter` | `static DataTable<TRow> ImportFromJson<TRow>(string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 354 |
| `new` | `DataTableImporter` | `static DataTable<TRow> ImportFromBinary<TRow>(string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 361 |
| `new` | `DataTableImporter` | `static DataTable<TRow> ImportFromDirectory<TRow>(string directory, string searchPattern = "*.csv") where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 368 |
| `new` | `DataTableImporter` | `static DataTable<TRow> Import<TRow>(string filePath) where TRow : DataTableRow, new()` | `YamaEngine/DataSystem/DataTableSystem.cs` | 383 |
| `new` | `EngineSerializer` | `T? DeserializeObject<T>(byte[] data) where T : class, new()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 320 |
| `new` | `GameConfig` | `readonly Dictionary<string, object?> _values = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 130 |
| `new` | `GameConfig` | `readonly Dictionary<string, ConfigValidationRule> _rules = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/DataSystem/ConfigSystem.cs` | 131 |
| `new` | `JsonEngineSerializer` | `T? DeserializeFromJson<T>(string json) where T : class, new()` | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 763 |
| `new` | `JsonSerializer2` | `static T? DeserializeFromJson<T>(string json) where T : ISerializable, new()` | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 778 |
| `operator` | `GameplayTag` | `static bool operator ==(GameplayTag? a, GameplayTag? b)` | `YamaEngine/DataSystem/TagSystem.cs` | 141 |
| `operator` | `GameplayTag` | `static bool operator !=(GameplayTag? a, GameplayTag? b)` | `YamaEngine/DataSystem/TagSystem.cs` | 143 |
| `operator` | `SmartEnum` | `static bool operator ==(SmartEnum<T>? a, SmartEnum<T>? b)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 241 |
| `operator` | `SmartEnum` | `static bool operator !=(SmartEnum<T>? a, SmartEnum<T>? b)` | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 248 |
