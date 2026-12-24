# 深度说明 · YamaEditor

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 20 |
| 类型声明 | 52 |
| 公开/受保护成员 | 328 |
| 源码行数 | 6056 |
| 命名空间 | 4 |
| 外部 using 命名空间 | 32 |
| 平均成员/类型 | 6.31 |

---

## 结构画像

本组共 52 个类型声明，类型形态分布：`class` 46、`struct` 3、`enum` 3。
公开/受保护成员 328 个，平均每个类型 6.31 个。
命名空间分布：`YamaEditor.Pages` 23、`YamaEditor.Controls` 14、`YamaEditor` 10、`YamaEditor.Dialogs` 5。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEditor/Controls/MeshRenderer.cs` | 636 | 1 | 24 |
| `YamaEditor/Core/EditorCore.cs` | 527 | 7 | 42 |
| `YamaEditor/Controls/ViewportSceneRenderer.cs` | 480 | 2 | 25 |
| `YamaEditor/Controls/EngineViewport.cs` | 476 | 3 | 23 |
| `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 432 | 3 | 16 |
| `YamaEditor/MainWindow.xaml.cs` | 379 | 1 | 1 |
| `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 365 | 6 | 21 |
| `YamaEditor/Pages/InspectorPage.xaml.cs` | 363 | 5 | 24 |
| `YamaEditor/Controls/GridRenderer.cs` | 347 | 1 | 8 |
| `YamaEditor/Controls/ViewportCamera3D.cs` | 342 | 1 | 28 |
| `YamaEditor/Pages/OutlinerPage.xaml.cs` | 342 | 2 | 12 |
| `YamaEditor/Pages/ConsolePage.xaml.cs` | 334 | 5 | 16 |
| `YamaEditor/Controls/TriangleRenderer.cs` | 257 | 1 | 6 |
| `YamaEditor/App.xaml.cs` | 172 | 1 | 10 |
| `YamaEditor/Dialogs/NewProjectDialog.xaml.cs` | 150 | 2 | 22 |
| `YamaEditor/Dialogs/SettingsDialog.cs` | 125 | 3 | 32 |
| `YamaEditor/Controls/GridSplitter.cs` | 122 | 1 | 2 |
| `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 105 | 2 | 10 |
| `YamaEditor/Controls/EditorShaderCompiler.cs` | 88 | 4 | 5 |
| `YamaEditor/Program.cs` | 14 | 1 | 1 |

## 行数最高的十个文件

