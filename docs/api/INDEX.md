# Yama-Engine API 参考总索引

> 按源码目录 / 命名空间 / 成员签名三种视角组织，全部来自静态抽取。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| tracked C# 文件 | 1268 |
| 类型声明 | 11480 |
| 公开 / 受保护成员签名 | 107901 |
| 命名空间 | 114 |
| 源码子系统分组 | 65 |
| 命名空间依赖边（去重） | 349 |

---

## 阅读路径

1. 想按目录查某个子系统的全部类型与成员 → `by-subsystem/`。
2. 想按命名空间查类型清单 → `by-namespace/`。
3. 想按方法名反查签名与源码位置 → `signatures/`。
4. 想理解子系统的文件构成、依赖与复杂度 → `../deep-dive/`。

## 子系统分布

| 子系统 | 文件数 | 类型数 | 成员签名数 | 源码行数 |
| --- | ---: | ---: | ---: | ---: |
| [AI](by-subsystem/AI.md) | 34 | 595 | 4034 | 40083 |
| [Animation](by-subsystem/Animation.md) | 40 | 374 | 2682 | 28389 |
| [Assets](by-subsystem/Assets.md) | 34 | 295 | 1714 | 30588 |
| [Audio](by-subsystem/Audio.md) | 41 | 403 | 3012 | 33108 |
| [Build](by-subsystem/Build.md) | 14 | 136 | 909 | 13663 |
| [Cel2D](by-subsystem/Cel2D.md) | 14 | 61 | 456 | 3876 |
| [Character](by-subsystem/Character.md) | 6 | 49 | 359 | 2627 |
| [Cinematics](by-subsystem/Cinematics.md) | 2 | 46 | 345 | 3115 |
| [CodeEditing](by-subsystem/CodeEditing.md) | 8 | 74 | 557 | 5589 |
| [Config](by-subsystem/Config.md) | 2 | 14 | 95 | 1036 |
| [Core](by-subsystem/Core.md) | 24 | 185 | 1391 | 11402 |
| [DCC](by-subsystem/DCC.md) | 7 | 61 | 388 | 5832 |
| [DataSystem](by-subsystem/DataSystem.md) | 9 | 66 | 595 | 5916 |
| [Diagnostics](by-subsystem/Diagnostics.md) | 20 | 117 | 829 | 6941 |
| [ECS](by-subsystem/ECS.md) | 19 | 130 | 967 | 10531 |
| [Editor](by-subsystem/Editor.md) | 55 | 299 | 2368 | 30106 |
| [GameFramework](by-subsystem/GameFramework.md) | 19 | 77 | 726 | 7022 |
| [Gameplay](by-subsystem/Gameplay.md) | 81 | 2797 | 41437 | 254709 |
| [IO](by-subsystem/IO.md) | 1 | 8 | 46 | 521 |
| [Input](by-subsystem/Input.md) | 14 | 178 | 1448 | 13127 |
| [Jobs](by-subsystem/Jobs.md) | 1 | 11 | 39 | 551 |
| [Localization](by-subsystem/Localization.md) | 8 | 77 | 544 | 5968 |
| [Materials](by-subsystem/Materials.md) | 8 | 98 | 697 | 8773 |
| [Memory](by-subsystem/Memory.md) | 3 | 29 | 222 | 2380 |
| [MicroCluster](by-subsystem/MicroCluster.md) | 5 | 23 | 191 | 3816 |
| [Modeling](by-subsystem/Modeling.md) | 10 | 89 | 466 | 9783 |
| [NPC](by-subsystem/NPC.md) | 25 | 118 | 701 | 6339 |
| [NativeInterop](by-subsystem/NativeInterop.md) | 4 | 4 | 13 | 120 |
| [Network](by-subsystem/Network.md) | 26 | 209 | 1998 | 26869 |
| [Networking](by-subsystem/Networking.md) | 3 | 98 | 820 | 6976 |
| [Packages](by-subsystem/Packages.md) | 2 | 18 | 111 | 856 |
| [Particles](by-subsystem/Particles.md) | 16 | 266 | 1824 | 15671 |
| [Physics](by-subsystem/Physics.md) | 92 | 717 | 6512 | 69975 |
| [Platform](by-subsystem/Platform.md) | 7 | 47 | 839 | 5699 |
| [Platforms](by-subsystem/Platforms.md) | 1 | 16 | 194 | 994 |
| [PluginSystem](by-subsystem/PluginSystem.md) | 8 | 115 | 904 | 8070 |
| [Plugins](by-subsystem/Plugins.md) | 3 | 53 | 277 | 3260 |
| [Prefabs](by-subsystem/Prefabs.md) | 1 | 7 | 44 | 563 |
| [Processing](by-subsystem/Processing.md) | 3 | 50 | 247 | 4605 |
| [Projects](by-subsystem/Projects.md) | 1 | 2 | 11 | 126 |
| [RHI](by-subsystem/RHI.md) | 13 | 214 | 1596 | 11050 |
| [Reality](by-subsystem/Reality.md) | 45 | 80 | 688 | 7967 |
| [Rendering](by-subsystem/Rendering.md) | 127 | 1169 | 9341 | 99291 |
| [Runtime](by-subsystem/Runtime.md) | 10 | 94 | 573 | 6026 |
| [Scenes](by-subsystem/Scenes.md) | 3 | 16 | 121 | 2245 |
| [Scripting](by-subsystem/Scripting.md) | 23 | 224 | 1002 | 11028 |
| [Sequencer](by-subsystem/Sequencer.md) | 6 | 93 | 764 | 6692 |
| [ShaderGraph](by-subsystem/ShaderGraph.md) | 6 | 249 | 895 | 8429 |
| [Shaders](by-subsystem/Shaders.md) | 3 | 25 | 212 | 2763 |
| [Skinning](by-subsystem/Skinning.md) | 3 | 7 | 44 | 403 |
| [Testing](by-subsystem/Testing.md) | 16 | 57 | 230 | 2618 |
| [UI](by-subsystem/UI.md) | 31 | 230 | 1753 | 14491 |
| [VFX](by-subsystem/VFX.md) | 11 | 177 | 1509 | 9471 |
| [VisualScript](by-subsystem/VisualScript.md) | 9 | 100 | 831 | 12580 |
| [Vulkan](by-subsystem/Vulkan.md) | 17 | 250 | 2150 | 20802 |
| [World](by-subsystem/World.md) | 8 | 142 | 1098 | 10793 |
| [YamaCLI](by-subsystem/YamaCLI.md) | 1 | 1 | 1 | 240 |
| [YamaCel2DSandbox](by-subsystem/YamaCel2DSandbox.md) | 4 | 4 | 4 | 537 |
| [YamaEditor](by-subsystem/YamaEditor.md) | 20 | 49 | 328 | 6056 |
| [YamaEngine(root)](by-subsystem/YamaEngine_root_.md) | 3 | 29 | 182 | 2502 |
| [YamaEngine.Tests](by-subsystem/YamaEngine.Tests.md) | 198 | 223 | 2700 | 51317 |
| [YamaRuntime](by-subsystem/YamaRuntime.md) | 1 | 1 | 1 | 69 |
| [YamaVulkanSandbox](by-subsystem/YamaVulkanSandbox.md) | 4 | 4 | 32 | 4555 |
| [ci](by-subsystem/ci.md) | 26 | 26 | 830 | 10596 |
| [tools](by-subsystem/tools.md) | 3 | 4 | 4 | 231 |

