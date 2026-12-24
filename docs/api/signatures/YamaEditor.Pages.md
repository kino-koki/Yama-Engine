# 签名倒排索引 · `YamaEditor.Pages`

> 99 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 99 |
| 不同成员名 | 82 |
| 涉及类型 | 18 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Actor` | `ActorViewModel` | `Assets.SceneObject? Actor` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 285 |
| `ActorViewModel` | `ActorViewModel` | `ActorViewModel(Assets.SceneObject actor)` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 325 |
| `AddComponent` | `PropertyViewModel` | `void AddComponent(ComponentViewModel component)` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 189 |
| `AssetPath` | `AssetItemViewModel` | `string AssetPath` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 384 |
| `CanExecute` | `ConsoleRelayCommand` | `bool CanExecute(object? parameter)` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 324 |
| `CanExecuteChanged` | `ConsoleRelayCommand` | `event EventHandler? CanExecuteChanged` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 326 |
| `Category` | `LogEntry` | `string Category` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 47 |
| `Channel` | `TextureBrowseEventArgs` | `string Channel` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 102 |
| `Children` | `ActorViewModel` | `ObservableCollection<ActorViewModel> Children` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 286 |
| `Children` | `DirectoryViewModel` | `ObservableCollection<DirectoryViewModel> Children` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 349 |
| `ClearAll` | `LogEntry` | `void ClearAll()` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 120 |
| `ClearComponents` | `PropertyViewModel` | `void ClearComponents()` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 187 |
| `ComponentAdded` | `PropertyViewModel` | `event EventHandler<ComponentEventArgs>? ComponentAdded` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 346 |
| `ComponentEventArgs` | `ComponentEventArgs` | `ComponentEventArgs(string componentType)` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 361 |
| `ComponentName` | `ComponentViewModel` | `string ComponentName` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 32 |
| `ComponentType` | `ComponentEventArgs` | `string ComponentType` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 360 |
| `ComponentType` | `ComponentViewModel` | `string ComponentType` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 33 |
| `Components` | `PropertyViewModel` | `ObservableCollection<ComponentViewModel> Components` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 54 |
| `ConsolePage` | `LogEntry` | `ConsolePage()` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 83 |
| `ConsoleRelayCommand` | `ConsoleRelayCommand` | `ConsoleRelayCommand(Action<object?> execute)` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 323 |
| `ContentBrowserPage` | `ContentBrowserPage` | `ContentBrowserPage()` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 31 |
| `DirectoryViewModel` | `DirectoryViewModel` | `DirectoryViewModel(string name, string fullPath, DirectoryViewModel? parent)` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 351 |
| `DisplayValue` | `PropertyViewModel` | `string DisplayValue` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 46 |
| `Execute` | `ConsoleRelayCommand` | `void Execute(object? parameter)` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 325 |
| `FileOpenEventArgs` | `FileOpenEventArgs` | `FileOpenEventArgs(string filePath)` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 332 |
| `FileOpenRequested` | `LogEntry` | `event EventHandler<FileOpenEventArgs>? FileOpenRequested` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 317 |
| `FilePath` | `FileOpenEventArgs` | `string FilePath` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 331 |
| `FileSize` | `AssetItemViewModel` | `long FileSize` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 390 |
| `Frame` | `FrameChangedEventArgs` | `int Frame` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 362 |
| `Frame` | `KeyframeViewModel` | `int Frame` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 71 |
| `Frame` | `PlaybackEventArgs` | `int? Frame` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 352 |
| `FrameChanged` | `KeyframeViewModel` | `event EventHandler<FrameChangedEventArgs>? FrameChanged` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 344 |
| `FrameChangedEventArgs` | `FrameChangedEventArgs` | `FrameChangedEventArgs(int frame)` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 363 |
| `FullPath` | `DirectoryViewModel` | `string FullPath` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 347 |
| `HasSelection` | `PropertyViewModel` | `bool HasSelection` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 61 |
| `IconColor` | `LogEntry` | `Windows.UI.Color IconColor` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 50 |
| `InspectObject` | `PropertyViewModel` | `void InspectObject(Assets.SceneObject? obj)` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 105 |
| `InspectorPage` | `PropertyViewModel` | `InspectorPage()` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 81 |
| `IsLocked` | `TrackViewModel` | `bool IsLocked` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 46 |
| `IsMultiSelect` | `PropertyViewModel` | `bool IsMultiSelect` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 69 |
| `IsMuted` | `TrackViewModel` | `bool IsMuted` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 45 |
| `IsPlaying` | `PlaybackEventArgs` | `bool IsPlaying` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 351 |
| `IsSelected` | `ActorViewModel` | `bool IsSelected` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 317 |
| `IsSelected` | `KeyframeViewModel` | `bool IsSelected` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 73 |
| `IsVisible` | `ActorViewModel` | `bool IsVisible` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 299 |
| `IsVisible` | `TrackViewModel` | `bool IsVisible` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 44 |
| `IsVisibleInScene` | `ActorViewModel` | `bool IsVisibleInScene` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 305 |
| `Keyframes` | `TrackViewModel` | `ObservableCollection<KeyframeViewModel> Keyframes` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 47 |
| `LastModified` | `AssetItemViewModel` | `DateTime LastModified` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 391 |
| `Level` | `LogEntry` | `LogLevel Level` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 35 |
| `LogMessage` | `LogEntry` | `void LogMessage(LogLevel level, string category, string message)` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 91 |
| `MaterialApplied` | `MaterialEditorPage` | `event EventHandler? MaterialApplied` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 94 |
| `MaterialEditorPage` | `MaterialEditorPage` | `MaterialEditorPage()` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 15 |
| `MaterialReset` | `MaterialEditorPage` | `event EventHandler? MaterialReset` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 96 |
| `MaterialSaved` | `MaterialEditorPage` | `event EventHandler? MaterialSaved` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 93 |
| `Message` | `LogEntry` | `string Message` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 48 |
| `Name` | `ActorViewModel` | `string Name` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 293 |
| `Name` | `AssetItemViewModel` | `string Name` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 372 |
| `Name` | `DirectoryViewModel` | `string Name` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 346 |
| `OutlinerPage` | `OutlinerPage` | `OutlinerPage()` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 28 |
| `Parent` | `DirectoryViewModel` | `DirectoryViewModel? Parent` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 348 |
| `PlaybackEventArgs` | `PlaybackEventArgs` | `PlaybackEventArgs(bool isPlaying, int? frame = null)` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 353 |
| `PlaybackStateChanged` | `KeyframeViewModel` | `event EventHandler<PlaybackEventArgs>? PlaybackStateChanged` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 343 |
| `Position` | `TransformChangedEventArgs` | `System.Numerics.Vector3 Position` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 353 |
| `PreviewRequested` | `MaterialEditorPage` | `event EventHandler? PreviewRequested` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 95 |
| `Properties` | `ComponentViewModel` | `ObservableCollection<PropertyViewModel> Properties` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 34 |
| `PropertyChanged` | `ActorViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 338 |
| `PropertyChanged` | `AssetItemViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 428 |
| `PropertyChanged` | `ComponentViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 36 |
| `PropertyChanged` | `DirectoryViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 358 |
| `PropertyChanged` | `KeyframeViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 75 |
| `PropertyChanged` | `LogEntry` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 59 |
| `PropertyChanged` | `PropertyViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 48 |
| `PropertyChanged` | `TrackViewModel` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 61 |
| `PropertyName` | `PropertyViewModel` | `string PropertyName` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 45 |
| `Refresh` | `ContentBrowserPage` | `void Refresh()` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 334 |
| `Refresh` | `OutlinerPage` | `void Refresh()` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 267 |
| `Refresh` | `PropertyViewModel` | `void Refresh()` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 336 |
| `RemoveComponentAt` | `PropertyViewModel` | `void RemoveComponentAt(int index)` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 191 |
| `Rotation` | `TransformChangedEventArgs` | `System.Numerics.Vector3 Rotation` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 354 |
| `Scale` | `TransformChangedEventArgs` | `System.Numerics.Vector3 Scale` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 355 |
| `SelectActor` | `OutlinerPage` | `void SelectActor(Assets.SceneObject? actor)` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 269 |
| `SequenceEditorPage` | `KeyframeViewModel` | `SequenceEditorPage()` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 93 |
| `SetTextureInfo` | `MaterialEditorPage` | `void SetTextureInfo(string resolution, string format, string memory)` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 84 |
| `SetTextureSlot` | `MaterialEditorPage` | `void SetTextureSlot(string channel, string textureName)` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 71 |
| `SetTransform` | `PropertyViewModel` | `void SetTransform(Vector3 position, Vector3 rotationEuler, Vector3 scale)` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 320 |
| `TextureBrowseEventArgs` | `TextureBrowseEventArgs` | `TextureBrowseEventArgs(string channel)` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 103 |
| `TextureBrowseRequested` | `MaterialEditorPage` | `event EventHandler<TextureBrowseEventArgs>? TextureBrowseRequested` | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 97 |
| `Timestamp` | `LogEntry` | `string Timestamp` | `YamaEditor/Pages/ConsolePage.xaml.cs` | 46 |
| `TrackColor` | `TrackViewModel` | `Color TrackColor` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 49 |
| `TrackName` | `TrackViewModel` | `string TrackName` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 42 |
| `TrackType` | `TrackViewModel` | `TrackType TrackType` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 43 |
| `Tracks` | `KeyframeViewModel` | `ObservableCollection<TrackViewModel> Tracks` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 81 |
| `TransformChanged` | `PropertyViewModel` | `event EventHandler<TransformChangedEventArgs>? TransformChanged` | `YamaEditor/Pages/InspectorPage.xaml.cs` | 345 |
| `Type` | `AssetItemViewModel` | `AssetType Type` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 378 |
| `TypeColor` | `AssetItemViewModel` | `SolidColorBrush TypeColor` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 413 |
| `TypeGlyph` | `AssetItemViewModel` | `string TypeGlyph` | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 394 |
| `Value` | `KeyframeViewModel` | `string Value` | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 72 |
| `VisibilityGlyph` | `ActorViewModel` | `string VisibilityGlyph` | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 323 |
