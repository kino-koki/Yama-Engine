# 签名倒排索引 · `YamaEditor`

> 54 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 54 |
| 不同成员名 | 51 |
| 涉及类型 | 10 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `App` | `App` | `App()` | `YamaEditor/App.xaml.cs` | 28 |
| `BakeLightmaps` | `EngineHost` | `void BakeLightmaps()` | `YamaEditor/Core/EditorCore.cs` | 293 |
| `CanExecute` | `RelayCommand` | `bool CanExecute(object? parameter)` | `YamaEditor/Core/EditorCore.cs` | 444 |
| `CanExecuteChanged` | `RelayCommand` | `event EventHandler? CanExecuteChanged` | `YamaEditor/Core/EditorCore.cs` | 443 |
| `Commands` | `App` | `static CommandRegistry Commands` | `YamaEditor/App.xaml.cs` | 18 |
| `ConsoleMessages` | `EditorState` | `ObservableCollection<string> ConsoleMessages` | `YamaEditor/Core/EditorCore.cs` | 461 |
| `CreateScene` | `EngineHost` | `void CreateScene()` | `YamaEditor/Core/EditorCore.cs` | 114 |
| `CurrentProjectName` | `EditorState` | `string CurrentProjectName` | `YamaEditor/Core/EditorCore.cs` | 475 |
| `CurrentProjectPath` | `EditorState` | `string CurrentProjectPath` | `YamaEditor/Core/EditorCore.cs` | 469 |
| `CurrentScene` | `App` | `static EngineScene CurrentScene` | `YamaEditor/App.xaml.cs` | 20 |
| `CurrentScenePath` | `EditorState` | `string CurrentScenePath` | `YamaEditor/Core/EditorCore.cs` | 463 |
| `DeleteSelected` | `EngineHost` | `void DeleteSelected()` | `YamaEditor/Core/EditorCore.cs` | 255 |
| `Engine` | `App` | `static EngineHost Engine` | `YamaEditor/App.xaml.cs` | 16 |
| `EngineBridge` | `EngineHost` | `EditorEngineBridge? EngineBridge` | `YamaEditor/Core/EditorCore.cs` | 46 |
| `Execute` | `CommandRegistry` | `bool Execute(string name, object? parameter = null)` | `YamaEditor/Core/EditorCore.cs` | 420 |
| `Execute` | `RelayCommand` | `void Execute(object? parameter)` | `YamaEditor/Core/EditorCore.cs` | 445 |
| `GenerateLOD` | `EngineHost` | `void GenerateLOD()` | `YamaEditor/Core/EditorCore.cs` | 281 |
| `GizmoMode` | `EditorState` | `YamaEngine.Core.GizmoMode GizmoMode` | `YamaEditor/Core/EditorCore.cs` | 487 |
| `Id` | `EngineHost` | `Guid Id` | `YamaEditor/Core/EditorCore.cs` | 397 |
| `ImportFromUnity` | `PluginImporter` | `static void ImportFromUnity()` | `YamaEditor/Core/EditorCore.cs` | 524 |
| `ImportFromUnreal` | `PluginImporter` | `static void ImportFromUnreal()` | `YamaEditor/Core/EditorCore.cs` | 525 |
| `ImportScene` | `BlenderInterop` | `static Task ImportScene()` | `YamaEditor/Core/EditorCore.cs` | 514 |
| `Initialize` | `EngineHost` | `void Initialize()` | `YamaEditor/Core/EditorCore.cs` | 66 |
| `IsActive` | `EngineScene` | `bool IsActive` | `YamaEditor/Core/EditorCore.cs` | 24 |
| `IsInitialized` | `EngineHost` | `bool IsInitialized` | `YamaEditor/Core/EditorCore.cs` | 57 |
| `IsModified` | `EditorState` | `bool IsModified` | `YamaEditor/Core/EditorCore.cs` | 481 |
| `IsVisible` | `EngineHost` | `bool IsVisible` | `YamaEditor/Core/EditorCore.cs` | 403 |
| `Launch` | `BlenderInterop` | `static void Launch()` | `YamaEditor/Core/EditorCore.cs` | 513 |
| `LogMessage` | `EditorState` | `void LogMessage(string message)` | `YamaEditor/Core/EditorCore.cs` | 495 |
| `Main` | `Program` | `static void Main(string[] args)` | `YamaEditor/Program.cs` | 8 |
| `MainWindow` | `App` | `Window MainWindow` | `YamaEditor/App.xaml.cs` | 26 |
| `MainWindow` | `MainWindow` | `MainWindow()` | `YamaEditor/MainWindow.xaml.cs` | 25 |
| `MeshAssetPath` | `EngineHost` | `string MeshAssetPath` | `YamaEditor/Core/EditorCore.cs` | 402 |
| `Name` | `EngineHost` | `string Name` | `YamaEditor/Core/EditorCore.cs` | 398 |
| `Name` | `EngineScene` | `string Name` | `YamaEditor/Core/EditorCore.cs` | 23 |
| `OnLaunched` | `App` | `override void OnLaunched(LaunchActivatedEventArgs args)` | `YamaEditor/App.xaml.cs` | 39 |
| `OpenSceneDialog` | `EngineHost` | `void OpenSceneDialog()` | `YamaEditor/Core/EditorCore.cs` | 127 |
| `Pie` | `App` | `static PieIntegration? Pie` | `YamaEditor/App.xaml.cs` | 23 |
| `Position` | `EngineHost` | `float[] Position` | `YamaEditor/Core/EditorCore.cs` | 399 |
| `PropertyChanged` | `EditorState` | `event PropertyChangedEventHandler? PropertyChanged` | `YamaEditor/Core/EditorCore.cs` | 493 |
| `RaiseCanExecuteChanged` | `RelayCommand` | `void RaiseCanExecuteChanged()` | `YamaEditor/Core/EditorCore.cs` | 446 |
| `Redo` | `EngineHost` | `void Redo()` | `YamaEditor/Core/EditorCore.cs` | 234 |
| `Register` | `CommandRegistry` | `void Register(string name, ICommand command)` | `YamaEditor/Core/EditorCore.cs` | 415 |
| `RelayCommand` | `RelayCommand` | `RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)` | `YamaEditor/Core/EditorCore.cs` | 437 |
| `Rotation` | `EngineHost` | `float[] Rotation` | `YamaEditor/Core/EditorCore.cs` | 400 |
| `SaveScene` | `EngineHost` | `void SaveScene()` | `YamaEditor/Core/EditorCore.cs` | 165 |
| `SaveSceneAs` | `EngineHost` | `void SaveSceneAs()` | `YamaEditor/Core/EditorCore.cs` | 187 |
| `Scale` | `EngineHost` | `float[] Scale` | `YamaEditor/Core/EditorCore.cs` | 401 |
| `Shutdown` | `EngineHost` | `void Shutdown()` | `YamaEditor/Core/EditorCore.cs` | 97 |
| `State` | `App` | `static EditorState State` | `YamaEditor/App.xaml.cs` | 17 |
| `SyncWithEngine` | `BlenderInterop` | `static Task SyncWithEngine()` | `YamaEditor/Core/EditorCore.cs` | 515 |
| `Systems` | `App` | `static EngineSystems Systems` | `YamaEditor/App.xaml.cs` | 19 |
| `Undo` | `EngineHost` | `void Undo()` | `YamaEditor/Core/EditorCore.cs` | 213 |
| `UseProject` | `App` | `static void UseProject(YamaProject project)` | `YamaEditor/App.xaml.cs` | 142 |