## 命名空间分布

| 命名空间 | 类型数 | 成员签名数 |
| --- | ---: | ---: |
| `(global)` | 2 | 1 |
| `PhysDiag` | 3 | 3 |
| `System.Numerics` | 2 | 5 |
| `Vortice.D3DCompiler` | 5 | 12 |
| `YamaCLI` | 1 | 1 |
| `YamaCel2DSandbox` | 4 | 4 |
| `YamaEditor` | 10 | 54 |
| `YamaEditor.Controls` | 11 | 121 |
| `YamaEditor.Dialogs` | 5 | 54 |
| `YamaEditor.Pages` | 23 | 99 |
| `YamaEngine` | 13 | 127 |
| `YamaEngine.AI` | 595 | 4034 |
| `YamaEngine.Animation` | 289 | 2190 |
| `YamaEngine.Animation.BlendSpaces` | 15 | 105 |
| `YamaEngine.Animation.ControlRig` | 23 | 127 |
| `YamaEngine.Animation.FootIK` | 10 | 56 |
| `YamaEngine.Animation.FullBodyIKSystem` | 9 | 45 |
| `YamaEngine.Animation.Montage` | 8 | 42 |
| `YamaEngine.Animation.RuntimeGraph` | 21 | 122 |
| `YamaEngine.Assets` | 169 | 1009 |
| `YamaEngine.Assets.Importers` | 126 | 705 |
| `YamaEngine.Audio` | 315 | 2477 |
| `YamaEngine.Audio.Effects` | 26 | 119 |
| `YamaEngine.Audio.MetaSounds` | 14 | 76 |
| `YamaEngine.Audio.Middleware` | 48 | 340 |
| `YamaEngine.Bricks` | 16 | 99 |
| `YamaEngine.Bricks.AI` | 200 | 3220 |
| `YamaEngine.Bricks.Animation` | 200 | 3220 |
| `YamaEngine.Bricks.Audio` | 200 | 3220 |
| `YamaEngine.Bricks.Diagnostics` | 200 | 3220 |
| `YamaEngine.Bricks.Gameplay` | 200 | 3220 |
| `YamaEngine.Bricks.Network` | 200 | 3220 |
| `YamaEngine.Bricks.Physics` | 200 | 3220 |
| `YamaEngine.Bricks.Rendering` | 200 | 3220 |
| `YamaEngine.Bricks.Transform` | 200 | 3220 |
| `YamaEngine.Bricks.UI` | 200 | 3220 |
| `YamaEngine.Bricks.Vfx` | 200 | 3220 |
| `YamaEngine.Bricks.World` | 200 | 3220 |
| `YamaEngine.Build` | 136 | 909 |
| `YamaEngine.Cel2D` | 61 | 456 |
| `YamaEngine.Character` | 49 | 359 |
| `YamaEngine.Cinematics` | 46 | 345 |
| `YamaEngine.CodeEditing` | 62 | 519 |
| `YamaEngine.Config` | 14 | 95 |
| `YamaEngine.Core` | 185 | 1373 |
| `YamaEngine.DCC` | 61 | 388 |
| `YamaEngine.DataSystem` | 66 | 595 |
| `YamaEngine.Diagnostics` | 119 | 836 |
| `YamaEngine.ECS` | 130 | 967 |
| `YamaEngine.Editor` | 102 | 933 |
| `YamaEngine.Editor.CodeOss` | 28 | 241 |
| `YamaEngine.Editor.LevelEditor` | 130 | 944 |
| `YamaEngine.Editor.Panels` | 39 | 250 |
| `YamaEngine.GameFramework` | 78 | 732 |
| `YamaEngine.Gameplay` | 333 | 2270 |
| `YamaEngine.Gameplay.Effects` | 18 | 124 |
| `YamaEngine.Gameplay.Full` | 30 | 304 |
| `YamaEngine.IO` | 8 | 46 |
| `YamaEngine.Input` | 70 | 593 |
| `YamaEngine.Input.Enhanced` | 108 | 855 |
| `YamaEngine.Jobs` | 11 | 39 |
| `YamaEngine.Localization` | 77 | 544 |
| `YamaEngine.Materials` | 93 | 685 |
| `YamaEngine.Memory` | 29 | 222 |
| `YamaEngine.MicroCluster` | 23 | 191 |
| `YamaEngine.Modeling` | 89 | 466 |
| `YamaEngine.NPC` | 38 | 196 |
| `YamaEngine.NPC.AiNpc` | 30 | 151 |
| `YamaEngine.NPC.Runtime` | 50 | 354 |
| `YamaEngine.NativeInterop` | 4 | 13 |
| `YamaEngine.Network` | 209 | 1998 |
| `YamaEngine.Networking` | 98 | 820 |
| `YamaEngine.Packages` | 18 | 111 |
| `YamaEngine.Particles` | 266 | 1824 |
| `YamaEngine.Physics` | 631 | 5761 |
| `YamaEngine.Physics.Advanced` | 20 | 145 |
| `YamaEngine.Physics.Advanced.Tests` | 1 | 11 |
| `YamaEngine.Physics.Real` | 32 | 310 |
| `YamaEngine.Physics.Real.Tests` | 1 | 7 |
| `YamaEngine.Physics.Reality` | 33 | 287 |
| `YamaEngine.Platform` | 47 | 839 |
| `YamaEngine.Platforms` | 16 | 194 |
| `YamaEngine.PluginSystem` | 115 | 904 |
| `YamaEngine.Plugins` | 53 | 277 |
| `YamaEngine.Prefabs` | 7 | 44 |
| `YamaEngine.Processing` | 50 | 247 |
| `YamaEngine.Projects` | 2 | 11 |
| `YamaEngine.RHI` | 225 | 1639 |
| `YamaEngine.RHI.Vulkan` | 82 | 977 |
| `YamaEngine.Reality` | 80 | 688 |
| `YamaEngine.Rendering` | 1153 | 9231 |
| `YamaEngine.Rendering.Water.Real` | 10 | 89 |
| `YamaEngine.Rendering.Water.Real.Tests` | 1 | 8 |
| `YamaEngine.Runtime` | 79 | 454 |
| `YamaEngine.Runtime.GeneratedCatalog` | 3 | 15 |
| `YamaEngine.Runtime.Physics` | 4 | 51 |
| `YamaEngine.Runtime.Scripting` | 8 | 53 |
| `YamaEngine.Scenes` | 16 | 121 |
| `YamaEngine.Scripting` | 206 | 855 |
| `YamaEngine.Scripting.Abi` | 18 | 147 |
| `YamaEngine.Sequencer` | 93 | 764 |
| `YamaEngine.ShaderGraph` | 249 | 895 |
| `YamaEngine.Shaders` | 25 | 212 |
| `YamaEngine.Skinning` | 7 | 44 |
| `YamaEngine.Testing` | 41 | 149 |
| `YamaEngine.Tests` | 265 | 3611 |
| `YamaEngine.UI` | 230 | 1753 |
| `YamaEngine.VFX` | 178 | 1510 |
| `YamaEngine.VisualScript` | 100 | 831 |
| `YamaEngine.Vulkan` | 168 | 1173 |
| `YamaEngine.World` | 143 | 1105 |
| `YamaGame` | 13 | 41 |
| `YamaRuntime` | 1 | 1 |
| `YamaVulkanSandbox` | 3 | 32 |