- `YamaEditor/Controls/MeshRenderer.cs` — 636 行
- `YamaEditor/Core/EditorCore.cs` — 527 行
- `YamaEditor/Controls/ViewportSceneRenderer.cs` — 480 行
- `YamaEditor/Controls/EngineViewport.cs` — 476 行
- `YamaEditor/Pages/ContentBrowserPage.xaml.cs` — 432 行
- `YamaEditor/MainWindow.xaml.cs` — 379 行
- `YamaEditor/Pages/SequenceEditorPage.xaml.cs` — 365 行
- `YamaEditor/Pages/InspectorPage.xaml.cs` — 363 行
- `YamaEditor/Controls/GridRenderer.cs` — 347 行
- `YamaEditor/Controls/ViewportCamera3D.cs` — 342 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `Microsoft.UI.Xaml` | 35 |
| `Microsoft.UI.Xaml.Controls` | 33 |
| `System.Diagnostics` | 31 |
| `System.Collections.ObjectModel` | 31 |
| `System.ComponentModel` | 28 |
| `System.Runtime.CompilerServices` | 28 |
| `System.Numerics` | 21 |
| `YamaEngine.Core` | 19 |
| `System.Collections.Generic` | 19 |
| `Microsoft.UI.Xaml.Input` | 15 |
| `System.IO` | 14 |
| `YamaEngine.RHI` | 12 |
| `YamaEngine.Assets` | 11 |
| `Microsoft.UI.Xaml.Media` | 10 |
| `Windows.UI` | 9 |
| `YamaEngine.Editor` | 8 |
| `System.Runtime.InteropServices` | 8 |
| `YamaEngine.RHI.Vulkan` | 8 |
| `System.Text.Json` | 7 |
| `System.Threading.Tasks` | 7 |
| `System.Windows.Input` | 7 |
| `Windows.Storage.Pickers` | 7 |
| `Microsoft.UI.Xaml.Shapes` | 6 |
| `Windows.Foundation` | 6 |
| `Microsoft.UI.Xaml.Controls.Primitives` | 5 |
| `System.Linq` | 5 |
| `YamaEngine.Shaders` | 4 |
| `Windows.System` | 4 |
| `Microsoft.UI` | 4 |
| `YamaEngine.Config` | 1 |
| `YamaEngine.Projects` | 1 |
| `YamaEngine.ECS` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 1 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/YamaEditor.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `App` | `class` | 10 | `YamaEditor/App.xaml.cs` | 14 |
| `EditorShaderCompiler` | `class` | 1 | `YamaEditor/Controls/EditorShaderCompiler.cs` | 18 |
| `VSInput` | `struct` | 0 | `YamaEditor/Controls/EditorShaderCompiler.cs` | 25 |
| `VSOutput` | `struct` | 1 | `YamaEditor/Controls/EditorShaderCompiler.cs` | 31 |
| `VSOutput` | `struct` | 3 | `YamaEditor/Controls/EditorShaderCompiler.cs` | 48 |
| `EngineViewport` | `class` | 19 | `YamaEditor/Controls/EngineViewport.cs` | 20 |
| `ViewportMode` | `enum` | 0 | `YamaEditor/Controls/EngineViewport.cs` | 452 |
| `ViewportClickEventArgs` | `class` | 4 | `YamaEditor/Controls/EngineViewport.cs` | 464 |
| `GridRenderer` | `class` | 8 | `YamaEditor/Controls/GridRenderer.cs` | 22 |
| `GridSplitter` | `class` | 2 | `YamaEditor/Controls/GridSplitter.cs` | 17 |
| `MeshRenderer` | `class` | 24 | `YamaEditor/Controls/MeshRenderer.cs` | 23 |
| `TriangleRenderer` | `class` | 6 | `YamaEditor/Controls/TriangleRenderer.cs` | 14 |
| `ViewportCamera3D` | `class` | 28 | `YamaEditor/Controls/ViewportCamera3D.cs` | 16 |
| `ViewportSceneRenderer` | `class` | 15 | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 21 |
| `WireframePrimitiveRenderer` | `class` | 10 | `YamaEditor/Controls/ViewportSceneRenderer.cs` | 199 |
| `EngineScene` | `class` | 2 | `YamaEditor/Core/EditorCore.cs` | 21 |
| `EngineHost` | `class` | 20 | `YamaEditor/Core/EditorCore.cs` | 39 |
| `CommandRegistry` | `class` | 2 | `YamaEditor/Core/EditorCore.cs` | 411 |
| `RelayCommand` | `class` | 5 | `YamaEditor/Core/EditorCore.cs` | 432 |
| `EditorState` | `class` | 8 | `YamaEditor/Core/EditorCore.cs` | 453 |
| `BlenderInterop` | `class` | 3 | `YamaEditor/Core/EditorCore.cs` | 511 |
| `PluginImporter` | `class` | 2 | `YamaEditor/Core/EditorCore.cs` | 522 |
| `NewProjectDialog` | `class` | 12 | `YamaEditor/Dialogs/NewProjectDialog.xaml.cs` | 12 |
| `NewProjectEventArgs` | `class` | 10 | `YamaEditor/Dialogs/NewProjectDialog.xaml.cs` | 124 |
| `SettingsDialog` | `class` | 0 | `YamaEditor/Dialogs/SettingsDialog.cs` | 12 |
| `ShortcutEntry` | `class` | 30 | `YamaEditor/Dialogs/SettingsDialog.cs` | 16 |
| `SettingsEventArgs` | `class` | 2 | `YamaEditor/Dialogs/SettingsDialog.cs` | 120 |
| `MainWindow` | `class` | 1 | `YamaEditor/MainWindow.xaml.cs` | 18 |
| `ConsolePage` | `class` | 0 | `YamaEditor/Pages/ConsolePage.xaml.cs` | 16 |
| `LogLevel` | `enum` | 0 | `YamaEditor/Pages/ConsolePage.xaml.cs` | 20 |
| `LogEntry` | `class` | 10 | `YamaEditor/Pages/ConsolePage.xaml.cs` | 28 |
| `ConsoleRelayCommand` | `class` | 4 | `YamaEditor/Pages/ConsolePage.xaml.cs` | 320 |
| `FileOpenEventArgs` | `class` | 2 | `YamaEditor/Pages/ConsolePage.xaml.cs` | 329 |
| `ContentBrowserPage` | `class` | 2 | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 23 |
| `DirectoryViewModel` | `class` | 6 | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 344 |
| `AssetItemViewModel` | `class` | 8 | `YamaEditor/Pages/ContentBrowserPage.xaml.cs` | 366 |
| `InspectorPage` | `class` | 0 | `YamaEditor/Pages/InspectorPage.xaml.cs` | 22 |
| `ComponentViewModel` | `class` | 4 | `YamaEditor/Pages/InspectorPage.xaml.cs` | 26 |
| `PropertyViewModel` | `class` | 15 | `YamaEditor/Pages/InspectorPage.xaml.cs` | 40 |
| `TransformChangedEventArgs` | `class` | 3 | `YamaEditor/Pages/InspectorPage.xaml.cs` | 351 |
| `ComponentEventArgs` | `class` | 2 | `YamaEditor/Pages/InspectorPage.xaml.cs` | 358 |
| `MaterialEditorPage` | `class` | 8 | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 11 |
| `TextureBrowseEventArgs` | `class` | 2 | `YamaEditor/Pages/MaterialEditorPage.xaml.cs` | 100 |
| `OutlinerPage` | `class` | 3 | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 22 |
| `ActorViewModel` | `class` | 9 | `YamaEditor/Pages/OutlinerPage.xaml.cs` | 283 |
| `SequenceEditorPage` | `class` | 0 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 18 |
| `TrackType` | `enum` | 0 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 22 |
| `TrackViewModel` | `class` | 8 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 33 |
| `KeyframeViewModel` | `class` | 8 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 65 |
| `PlaybackEventArgs` | `class` | 3 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 349 |
| `FrameChangedEventArgs` | `class` | 2 | `YamaEditor/Pages/SequenceEditorPage.xaml.cs` | 360 |
| `Program` | `class` | 1 | `YamaEditor/Program.cs` | 5 |
