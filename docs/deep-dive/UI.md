# 深度说明 · UI

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 31 |
| 类型声明 | 230 |
| 公开/受保护成员 | 1753 |
| 源码行数 | 14487 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 8 |
| 平均成员/类型 | 7.62 |

---

## 结构画像

本组共 230 个类型声明，类型形态分布：`class` 145、`enum` 58、`struct` 23、`interface` 4。
公开/受保护成员 1753 个，平均每个类型 7.62 个。
命名空间分布：`YamaEngine.UI` 230。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/UI/UmgWidgetSystem.cs` | 2033 | 51 | 395 |
| `YamaEngine/UI/UIRendererReal.cs` | 1692 | 13 | 113 |
| `YamaEngine/UI/WidgetControls.cs` | 1429 | 16 | 212 |
| `YamaEngine/UI/UILayoutReal.cs` | 1157 | 14 | 103 |
| `YamaEngine/UI/WidgetPanels.cs` | 927 | 16 | 80 |
| `YamaEngine/UI/WidgetSystem.cs` | 682 | 3 | 56 |
| `YamaEngine/UI/WidgetBase.cs` | 568 | 7 | 126 |
| `YamaEngine/UI/Sprite2D.cs` | 497 | 7 | 80 |
| `YamaEngine/UI/Tween.cs` | 483 | 8 | 38 |
| `YamaEngine/UI/RigidBody2D.cs` | 393 | 2 | 36 |
| `YamaEngine/UI/CanvasRenderer.cs` | 386 | 9 | 70 |
| `YamaEngine/UI/AdvancedRuntimeUI.cs` | 381 | 10 | 37 |
| `YamaEngine/UI/Node2D.cs` | 332 | 3 | 33 |
| `YamaEngine/UI/KinematicBody2D.cs` | 290 | 6 | 24 |
| `YamaEngine/UI/EcsUIBridge.cs` | 287 | 1 | 8 |
| `YamaEngine/UI/Area2D.cs` | 284 | 9 | 31 |
| `YamaEngine/UI/CPUParticles2D.cs` | 272 | 3 | 28 |
| `YamaEngine/UI/WidgetAnimation.cs` | 245 | 7 | 21 |
| `YamaEngine/UI/Navigation2D.cs` | 243 | 1 | 17 |
| `YamaEngine/UI/CanvasItemClip.cs` | 238 | 4 | 30 |
| `YamaEngine/UI/GodotResourceLoader.cs` | 238 | 7 | 27 |
| `YamaEngine/UI/CanvasLayer.cs` | 225 | 3 | 33 |
| `YamaEngine/UI/TileMapAutotile.cs` | 220 | 5 | 15 |
| `YamaEngine/UI/TileMap.cs` | 197 | 4 | 40 |
| `YamaEngine/UI/CanvasItemDraw.cs` | 172 | 3 | 16 |
| `YamaEngine/UI/ShaderMaterial.cs` | 161 | 4 | 21 |
| `YamaEngine/UI/Parallax2D.cs` | 137 | 2 | 19 |
| `YamaEngine/UI/TextBox.cs` | 121 | 3 | 22 |
| `YamaEngine/UI/ResourceSaver.cs` | 106 | 4 | 8 |
| `YamaEngine/UI/ProgressBar.cs` | 85 | 2 | 14 |
| `YamaEngine/UI/Button.cs` | 6 | 3 | 0 |

## 行数最高的十个文件

- `YamaEngine/UI/UmgWidgetSystem.cs` — 2033 行
- `YamaEngine/UI/UIRendererReal.cs` — 1692 行
- `YamaEngine/UI/WidgetControls.cs` — 1429 行
- `YamaEngine/UI/UILayoutReal.cs` — 1157 行
- `YamaEngine/UI/WidgetPanels.cs` — 927 行
- `YamaEngine/UI/WidgetSystem.cs` — 682 行
- `YamaEngine/UI/WidgetBase.cs` — 568 行
- `YamaEngine/UI/Sprite2D.cs` — 497 行
- `YamaEngine/UI/Tween.cs` — 483 行
- `YamaEngine/UI/RigidBody2D.cs` — 393 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 222 |
| `System.Numerics` | 196 |
| `System.Text` | 67 |
| `YamaEngine.RHI` | 51 |
| `YamaEngine.Input` | 26 |
| `System.Linq` | 17 |
| `System.Threading` | 7 |
| `YamaEngine.ECS` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 2 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/UI.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AdvancedUIRect` | `struct` | 5 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 7 |
| `AdvancedUILayoutSolver` | `class` | 6 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 23 |
| `UIInteractionState` | `enum` | 0 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 110 |
| `AdvancedStyleSheet` | `class` | 7 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 119 |
| `UIEventPhase` | `enum` | 0 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 205 |
| `UIEvent` | `class` | 6 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 212 |
| `UIEventTrace` | `class` | 2 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 231 |
| `AdvancedUIEventRouter` | `class` | 5 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 237 |
| `UIEasingKind` | `enum` | 0 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 313 |
| `AdvancedUIAnimationTimeline` | `class` | 6 | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 322 |
| `Shape2D` | `class` | 3 | `YamaEngine/UI/Area2D.cs` | 20 |
| `ShapeKind` | `enum` | 0 | `YamaEngine/UI/Area2D.cs` | 34 |
| `CircleShape2D` | `class` | 4 | `YamaEngine/UI/Area2D.cs` | 37 |
| `RectangleShape2D` | `class` | 5 | `YamaEngine/UI/Area2D.cs` | 49 |
| `CapsuleShape2D` | `class` | 5 | `YamaEngine/UI/Area2D.cs` | 68 |
| `AreaEventKind` | `enum` | 0 | `YamaEngine/UI/Area2D.cs` | 87 |
| `AreaEventArgs` | `class` | 2 | `YamaEngine/UI/Area2D.cs` | 90 |
| `Area2D` | `class` | 8 | `YamaEngine/UI/Area2D.cs` | 103 |
| `Area2DWorld` | `class` | 4 | `YamaEngine/UI/Area2D.cs` | 174 |
| `ButtonState` | `enum` | 0 | `YamaEngine/UI/Button.cs` | 3 |
| `ButtonStyle` | `enum` | 0 | `YamaEngine/UI/Button.cs` | 4 |
| `ClickType` | `enum` | 0 | `YamaEngine/UI/Button.cs` | 5 |
| `Particle2D` | `struct` | 6 | `YamaEngine/UI/CPUParticles2D.cs` | 23 |
| `ColorRamp` | `class` | 3 | `YamaEngine/UI/CPUParticles2D.cs` | 45 |
| `CPUParticles2D` | `class` | 19 | `YamaEngine/UI/CPUParticles2D.cs` | 90 |
| `ClipMode` | `enum` | 0 | `YamaEngine/UI/CanvasItemClip.cs` | 21 |
| `ClipRect` | `class` | 8 | `YamaEngine/UI/CanvasItemClip.cs` | 32 |
| `VisibilityRect` | `class` | 7 | `YamaEngine/UI/CanvasItemClip.cs` | 58 |
| `CanvasItemClipExtensions` | `class` | 15 | `YamaEngine/UI/CanvasItemClip.cs` | 81 |
| `DrawPrimitive` | `enum` | 0 | `YamaEngine/UI/CanvasItemDraw.cs` | 19 |
| `DrawCommand` | `class` | 10 | `YamaEngine/UI/CanvasItemDraw.cs` | 29 |
| `CanvasItemDrawExtensions` | `class` | 6 | `YamaEngine/UI/CanvasItemDraw.cs` | 66 |
| `ViewportReal` | `class` | 6 | `YamaEngine/UI/CanvasLayer.cs` | 21 |
| `CanvasLayerReal` | `class` | 17 | `YamaEngine/UI/CanvasLayer.cs` | 55 |
| `CanvasLayerStack` | `class` | 10 | `YamaEngine/UI/CanvasLayer.cs` | 159 |
| `DrawCmdType` | `enum` | 0 | `YamaEngine/UI/CanvasRenderer.cs` | 17 |
| `DrawCmd` | `class` | 5 | `YamaEngine/UI/CanvasRenderer.cs` | 32 |
| `FillRectCmd` | `class` | 5 | `YamaEngine/UI/CanvasRenderer.cs` | 42 |
| `StrokeRectCmd` | `class` | 6 | `YamaEngine/UI/CanvasRenderer.cs` | 54 |
| `DrawLineCmd` | `class` | 5 | `YamaEngine/UI/CanvasRenderer.cs` | 67 |
| `DrawTextCmd` | `class` | 8 | `YamaEngine/UI/CanvasRenderer.cs` | 79 |
| `DrawImageCmd` | `class` | 5 | `YamaEngine/UI/CanvasRenderer.cs` | 94 |
| `ClipRectCmd` | `class` | 2 | `YamaEngine/UI/CanvasRenderer.cs` | 106 |
| `CanvasRenderer` | `class` | 34 | `YamaEngine/UI/CanvasRenderer.cs` | 121 |
| `EcsUIBridge` | `class` | 8 | `YamaEngine/UI/EcsUIBridge.cs` | 25 |
| `Resource` | `class` | 5 | `YamaEngine/UI/GodotResourceLoader.cs` | 22 |
| `TextResource` | `class` | 2 | `YamaEngine/UI/GodotResourceLoader.cs` | 47 |
| `CompositeResource` | `class` | 2 | `YamaEngine/UI/GodotResourceLoader.cs` | 54 |
| `IResourceBackend` | `interface` | 0 | `YamaEngine/UI/GodotResourceLoader.cs` | 61 |
| `LoadThreadedStatus` | `enum` | 0 | `YamaEngine/UI/GodotResourceLoader.cs` | 71 |
| `CacheMode` | `enum` | 0 | `YamaEngine/UI/GodotResourceLoader.cs` | 80 |
| `GodotResourceLoader` | `class` | 18 | `YamaEngine/UI/GodotResourceLoader.cs` | 90 |
| `CollisionNormal` | `enum` | 0 | `YamaEngine/UI/KinematicBody2D.cs` | 22 |
| `SlideCollision` | `class` | 3 | `YamaEngine/UI/KinematicBody2D.cs` | 31 |
| `PhysicsBody2D` | `class` | 3 | `YamaEngine/UI/KinematicBody2D.cs` | 44 |
| `StaticBody2D` | `class` | 1 | `YamaEngine/UI/KinematicBody2D.cs` | 56 |
| `KinematicBody2D` | `class` | 12 | `YamaEngine/UI/KinematicBody2D.cs` | 64 |
| `PhysicsWorld` | `class` | 5 | `YamaEngine/UI/KinematicBody2D.cs` | 209 |
| `Navigation2D` | `class` | 17 | `YamaEngine/UI/Navigation2D.cs` | 21 |
| `CanvasItem2D` | `class` | 16 | `YamaEngine/UI/Node2D.cs` | 20 |
| `Node2D` | `class` | 11 | `YamaEngine/UI/Node2D.cs` | 142 |
| `SceneTree2D` | `class` | 6 | `YamaEngine/UI/Node2D.cs` | 245 |
| `ParallaxLayer` | `class` | 4 | `YamaEngine/UI/Parallax2D.cs` | 25 |
| `ParallaxBackground` | `class` | 15 | `YamaEngine/UI/Parallax2D.cs` | 74 |
| `Toggle` | `class` | 6 | `YamaEngine/UI/ProgressBar.cs` | 4 |
| `Dropdown` | `class` | 8 | `YamaEngine/UI/ProgressBar.cs` | 27 |
| `IResourceStorageBackend` | `interface` | 0 | `YamaEngine/UI/ResourceSaver.cs` | 18 |
| `IResourceSerializer` | `interface` | 0 | `YamaEngine/UI/ResourceSaver.cs` | 25 |
| `TextResourceSerializer` | `class` | 4 | `YamaEngine/UI/ResourceSaver.cs` | 38 |
| `ResourceSaver` | `class` | 4 | `YamaEngine/UI/ResourceSaver.cs` | 67 |
| `RigidBody2D` | `class` | 27 | `YamaEngine/UI/RigidBody2D.cs` | 25 |
| `RigidBodyWorld` | `class` | 9 | `YamaEngine/UI/RigidBody2D.cs` | 226 |
| `ShaderMode` | `enum` | 0 | `YamaEngine/UI/ShaderMaterial.cs` | 21 |
| `ShaderUniformType` | `enum` | 0 | `YamaEngine/UI/ShaderMaterial.cs` | 30 |
| `Shader` | `class` | 7 | `YamaEngine/UI/ShaderMaterial.cs` | 42 |
| `ShaderMaterial` | `class` | 14 | `YamaEngine/UI/ShaderMaterial.cs` | 77 |
| `Sprite2D` | `class` | 9 | `YamaEngine/UI/Sprite2D.cs` | 21 |
| `Rect2` | `struct` | 9 | `YamaEngine/UI/Sprite2D.cs` | 52 |
| `SpriteFrame` | `class` | 4 | `YamaEngine/UI/Sprite2D.cs` | 80 |
| `SpriteFrames` | `class` | 19 | `YamaEngine/UI/Sprite2D.cs` | 99 |
| `SpriteAnimState` | `enum` | 0 | `YamaEngine/UI/Sprite2D.cs` | 220 |
| `AnimatedSprite2D` | `class` | 13 | `YamaEngine/UI/Sprite2D.cs` | 225 |
| `Camera2D` | `class` | 26 | `YamaEngine/UI/Sprite2D.cs` | 343 |
| `Modifier` | `enum` | 0 | `YamaEngine/UI/TextBox.cs` | 5 |
| `YamaClipboard` | `class` | 3 | `YamaEngine/UI/TextBox.cs` | 15 |
| `TextBox` | `class` | 19 | `YamaEngine/UI/TextBox.cs` | 27 |
| `Tile` | `class` | 7 | `YamaEngine/UI/TileMap.cs` | 22 |
| `TileSet` | `class` | 6 | `YamaEngine/UI/TileMap.cs` | 44 |
| `TileMap` | `class` | 16 | `YamaEngine/UI/TileMap.cs` | 70 |
| `Vector2I` | `struct` | 11 | `YamaEngine/UI/TileMap.cs` | 179 |
| `TileNeighbor` | `enum` | 0 | `YamaEngine/UI/TileMapAutotile.cs` | 21 |
| `TileNeighborDir` | `class` | 1 | `YamaEngine/UI/TileMapAutotile.cs` | 35 |
| `AutoTileCandidate` | `class` | 4 | `YamaEngine/UI/TileMapAutotile.cs` | 55 |
| `AutoTileRules` | `class` | 4 | `YamaEngine/UI/TileMapAutotile.cs` | 75 |
| `TileMapAutotileExtensions` | `class` | 6 | `YamaEngine/UI/TileMapAutotile.cs` | 127 |
| `TweenTransition` | `enum` | 0 | `YamaEngine/UI/Tween.cs` | 20 |
| `TweenEase` | `enum` | 0 | `YamaEngine/UI/Tween.cs` | 29 |
| `TweenProperty` | `enum` | 0 | `YamaEngine/UI/Tween.cs` | 37 |
| `TweenStepKind` | `enum` | 0 | `YamaEngine/UI/Tween.cs` | 48 |
| `TweenStep` | `class` | 12 | `YamaEngine/UI/Tween.cs` | 56 |
| `Tween` | `class` | 23 | `YamaEngine/UI/Tween.cs` | 98 |
| `TweenState` | `enum` | 0 | `YamaEngine/UI/Tween.cs` | 451 |
| `TweenFactory` | `class` | 3 | `YamaEngine/UI/Tween.cs` | 456 |
| `UICanvasRenderMode` | `enum` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 27 |
| `UIChildAlignment` | `enum` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 38 |
| `UIGridConstraint` | `enum` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 46 |
| `UIFitMode` | `enum` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 54 |
| `UIRect` | `struct` | 12 | `YamaEngine/UI/UILayoutReal.cs` | 62 |
| `RectTransform` | `class` | 27 | `YamaEngine/UI/UILayoutReal.cs` | 119 |
| `UILayoutEngine` | `class` | 15 | `YamaEngine/UI/UILayoutReal.cs` | 412 |
| `CanvasScalerMode` | `enum` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 542 |
| `ILayoutGroup` | `interface` | 0 | `YamaEngine/UI/UILayoutReal.cs` | 549 |
| `VerticalLayoutGroup` | `class` | 12 | `YamaEngine/UI/UILayoutReal.cs` | 572 |
| `HorizontalLayoutGroup` | `class` | 12 | `YamaEngine/UI/UILayoutReal.cs` | 725 |
| `GridLayoutGroup` | `class` | 10 | `YamaEngine/UI/UILayoutReal.cs` | 847 |
| `ContentSizeFitter` | `class` | 6 | `YamaEngine/UI/UILayoutReal.cs` | 971 |
| `LayoutUtility` | `class` | 9 | `YamaEngine/UI/UILayoutReal.cs` | 1044 |
| `UIVertex` | `struct` | 6 | `YamaEngine/UI/UIRendererReal.cs` | 29 |
| `UISimpleVertex` | `struct` | 4 | `YamaEngine/UI/UIRendererReal.cs` | 54 |
| `UITextAlignment` | `enum` | 0 | `YamaEngine/UI/UIRendererReal.cs` | 69 |
| `UITextWrapMode` | `enum` | 0 | `YamaEngine/UI/UIRendererReal.cs` | 72 |
| `DPIScale` | `class` | 12 | `YamaEngine/UI/UIRendererReal.cs` | 82 |
| `UIVertexGenerator` | `class` | 9 | `YamaEngine/UI/UIRendererReal.cs` | 127 |
| `FontGlyph` | `class` | 10 | `YamaEngine/UI/UIRendererReal.cs` | 598 |
| `FontAtlas` | `class` | 16 | `YamaEngine/UI/UIRendererReal.cs` | 632 |
| `GlyphRenderer` | `class` | 5 | `YamaEngine/UI/UIRendererReal.cs` | 1040 |
| `UIBatch` | `class` | 13 | `YamaEngine/UI/UIRendererReal.cs` | 1297 |
| `UIBatchManager` | `class` | 6 | `YamaEngine/UI/UIRendererReal.cs` | 1365 |
| `UIClipRect` | `struct` | 5 | `YamaEngine/UI/UIRendererReal.cs` | 1424 |
| `UIRendererReal` | `class` | 27 | `YamaEngine/UI/UIRendererReal.cs` | 1464 |
| `Color` | `struct` | 15 | `YamaEngine/UI/UmgWidgetSystem.cs` | 36 |
| `BrushType` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 64 |
| `SlateBrush` | `class` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 70 |
| `SlateFontInfo` | `class` | 7 | `YamaEngine/UI/UmgWidgetSystem.cs` | 97 |
| `SlateBorderStyle` | `class` | 4 | `YamaEngine/UI/UmgWidgetSystem.cs` | 112 |
| `SlateStyle` | `class` | 15 | `YamaEngine/UI/UmgWidgetSystem.cs` | 123 |
| `Anchors` | `struct` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 161 |
| `Margins` | `struct` | 5 | `YamaEngine/UI/UmgWidgetSystem.cs` | 186 |
| `Alignment` | `struct` | 6 | `YamaEngine/UI/UmgWidgetSystem.cs` | 196 |
| `LayoutGeometry` | `struct` | 4 | `YamaEngine/UI/UmgWidgetSystem.cs` | 211 |
| `HAlign` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 220 |
| `VAlign` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 221 |
| `WidgetEventArgs` | `struct` | 8 | `YamaEngine/UI/UmgWidgetSystem.cs` | 228 |
| `EventRouting` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 243 |
| `WidgetEventSystem` | `class` | 11 | `YamaEngine/UI/UmgWidgetSystem.cs` | 248 |
| `WidgetFlags` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 403 |
| `Widget` | `class` | 38 | `YamaEngine/UI/UmgWidgetSystem.cs` | 418 |
| `LeafWidget` | `class` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 538 |
| `PanelWidget` | `class` | 9 | `YamaEngine/UI/UmgWidgetSystem.cs` | 543 |
| `WidgetSlot` | `class` | 5 | `YamaEngine/UI/UmgWidgetSystem.cs` | 618 |
| `TextWidget` | `class` | 11 | `YamaEngine/UI/UmgWidgetSystem.cs` | 632 |
| `ImageWidget` | `class` | 5 | `YamaEngine/UI/UmgWidgetSystem.cs` | 664 |
| `SpacerWidget` | `class` | 4 | `YamaEngine/UI/UmgWidgetSystem.cs` | 684 |
| `ProgressBarWidget` | `class` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 693 |
| `CheckBoxWidget` | `class` | 11 | `YamaEngine/UI/UmgWidgetSystem.cs` | 734 |
| `SliderWidget` | `class` | 15 | `YamaEngine/UI/UmgWidgetSystem.cs` | 775 |
| `Orientation` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 839 |
| `InputFieldWidget` | `class` | 18 | `YamaEngine/UI/UmgWidgetSystem.cs` | 842 |
| `ComboBoxWidget` | `class` | 12 | `YamaEngine/UI/UmgWidgetSystem.cs` | 913 |
| `ButtonWidget` | `class` | 20 | `YamaEngine/UI/UmgWidgetSystem.cs` | 980 |
| `CanvasPanelWidget` | `class` | 2 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1032 |
| `VerticalBoxWidget` | `class` | 3 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1049 |
| `HorizontalBoxWidget` | `class` | 3 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1071 |
| `BorderWidget` | `class` | 7 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1093 |
| `ScrollBoxWidget` | `class` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1119 |
| `BindingMode` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1179 |
| `Binding` | `class` | 7 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1185 |
| `BindingManager` | `class` | 5 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1262 |
| `AnimationTrackType` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1285 |
| `AnimationTrack` | `struct` | 6 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1288 |
| `WidgetAnimation` | `class` | 12 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1301 |
| `SDFFontAtlas` | `class` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1391 |
| `GlyphInfo` | `struct` | 5 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1426 |
| `RichTextSegment` | `struct` | 6 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1436 |
| `RichTextParser` | `class` | 1 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1447 |
| `DrawElementType` | `enum` | 0 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1507 |
| `DrawElement` | `struct` | 10 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1510 |
| `UmgPaintContext` | `class` | 12 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1528 |
| `UmgRenderer` | `class` | 12 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1570 |
| `DPIScaler` | `class` | 8 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1877 |
| `UmgRoot` | `class` | 23 | `YamaEngine/UI/UmgWidgetSystem.cs` | 1915 |
| `EasingType` | `enum` | 0 | `YamaEngine/UI/WidgetAnimation.cs` | 24 |
| `WidgetEasing` | `class` | 1 | `YamaEngine/UI/WidgetAnimation.cs` | 51 |
| `WidgetTrackType` | `enum` | 0 | `YamaEngine/UI/WidgetAnimation.cs` | 98 |
| `WidgetKeyframe` | `struct` | 4 | `YamaEngine/UI/WidgetAnimation.cs` | 108 |
| `WidgetAnimationTrack` | `class` | 5 | `YamaEngine/UI/WidgetAnimation.cs` | 123 |
| `WidgetAnimationPlaybackState` | `enum` | 0 | `YamaEngine/UI/WidgetAnimation.cs` | 171 |
| `WidgetAnimationPlayer` | `class` | 11 | `YamaEngine/UI/WidgetAnimation.cs` | 179 |
| `ClippingMode` | `enum` | 0 | `YamaEngine/UI/WidgetBase.cs` | 13 |
| `SizePolicy` | `enum` | 0 | `YamaEngine/UI/WidgetBase.cs` | 21 |
| `EVisibility` | `enum` | 0 | `YamaEngine/UI/WidgetBase.cs` | 30 |
| `PaintContext` | `class` | 9 | `YamaEngine/UI/WidgetBase.cs` | 46 |
| `WidgetBase` | `class` | 103 | `YamaEngine/UI/WidgetBase.cs` | 104 |
| `Rectangle` | `struct` | 14 | `YamaEngine/UI/WidgetBase.cs` | 518 |
| `MouseButton` | `enum` | 0 | `YamaEngine/UI/WidgetBase.cs` | 560 |
| `TextBlock` | `class` | 24 | `YamaEngine/UI/WidgetControls.cs` | 18 |
| `ImageStretch` | `enum` | 0 | `YamaEngine/UI/WidgetControls.cs` | 115 |
| `Image` | `class` | 10 | `YamaEngine/UI/WidgetControls.cs` | 129 |
| `ClickMethod` | `enum` | 0 | `YamaEngine/UI/WidgetControls.cs` | 190 |
| `Button` | `class` | 35 | `YamaEngine/UI/WidgetControls.cs` | 203 |
| `TextBlockButton` | `class` | 14 | `YamaEngine/UI/WidgetControls.cs` | 389 |
| `ImageButton` | `class` | 16 | `YamaEngine/UI/WidgetControls.cs` | 465 |
| `TextCommitType` | `enum` | 0 | `YamaEngine/UI/WidgetControls.cs` | 537 |
| `EditableTextBox` | `class` | 30 | `YamaEngine/UI/WidgetControls.cs` | 549 |
| `Slider` | `class` | 18 | `YamaEngine/UI/WidgetControls.cs` | 845 |
| `ProgressBar` | `class` | 15 | `YamaEngine/UI/WidgetControls.cs` | 969 |
| `CheckBoxState` | `enum` | 0 | `YamaEngine/UI/WidgetControls.cs` | 1074 |
| `CheckBox` | `class` | 16 | `YamaEngine/UI/WidgetControls.cs` | 1085 |
| `ComboBox` | `class` | 18 | `YamaEngine/UI/WidgetControls.cs` | 1197 |
| `Border` | `class` | 8 | `YamaEngine/UI/WidgetControls.cs` | 1326 |
| `UserWidget` | `class` | 8 | `YamaEngine/UI/WidgetControls.cs` | 1390 |
| `CanvasPanel` | `class` | 0 | `YamaEngine/UI/WidgetPanels.cs` | 16 |
| `SpaceMode` | `enum` | 5 | `YamaEngine/UI/WidgetPanels.cs` | 18 |
| `HorizontalBox` | `class` | 1 | `YamaEngine/UI/WidgetPanels.cs` | 105 |
| `ChildAlignment` | `enum` | 1 | `YamaEngine/UI/WidgetPanels.cs` | 109 |
| `DistributionMode` | `enum` | 5 | `YamaEngine/UI/WidgetPanels.cs` | 112 |
| `VerticalBox` | `class` | 1 | `YamaEngine/UI/WidgetPanels.cs` | 204 |
| `ChildAlignment` | `enum` | 5 | `YamaEngine/UI/WidgetPanels.cs` | 208 |
| `Overlay` | `class` | 3 | `YamaEngine/UI/WidgetPanels.cs` | 278 |
| `GridPanel` | `class` | 0 | `YamaEngine/UI/WidgetPanels.cs` | 338 |
| `RowDefinition` | `struct` | 0 | `YamaEngine/UI/WidgetPanels.cs` | 341 |
| `UnitType` | `enum` | 6 | `YamaEngine/UI/WidgetPanels.cs` | 343 |
| `ColumnDefinition` | `struct` | 0 | `YamaEngine/UI/WidgetPanels.cs` | 359 |
| `UnitType` | `enum` | 15 | `YamaEngine/UI/WidgetPanels.cs` | 361 |
| `ScrollBox` | `class` | 0 | `YamaEngine/UI/WidgetPanels.cs` | 540 |
| `ScrollDirection` | `enum` | 28 | `YamaEngine/UI/WidgetPanels.cs` | 542 |
| `SizeBox` | `class` | 10 | `YamaEngine/UI/WidgetPanels.cs` | 865 |
| `HitTestResult` | `struct` | 6 | `YamaEngine/UI/WidgetSystem.cs` | 15 |
| `WidgetTree` | `class` | 11 | `YamaEngine/UI/WidgetSystem.cs` | 43 |
| `WidgetSystem` | `class` | 39 | `YamaEngine/UI/WidgetSystem.cs` | 166 |
