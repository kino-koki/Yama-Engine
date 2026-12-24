# 深度说明 · Plugins

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 53 |
| 公开/受保护成员 | 277 |
| 源码行数 | 3260 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 10 |
| 平均成员/类型 | 5.23 |

---

## 结构画像

本组共 53 个类型声明，类型形态分布：`class` 38、`enum` 15。
公开/受保护成员 277 个，平均每个类型 5.23 个。
命名空间分布：`YamaEngine.Plugins` 53。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1320 | 21 | 146 |
| `YamaEngine/Plugins/PluginSystem.cs` | 1189 | 13 | 114 |
| `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 751 | 19 | 17 |

## 行数最高的十个文件

- `YamaEngine/Plugins/ModFrameworkSystem.cs` — 1320 行
- `YamaEngine/Plugins/PluginSystem.cs` — 1189 行
- `YamaEngine/Plugins/ScriptHotReloadSystem.cs` — 751 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 490 |
| `System.IO` | 490 |
| `System.Linq` | 490 |
| `System.Reflection` | 490 |
| `System.Runtime.Loader` | 490 |
| `System.Text.Json` | 490 |
| `System.Threading` | 490 |
| `System.Diagnostics` | 456 |
| `System.Text` | 456 |
| `System.Text.Json.Serialization` | 34 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Plugins.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ModLoadPriority` | `enum` | 0 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 29 |
| `ModDependency` | `class` | 4 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 39 |
| `ModManifest` | `class` | 20 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 55 |
| `ModConfigManifest` | `class` | 1 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 100 |
| `ModConfigEntry` | `class` | 8 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 106 |
| `ModAssetAction` | `enum` | 0 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 123 |
| `ModAsset` | `class` | 7 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 132 |
| `AssetOverrideMap` | `class` | 5 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 150 |
| `ModConfig` | `class` | 5 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 203 |
| `GameEventType` | `enum` | 0 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 320 |
| `GameEventArgs` | `class` | 5 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 343 |
| `GameToModAPI` | `class` | 7 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 362 |
| `ModToGameAPI` | `class` | 5 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 499 |
| `ModSandbox` | `class` | 10 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 545 |
| `ModLoadOrder` | `class` | 4 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 622 |
| `ModContentLoader` | `class` | 5 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 746 |
| `ModBrowserEntry` | `class` | 15 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 820 |
| `ModBrowser` | `class` | 10 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 840 |
| `Mod` | `class` | 16 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 943 |
| `ModManager` | `class` | 18 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 988 |
| `DefaultMod` | `class` | 1 | `YamaEngine/Plugins/ModFrameworkSystem.cs` | 1314 |
| `SemanticVersion` | `class` | 21 | `YamaEngine/Plugins/PluginSystem.cs` | 28 |
| `VersionRange` | `class` | 5 | `YamaEngine/Plugins/PluginSystem.cs` | 151 |
| `PluginState` | `enum` | 0 | `YamaEngine/Plugins/PluginSystem.cs` | 252 |
| `PluginAPIAttribute` | `class` | 4 | `YamaEngine/Plugins/PluginSystem.cs` | 265 |
| `PluginDependency` | `class` | 4 | `YamaEngine/Plugins/PluginSystem.cs` | 278 |
| `PluginManifest` | `class` | 19 | `YamaEngine/Plugins/PluginSystem.cs` | 294 |
| `PluginModuleManifest` | `class` | 3 | `YamaEngine/Plugins/PluginSystem.cs` | 364 |
| `PluginModule` | `class` | 6 | `YamaEngine/Plugins/PluginSystem.cs` | 372 |
| `PluginConflictInfo` | `class` | 5 | `YamaEngine/Plugins/PluginSystem.cs` | 400 |
| `Plugin` | `class` | 16 | `YamaEngine/Plugins/PluginSystem.cs` | 417 |
| `PluginServiceLocator` | `class` | 9 | `YamaEngine/Plugins/PluginSystem.cs` | 492 |
| `PluginDependencyResolver` | `class` | 4 | `YamaEngine/Plugins/PluginSystem.cs` | 602 |
| `PluginManager` | `class` | 18 | `YamaEngine/Plugins/PluginSystem.cs` | 741 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 287 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 318 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 350 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 390 |
| `StateMigrationConfig` | `class` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 401 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 433 |
| `StateMigrationConfig` | `class` | 1 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 444 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 477 |
| `StateMigrationConfig` | `class` | 1 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 488 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 523 |
| `StateMigrationConfig` | `class` | 2 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 534 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 570 |
| `StateMigrationConfig` | `class` | 3 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 581 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 620 |
| `StateMigrationConfig` | `class` | 3 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 631 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 672 |
| `StateMigrationConfig` | `class` | 3 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 683 |
| `StateMigrationStrategy` | `enum` | 0 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 725 |
| `StateMigrationConfig` | `class` | 4 | `YamaEngine/Plugins/ScriptHotReloadSystem.cs` | 736 |
