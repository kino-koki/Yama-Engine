# 签名倒排索引 · `YamaEngine.UI`

> 1753 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1753 |
| 不同成员名 | 1051 |
| 涉及类型 | 167 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `UIVertex` | `byte FontChannel; // 0=R, 1=G, 2=B, 3=A（SDF字体通道）` | `YamaEngine/UI/UIRendererReal.cs` | 34 |
| `0` | `WidgetSlot` | `float SizeRule; // 0=自动, 1=填充` | `YamaEngine/UI/UmgWidgetSystem.cs` | 624 |
| `A` | `Color` | `float R, G, B, A` | `YamaEngine/UI/UmgWidgetSystem.cs` | 38 |
| `A` | `DrawCommand` | `Vector2 A` | `YamaEngine/UI/CanvasItemDraw.cs` | 35 |
| `AbsolutePosition` | `LayoutGeometry` | `Vector2 AbsolutePosition` | `YamaEngine/UI/UmgWidgetSystem.cs` | 213 |
| `AbsoluteToLocal` | `WidgetBase` | `Vector2 AbsoluteToLocal(Vector2 absolutePoint)` | `YamaEngine/UI/WidgetBase.cs` | 390 |
| `AbsoluteTransform` | `WidgetBase` | `Matrix4x4 AbsoluteTransform` | `YamaEngine/UI/WidgetBase.cs` | 174 |
| `Action` | `TweenStep` | `Action? Action` | `YamaEngine/UI/Tween.cs` | 92 |
| `ActiveCount` | `TweenFactory` | `int ActiveCount` | `YamaEngine/UI/Tween.cs` | 481 |
| `Add` | `BindingManager` | `void Add(Binding b)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1265 |
| `AddAnimation` | `SpriteFrames` | `SpriteFrames AddAnimation(string name, float fps = 10f, bool loop = true)` | `YamaEngine/UI/Sprite2D.cs` | 117 |
| `AddArea` | `Area2DWorld` | `void AddArea(Area2D area)` | `YamaEngine/UI/Area2D.cs` | 182 |
| `AddBody` | `PhysicsWorld` | `void AddBody(PhysicsBody2D body)` | `YamaEngine/UI/KinematicBody2D.cs` | 220 |
| `AddBody` | `RigidBodyWorld` | `void AddBody(RigidBody2D body)` | `YamaEngine/UI/RigidBody2D.cs` | 243 |
| `AddCandidate` | `AutoTileRules` | `void AddCandidate(int tileId, TileNeighbor templateMask)` | `YamaEngine/UI/TileMapAutotile.cs` | 83 |
| `AddChild` | `CanvasItem2D` | `void AddChild(CanvasItem2D child)` | `YamaEngine/UI/Node2D.cs` | 66 |
| `AddChild` | `CanvasLayerReal` | `void AddChild(RectTransform child)` | `YamaEngine/UI/CanvasLayer.cs` | 101 |
| `AddChild` | `PanelWidget` | `virtual Widget AddChild(Widget child, WidgetSlot? slot = null)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 551 |
| `AddChild` | `RectTransform` | `void AddChild(RectTransform child)` | `YamaEngine/UI/UILayoutReal.cs` | 317 |
| `AddChild` | `UnitType` | `void AddChild(WidgetBase child, int row, int col)` | `YamaEngine/UI/WidgetPanels.cs` | 390 |
| `AddChild` | `WidgetBase` | `virtual void AddChild(WidgetBase child)` | `YamaEngine/UI/WidgetBase.cs` | 268 |
| `AddFloatTrack` | `AdvancedUIAnimationTimeline` | `AdvancedUIAnimationTimeline AddFloatTrack(string property, double time, float value, UIEasingKind easing = UIEasingKind.Linear)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 339 |
| `AddFrame` | `SpriteFrames` | `SpriteFrames AddFrame(string name, Rect2 region, float duration = 0.1f)` | `YamaEngine/UI/Sprite2D.cs` | 124 |
| `AddGlyph` | `SDFFontAtlas` | `void AddGlyph(char c, Vector2 uvMin, Vector2 uvMax, Vector2 offset, Vector2 size, float advance)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1403 |
| `AddKeyframe` | `WidgetAnimationTrack` | `void AddKeyframe(float time, Vector4 value, EasingType easing = EasingType.Linear)` | `YamaEngine/UI/WidgetAnimation.cs` | 157 |
| `AddLayer` | `CanvasLayerStack` | `void AddLayer(CanvasLayerReal layer)` | `YamaEngine/UI/CanvasLayer.cs` | 173 |
| `AddLayer` | `ParallaxBackground` | `void AddLayer(ParallaxLayer layer)` | `YamaEngine/UI/Parallax2D.cs` | 109 |
| `AddLayer` | `TileMap` | `int AddLayer()` | `YamaEngine/UI/TileMap.cs` | 90 |
| `AddRoot` | `SceneTree2D` | `void AddRoot(Node2D node)` | `YamaEngine/UI/Node2D.cs` | 259 |
| `AddRoot` | `WidgetTree` | `void AddRoot(WidgetBase widget)` | `YamaEngine/UI/WidgetSystem.cs` | 53 |
| `AddRule` | `AdvancedStyleSheet` | `AdvancedStyleSheet AddRule(string selector, Dictionary<string, string> declarations)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 138 |
| `AddStatic` | `RigidBodyWorld` | `void AddStatic(PhysicsBody2D body)` | `YamaEngine/UI/RigidBody2D.cs` | 250 |
| `AddStop` | `ColorRamp` | `void AddStop(float t, Vector4 color)` | `YamaEngine/UI/CPUParticles2D.cs` | 50 |
| `AddTile` | `TileSet` | `void AddTile(Tile tile)` | `YamaEngine/UI/TileMap.cs` | 55 |
| `AddToViewport` | `UmgRoot` | `Widget AddToViewport(Widget widget)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1959 |
| `AddToViewport` | `WidgetSystem` | `WidgetBase AddToViewport(WidgetBase widget)` | `YamaEngine/UI/WidgetSystem.cs` | 255 |
| `AddTrack` | `WidgetAnimation` | `WidgetAnimation AddTrack(AnimationTrackType type, float from, float to, float start, float dur, EasingType ease = EasingType.EaseInOut)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1311 |
| `Advance` | `FontGlyph` | `float Advance` | `YamaEngine/UI/UIRendererReal.cs` | 607 |
| `Advance` | `GlyphInfo` | `float Advance` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1432 |
| `AdvancedUIAnimationTimeline` | `AdvancedUIAnimationTimeline` | `AdvancedUIAnimationTimeline(bool loop = false)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 334 |
| `AdvancedUIRect` | `AdvancedUIRect` | `AdvancedUIRect(float x, float y, float width, float height)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 14 |
| `Alignment` | `Alignment` | `Alignment(float h, float v)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 200 |
| `Alignment` | `ChildAlignment` | `new ChildAlignment Alignment` | `YamaEngine/UI/WidgetPanels.cs` | 110 |
| `Alignment` | `ChildAlignment` | `new ChildAlignment Alignment` | `YamaEngine/UI/WidgetPanels.cs` | 209 |
| `Alignment` | `Widget` | `Alignment Alignment = Alignment.TopLeft` | `YamaEngine/UI/UmgWidgetSystem.cs` | 429 |
| `Alignment` | `WidgetBase` | `Alignment Alignment` | `YamaEngine/UI/WidgetBase.cs` | 157 |
| `Alive` | `Particle2D` | `bool Alive` | `YamaEngine/UI/CPUParticles2D.cs` | 41 |
| `AliveCount` | `CPUParticles2D` | `int AliveCount` | `YamaEngine/UI/CPUParticles2D.cs` | 127 |
| `AllowedChars` | `TextBox` | `string AllowedChars = ""` | `YamaEngine/UI/TextBox.cs` | 34 |
| `Amount` | `CPUParticles2D` | `int Amount` | `YamaEngine/UI/CPUParticles2D.cs` | 96 |
| `AnchorMax` | `WidgetBase` | `Vector2 AnchorMax` | `YamaEngine/UI/WidgetBase.cs` | 148 |
| `AnchorMin` | `WidgetBase` | `Vector2 AnchorMin` | `YamaEngine/UI/WidgetBase.cs` | 147 |
| `AnchoredPosition` | `RectTransform` | `Vector2 AnchoredPosition` | `YamaEngine/UI/UILayoutReal.cs` | 170 |
| `Anchors` | `Anchors` | `Anchors(float min, float max)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 166 |
| `Anchors` | `Anchors` | `Anchors(float minX, float minY, float maxX, float maxY)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 167 |
| `Anchors` | `Anchors` | `Anchors(Vector2 min, Vector2 max)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 168 |
| `Anchors` | `Widget` | `Anchors Anchors = Anchors.TopLeft` | `YamaEngine/UI/UmgWidgetSystem.cs` | 425 |
| `AngularVelocity` | `RigidBody2D` | `float AngularVelocity` | `YamaEngine/UI/RigidBody2D.cs` | 57 |
| `AngularVelocitySleepThreshold` | `RigidBody2D` | `float AngularVelocitySleepThreshold` | `YamaEngine/UI/RigidBody2D.cs` | 63 |
| `AnimSpeed` | `ProgressBar` | `float AnimSpeed` | `YamaEngine/UI/WidgetControls.cs` | 989 |
| `AnimatedSprite2D` | `AnimatedSprite2D` | `AnimatedSprite2D(SpriteFrames frames, string name = "AnimatedSprite2D") : base(name)` | `YamaEngine/UI/Sprite2D.cs` | 263 |
| `Animation` | `AnimatedSprite2D` | `string Animation` | `YamaEngine/UI/Sprite2D.cs` | 235 |
| `AnimationCount` | `SpriteFrames` | `int AnimationCount` | `YamaEngine/UI/Sprite2D.cs` | 111 |
| `ApplyAngularImpulse` | `RigidBody2D` | `void ApplyAngularImpulse(float angularImpulse)` | `YamaEngine/UI/RigidBody2D.cs` | 138 |
| `ApplyCentralImpulse` | `RigidBody2D` | `void ApplyCentralImpulse(Vector2 impulse)` | `YamaEngine/UI/RigidBody2D.cs` | 115 |
| `ApplyForce` | `RigidBody2D` | `void ApplyForce(Vector2 force, float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 156 |
| `ApplyImpulse` | `RigidBody2D` | `void ApplyImpulse(Vector2 impulse)` | `YamaEngine/UI/RigidBody2D.cs` | 107 |
| `ApplyImpulseAtOffset` | `RigidBody2D` | `void ApplyImpulseAtOffset(Vector2 impulse, Vector2 offset)` | `YamaEngine/UI/RigidBody2D.cs` | 121 |
| `ApplyTorque` | `RigidBody2D` | `void ApplyTorque(float torque, float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 129 |
| `Area2D` | `Area2D` | `Area2D(string name = "Area2D") : base(name)` | `YamaEngine/UI/Area2D.cs` | 126 |
| `AreaCount` | `Area2DWorld` | `int AreaCount` | `YamaEngine/UI/Area2D.cs` | 179 |
| `AreaEntered` | `Area2D` | `event Action<AreaEventArgs>? AreaEntered` | `YamaEngine/UI/Area2D.cs` | 121 |
| `AreaExited` | `Area2D` | `event Action<AreaEventArgs>? AreaExited` | `YamaEngine/UI/Area2D.cs` | 124 |
| `Arrange` | `Widget` | `virtual void Arrange(Vector2 slotPosition, Vector2 slotSize, float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 481 |
| `Arrange` | `WidgetBase` | `virtual void Arrange(Rectangle finalRect)` | `YamaEngine/UI/WidgetBase.cs` | 352 |
| `ArrangeChildren` | `Border` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetControls.cs` | 1339 |
| `ArrangeChildren` | `BorderWidget` | `override void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1101 |
| `ArrangeChildren` | `CanvasPanelWidget` | `override void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1034 |
| `ArrangeChildren` | `ChildAlignment` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 237 |
| `ArrangeChildren` | `DistributionMode` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 141 |
| `ArrangeChildren` | `HorizontalBoxWidget` | `override void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1074 |
| `ArrangeChildren` | `ImageButton` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetControls.cs` | 525 |
| `ArrangeChildren` | `Overlay` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 285 |
| `ArrangeChildren` | `PanelWidget` | `virtual void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 593 |
| `ArrangeChildren` | `ScrollBoxWidget` | `override void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1140 |
| `ArrangeChildren` | `ScrollDirection` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 624 |
| `ArrangeChildren` | `SizeBox` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 897 |
| `ArrangeChildren` | `SpaceMode` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 27 |
| `ArrangeChildren` | `TextBlockButton` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetControls.cs` | 451 |
| `ArrangeChildren` | `UnitType` | `override void ArrangeChildren()` | `YamaEngine/UI/WidgetPanels.cs` | 402 |
| `ArrangeChildren` | `VerticalBoxWidget` | `override void ArrangeChildren(float scale)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1052 |
| `ArrangeChildren` | `WidgetBase` | `virtual void ArrangeChildren()` | `YamaEngine/UI/WidgetBase.cs` | 397 |
| `AtlasBitmap` | `FontAtlas` | `byte[]? AtlasBitmap` | `YamaEngine/UI/UIRendererReal.cs` | 657 |
| `AtlasHeight` | `FontAtlas` | `int AtlasHeight = 512` | `YamaEngine/UI/UIRendererReal.cs` | 636 |
| `AtlasHeight` | `SDFFontAtlas` | `int AtlasHeight = 1024` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1397 |
| `AtlasTextureName` | `SDFFontAtlas` | `string AtlasTextureName = "Font_Atlas"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1395 |
| `AtlasWidth` | `FontAtlas` | `int AtlasWidth = 512` | `YamaEngine/UI/UIRendererReal.cs` | 635 |
| `AtlasWidth` | `SDFFontAtlas` | `int AtlasWidth = 1024` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1396 |
| `Auto` | `UnitType` | `static RowDefinition Auto()` | `YamaEngine/UI/WidgetPanels.cs` | 355 |
| `Auto` | `UnitType` | `static ColumnDefinition Auto()` | `YamaEngine/UI/WidgetPanels.cs` | 373 |
| `AutoFillLayer` | `TileMapAutotileExtensions` | `static int AutoFillLayer(` | `YamaEngine/UI/TileMapAutotile.cs` | 167 |
| `AutoPlay` | `WidgetAnimation` | `bool AutoPlay` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1306 |
| `AutoScrollToBottom` | `ScrollBoxWidget` | `bool AutoScrollToBottom` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1126 |
| `AutoScrollToBottom` | `ScrollDirection` | `bool AutoScrollToBottom` | `YamaEngine/UI/WidgetPanels.cs` | 570 |
| `AutoTileCandidate` | `AutoTileCandidate` | `AutoTileCandidate()` | `YamaEngine/UI/TileMapAutotile.cs` | 63 |
| `AutoTileCandidate` | `AutoTileCandidate` | `AutoTileCandidate(int tileId, TileNeighbor templateMask)` | `YamaEngine/UI/TileMapAutotile.cs` | 64 |
| `AutoWrap` | `TextBlock` | `bool AutoWrap` | `YamaEngine/UI/WidgetControls.cs` | 32 |
| `B` | `DrawCommand` | `Vector2 B` | `YamaEngine/UI/CanvasItemDraw.cs` | 38 |
| `BackgroundColor` | `Border` | `Color BackgroundColor` | `YamaEngine/UI/WidgetControls.cs` | 1328 |
| `BackgroundColor` | `ComboBox` | `Color BackgroundColor` | `YamaEngine/UI/WidgetControls.cs` | 1203 |
| `BackgroundColor` | `EditableTextBox` | `Color BackgroundColor` | `YamaEngine/UI/WidgetControls.cs` | 577 |
| `BackgroundColor` | `ProgressBar` | `Color BackgroundColor` | `YamaEngine/UI/WidgetControls.cs` | 976 |
| `BackgroundTexture` | `Border` | `string BackgroundTexture` | `YamaEngine/UI/WidgetControls.cs` | 1329 |
| `BarColor` | `ProgressBarWidget` | `Color BarColor = Color.Blue` | `YamaEngine/UI/UmgWidgetSystem.cs` | 696 |
| `BarColor` | `SliderWidget` | `Color BarColor = Color.Blue` | `YamaEngine/UI/UmgWidgetSystem.cs` | 782 |
| `BaseDPI` | `DPIScale` | `const float BaseDPI = 96f` | `YamaEngine/UI/UIRendererReal.cs` | 88 |
| `BaseDPI` | `DPIScaler` | `const float BaseDPI = 96f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1880 |
| `BaseSize` | `SDFFontAtlas` | `float BaseSize = 32f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1398 |
| `Baseline` | `FontAtlas` | `float Baseline = 12f` | `YamaEngine/UI/UIRendererReal.cs` | 645 |
| `Batches` | `UIBatchManager` | `List<UIBatch> Batches` | `YamaEngine/UI/UIRendererReal.cs` | 1371 |
| `Batches` | `UIRendererReal` | `IReadOnlyList<UIBatch> Batches` | `YamaEngine/UI/UIRendererReal.cs` | 1501 |
| `BearingX` | `FontGlyph` | `float BearingX` | `YamaEngine/UI/UIRendererReal.cs` | 617 |
| `BearingY` | `FontGlyph` | `float BearingY` | `YamaEngine/UI/UIRendererReal.cs` | 620 |
| `BeginDrag` | `WidgetEventSystem` | `void BeginDrag(Widget widget, Vector2 start)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 373 |
| `BeginDraw` | `UIRendererReal` | `void BeginDraw()` | `YamaEngine/UI/UIRendererReal.cs` | 1524 |
| `BeginFrame` | `CanvasRenderer` | `void BeginFrame()` | `YamaEngine/UI/CanvasRenderer.cs` | 155 |
| `BeginFrame` | `UIBatchManager` | `void BeginFrame()` | `YamaEngine/UI/UIRendererReal.cs` | 1374 |
| `BeginPlay` | `WidgetBase` | `void BeginPlay()` | `YamaEngine/UI/WidgetBase.cs` | 238 |
| `Bindings` | `UmgRoot` | `BindingManager Bindings` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1930 |
| `Bitmap` | `FontGlyph` | `byte[]? Bitmap` | `YamaEngine/UI/UIRendererReal.cs` | 610 |
| `BitmapHeight` | `FontGlyph` | `int BitmapHeight` | `YamaEngine/UI/UIRendererReal.cs` | 614 |
| `BitmapWidth` | `FontGlyph` | `int BitmapWidth` | `YamaEngine/UI/UIRendererReal.cs` | 613 |
| `BlendMode` | `UIBatch` | `int BlendMode` | `YamaEngine/UI/UIRendererReal.cs` | 1309 |
| `BodyCount` | `PhysicsWorld` | `int BodyCount` | `YamaEngine/UI/KinematicBody2D.cs` | 217 |
| `BodyCount` | `RigidBodyWorld` | `int BodyCount` | `YamaEngine/UI/RigidBody2D.cs` | 238 |
| `Bold` | `RichTextSegment` | `bool Bold` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1440 |
| `Bold` | `SlateFontInfo` | `bool Bold` | `YamaEngine/UI/UmgWidgetSystem.cs` | 102 |
| `Bold` | `TextBlock` | `bool Bold` | `YamaEngine/UI/WidgetControls.cs` | 23 |
| `Border` | `Border` | `Border()` | `YamaEngine/UI/WidgetControls.cs` | 1334 |
| `BorderColor` | `Border` | `Color BorderColor` | `YamaEngine/UI/WidgetControls.cs` | 1332 |
| `BorderColor` | `ProgressBar` | `Color BorderColor` | `YamaEngine/UI/WidgetControls.cs` | 977 |
| `BorderThickness` | `Border` | `float BorderThickness` | `YamaEngine/UI/WidgetControls.cs` | 1331 |
| `BorderThickness` | `BorderWidget` | `float BorderThickness = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1097 |
| `BorderThickness` | `ProgressBar` | `float BorderThickness` | `YamaEngine/UI/WidgetControls.cs` | 979 |
| `BorderThickness` | `ProgressBarWidget` | `float BorderThickness = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 698 |
| `Bottom` | `Margins` | `float Left, Top, Right, Bottom` | `YamaEngine/UI/UmgWidgetSystem.cs` | 188 |
| `Bottom` | `Rectangle` | `float Bottom` | `YamaEngine/UI/WidgetBase.cs` | 522 |
| `Bottom` | `UIRect` | `float Bottom` | `YamaEngine/UI/UILayoutReal.cs` | 78 |
| `BottomToTop` | `GridLayoutGroup` | `bool BottomToTop` | `YamaEngine/UI/UILayoutReal.cs` | 871 |
| `Bounce` | `RigidBody2D` | `float Bounce` | `YamaEngine/UI/RigidBody2D.cs` | 37 |
| `BounceEffect` | `ScrollDirection` | `bool BounceEffect` | `YamaEngine/UI/WidgetPanels.cs` | 560 |
| `BounceStiffness` | `ScrollDirection` | `float BounceStiffness` | `YamaEngine/UI/WidgetPanels.cs` | 561 |
| `BoundProperties` | `UserWidget` | `Dictionary<string, object> BoundProperties` | `YamaEngine/UI/WidgetControls.cs` | 1399 |
| `BoxSize` | `CheckBox` | `float BoxSize` | `YamaEngine/UI/WidgetControls.cs` | 1104 |
| `Brush` | `SlateBorderStyle` | `SlateBrush? Brush` | `YamaEngine/UI/UmgWidgetSystem.cs` | 117 |
| `BuildBuiltinFont` | `FontAtlas` | `void BuildBuiltinFont(float fontSize)` | `YamaEngine/UI/UIRendererReal.cs` | 671 |
| `BuildDefaultFont` | `UIRendererReal` | `void BuildDefaultFont(float fontSize = 14f)` | `YamaEngine/UI/UIRendererReal.cs` | 1516 |
| `Button` | `Button` | `Button()` | `YamaEngine/UI/WidgetControls.cs` | 245 |
| `Button` | `Button` | `Button(string text) : this()` | `YamaEngine/UI/WidgetControls.cs` | 250 |
| `Button` | `WidgetEventArgs` | `MouseButton Button` | `YamaEngine/UI/UmgWidgetSystem.cs` | 233 |
| `CPUParticles2D` | `CPUParticles2D` | `CPUParticles2D(string name = "CPUParticles2D") : base(name)` | `YamaEngine/UI/CPUParticles2D.cs` | 139 |
| `CacheCount` | `GodotResourceLoader` | `int CacheCount` | `YamaEngine/UI/GodotResourceLoader.cs` | 96 |
| `CachedGeometry` | `Widget` | `LayoutGeometry CachedGeometry` | `YamaEngine/UI/UmgWidgetSystem.cs` | 451 |
| `CachedRect` | `WidgetBase` | `Rectangle CachedRect` | `YamaEngine/UI/WidgetBase.cs` | 172 |
| `CalculateLayout` | `GridLayoutGroup` | `void CalculateLayout()` | `YamaEngine/UI/UILayoutReal.cs` | 877 |
| `CalculateLayout` | `HorizontalLayoutGroup` | `void CalculateLayout()` | `YamaEngine/UI/UILayoutReal.cs` | 752 |
| `CalculateLayout` | `VerticalLayoutGroup` | `void CalculateLayout()` | `YamaEngine/UI/UILayoutReal.cs` | 615 |
| `Camera` | `ParallaxBackground` | `Camera2D? Camera` | `YamaEngine/UI/Parallax2D.cs` | 86 |
| `Camera2D` | `Camera2D` | `Camera2D(string name = "Camera2D") : base(name)` | `YamaEngine/UI/Sprite2D.cs` | 428 |
| `CameraPosition` | `ViewportReal` | `Vector2 CameraPosition` | `YamaEngine/UI/CanvasLayer.cs` | 30 |
| `CameraZoom` | `ViewportReal` | `float CameraZoom` | `YamaEngine/UI/CanvasLayer.cs` | 33 |
| `CanFocus` | `TextBox` | `bool CanFocus = true` | `YamaEngine/UI/TextBox.cs` | 36 |
| `CanSleep` | `RigidBody2D` | `bool CanSleep` | `YamaEngine/UI/RigidBody2D.cs` | 46 |
| `CandidateCount` | `AutoTileRules` | `int CandidateCount` | `YamaEngine/UI/TileMapAutotile.cs` | 80 |
| `Candidates` | `AutoTileRules` | `IReadOnlyList<AutoTileCandidate> Candidates` | `YamaEngine/UI/TileMapAutotile.cs` | 87 |
| `CanvasHeight` | `UIRendererReal` | `float CanvasHeight = 1080f` | `YamaEngine/UI/UIRendererReal.cs` | 1486 |
| `CanvasLayerReal` | `CanvasLayerReal` | `CanvasLayerReal(string name = "CanvasLayer")` | `YamaEngine/UI/CanvasLayer.cs` | 90 |
| `CanvasLayerReal` | `CanvasLayerReal` | `CanvasLayerReal(string name, int layer) : this(name)` | `YamaEngine/UI/CanvasLayer.cs` | 95 |
| `CanvasPanel` | `SpaceMode` | `CanvasPanel()` | `YamaEngine/UI/WidgetPanels.cs` | 22 |
| `CanvasRoot` | `UILayoutEngine` | `RectTransform? CanvasRoot` | `YamaEngine/UI/UILayoutReal.cs` | 430 |
| `CanvasWidth` | `UIRendererReal` | `float CanvasWidth = 1920f` | `YamaEngine/UI/UIRendererReal.cs` | 1485 |
| `CapsuleShape2D` | `CapsuleShape2D` | `CapsuleShape2D()` | `YamaEngine/UI/Area2D.cs` | 78 |
| `CapsuleShape2D` | `CapsuleShape2D` | `CapsuleShape2D(float radius, float height)` | `YamaEngine/UI/Area2D.cs` | 79 |
| `CaretBlinkRate` | `EditableTextBox` | `float CaretBlinkRate` | `YamaEngine/UI/WidgetControls.cs` | 598 |
| `CaretBlinkTime` | `InputFieldWidget` | `float CaretBlinkTime` | `YamaEngine/UI/UmgWidgetSystem.cs` | 853 |
| `CaretColor` | `EditableTextBox` | `Color CaretColor` | `YamaEngine/UI/WidgetControls.cs` | 578 |
| `CaretColor` | `InputFieldWidget` | `Color CaretColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 850 |
| `CastOverlap` | `PhysicsWorld` | `PhysicsBody2D? CastOverlap(PhysicsBody2D self, Vector2 testPosition, Shape2D? shape, uint mask)` | `YamaEngine/UI/KinematicBody2D.cs` | 233 |
| `CellCount` | `Navigation2D` | `int CellCount` | `YamaEngine/UI/Navigation2D.cs` | 35 |
| `CellSize` | `TileMap` | `Vector2 CellSize` | `YamaEngine/UI/TileMap.cs` | 76 |
| `CellSize` | `TileSet` | `Vector2 CellSize` | `YamaEngine/UI/TileMap.cs` | 49 |
| `Center` | `ClipRect` | `Vector2 Center` | `YamaEngine/UI/CanvasItemClip.cs` | 48 |
| `Center` | `Rect2` | `Vector2 Center` | `YamaEngine/UI/Sprite2D.cs` | 74 |
| `Center` | `UIRect` | `Vector2 Center` | `YamaEngine/UI/UILayoutReal.cs` | 80 |
| `Center` | `VisibilityRect` | `Vector2 Center` | `YamaEngine/UI/CanvasItemClip.cs` | 74 |
| `Chain` | `Tween` | `Tween Chain()` | `YamaEngine/UI/Tween.cs` | 194 |
| `Char` | `WidgetEventArgs` | `char Char` | `YamaEngine/UI/UmgWidgetSystem.cs` | 236 |
| `Character` | `FontGlyph` | `char Character` | `YamaEngine/UI/UIRendererReal.cs` | 601 |
| `CheckBox` | `CheckBox` | `CheckBox()` | `YamaEngine/UI/WidgetControls.cs` | 1108 |
| `CheckMarkColor` | `CheckBox` | `Color CheckMarkColor` | `YamaEngine/UI/WidgetControls.cs` | 1101 |
| `CheckedColor` | `CheckBox` | `Color CheckedColor` | `YamaEngine/UI/WidgetControls.cs` | 1098 |
| `ChildAlignment` | `GridLayoutGroup` | `UIChildAlignment ChildAlignment = UIChildAlignment.MiddleCenter` | `YamaEngine/UI/UILayoutReal.cs` | 874 |
| `ChildAlignment` | `HorizontalLayoutGroup` | `UIChildAlignment ChildAlignment = UIChildAlignment.TopLeft` | `YamaEngine/UI/UILayoutReal.cs` | 740 |
| `ChildAlignment` | `VerticalLayoutGroup` | `UIChildAlignment ChildAlignment = UIChildAlignment.TopLeft` | `YamaEngine/UI/UILayoutReal.cs` | 593 |
| `ChildCount` | `CanvasItem2D` | `int ChildCount` | `YamaEngine/UI/Node2D.cs` | 63 |
| `ChildCount` | `CanvasLayerReal` | `int ChildCount` | `YamaEngine/UI/CanvasLayer.cs` | 88 |
| `ChildMinHeight` | `HorizontalLayoutGroup` | `float ChildMinHeight = 100f` | `YamaEngine/UI/UILayoutReal.cs` | 749 |
| `ChildMinHeight` | `VerticalLayoutGroup` | `float ChildMinHeight = 20f` | `YamaEngine/UI/UILayoutReal.cs` | 602 |
| `ChildMinWidth` | `HorizontalLayoutGroup` | `float ChildMinWidth = 20f` | `YamaEngine/UI/UILayoutReal.cs` | 748 |
| `ChildMinWidth` | `VerticalLayoutGroup` | `float ChildMinWidth = 100f` | `YamaEngine/UI/UILayoutReal.cs` | 605 |
| `Children` | `CanvasItem2D` | `List<CanvasItem2D> Children` | `YamaEngine/UI/Node2D.cs` | 60 |
| `Children` | `CompositeResource` | `List<Resource> Children` | `YamaEngine/UI/GodotResourceLoader.cs` | 56 |
| `Children` | `WidgetBase` | `IReadOnlyList<WidgetBase> Children` | `YamaEngine/UI/WidgetBase.cs` | 180 |
| `CircleSegments` | `DrawCommand` | `int CircleSegments` | `YamaEngine/UI/CanvasItemDraw.cs` | 47 |
| `CircleShape2D` | `CircleShape2D` | `CircleShape2D()` | `YamaEngine/UI/Area2D.cs` | 44 |
| `CircleShape2D` | `CircleShape2D` | `CircleShape2D(float radius)` | `YamaEngine/UI/Area2D.cs` | 45 |
| `Classification` | `SlideCollision` | `CollisionNormal Classification` | `YamaEngine/UI/KinematicBody2D.cs` | 40 |
| `Cleanup` | `EcsUIBridge` | `void Cleanup()` | `YamaEngine/UI/EcsUIBridge.cs` | 262 |
| `Clear` | `BindingManager` | `void Clear()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1267 |
| `Clear` | `GlyphRenderer` | `void Clear()` | `YamaEngine/UI/UIRendererReal.cs` | 1283 |
| `Clear` | `SpriteFrames` | `void Clear()` | `YamaEngine/UI/Sprite2D.cs` | 216 |
| `Clear` | `TextBox` | `void Clear()` | `YamaEngine/UI/TextBox.cs` | 114 |
| `Clear` | `UIBatch` | `void Clear()` | `YamaEngine/UI/UIRendererReal.cs` | 1355 |
| `Clear` | `WidgetTree` | `void Clear()` | `YamaEngine/UI/WidgetSystem.cs` | 76 |
| `ClearAutoTileRules` | `TileMapAutotileExtensions` | `static void ClearAutoTileRules(this TileMap map)` | `YamaEngine/UI/TileMapAutotile.cs` | 140 |
| `ClearCache` | `GodotResourceLoader` | `void ClearCache()` | `YamaEngine/UI/GodotResourceLoader.cs` | 162 |
| `ClearChildren` | `PanelWidget` | `virtual void ClearChildren()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 573 |
| `ClearChildren` | `WidgetBase` | `void ClearChildren()` | `YamaEngine/UI/WidgetBase.cs` | 290 |
| `ClearClipData` | `CanvasItemClipExtensions` | `static void ClearClipData(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 116 |
| `ClearClipRect` | `CanvasItemClipExtensions` | `static void ClearClipRect(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 104 |
| `ClearCommands` | `CanvasRenderer` | `void ClearCommands()` | `YamaEngine/UI/CanvasRenderer.cs` | 174 |
| `ClearCurrent` | `Camera2D` | `static void ClearCurrent()` | `YamaEngine/UI/Sprite2D.cs` | 437 |
| `ClearDirty` | `ShaderMaterial` | `void ClearDirty()` | `YamaEngine/UI/ShaderMaterial.cs` | 159 |
| `ClearDrawCommands` | `CanvasItem2D` | `void ClearDrawCommands()` | `YamaEngine/UI/Node2D.cs` | 124 |
| `ClearFocus` | `WidgetSystem` | `void ClearFocus()` | `YamaEngine/UI/WidgetSystem.cs` | 293 |
| `ClearLayer` | `TileMap` | `void ClearLayer(int layer)` | `YamaEngine/UI/TileMap.cs` | 121 |
| `ClearPointSolid` | `Navigation2D` | `void ClearPointSolid(int x, int y)` | `YamaEngine/UI/Navigation2D.cs` | 56 |
| `ClearShaderParameters` | `ShaderMaterial` | `void ClearShaderParameters()` | `YamaEngine/UI/ShaderMaterial.cs` | 139 |
| `ClearThreadedTasks` | `GodotResourceLoader` | `void ClearThreadedTasks()` | `YamaEngine/UI/GodotResourceLoader.cs` | 236 |
| `ClearVisibilityRect` | `CanvasItemClipExtensions` | `static void ClearVisibilityRect(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 113 |
| `Click` | `WidgetBase` | `event Action<WidgetBase, Vector2, MouseButton>? Click` | `YamaEngine/UI/WidgetBase.cs` | 185 |
| `ClickMethod` | `Button` | `ClickMethod ClickMethod` | `YamaEngine/UI/WidgetControls.cs` | 220 |
| `Clip` | `ClipRectCmd` | `Rectangle Clip` | `YamaEngine/UI/CanvasRenderer.cs` | 108 |
| `ClipRect` | `ClipRect` | `ClipRect()` | `YamaEngine/UI/CanvasItemClip.cs` | 40 |
| `ClipRect` | `ClipRect` | `ClipRect(Vector2 position, Vector2 size)` | `YamaEngine/UI/CanvasItemClip.cs` | 41 |
| `ClipRect` | `ClipRect` | `ClipRect(float x, float y, float w, float h)` | `YamaEngine/UI/CanvasItemClip.cs` | 42 |
| `ClipRect` | `DrawCmd` | `Rectangle ClipRect = Rectangle.Empty` | `YamaEngine/UI/CanvasRenderer.cs` | 36 |
| `ClipRect` | `DrawElement` | `Vector4 ClipRect` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1520 |
| `ClipRectCmd` | `ClipRectCmd` | `ClipRectCmd(Rectangle clip) : base(DrawCmdType.ClipRect)` | `YamaEngine/UI/CanvasRenderer.cs` | 109 |
| `Clipping` | `WidgetBase` | `ClippingMode Clipping` | `YamaEngine/UI/WidgetBase.cs` | 164 |
| `Code` | `Shader` | `string Code` | `YamaEngine/UI/ShaderMaterial.cs` | 45 |
| `CollectVisibleSorted` | `CanvasItem2D` | `void CollectVisibleSorted(List<CanvasItem2D> result)` | `YamaEngine/UI/Node2D.cs` | 109 |
| `Collider` | `SlideCollision` | `PhysicsBody2D Collider` | `YamaEngine/UI/KinematicBody2D.cs` | 34 |
| `CollisionLayer` | `PhysicsBody2D` | `uint CollisionLayer` | `YamaEngine/UI/KinematicBody2D.cs` | 47 |
| `CollisionMask` | `PhysicsBody2D` | `uint CollisionMask` | `YamaEngine/UI/KinematicBody2D.cs` | 50 |
| `Color` | `CPUParticles2D` | `Vector4 Color` | `YamaEngine/UI/CPUParticles2D.cs` | 121 |
| `Color` | `Color` | `Color(float r, float g, float b, float a = 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 39 |
| `Color` | `DrawCommand` | `Vector4 Color` | `YamaEngine/UI/CanvasItemDraw.cs` | 53 |
| `Color` | `DrawLineCmd` | `Color Color` | `YamaEngine/UI/CanvasRenderer.cs` | 71 |
| `Color` | `DrawTextCmd` | `Color Color` | `YamaEngine/UI/CanvasRenderer.cs` | 84 |
| `Color` | `FillRectCmd` | `Color Color` | `YamaEngine/UI/CanvasRenderer.cs` | 46 |
| `Color` | `Particle2D` | `Vector4 Color` | `YamaEngine/UI/CPUParticles2D.cs` | 38 |
| `Color` | `RichTextSegment` | `Color Color` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1439 |
| `Color` | `SlateBorderStyle` | `Color Color = Color.Black` | `YamaEngine/UI/UmgWidgetSystem.cs` | 114 |
| `Color` | `StrokeRectCmd` | `Color Color` | `YamaEngine/UI/CanvasRenderer.cs` | 58 |
| `Color` | `TextBlock` | `Color Color` | `YamaEngine/UI/WidgetControls.cs` | 25 |
| `Color` | `TextWidget` | `Color Color = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 636 |
| `Color` | `UISimpleVertex` | `Vector4 Color` | `YamaEngine/UI/UIRendererReal.cs` | 58 |
| `Color` | `UIVertex` | `Vector4 Color` | `YamaEngine/UI/UIRendererReal.cs` | 33 |
| `ColorRamp` | `CPUParticles2D` | `ColorRamp? ColorRamp` | `YamaEngine/UI/CPUParticles2D.cs` | 124 |
| `ColumnDefinition` | `UnitType` | `ColumnDefinition(UnitType unit, float value = 0)` | `YamaEngine/UI/WidgetPanels.cs` | 365 |
| `ColumnSpacing` | `UnitType` | `float ColumnSpacing` | `YamaEngine/UI/WidgetPanels.cs` | 379 |
| `Columns` | `UnitType` | `List<ColumnDefinition> Columns` | `YamaEngine/UI/WidgetPanels.cs` | 377 |
| `ComboBox` | `ComboBox` | `ComboBox()` | `YamaEngine/UI/WidgetControls.cs` | 1219 |
| `CommandCount` | `CanvasRenderer` | `int CommandCount` | `YamaEngine/UI/CanvasRenderer.cs` | 152 |
| `ComputeDesiredSize` | `Button` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 255 |
| `ComputeDesiredSize` | `ButtonWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1006 |
| `ComputeDesiredSize` | `CheckBox` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 1135 |
| `ComputeDesiredSize` | `CheckBoxWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 752 |
| `ComputeDesiredSize` | `ChildAlignment` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetPanels.cs` | 217 |
| `ComputeDesiredSize` | `ComboBox` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 1259 |
| `ComputeDesiredSize` | `ComboBoxWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 946 |
| `ComputeDesiredSize` | `DistributionMode` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetPanels.cs` | 121 |
| `ComputeDesiredSize` | `EditableTextBox` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 618 |
| `ComputeDesiredSize` | `Image` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 150 |
| `ComputeDesiredSize` | `ImageWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 670 |
| `ComputeDesiredSize` | `InputFieldWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 885 |
| `ComputeDesiredSize` | `ProgressBar` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 998 |
| `ComputeDesiredSize` | `ProgressBarWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 709 |
| `ComputeDesiredSize` | `ScrollDirection` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetPanels.cs` | 609 |
| `ComputeDesiredSize` | `SizeBox` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetPanels.cs` | 879 |
| `ComputeDesiredSize` | `Slider` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 872 |
| `ComputeDesiredSize` | `SliderWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 811 |
| `ComputeDesiredSize` | `SpacerWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 688 |
| `ComputeDesiredSize` | `TextBlock` | `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetControls.cs` | 56 |
| `ComputeDesiredSize` | `TextWidget` | `override Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 644 |
| `ComputeDesiredSize` | `Widget` | `virtual Vector2 ComputeDesiredSize(Vector2 available)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 478 |
| `ComputeDesiredSize` | `WidgetBase` | `virtual Vector2 ComputeDesiredSize(Vector2 availableSize)` | `YamaEngine/UI/WidgetBase.cs` | 347 |
| `ComputeDragTarget` | `Camera2D` | `Vector2 ComputeDragTarget()` | `YamaEngine/UI/Sprite2D.cs` | 398 |
| `Constraint` | `GridLayoutGroup` | `UIGridConstraint Constraint = UIGridConstraint.FixedColumnCount` | `YamaEngine/UI/UILayoutReal.cs` | 859 |
| `ConstraintCount` | `GridLayoutGroup` | `int ConstraintCount = 4` | `YamaEngine/UI/UILayoutReal.cs` | 862 |
| `Construct` | `UserWidget` | `new virtual void Construct()` | `YamaEngine/UI/WidgetControls.cs` | 1393 |
| `Construct` | `WidgetBase` | `void Construct()` | `YamaEngine/UI/WidgetBase.cs` | 221 |
| `ContactNormals` | `RigidBody2D` | `IReadOnlyList<Vector2> ContactNormals` | `YamaEngine/UI/RigidBody2D.cs` | 52 |
| `Contains` | `Rectangle` | `bool Contains(Vector2 point)` | `YamaEngine/UI/WidgetBase.cs` | 538 |
| `Contains` | `UIClipRect` | `bool Contains(float px, float py)` | `YamaEngine/UI/UIRendererReal.cs` | 1449 |
| `Contains` | `UIRect` | `bool Contains(Vector2 point)` | `YamaEngine/UI/UILayoutReal.cs` | 94 |
| `ContainsPoint` | `WidgetBase` | `bool ContainsPoint(float x, float y)` | `YamaEngine/UI/WidgetBase.cs` | 144 |
| `ContentHeight` | `ScrollBoxWidget` | `float ContentHeight` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1122 |
| `ContentHeight` | `ScrollDirection` | `float ContentHeight` | `YamaEngine/UI/WidgetPanels.cs` | 551 |
| `ContentWidth` | `ScrollDirection` | `float ContentWidth` | `YamaEngine/UI/WidgetPanels.cs` | 550 |
| `Context` | `UmgRenderer` | `UmgPaintContext Context` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1585 |
| `ControlChildHeight` | `HorizontalLayoutGroup` | `bool ControlChildHeight = true` | `YamaEngine/UI/UILayoutReal.cs` | 743 |
| `ControlChildHeight` | `VerticalLayoutGroup` | `bool ControlChildHeight` | `YamaEngine/UI/UILayoutReal.cs` | 599 |
| `ControlChildWidth` | `HorizontalLayoutGroup` | `bool ControlChildWidth` | `YamaEngine/UI/UILayoutReal.cs` | 746 |
| `ControlChildWidth` | `VerticalLayoutGroup` | `bool ControlChildWidth = true` | `YamaEngine/UI/UILayoutReal.cs` | 596 |
| `ConvertAnchorToStretch` | `LayoutUtility` | `static void ConvertAnchorToStretch(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1106 |
| `ConvertStretchToAnchor` | `LayoutUtility` | `static void ConvertStretchToAnchor(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1084 |
| `CornerRadius` | `Border` | `float CornerRadius` | `YamaEngine/UI/WidgetControls.cs` | 1330 |
| `CornerRadius` | `BorderWidget` | `float CornerRadius` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1099 |
| `CornerRadius` | `Button` | `float CornerRadius` | `YamaEngine/UI/WidgetControls.cs` | 221 |
| `CornerRadius` | `FillRectCmd` | `float CornerRadius` | `YamaEngine/UI/CanvasRenderer.cs` | 47 |
| `CornerRadius` | `Image` | `float CornerRadius` | `YamaEngine/UI/WidgetControls.cs` | 140 |
| `CornerRadius` | `ProgressBar` | `float CornerRadius` | `YamaEngine/UI/WidgetControls.cs` | 980 |
| `CornerRadius` | `SlateBorderStyle` | `float CornerRadius` | `YamaEngine/UI/UmgWidgetSystem.cs` | 116 |
| `CornerRadius` | `SlateStyle` | `float CornerRadius = 3f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 136 |
| `CornerRadius` | `StrokeRectCmd` | `float CornerRadius` | `YamaEngine/UI/CanvasRenderer.cs` | 60 |
| `Count` | `BindingManager` | `int Count` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1277 |
| `Count` | `CanvasLayerStack` | `int Count` | `YamaEngine/UI/CanvasLayer.cs` | 164 |
| `Count` | `Navigation2D` | `int Count` | `YamaEngine/UI/Navigation2D.cs` | 196 |
| `CreateCanvas` | `WidgetSystem` | `CanvasPanel CreateCanvas(string name = "Canvas")` | `YamaEngine/UI/WidgetSystem.cs` | 226 |
| `CreateGrid` | `AdvancedUILayoutSolver` | `static AdvancedUILayoutSolver CreateGrid(float width, float height, int columns, int rows)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 52 |
| `CreateTween` | `TweenFactory` | `Tween CreateTween()` | `YamaEngine/UI/Tween.cs` | 461 |
| `Current` | `Camera2D` | `static Camera2D? Current` | `YamaEngine/UI/Sprite2D.cs` | 434 |
| `CurrentClip` | `CanvasRenderer` | `Rectangle CurrentClip` | `YamaEngine/UI/CanvasRenderer.cs` | 139 |
| `CurrentClip` | `UmgPaintContext` | `Vector4 CurrentClip` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1559 |
| `CurrentClipRect` | `PaintContext` | `Rectangle CurrentClipRect` | `YamaEngine/UI/WidgetBase.cs` | 52 |
| `CurrentDPI` | `DPIScale` | `float CurrentDPI` | `YamaEngine/UI/UIRendererReal.cs` | 91 |
| `CurrentDPI` | `DPIScaler` | `static float CurrentDPI = 96f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1882 |
| `CurrentOpacity` | `CanvasRenderer` | `float CurrentOpacity` | `YamaEngine/UI/CanvasRenderer.cs` | 136 |
| `CurrentOpacity` | `PaintContext` | `float CurrentOpacity` | `YamaEngine/UI/WidgetBase.cs` | 51 |
| `CurrentOpacity` | `UmgPaintContext` | `float CurrentOpacity = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1533 |
| `CurrentRegion` | `AnimatedSprite2D` | `Rect2 CurrentRegion` | `YamaEngine/UI/Sprite2D.cs` | 253 |
| `CurrentState` | `Button` | `ButtonState CurrentState` | `YamaEngine/UI/WidgetControls.cs` | 224 |
| `CurrentTime` | `WidgetAnimation` | `float CurrentTime` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1308 |
| `CurrentTime` | `WidgetAnimationPlayer` | `float CurrentTime` | `YamaEngine/UI/WidgetAnimation.cs` | 189 |
| `CurrentTransform` | `CanvasRenderer` | `Matrix4x4 CurrentTransform` | `YamaEngine/UI/CanvasRenderer.cs` | 142 |
| `CursorIndex` | `EditableTextBox` | `int CursorIndex` | `YamaEngine/UI/WidgetControls.cs` | 583 |
| `CustomData` | `Tile` | `Dictionary<string, object> CustomData` | `YamaEngine/UI/TileMap.cs` | 37 |
| `CustomViewport` | `CanvasLayerReal` | `ViewportReal? CustomViewport` | `YamaEngine/UI/CanvasLayer.cs` | 82 |
| `CutSelectedText` | `EditableTextBox` | `string CutSelectedText()` | `YamaEngine/UI/WidgetControls.cs` | 752 |
| `DPIScale` | `DPIScale` | `DPIScale()` | `YamaEngine/UI/UIRendererReal.cs` | 93 |
| `DPIScale` | `DPIScale` | `DPIScale(float scale)` | `YamaEngine/UI/UIRendererReal.cs` | 94 |
| `Dark` | `SlateStyle` | `static SlateStyle Dark` | `YamaEngine/UI/UmgWidgetSystem.cs` | 140 |
| `Data` | `UIEvent` | `Dictionary<string, object> Data` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 217 |
| `DataContext` | `Widget` | `object? DataContext` | `YamaEngine/UI/UmgWidgetSystem.cs` | 448 |
| `DeclareUniform` | `Shader` | `Shader DeclareUniform(string name, ShaderUniformType type)` | `YamaEngine/UI/ShaderMaterial.cs` | 54 |
| `DefaultFontName` | `UIRendererReal` | `string DefaultFontName = "Default"` | `YamaEngine/UI/UIRendererReal.cs` | 1492 |
| `DefaultViewport` | `CanvasLayerStack` | `ViewportReal? DefaultViewport` | `YamaEngine/UI/CanvasLayer.cs` | 170 |
| `Depth` | `DrawElement` | `float Depth` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1519 |
| `Deserialize` | `TextResourceSerializer` | `static TextResource? Deserialize(string data)` | `YamaEngine/UI/ResourceSaver.cs` | 53 |
| `Destroy` | `WidgetBase` | `void Destroy()` | `YamaEngine/UI/WidgetBase.cs` | 257 |
| `Destruct` | `UserWidget` | `virtual void Destruct()` | `YamaEngine/UI/WidgetControls.cs` | 1396 |
| `Direction` | `CPUParticles2D` | `Vector2 Direction` | `YamaEngine/UI/CPUParticles2D.cs` | 108 |
| `Direction` | `ScrollDirection` | `ScrollDirection Direction` | `YamaEngine/UI/WidgetPanels.cs` | 544 |
| `DisabledColor` | `Button` | `Color DisabledColor` | `YamaEngine/UI/WidgetControls.cs` | 209 |
| `DisabledTexture` | `Button` | `string DisabledTexture` | `YamaEngine/UI/WidgetControls.cs` | 214 |
| `DispatchCharInput` | `WidgetEventSystem` | `bool DispatchCharInput(char c)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 357 |
| `DispatchKeyDown` | `WidgetEventSystem` | `bool DispatchKeyDown(int keyCode)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 349 |
| `DispatchKeyDown` | `WidgetSystem` | `void DispatchKeyDown(InputKey key)` | `YamaEngine/UI/WidgetSystem.cs` | 513 |
| `DispatchKeyUp` | `WidgetSystem` | `void DispatchKeyUp(InputKey key)` | `YamaEngine/UI/WidgetSystem.cs` | 527 |
| `DispatchMouseDown` | `WidgetEventSystem` | `bool DispatchMouseDown(Widget root, Vector2 mousePos, MouseButton button)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 262 |
| `DispatchMouseDown` | `WidgetSystem` | `void DispatchMouseDown(MouseButton button, Vector2 screenPosition)` | `YamaEngine/UI/WidgetSystem.cs` | 408 |
| `DispatchMouseMove` | `WidgetEventSystem` | `void DispatchMouseMove(Widget root, Vector2 mousePos)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 306 |
| `DispatchMouseMove` | `WidgetSystem` | `void DispatchMouseMove(Vector2 screenPosition)` | `YamaEngine/UI/WidgetSystem.cs` | 456 |
| `DispatchMouseUp` | `WidgetEventSystem` | `bool DispatchMouseUp(Widget root, Vector2 mousePos, MouseButton button)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 286 |
| `DispatchMouseUp` | `WidgetSystem` | `void DispatchMouseUp(MouseButton button, Vector2 screenPosition)` | `YamaEngine/UI/WidgetSystem.cs` | 427 |
| `DispatchMouseWheel` | `WidgetEventSystem` | `void DispatchMouseWheel(Widget root, Vector2 mousePos, float delta)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 341 |
| `DispatchMouseWheel` | `WidgetSystem` | `void DispatchMouseWheel(Vector2 screenPosition, float delta)` | `YamaEngine/UI/WidgetSystem.cs` | 501 |
| `DispatchTextInput` | `WidgetSystem` | `void DispatchTextInput(char c)` | `YamaEngine/UI/WidgetSystem.cs` | 533 |
| `DispatchTouchDown` | `WidgetSystem` | `void DispatchTouchDown(int touchId, Vector2 position)` | `YamaEngine/UI/WidgetSystem.cs` | 539 |
| `DispatchTouchMove` | `WidgetSystem` | `void DispatchTouchMove(int touchId, Vector2 position)` | `YamaEngine/UI/WidgetSystem.cs` | 549 |
| `DispatchTouchUp` | `WidgetSystem` | `void DispatchTouchUp(int touchId, Vector2 position)` | `YamaEngine/UI/WidgetSystem.cs` | 544 |
| `DisplayText` | `TextBox` | `string DisplayText` | `YamaEngine/UI/TextBox.cs` | 47 |
| `Dispose` | `EcsUIBridge` | `void Dispose()` | `YamaEngine/UI/EcsUIBridge.cs` | 38 |
| `Dispose` | `UmgRoot` | `void Dispose()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1956 |
| `Distance` | `HitTestResult` | `float Distance` | `YamaEngine/UI/WidgetSystem.cs` | 22 |
| `Distribution` | `DistributionMode` | `DistributionMode Distribution` | `YamaEngine/UI/WidgetPanels.cs` | 113 |
| `Done` | `TweenStep` | `bool Done` | `YamaEngine/UI/Tween.cs` | 89 |
| `DpiScale` | `UILayoutEngine` | `DPIScale DpiScale` | `YamaEngine/UI/UILayoutReal.cs` | 439 |
| `DpiScale` | `UIRendererReal` | `DPIScale DpiScale` | `YamaEngine/UI/UIRendererReal.cs` | 1478 |
| `DragEnd` | `WidgetBase` | `event Action<WidgetBase, Vector2>? DragEnd` | `YamaEngine/UI/WidgetBase.cs` | 191 |
| `DragMarginEnabled` | `Camera2D` | `bool DragMarginEnabled` | `YamaEngine/UI/Sprite2D.cs` | 379 |
| `DragMarginH` | `Camera2D` | `float DragMarginH` | `YamaEngine/UI/Sprite2D.cs` | 382 |
| `DragMarginV` | `Camera2D` | `float DragMarginV` | `YamaEngine/UI/Sprite2D.cs` | 385 |
| `DragMove` | `WidgetBase` | `event Action<WidgetBase, Vector2>? DragMove` | `YamaEngine/UI/WidgetBase.cs` | 190 |
| `DragStart` | `WidgetBase` | `event Action<WidgetBase, Vector2>? DragStart` | `YamaEngine/UI/WidgetBase.cs` | 189 |
| `DrawArc` | `UIRendererReal` | `void DrawArc(float cx, float cy, float radius, float startAngle, float sweepAngle, int segments, float thickness, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1616 |
| `DrawBrush` | `UmgRenderer` | `void DrawBrush(Vector2 pos, Vector2 size, SlateBrush brush)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1666 |
| `DrawCallCount` | `UmgRenderer` | `int DrawCallCount` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1582 |
| `DrawCircle` | `CanvasItemDrawExtensions` | `static DrawCommand DrawCircle(` | `YamaEngine/UI/CanvasItemDraw.cs` | 104 |
| `DrawCircle` | `CanvasRenderer` | `void DrawCircle(Vector2 center, float radius, Vector4 color)` | `YamaEngine/UI/CanvasRenderer.cs` | 346 |
| `DrawCircle` | `UIRendererReal` | `void DrawCircle(float cx, float cy, float radius, int segments, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1600 |
| `DrawCmd` | `DrawCmd` | `DrawCmd(DrawCmdType type)` | `YamaEngine/UI/CanvasRenderer.cs` | 38 |
| `DrawColoredPolygon` | `CanvasItemDrawExtensions` | `static DrawCommand DrawColoredPolygon(` | `YamaEngine/UI/CanvasItemDraw.cs` | 138 |
| `DrawCommands` | `CanvasItem2D` | `List<DrawCommand> DrawCommands` | `YamaEngine/UI/Node2D.cs` | 121 |
| `DrawEllipse` | `UIRendererReal` | `void DrawEllipse(float cx, float cy, float rx, float ry, int segments, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1608 |
| `DrawImage` | `CanvasRenderer` | `void DrawImage(object texture, Vector2 position, Vector2 size, Color tint)` | `YamaEngine/UI/CanvasRenderer.cs` | 280 |
| `DrawImage` | `UIRendererReal` | `void DrawImage(float x, float y, float w, float h, int textureId, string texName)` | `YamaEngine/UI/UIRendererReal.cs` | 1573 |
| `DrawImageCmd` | `DrawImageCmd` | `DrawImageCmd(object texture, Vector2 pos, Vector2 size, Color tint)` | `YamaEngine/UI/CanvasRenderer.cs` | 100 |
| `DrawLine` | `CanvasItemDrawExtensions` | `static DrawCommand DrawLine(` | `YamaEngine/UI/CanvasItemDraw.cs` | 69 |
| `DrawLine` | `CanvasRenderer` | `void DrawLine(Vector2 start, Vector2 end, Color color, float thickness = 1f)` | `YamaEngine/UI/CanvasRenderer.cs` | 256 |
| `DrawLine` | `UIRendererReal` | `void DrawLine(float x0, float y0, float x1, float y1, float thickness, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1624 |
| `DrawLineCmd` | `DrawLineCmd` | `DrawLineCmd(Vector2 start, Vector2 end, Color color, float thickness = 1f)` | `YamaEngine/UI/CanvasRenderer.cs` | 73 |
| `DrawNineSlice` | `CanvasRenderer` | `void DrawNineSlice(Vector2 position, Vector2 size, string textureName, Vector4 uvRegion, float margin, Color color)` | `YamaEngine/UI/CanvasRenderer.cs` | 308 |
| `DrawNineSlice` | `UmgRenderer` | `void DrawNineSlice(Vector2 pos, Vector2 size, SlateBrush brush)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1714 |
| `DrawPath` | `UIRendererReal` | `void DrawPath(List<Vector2> points, float width, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1665 |
| `DrawPill` | `CanvasRenderer` | `void DrawPill(float x, float y, float w, float h, Vector4 color)` | `YamaEngine/UI/CanvasRenderer.cs` | 352 |
| `DrawPolygon` | `UIRendererReal` | `void DrawPolygon(List<Vector2> points, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1676 |
| `DrawPolyline` | `CanvasItemDrawExtensions` | `static DrawCommand DrawPolyline(` | `YamaEngine/UI/CanvasItemDraw.cs` | 122 |
| `DrawRect` | `CanvasItemDrawExtensions` | `static DrawCommand DrawRect(` | `YamaEngine/UI/CanvasItemDraw.cs` | 86 |
| `DrawRect` | `CanvasRenderer` | `void DrawRect(Vector2 position, Vector2 size, float thickness, Color color)` | `YamaEngine/UI/CanvasRenderer.cs` | 324 |
| `DrawRect` | `CanvasRenderer` | `void DrawRect(float x, float y, float w, float h, Vector4 color)` | `YamaEngine/UI/CanvasRenderer.cs` | 334 |
| `DrawRect` | `CanvasRenderer` | `void DrawRect(float x, float y, float w, float h, Vector4 color, float cornerRadius)` | `YamaEngine/UI/CanvasRenderer.cs` | 338 |
| `DrawRect` | `UIRendererReal` | `void DrawRect(float x, float y, float w, float h, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1565 |
| `DrawRect` | `UmgRenderer` | `void DrawRect(Vector2 pos, Vector2 size, Color color, float borderThickness, Color borderColor)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1626 |
| `DrawRectOutline` | `CanvasRenderer` | `void DrawRectOutline(float x, float y, float w, float h, Vector4 color, float thickness, float cornerRadius)` | `YamaEngine/UI/CanvasRenderer.cs` | 342 |
| `DrawRoundedRect` | `UIRendererReal` | `void DrawRoundedRect(float x, float y, float w, float h, float radius, int cornerSegments, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1592 |
| `DrawScale` | `SlateBrush` | `Vector2 DrawScale = Vector2.One` | `YamaEngine/UI/UmgWidgetSystem.cs` | 89 |
| `DrawText` | `CanvasRenderer` | `void DrawText(string text, Vector2 position, Color color, float fontSize = 14f, string fontName = "Default")` | `YamaEngine/UI/CanvasRenderer.cs` | 264 |
| `DrawText` | `CanvasRenderer` | `void DrawText(Vector2 position, Vector2 size, string text, string fontName,` | `YamaEngine/UI/CanvasRenderer.cs` | 290 |
| `DrawText` | `CanvasRenderer` | `void DrawText(string text, float x, float y, Vector4 color, float fontSize)` | `YamaEngine/UI/CanvasRenderer.cs` | 356 |
| `DrawText` | `UIRendererReal` | `void DrawText(string text, string fontName, float x, float y, float size, Vector4 color,` | `YamaEngine/UI/UIRendererReal.cs` | 1632 |
| `DrawText` | `UIRendererReal` | `void DrawText(string text, float x, float y, float size, Vector4 color,` | `YamaEngine/UI/UIRendererReal.cs` | 1656 |
| `DrawText` | `UmgRenderer` | `void DrawText(Vector2 pos, Vector2 size, string text, SlateFontInfo font, Color color,` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1777 |
| `DrawTextCmd` | `DrawTextCmd` | `DrawTextCmd(string text, Vector2 pos, Color color, float fontSize = 14f, string fontName = "Default")` | `YamaEngine/UI/CanvasRenderer.cs` | 88 |
| `DrawTextWrapped` | `CanvasRenderer` | `void DrawTextWrapped(string text, Vector2 position, Color color, float maxWidth, float fontSize = 14f, string fontName = "Default")` | `YamaEngine/UI/CanvasRenderer.cs` | 272 |
| `DrawTexture` | `CanvasRenderer` | `void DrawTexture(Vector2 position, Vector2 size, string textureName, Vector4 uvRegion, Color color)` | `YamaEngine/UI/CanvasRenderer.cs` | 300 |
| `Dropdown` | `Dropdown` | `Dropdown()` | `YamaEngine/UI/ProgressBar.cs` | 35 |
| `DropdownBackgroundColor` | `ComboBox` | `Color DropdownBackgroundColor` | `YamaEngine/UI/WidgetControls.cs` | 1204 |
| `DropdownMaxHeight` | `ComboBox` | `float DropdownMaxHeight` | `YamaEngine/UI/WidgetControls.cs` | 1211 |
| `Duration` | `AnimationTrack` | `float Duration` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1294 |
| `Duration` | `SpriteFrame` | `float Duration` | `YamaEngine/UI/Sprite2D.cs` | 86 |
| `Duration` | `TweenStep` | `float Duration` | `YamaEngine/UI/Tween.cs` | 74 |
| `Duration` | `WidgetAnimation` | `float Duration = 0.3f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1304 |
| `Duration` | `WidgetAnimationPlayer` | `float Duration` | `YamaEngine/UI/WidgetAnimation.cs` | 190 |
| `Duration` | `WidgetAnimationTrack` | `float Duration` | `YamaEngine/UI/WidgetAnimation.cs` | 128 |
| `Ease` | `AdvancedUIAnimationTimeline` | `UIEasingKind Ease` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 328 |
| `Ease` | `TweenStep` | `TweenEase Ease` | `YamaEngine/UI/Tween.cs` | 80 |
| `EaseValue` | `Tween` | `static float EaseValue(float t, TweenTransition trans, TweenEase ease)` | `YamaEngine/UI/Tween.cs` | 277 |
| `Easing` | `AnimationTrack` | `EasingType Easing` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1295 |
| `Easing` | `WidgetKeyframe` | `EasingType Easing` | `YamaEngine/UI/WidgetAnimation.cs` | 112 |
| `EcsUIBridge` | `EcsUIBridge` | `EcsUIBridge(EntityComponentSystem ecs)` | `YamaEngine/UI/EcsUIBridge.cs` | 33 |
| `EditableTextBox` | `EditableTextBox` | `EditableTextBox()` | `YamaEngine/UI/WidgetControls.cs` | 608 |
| `EditableTextBox` | `EditableTextBox` | `EditableTextBox(string text) : this()` | `YamaEngine/UI/WidgetControls.cs` | 613 |
| `Elapsed` | `TweenStep` | `float Elapsed` | `YamaEngine/UI/Tween.cs` | 86 |
| `Emitting` | `CPUParticles2D` | `bool Emitting` | `YamaEngine/UI/CPUParticles2D.cs` | 93 |
| `End` | `ClipRect` | `Vector2 End` | `YamaEngine/UI/CanvasItemClip.cs` | 45 |
| `End` | `DrawLineCmd` | `Vector2 End` | `YamaEngine/UI/CanvasRenderer.cs` | 70 |
| `End` | `Rect2` | `Vector2 End` | `YamaEngine/UI/Sprite2D.cs` | 71 |
| `End` | `VisibilityRect` | `Vector2 End` | `YamaEngine/UI/CanvasItemClip.cs` | 71 |
| `EndDrag` | `WidgetEventSystem` | `void EndDrag()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 374 |
| `EndDraw` | `UIRendererReal` | `void EndDraw()` | `YamaEngine/UI/UIRendererReal.cs` | 1535 |
| `EndFrame` | `CanvasRenderer` | `void EndFrame()` | `YamaEngine/UI/CanvasRenderer.cs` | 166 |
| `EndFrame` | `UIBatchManager` | `void EndFrame()` | `YamaEngine/UI/UIRendererReal.cs` | 1394 |
| `EndPlay` | `WidgetBase` | `void EndPlay()` | `YamaEngine/UI/WidgetBase.cs` | 248 |
| `Equals` | `Vector2I` | `bool Equals(Vector2I other)` | `YamaEngine/UI/TileMap.cs` | 186 |
| `Equals` | `Vector2I` | `override bool Equals(object? obj)` | `YamaEngine/UI/TileMap.cs` | 187 |
| `EraseCell` | `TileMap` | `void EraseCell(int layer, Vector2I coords)` | `YamaEngine/UI/TileMap.cs` | 118 |
| `Error` | `GodotResourceLoader` | `string? Error` | `YamaEngine/UI/GodotResourceLoader.cs` | 106 |
| `Evaluate` | `WidgetEasing` | `static float Evaluate(EasingType type, float t)` | `YamaEngine/UI/WidgetAnimation.cs` | 53 |
| `Events` | `UmgRoot` | `WidgetEventSystem Events` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1928 |
| `Explosiveness` | `CPUParticles2D` | `float Explosiveness` | `YamaEngine/UI/CPUParticles2D.cs` | 105 |
| `FillColor` | `ProgressBar` | `Color FillColor` | `YamaEngine/UI/WidgetControls.cs` | 975 |
| `FillColor` | `Slider` | `Color FillColor` | `YamaEngine/UI/WidgetControls.cs` | 856 |
| `FillDirection` | `ProgressBar` | `int FillDirection` | `YamaEngine/UI/WidgetControls.cs` | 983 |
| `FillRect` | `CanvasRenderer` | `void FillRect(Vector2 position, Vector2 size, Color color, float cornerRadius = 0f)` | `YamaEngine/UI/CanvasRenderer.cs` | 234 |
| `FillRect` | `CanvasRenderer` | `void FillRect(Rectangle rect, Color color, float cornerRadius = 0f)` | `YamaEngine/UI/CanvasRenderer.cs` | 242 |
| `FillRectCmd` | `FillRectCmd` | `FillRectCmd(Vector2 pos, Vector2 size, Color color, float cornerRadius = 0f)` | `YamaEngine/UI/CanvasRenderer.cs` | 48 |
| `FillRoundedRect` | `CanvasRenderer` | `void FillRoundedRect(Vector2 position, Vector2 size, float cornerRadius, Color color)` | `YamaEngine/UI/CanvasRenderer.cs` | 316 |
| `Filled` | `DrawCommand` | `bool Filled` | `YamaEngine/UI/CanvasItemDraw.cs` | 56 |
| `FindChild` | `PanelWidget` | `override Widget? FindChild(string name)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 581 |
| `FindChild` | `Widget` | `virtual Widget? FindChild(string name)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 528 |
| `FindChild` | `WidgetBase` | `WidgetBase? FindChild(string name)` | `YamaEngine/UI/WidgetBase.cs` | 307 |
| `FindWidgetByName` | `WidgetTree` | `WidgetBase FindWidgetByName(string name)` | `YamaEngine/UI/WidgetSystem.cs` | 116 |
| `Finished` | `Tween` | `event Action? Finished` | `YamaEngine/UI/Tween.cs` | 112 |
| `FinishedCount` | `AnimatedSprite2D` | `int FinishedCount` | `YamaEngine/UI/Sprite2D.cs` | 250 |
| `FinishedCount` | `Tween` | `int FinishedCount` | `YamaEngine/UI/Tween.cs` | 131 |
| `Fixed` | `UnitType` | `static RowDefinition Fixed(float pixels)` | `YamaEngine/UI/WidgetPanels.cs` | 353 |
| `Fixed` | `UnitType` | `static ColumnDefinition Fixed(float pixels)` | `YamaEngine/UI/WidgetPanels.cs` | 371 |
| `FlipH` | `Sprite2D` | `bool FlipH` | `YamaEngine/UI/Sprite2D.cs` | 33 |
| `FlipV` | `Sprite2D` | `bool FlipV` | `YamaEngine/UI/Sprite2D.cs` | 36 |
| `FloorNormal` | `KinematicBody2D` | `Vector2 FloorNormal` | `YamaEngine/UI/KinematicBody2D.cs` | 79 |
| `Flush` | `UmgRenderer` | `void Flush(RHIViewport viewport)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1812 |
| `FocusGained` | `WidgetBase` | `event Action<WidgetBase>? FocusGained` | `YamaEngine/UI/WidgetBase.cs` | 195 |
| `FocusLost` | `WidgetBase` | `event Action<WidgetBase>? FocusLost` | `YamaEngine/UI/WidgetBase.cs` | 196 |
| `FocusNextWidget` | `WidgetSystem` | `void FocusNextWidget()` | `YamaEngine/UI/WidgetSystem.cs` | 304 |
| `FocusPreviousWidget` | `WidgetSystem` | `void FocusPreviousWidget()` | `YamaEngine/UI/WidgetSystem.cs` | 315 |
| `FocusedWidget` | `WidgetEventSystem` | `Widget? FocusedWidget` | `YamaEngine/UI/UmgWidgetSystem.cs` | 259 |
| `FocusedWidget` | `WidgetSystem` | `WidgetBase FocusedWidget` | `YamaEngine/UI/WidgetSystem.cs` | 179 |
| `FollowViewportEnabled` | `CanvasLayerReal` | `bool FollowViewportEnabled` | `YamaEngine/UI/CanvasLayer.cs` | 76 |
| `FollowViewportScale` | `CanvasLayerReal` | `float FollowViewportScale` | `YamaEngine/UI/CanvasLayer.cs` | 79 |
| `FontName` | `Button` | `string FontName` | `YamaEngine/UI/WidgetControls.cs` | 238 |
| `FontName` | `DrawTextCmd` | `string FontName = "Default"` | `YamaEngine/UI/CanvasRenderer.cs` | 85 |
| `FontName` | `EditableTextBox` | `string FontName` | `YamaEngine/UI/WidgetControls.cs` | 573 |
| `FontName` | `SDFFontAtlas` | `string FontName = "Default"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1393 |
| `FontName` | `SlateFontInfo` | `string FontName = "Default"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 99 |
| `FontName` | `TextBlock` | `string FontName` | `YamaEngine/UI/WidgetControls.cs` | 21 |
| `FontSize` | `Button` | `float FontSize` | `YamaEngine/UI/WidgetControls.cs` | 237 |
| `FontSize` | `CheckBox` | `float FontSize` | `YamaEngine/UI/WidgetControls.cs` | 1096 |
| `FontSize` | `ComboBox` | `float FontSize` | `YamaEngine/UI/WidgetControls.cs` | 1209 |
| `FontSize` | `DrawTextCmd` | `float FontSize = 14f` | `YamaEngine/UI/CanvasRenderer.cs` | 83 |
| `FontSize` | `EditableTextBox` | `float FontSize` | `YamaEngine/UI/WidgetControls.cs` | 574 |
| `FontSize` | `FontAtlas` | `float FontSize = 14f` | `YamaEngine/UI/UIRendererReal.cs` | 651 |
| `FontSize` | `TextBlock` | `float FontSize` | `YamaEngine/UI/WidgetControls.cs` | 22 |
| `FontSize` | `TextBox` | `float FontSize = 14; public int MaxLength = 256` | `YamaEngine/UI/TextBox.cs` | 32 |
| `ForegroundColor` | `SlateStyle` | `Color ForegroundColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 126 |
| `Fps` | `SpriteFrames` | `float Fps` | `YamaEngine/UI/Sprite2D.cs` | 104 |
| `FrameCount` | `AnimatedSprite2D` | `int FrameCount` | `YamaEngine/UI/Sprite2D.cs` | 244 |
| `FrameIndex` | `AnimatedSprite2D` | `int FrameIndex` | `YamaEngine/UI/Sprite2D.cs` | 241 |
| `Frames` | `SpriteFrames` | `List<SpriteFrame> Frames` | `YamaEngine/UI/Sprite2D.cs` | 103 |
| `Friction` | `RigidBody2D` | `float Friction` | `YamaEngine/UI/RigidBody2D.cs` | 40 |
| `From` | `AnimationTrack` | `float From` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1291 |
| `From` | `TweenStep` | `float From` | `YamaEngine/UI/Tween.cs` | 68 |
| `FromSRGB` | `Color` | `static Color FromSRGB(byte r, byte g, byte b, byte a = 255)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 52 |
| `GenerateArc` | `UIVertexGenerator` | `static void GenerateArc(` | `YamaEngine/UI/UIRendererReal.cs` | 317 |
| `GenerateCircle` | `UIVertexGenerator` | `static void GenerateCircle(` | `YamaEngine/UI/UIRendererReal.cs` | 245 |
| `GenerateEllipse` | `UIVertexGenerator` | `static void GenerateEllipse(` | `YamaEngine/UI/UIRendererReal.cs` | 281 |
| `GenerateLine` | `UIVertexGenerator` | `static void GenerateLine(` | `YamaEngine/UI/UIRendererReal.cs` | 367 |
| `GeneratePath` | `UIVertexGenerator` | `static void GeneratePath(` | `YamaEngine/UI/UIRendererReal.cs` | 399 |
| `GeneratePolygon` | `UIVertexGenerator` | `static void GeneratePolygon(` | `YamaEngine/UI/UIRendererReal.cs` | 476 |
| `GenerateQuad` | `UIVertexGenerator` | `static void GenerateQuad(` | `YamaEngine/UI/UIRendererReal.cs` | 133 |
| `GenerateQuad` | `UIVertexGenerator` | `static void GenerateQuad(` | `YamaEngine/UI/UIRendererReal.cs` | 153 |
| `GenerateRoundedRect` | `UIVertexGenerator` | `static void GenerateRoundedRect(` | `YamaEngine/UI/UIRendererReal.cs` | 170 |
| `GetAllCanvases` | `EcsUIBridge` | `IEnumerable<CanvasPanelWidget> GetAllCanvases()` | `YamaEngine/UI/EcsUIBridge.cs` | 259 |
| `GetAllChildren` | `WidgetBase` | `List<WidgetBase> GetAllChildren()` | `YamaEngine/UI/WidgetBase.cs` | 318 |
| `GetAnimationFps` | `SpriteFrames` | `float GetAnimationFps(string name)` | `YamaEngine/UI/Sprite2D.cs` | 169 |
| `GetAnimationLoop` | `SpriteFrames` | `bool GetAnimationLoop(string name)` | `YamaEngine/UI/Sprite2D.cs` | 172 |
| `GetAnimationNames` | `SpriteFrames` | `IReadOnlyList<string> GetAnimationNames()` | `YamaEngine/UI/Sprite2D.cs` | 147 |
| `GetAutoTileMask` | `TileMapAutotileExtensions` | `static TileNeighbor GetAutoTileMask(` | `YamaEngine/UI/TileMapAutotile.cs` | 148 |
| `GetAutoTileRules` | `TileMapAutotileExtensions` | `static AutoTileRules? GetAutoTileRules(this TileMap map)` | `YamaEngine/UI/TileMapAutotile.cs` | 136 |
| `GetBatch` | `UIBatchManager` | `UIBatch GetBatch(int materialId, int textureId, string texName, int blend, bool transparent)` | `YamaEngine/UI/UIRendererReal.cs` | 1383 |
| `GetCachedRefCount` | `GodotResourceLoader` | `int GetCachedRefCount(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 150 |
| `GetCanvas` | `EcsUIBridge` | `CanvasPanelWidget? GetCanvas(int entityId)` | `YamaEngine/UI/EcsUIBridge.cs` | 252 |
| `GetCanvases` | `WidgetSystem` | `List<CanvasPanel> GetCanvases()` | `YamaEngine/UI/WidgetSystem.cs` | 241 |
| `GetCell` | `TileMap` | `int GetCell(int layer, Vector2I coords)` | `YamaEngine/UI/TileMap.cs` | 111 |
| `GetCenter` | `Camera2D` | `Vector2 GetCenter()` | `YamaEngine/UI/Sprite2D.cs` | 440 |
| `GetCenterGlobal` | `Sprite2D` | `Vector2 GetCenterGlobal()` | `YamaEngine/UI/Sprite2D.cs` | 47 |
| `GetChildIndex` | `WidgetBase` | `int GetChildIndex(WidgetBase child)` | `YamaEngine/UI/WidgetBase.cs` | 334 |
| `GetChildPosition` | `UnitType` | `(int row, int col) GetChildPosition(WidgetBase child)` | `YamaEngine/UI/WidgetPanels.cs` | 397 |
| `GetClipMode` | `CanvasItemClipExtensions` | `static ClipMode GetClipMode(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 88 |
| `GetClipRect` | `CanvasItemClipExtensions` | `static ClipRect? GetClipRect(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 98 |
| `GetCommands` | `CanvasRenderer` | `IReadOnlyList<DrawCmd> GetCommands()` | `YamaEngine/UI/CanvasRenderer.cs` | 384 |
| `GetCurrentClip` | `UIRendererReal` | `UIClipRect GetCurrentClip()` | `YamaEngine/UI/UIRendererReal.cs` | 1560 |
| `GetDrawOrder` | `WidgetBase` | `virtual float GetDrawOrder()` | `YamaEngine/UI/WidgetBase.cs` | 500 |
| `GetEffectiveModulate` | `CanvasItem2D` | `Vector4 GetEffectiveModulate()` | `YamaEngine/UI/Node2D.cs` | 96 |
| `GetEffectiveVisibleRect` | `CanvasItemClipExtensions` | `static Rect2? GetEffectiveVisibleRect(this Node2D node)` | `YamaEngine/UI/CanvasItemClip.cs` | 217 |
| `GetFinalRect` | `UILayoutEngine` | `UIRect GetFinalRect(RectTransform transform)` | `YamaEngine/UI/UILayoutReal.cs` | 512 |
| `GetFlexibleSize` | `LayoutUtility` | `static float GetFlexibleSize(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1075 |
| `GetFont` | `UIRendererReal` | `FontAtlas GetFont(string name)` | `YamaEngine/UI/UIRendererReal.cs` | 1510 |
| `GetFrameCount` | `SpriteFrames` | `int GetFrameCount(string name)` | `YamaEngine/UI/Sprite2D.cs` | 175 |
| `GetFrameRegion` | `SpriteFrames` | `Rect2 GetFrameRegion(string name, int index)` | `YamaEngine/UI/Sprite2D.cs` | 207 |
| `GetGlobalCenter` | `Shape2D` | `Vector2 GetGlobalCenter(Vector2 areaGlobalPos)` | `YamaEngine/UI/Area2D.cs` | 29 |
| `GetGlobalClipRect` | `CanvasItemClipExtensions` | `static Rect2? GetGlobalClipRect(this Node2D node)` | `YamaEngine/UI/CanvasItemClip.cs` | 127 |
| `GetGlobalVisibilityRect` | `CanvasItemClipExtensions` | `static Rect2 GetGlobalVisibilityRect(this Node2D node)` | `YamaEngine/UI/CanvasItemClip.cs` | 154 |
| `GetGlyph` | `FontAtlas` | `FontGlyph GetGlyph(char c)` | `YamaEngine/UI/UIRendererReal.cs` | 1017 |
| `GetHashCode` | `Vector2I` | `override int GetHashCode()` | `YamaEngine/UI/TileMap.cs` | 188 |
| `GetKerning` | `FontAtlas` | `float GetKerning(char left, char right)` | `YamaEngine/UI/UIRendererReal.cs` | 1026 |
| `GetLayerByName` | `CanvasLayerStack` | `CanvasLayerReal? GetLayerByName(string name)` | `YamaEngine/UI/CanvasLayer.cs` | 205 |
| `GetLayerByValue` | `CanvasLayerStack` | `CanvasLayerReal? GetLayerByValue(int layerValue)` | `YamaEngine/UI/CanvasLayer.cs` | 197 |
| `GetLayoutDepth` | `LayoutUtility` | `static int GetLayoutDepth(RectTransform node)` | `YamaEngine/UI/UILayoutReal.cs` | 1134 |
| `GetMinHeight` | `LayoutUtility` | `static float GetMinHeight(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1054 |
| `GetMinWidth` | `LayoutUtility` | `static float GetMinWidth(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1047 |
| `GetParticles` | `CPUParticles2D` | `IReadOnlyList<Particle2D> GetParticles()` | `YamaEngine/UI/CPUParticles2D.cs` | 145 |
| `GetPivotWorldPosition` | `RectTransform` | `Vector2 GetPivotWorldPosition()` | `YamaEngine/UI/UILayoutReal.cs` | 256 |
| `GetPreferredSizeHeight` | `LayoutUtility` | `static float GetPreferredSizeHeight(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1068 |
| `GetPreferredSizeWidth` | `LayoutUtility` | `static float GetPreferredSizeWidth(RectTransform rect)` | `YamaEngine/UI/UILayoutReal.cs` | 1061 |
| `GetRect` | `RectTransform` | `UIRect GetRect()` | `YamaEngine/UI/UILayoutReal.cs` | 206 |
| `GetRenderOrder` | `CanvasLayerStack` | `List<string> GetRenderOrder()` | `YamaEngine/UI/CanvasLayer.cs` | 216 |
| `GetRenderOrder` | `SceneTree2D` | `List<CanvasItem2D> GetRenderOrder()` | `YamaEngine/UI/Node2D.cs` | 265 |
| `GetScreenRect` | `WidgetBase` | `virtual Rectangle GetScreenRect()` | `YamaEngine/UI/WidgetBase.cs` | 400 |
| `GetShaderParameter` | `ShaderMaterial` | `object? GetShaderParameter(string name)` | `YamaEngine/UI/ShaderMaterial.cs` | 116 |
| `GetShapeGlobalCenter` | `Area2D` | `Vector2 GetShapeGlobalCenter()` | `YamaEngine/UI/Area2D.cs` | 163 |
| `GetSimplePath` | `Navigation2D` | `List<Vector2> GetSimplePath(` | `YamaEngine/UI/Navigation2D.cs` | 138 |
| `GetSlideCollision` | `KinematicBody2D` | `SlideCollision? GetSlideCollision(int i)` | `YamaEngine/UI/KinematicBody2D.cs` | 202 |
| `GetSlideCount` | `KinematicBody2D` | `int GetSlideCount` | `YamaEngine/UI/KinematicBody2D.cs` | 199 |
| `GetSortedRoots` | `WidgetTree` | `List<WidgetBase> GetSortedRoots()` | `YamaEngine/UI/WidgetSystem.cs` | 91 |
| `GetStats` | `UIRendererReal` | `string GetStats()` | `YamaEngine/UI/UIRendererReal.cs` | 1687 |
| `GetStats` | `WidgetSystem` | `string GetStats()` | `YamaEngine/UI/WidgetSystem.cs` | 676 |
| `GetStatsSummary` | `UmgRoot` | `string GetStatsSummary()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2020 |
| `GetTargetPosition` | `Camera2D` | `Vector2 GetTargetPosition()` | `YamaEngine/UI/Sprite2D.cs` | 391 |
| `GetText` | `YamaClipboard` | `static string GetText()` | `YamaEngine/UI/TextBox.cs` | 24 |
| `GetTile` | `TileSet` | `Tile? GetTile(int id)` | `YamaEngine/UI/TileMap.cs` | 58 |
| `GetTotalChildCount` | `LayoutUtility` | `static int GetTotalChildCount(RectTransform node)` | `YamaEngine/UI/UILayoutReal.cs` | 1147 |
| `GetTotalWidgetCount` | `WidgetTree` | `int GetTotalWidgetCount()` | `YamaEngine/UI/WidgetSystem.cs` | 99 |
| `GetTransform` | `CanvasLayerReal` | `Matrix3x2 GetTransform(ViewportReal? viewport = null)` | `YamaEngine/UI/CanvasLayer.cs` | 120 |
| `GetUniformType` | `Shader` | `ShaderUniformType? GetUniformType(string name)` | `YamaEngine/UI/ShaderMaterial.cs` | 64 |
| `GetUsedCells` | `TileMap` | `List<Vector2I> GetUsedCells(int layer)` | `YamaEngine/UI/TileMap.cs` | 142 |
| `GetUsedCellsCount` | `TileMap` | `int GetUsedCellsCount(int layer)` | `YamaEngine/UI/TileMap.cs` | 128 |
| `GetVisibilityRect` | `CanvasItemClipExtensions` | `static VisibilityRect? GetVisibilityRect(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 107 |
| `GetVisibleBounds` | `Camera2D` | `(float minX, float minY, float maxX, float maxY) GetVisibleBounds()` | `YamaEngine/UI/Sprite2D.cs` | 479 |
| `GetVisibleLayers` | `CanvasLayerStack` | `List<CanvasLayerReal> GetVisibleLayers()` | `YamaEngine/UI/CanvasLayer.cs` | 188 |
| `GetWeight` | `RigidBody2D` | `float GetWeight(Vector2 gravity)` | `YamaEngine/UI/RigidBody2D.cs` | 101 |
| `GetWorldCenter` | `RectTransform` | `Vector2 GetWorldCenter()` | `YamaEngine/UI/UILayoutReal.cs` | 235 |
| `GetWorldDrawCommands` | `CanvasItem2D` | `List<DrawCommand> GetWorldDrawCommands()` | `YamaEngine/UI/Node2D.cs` | 127 |
| `GlobalPosition` | `Node2D` | `Vector2 GlobalPosition` | `YamaEngine/UI/Node2D.cs` | 201 |
| `GlobalTransform` | `Node2D` | `Matrix3x2 GlobalTransform` | `YamaEngine/UI/Node2D.cs` | 188 |
| `GlobalX` | `WidgetBase` | `float GlobalX` | `YamaEngine/UI/WidgetBase.cs` | 139 |
| `GlobalY` | `WidgetBase` | `float GlobalY` | `YamaEngine/UI/WidgetBase.cs` | 141 |
| `GodotResourceLoader` | `GodotResourceLoader` | `GodotResourceLoader(IResourceBackend backend)` | `YamaEngine/UI/GodotResourceLoader.cs` | 111 |
| `GradientAngle` | `SlateBrush` | `float GradientAngle = 90f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 85 |
| `GradientEnd` | `SlateBrush` | `Color GradientEnd = Color.Gray` | `YamaEngine/UI/UmgWidgetSystem.cs` | 83 |
| `GradientStart` | `SlateBrush` | `Color GradientStart = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 82 |
| `Gravity` | `CPUParticles2D` | `Vector2 Gravity` | `YamaEngine/UI/CPUParticles2D.cs` | 118 |
| `Gravity` | `RigidBodyWorld` | `Vector2 Gravity` | `YamaEngine/UI/RigidBody2D.cs` | 232 |
| `GravityScale` | `RigidBody2D` | `float GravityScale` | `YamaEngine/UI/RigidBody2D.cs` | 31 |
| `GridPanel` | `UnitType` | `GridPanel()` | `YamaEngine/UI/WidgetPanels.cs` | 384 |
| `HalfHeight` | `Camera2D` | `float HalfHeight` | `YamaEngine/UI/Sprite2D.cs` | 473 |
| `HalfHeight` | `RectangleShape2D` | `float HalfHeight` | `YamaEngine/UI/Area2D.cs` | 57 |
| `HalfWidth` | `Camera2D` | `float HalfWidth` | `YamaEngine/UI/Sprite2D.cs` | 470 |
| `HalfWidth` | `RectangleShape2D` | `float HalfWidth` | `YamaEngine/UI/Area2D.cs` | 54 |
| `HandleCharInput` | `InputFieldWidget` | `override void HandleCharInput(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 861 |
| `HandleCharInput` | `UmgRoot` | `bool HandleCharInput(char c)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2017 |
| `HandleCharInput` | `Widget` | `virtual void HandleCharInput(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 516 |
| `HandleClick` | `ButtonWidget` | `override void HandleClick(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1000 |
| `HandleClick` | `CheckBoxWidget` | `override void HandleClick(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 745 |
| `HandleClick` | `ComboBoxWidget` | `override void HandleClick(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 924 |
| `HandleClick` | `InputFieldWidget` | `override void HandleClick(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 857 |
| `HandleClick` | `Widget` | `virtual void HandleClick(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 510 |
| `HandleDrag` | `Widget` | `virtual void HandleDrag(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 519 |
| `HandleFocusLost` | `Widget` | `virtual void HandleFocusLost(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 518 |
| `HandleFocusReceived` | `Widget` | `virtual void HandleFocusReceived(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 517 |
| `HandleKeyDown` | `InputFieldWidget` | `override void HandleKeyDown(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 870 |
| `HandleKeyDown` | `UmgRoot` | `bool HandleKeyDown(int keyCode)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2016 |
| `HandleKeyDown` | `Widget` | `virtual void HandleKeyDown(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 515 |
| `HandleMouseDown` | `ButtonWidget` | `override void HandleMouseDown(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 998 |
| `HandleMouseDown` | `SliderWidget` | `override void HandleMouseDown(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 788 |
| `HandleMouseDown` | `UmgRoot` | `bool HandleMouseDown(Vector2 pos, MouseButton button)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2012 |
| `HandleMouseDown` | `Widget` | `virtual void HandleMouseDown(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 508 |
| `HandleMouseEnter` | `ButtonWidget` | `override void HandleMouseEnter(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 996 |
| `HandleMouseEnter` | `Widget` | `virtual void HandleMouseEnter(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 512 |
| `HandleMouseLeave` | `ButtonWidget` | `override void HandleMouseLeave(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 997 |
| `HandleMouseLeave` | `Widget` | `virtual void HandleMouseLeave(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 513 |
| `HandleMouseMove` | `SliderWidget` | `override void HandleMouseMove(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 795 |
| `HandleMouseMove` | `UmgRoot` | `void HandleMouseMove(Vector2 pos)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2014 |
| `HandleMouseMove` | `Widget` | `virtual void HandleMouseMove(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 511 |
| `HandleMouseUp` | `ButtonWidget` | `override void HandleMouseUp(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 999 |
| `HandleMouseUp` | `SliderWidget` | `override void HandleMouseUp(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 794 |
| `HandleMouseUp` | `UmgRoot` | `bool HandleMouseUp(Vector2 pos, MouseButton button)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2013 |
| `HandleMouseUp` | `Widget` | `virtual void HandleMouseUp(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 509 |
| `HandleMouseWheel` | `ScrollBoxWidget` | `override void HandleMouseWheel(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1129 |
| `HandleMouseWheel` | `UmgRoot` | `void HandleMouseWheel(Vector2 pos, float delta)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2015 |
| `HandleMouseWheel` | `Widget` | `virtual void HandleMouseWheel(WidgetEventArgs e)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 514 |
| `HandleSize` | `SliderWidget` | `float HandleSize = 12f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 784 |
| `HasAnimation` | `SpriteFrames` | `bool HasAnimation(string name)` | `YamaEngine/UI/Sprite2D.cs` | 114 |
| `HasCached` | `GodotResourceLoader` | `bool HasCached(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 147 |
| `HasCell` | `TileMap` | `bool HasCell(int layer, Vector2I coords)` | `YamaEngine/UI/TileMap.cs` | 135 |
| `HasClip` | `DrawElement` | `bool HasClip` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1521 |
| `HasClip` | `PaintContext` | `bool HasClip` | `YamaEngine/UI/WidgetBase.cs` | 92 |
| `HasClip` | `UmgPaintContext` | `bool HasClip` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1558 |
| `HasFocus` | `TextBox` | `bool HasFocus` | `YamaEngine/UI/TextBox.cs` | 35 |
| `HasSelection` | `EditableTextBox` | `bool HasSelection` | `YamaEngine/UI/WidgetControls.cs` | 585 |
| `HasSerializer` | `ResourceSaver` | `bool HasSerializer(string resourceType)` | `YamaEngine/UI/ResourceSaver.cs` | 83 |
| `HasShaderParameter` | `ShaderMaterial` | `bool HasShaderParameter(string name)` | `YamaEngine/UI/ShaderMaterial.cs` | 128 |
| `HasTile` | `TileSet` | `bool HasTile(int id)` | `YamaEngine/UI/TileMap.cs` | 64 |
| `HasUniform` | `Shader` | `bool HasUniform(string name)` | `YamaEngine/UI/ShaderMaterial.cs` | 61 |
| `Height` | `AdvancedUIRect` | `readonly float Height` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 12 |
| `Height` | `CapsuleShape2D` | `float Height` | `YamaEngine/UI/Area2D.cs` | 76 |
| `Height` | `Navigation2D` | `int Height` | `YamaEngine/UI/Navigation2D.cs` | 32 |
| `Height` | `Rect2` | `float Height` | `YamaEngine/UI/Sprite2D.cs` | 57 |
| `Height` | `Rectangle` | `float X, Y, Width, Height` | `YamaEngine/UI/WidgetBase.cs` | 520 |
| `Height` | `UIClipRect` | `float X, Y, Width, Height` | `YamaEngine/UI/UIRendererReal.cs` | 1426 |
| `Height` | `UIRect` | `float X, Y, Width, Height` | `YamaEngine/UI/UILayoutReal.cs` | 64 |
| `Height` | `WidgetBase` | `float Height` | `YamaEngine/UI/WidgetBase.cs` | 133 |
| `HitTest` | `WidgetEventSystem` | `Widget? HitTest(Widget widget, Vector2 point)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 377 |
| `HitTest` | `WidgetSystem` | `HitTestResult HitTest(Vector2 screenPosition, WidgetBase root = null)` | `YamaEngine/UI/WidgetSystem.cs` | 350 |
| `HitTestResult` | `HitTestResult` | `HitTestResult(WidgetBase widget, Vector2 localPos, float distance = 0)` | `YamaEngine/UI/WidgetSystem.cs` | 28 |
| `Horizontal` | `Alignment` | `float Horizontal` | `YamaEngine/UI/UmgWidgetSystem.cs` | 198 |
| `HorizontalAlignment` | `TextBlock` | `HAlign HorizontalAlignment` | `YamaEngine/UI/WidgetControls.cs` | 30 |
| `HorizontalAlignment` | `WidgetSlot` | `HAlign HorizontalAlignment = HAlign.Fill` | `YamaEngine/UI/UmgWidgetSystem.cs` | 620 |
| `HorizontalBox` | `DistributionMode` | `HorizontalBox()` | `YamaEngine/UI/WidgetPanels.cs` | 115 |
| `HorizontalFit` | `ContentSizeFitter` | `UIFitMode HorizontalFit = UIFitMode.PreferredSize` | `YamaEngine/UI/UILayoutReal.cs` | 977 |
| `Hover` | `WidgetBase` | `event Action<WidgetBase>? Hover` | `YamaEngine/UI/WidgetBase.cs` | 198 |
| `HoveredColor` | `Button` | `Color HoveredColor` | `YamaEngine/UI/WidgetControls.cs` | 207 |
| `HoveredItemColor` | `ComboBox` | `Color HoveredItemColor` | `YamaEngine/UI/WidgetControls.cs` | 1206 |
| `HoveredTextColor` | `TextBlockButton` | `Color HoveredTextColor` | `YamaEngine/UI/WidgetControls.cs` | 393 |
| `HoveredTexture` | `Button` | `string HoveredTexture` | `YamaEngine/UI/WidgetControls.cs` | 212 |
| `HoveredTexture` | `ImageButton` | `string HoveredTexture` | `YamaEngine/UI/WidgetControls.cs` | 470 |
| `HoveredTint` | `ImageButton` | `Color HoveredTint` | `YamaEngine/UI/WidgetControls.cs` | 474 |
| `HoveredWidget` | `WidgetSystem` | `WidgetBase HoveredWidget` | `YamaEngine/UI/WidgetSystem.cs` | 182 |
| `Icon` | `ImageButton` | `readonly Image Icon` | `YamaEngine/UI/WidgetControls.cs` | 467 |
| `Id` | `AdvancedUIEventRouter` | `string Id = ""` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 241 |
| `Id` | `Tile` | `int Id` | `YamaEngine/UI/TileMap.cs` | 25 |
| `IdPath` | `Navigation2D` | `List<(int X, int Y)> IdPath(int startX, int startY, int endX, int endY)` | `YamaEngine/UI/Navigation2D.cs` | 79 |
| `IgnoreCameraZoom` | `ParallaxBackground` | `bool IgnoreCameraZoom` | `YamaEngine/UI/Parallax2D.cs` | 95 |
| `Image` | `Image` | `Image()` | `YamaEngine/UI/WidgetControls.cs` | 145 |
| `ImageButton` | `ImageButton` | `ImageButton()` | `YamaEngine/UI/WidgetControls.cs` | 482 |
| `ImageSize` | `Button` | `Vector2 ImageSize` | `YamaEngine/UI/WidgetControls.cs` | 242 |
| `ImageTextSpacing` | `Button` | `float ImageTextSpacing` | `YamaEngine/UI/WidgetControls.cs` | 243 |
| `ImageTexture` | `Button` | `string ImageTexture` | `YamaEngine/UI/WidgetControls.cs` | 241 |
| `IndeterminateColor` | `CheckBox` | `Color IndeterminateColor` | `YamaEngine/UI/WidgetControls.cs` | 1100 |
| `IndexCount` | `DrawElement` | `int IndexCount` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1516 |
| `IndexCount` | `UIBatch` | `int IndexCount` | `YamaEngine/UI/UIRendererReal.cs` | 1321 |
| `IndexStart` | `DrawElement` | `int IndexStart` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1515 |
| `Indices` | `GlyphRenderer` | `List<ushort> Indices` | `YamaEngine/UI/UIRendererReal.cs` | 1048 |
| `Indices` | `UIRendererReal` | `IReadOnlyList<ushort> Indices` | `YamaEngine/UI/UIRendererReal.cs` | 1498 |
| `Inertia` | `RigidBody2D` | `float Inertia` | `YamaEngine/UI/RigidBody2D.cs` | 66 |
| `Inertia` | `ScrollDirection` | `bool Inertia` | `YamaEngine/UI/WidgetPanels.cs` | 564 |
| `InertiaDeceleration` | `ScrollDirection` | `float InertiaDeceleration` | `YamaEngine/UI/WidgetPanels.cs` | 565 |
| `InertiaOverride` | `RigidBody2D` | `float InertiaOverride` | `YamaEngine/UI/RigidBody2D.cs` | 60 |
| `Inflate` | `Rectangle` | `Rectangle Inflate(float dx, float dy)` | `YamaEngine/UI/WidgetBase.cs` | 554 |
| `InitialVelocityMax` | `CPUParticles2D` | `float InitialVelocityMax` | `YamaEngine/UI/CPUParticles2D.cs` | 115 |
| `InitialVelocityMin` | `CPUParticles2D` | `float InitialVelocityMin` | `YamaEngine/UI/CPUParticles2D.cs` | 114 |
| `Initialize` | `UmgRenderer` | `void Initialize(RHIDevice device, RHICommandList cmdList)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1593 |
| `Initialize` | `UmgRoot` | `void Initialize(RHIDevice device, int width, int height)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1944 |
| `Initialize` | `WidgetBase` | `void Initialize()` | `YamaEngine/UI/WidgetBase.cs` | 228 |
| `Initialize` | `WidgetSystem` | `void Initialize(float viewportWidth, float viewportHeight)` | `YamaEngine/UI/WidgetSystem.cs` | 214 |
| `InsertFrame` | `SpriteFrames` | `SpriteFrames InsertFrame(string name, int index, Rect2 region, float duration = 0.1f)` | `YamaEngine/UI/Sprite2D.cs` | 178 |
| `InsertText` | `EditableTextBox` | `void InsertText(string text)` | `YamaEngine/UI/WidgetControls.cs` | 760 |
| `Instance` | `WidgetSystem` | `static WidgetSystem Instance` | `YamaEngine/UI/WidgetSystem.cs` | 170 |
| `IntegrateGravity` | `RigidBody2D` | `void IntegrateGravity(Vector2 gravity, float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 167 |
| `IntegratePosition` | `RigidBody2D` | `void IntegratePosition(float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 173 |
| `IntegrateRotation` | `RigidBody2D` | `void IntegrateRotation(float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 147 |
| `Intersect` | `CanvasItemClipExtensions` | `static Rect2? Intersect(Rect2 a, Rect2 b)` | `YamaEngine/UI/CanvasItemClip.cs` | 203 |
| `Intersect` | `Rectangle` | `Rectangle Intersect(Rectangle other)` | `YamaEngine/UI/WidgetBase.cs` | 544 |
| `Intersect` | `UIClipRect` | `static UIClipRect Intersect(UIClipRect a, UIClipRect b)` | `YamaEngine/UI/UIRendererReal.cs` | 1437 |
| `Invalid` | `HitTestResult` | `static readonly HitTestResult Invalid = default` | `YamaEngine/UI/WidgetSystem.cs` | 26 |
| `InvalidateChildren` | `RectTransform` | `void InvalidateChildren()` | `YamaEngine/UI/UILayoutReal.cs` | 347 |
| `IsChecked` | `CheckBox` | `bool IsChecked` | `YamaEngine/UI/WidgetControls.cs` | 1088 |
| `IsChecked` | `CheckBoxWidget` | `bool IsChecked` | `YamaEngine/UI/UmgWidgetSystem.cs` | 736 |
| `IsClippedByAncestors` | `CanvasItemClipExtensions` | `static bool IsClippedByAncestors(this CanvasItem2D item)` | `YamaEngine/UI/CanvasItemClip.cs` | 168 |
| `IsConstructed` | `WidgetBase` | `bool IsConstructed` | `YamaEngine/UI/WidgetBase.cs` | 112 |
| `IsDestroyed` | `WidgetBase` | `bool IsDestroyed` | `YamaEngine/UI/WidgetBase.cs` | 115 |
| `IsDirty` | `RectTransform` | `bool IsDirty` | `YamaEngine/UI/UILayoutReal.cs` | 164 |
| `IsDirty` | `ShaderMaterial` | `bool IsDirty` | `YamaEngine/UI/ShaderMaterial.cs` | 102 |
| `IsDragging` | `SliderWidget` | `bool IsDragging` | `YamaEngine/UI/UmgWidgetSystem.cs` | 785 |
| `IsDropdownOpen` | `ComboBoxWidget` | `bool IsDropdownOpen` | `YamaEngine/UI/UmgWidgetSystem.cs` | 920 |
| `IsEmpty` | `Rect2` | `bool IsEmpty` | `YamaEngine/UI/Sprite2D.cs` | 65 |
| `IsEnabled` | `Widget` | `bool IsEnabled` | `YamaEngine/UI/UmgWidgetSystem.cs` | 459 |
| `IsEnabled` | `WidgetBase` | `bool IsEnabled` | `YamaEngine/UI/WidgetBase.cs` | 161 |
| `IsHitTestVisible` | `WidgetBase` | `virtual bool IsHitTestVisible` | `YamaEngine/UI/WidgetBase.cs` | 487 |
| `IsHovered` | `Button` | `bool IsHovered` | `YamaEngine/UI/WidgetControls.cs` | 225 |
| `IsHovered` | `ButtonWidget` | `bool IsHovered` | `YamaEngine/UI/UmgWidgetSystem.cs` | 992 |
| `IsHovered` | `ImageButton` | `bool IsHovered` | `YamaEngine/UI/WidgetControls.cs` | 477 |
| `IsHovered` | `TextBlockButton` | `bool IsHovered` | `YamaEngine/UI/WidgetControls.cs` | 396 |
| `IsInBounds` | `Navigation2D` | `bool IsInBounds(int x, int y)` | `YamaEngine/UI/Navigation2D.cs` | 50 |
| `IsInitialized` | `WidgetBase` | `bool IsInitialized` | `YamaEngine/UI/WidgetBase.cs` | 113 |
| `IsLayoutDirty` | `WidgetTree` | `bool IsLayoutDirty` | `YamaEngine/UI/WidgetSystem.cs` | 50 |
| `IsMultiline` | `EditableTextBox` | `bool IsMultiline` | `YamaEngine/UI/WidgetControls.cs` | 570 |
| `IsOnCeiling` | `KinematicBody2D` | `bool IsOnCeiling` | `YamaEngine/UI/KinematicBody2D.cs` | 188 |
| `IsOnFloor` | `KinematicBody2D` | `bool IsOnFloor` | `YamaEngine/UI/KinematicBody2D.cs` | 174 |
| `IsOnWall` | `KinematicBody2D` | `bool IsOnWall` | `YamaEngine/UI/KinematicBody2D.cs` | 177 |
| `IsOpen` | `ComboBox` | `bool IsOpen` | `YamaEngine/UI/WidgetControls.cs` | 1213 |
| `IsPassword` | `EditableTextBox` | `bool IsPassword` | `YamaEngine/UI/WidgetControls.cs` | 569 |
| `IsPassword` | `InputFieldWidget` | `bool IsPassword` | `YamaEngine/UI/UmgWidgetSystem.cs` | 851 |
| `IsPlaying` | `WidgetAnimation` | `bool IsPlaying` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1307 |
| `IsPlaying` | `WidgetBase` | `bool IsPlaying` | `YamaEngine/UI/WidgetBase.cs` | 114 |
| `IsPointSolid` | `Navigation2D` | `bool IsPointSolid(int x, int y)` | `YamaEngine/UI/Navigation2D.cs` | 59 |
| `IsPressed` | `Button` | `bool IsPressed` | `YamaEngine/UI/WidgetControls.cs` | 226 |
| `IsPressed` | `ButtonWidget` | `bool IsPressed` | `YamaEngine/UI/UmgWidgetSystem.cs` | 993 |
| `IsPressed` | `ImageButton` | `bool IsPressed` | `YamaEngine/UI/WidgetControls.cs` | 478 |
| `IsPressed` | `TextBlockButton` | `bool IsPressed` | `YamaEngine/UI/WidgetControls.cs` | 397 |
| `IsPropagationStopped` | `UIEvent` | `bool IsPropagationStopped` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 216 |
| `IsRunning` | `Tween` | `bool IsRunning` | `YamaEngine/UI/Tween.cs` | 128 |
| `IsThreeState` | `CheckBox` | `bool IsThreeState` | `YamaEngine/UI/WidgetControls.cs` | 1093 |
| `IsTransparent` | `UIBatch` | `bool IsTransparent` | `YamaEngine/UI/UIRendererReal.cs` | 1327 |
| `IsValid` | `ClipRect` | `bool IsValid` | `YamaEngine/UI/CanvasItemClip.cs` | 51 |
| `IsValid` | `FontGlyph` | `bool IsValid` | `YamaEngine/UI/UIRendererReal.cs` | 623 |
| `IsValid` | `HitTestResult` | `bool IsValid` | `YamaEngine/UI/WidgetSystem.cs` | 24 |
| `IsValid` | `UIClipRect` | `bool IsValid` | `YamaEngine/UI/UIRendererReal.cs` | 1434 |
| `IsVertical` | `Slider` | `bool IsVertical` | `YamaEngine/UI/WidgetControls.cs` | 853 |
| `IsVisible` | `Widget` | `bool IsVisible` | `YamaEngine/UI/UmgWidgetSystem.cs` | 454 |
| `IsVisibleInTree` | `CanvasItem2D` | `bool IsVisibleInTree` | `YamaEngine/UI/Node2D.cs` | 35 |
| `Italic` | `RichTextSegment` | `bool Italic` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1441 |
| `Italic` | `SlateFontInfo` | `bool Italic` | `YamaEngine/UI/UmgWidgetSystem.cs` | 103 |
| `Italic` | `TextBlock` | `bool Italic` | `YamaEngine/UI/WidgetControls.cs` | 24 |
| `ItemHeight` | `ComboBox` | `float ItemHeight` | `YamaEngine/UI/WidgetControls.cs` | 1210 |
| `ItemHeight` | `ComboBoxWidget` | `float ItemHeight = 22f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 921 |
| `Items` | `Dropdown` | `string[] Items = Array.Empty<string>(); public int SelectedIndex = -1` | `YamaEngine/UI/ProgressBar.cs` | 29 |
| `KeyCode` | `WidgetEventArgs` | `int KeyCode` | `YamaEngine/UI/UmgWidgetSystem.cs` | 235 |
| `KeyDown` | `WidgetBase` | `event Action<WidgetBase, InputKey>? KeyDown` | `YamaEngine/UI/WidgetBase.cs` | 192 |
| `KeyUp` | `WidgetBase` | `event Action<WidgetBase, InputKey>? KeyUp` | `YamaEngine/UI/WidgetBase.cs` | 193 |
| `Keyframes` | `WidgetAnimationTrack` | `List<WidgetKeyframe> Keyframes` | `YamaEngine/UI/WidgetAnimation.cs` | 126 |
| `Kill` | `Tween` | `void Kill()` | `YamaEngine/UI/Tween.cs` | 230 |
| `Kind` | `AreaEventArgs` | `AreaEventKind Kind` | `YamaEngine/UI/Area2D.cs` | 96 |
| `Kind` | `CapsuleShape2D` | `override ShapeKind Kind` | `YamaEngine/UI/Area2D.cs` | 70 |
| `Kind` | `CircleShape2D` | `override ShapeKind Kind` | `YamaEngine/UI/Area2D.cs` | 39 |
| `Kind` | `RectangleShape2D` | `override ShapeKind Kind` | `YamaEngine/UI/Area2D.cs` | 51 |
| `Kind` | `Shape2D` | `abstract ShapeKind Kind` | `YamaEngine/UI/Area2D.cs` | 23 |
| `Kind` | `TweenStep` | `TweenStepKind Kind` | `YamaEngine/UI/Tween.cs` | 59 |
| `KinematicBody2D` | `KinematicBody2D` | `KinematicBody2D(string name = "KinematicBody2D") : base(name)` | `YamaEngine/UI/KinematicBody2D.cs` | 85 |
| `Label` | `CheckBoxWidget` | `string Label = string.Empty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 739 |
| `Label` | `TextBlockButton` | `readonly TextBlock Label` | `YamaEngine/UI/WidgetControls.cs` | 391 |
| `Label` | `Toggle` | `bool IsOn; public string Label = "Toggle"` | `YamaEngine/UI/ProgressBar.cs` | 6 |
| `LabelColor` | `CheckBoxWidget` | `Color LabelColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 741 |
| `LastFloorState` | `KinematicBody2D` | `CollisionNormal LastFloorState` | `YamaEngine/UI/KinematicBody2D.cs` | 73 |
| `LastValue` | `Binding` | `object? LastValue` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1191 |
| `Layer` | `CanvasLayerReal` | `int Layer` | `YamaEngine/UI/CanvasLayer.cs` | 61 |
| `Layer` | `ParallaxBackground` | `int Layer` | `YamaEngine/UI/Parallax2D.cs` | 80 |
| `LayerCount` | `ParallaxBackground` | `int LayerCount` | `YamaEngine/UI/Parallax2D.cs` | 100 |
| `LayerCount` | `TileMap` | `int LayerCount` | `YamaEngine/UI/TileMap.cs` | 79 |
| `LayerRoot` | `CanvasLayerReal` | `RectTransform? LayerRoot` | `YamaEngine/UI/CanvasLayer.cs` | 85 |
| `Layers` | `ParallaxBackground` | `IReadOnlyList<ParallaxLayer> Layers` | `YamaEngine/UI/Parallax2D.cs` | 103 |
| `LayoutDirty` | `WidgetBase` | `bool LayoutDirty` | `YamaEngine/UI/WidgetBase.cs` | 175 |
| `Left` | `UIRect` | `float Left` | `YamaEngine/UI/UILayoutReal.cs` | 72 |
| `Lerp` | `Color` | `static Color Lerp(Color a, Color b, float t)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 59 |
| `LetterSpacing` | `SlateFontInfo` | `float LetterSpacing` | `YamaEngine/UI/UmgWidgetSystem.cs` | 108 |
| `LetterSpacing` | `TextBlock` | `float LetterSpacing` | `YamaEngine/UI/WidgetControls.cs` | 35 |
| `Life` | `Particle2D` | `float Life` | `YamaEngine/UI/CPUParticles2D.cs` | 32 |
| `Lifetime` | `CPUParticles2D` | `float Lifetime` | `YamaEngine/UI/CPUParticles2D.cs` | 99 |
| `Light` | `SlateStyle` | `static SlateStyle Light` | `YamaEngine/UI/UmgWidgetSystem.cs` | 142 |
| `LimitBottom` | `Camera2D` | `float LimitBottom` | `YamaEngine/UI/Sprite2D.cs` | 364 |
| `LimitEnabled` | `Camera2D` | `bool LimitEnabled` | `YamaEngine/UI/Sprite2D.cs` | 352 |
| `LimitLeft` | `Camera2D` | `float LimitLeft` | `YamaEngine/UI/Sprite2D.cs` | 355 |
| `LimitRight` | `Camera2D` | `float LimitRight` | `YamaEngine/UI/Sprite2D.cs` | 361 |
| `LimitTop` | `Camera2D` | `float LimitTop` | `YamaEngine/UI/Sprite2D.cs` | 358 |
| `LineHeight` | `FontAtlas` | `float LineHeight = 16f` | `YamaEngine/UI/UIRendererReal.cs` | 642 |
| `LineSpacing` | `TextBlock` | `float LineSpacing` | `YamaEngine/UI/WidgetControls.cs` | 34 |
| `LinearVelocity` | `RigidBody2D` | `Vector2 LinearVelocity` | `YamaEngine/UI/RigidBody2D.cs` | 34 |
| `LinearVelocitySleepThreshold` | `RigidBody2D` | `float LinearVelocitySleepThreshold` | `YamaEngine/UI/RigidBody2D.cs` | 49 |
| `Link` | `RichTextSegment` | `string Link` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1443 |
| `LoadThreadedGetError` | `GodotResourceLoader` | `string? LoadThreadedGetError(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 222 |
| `LoadThreadedGetStatus` | `GodotResourceLoader` | `LoadThreadedStatus LoadThreadedGetStatus(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 218 |
| `LoadThreadedRequest` | `GodotResourceLoader` | `void LoadThreadedRequest(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 174 |
| `LoadThreadedTick` | `GodotResourceLoader` | `void LoadThreadedTick(bool completeAll = true)` | `YamaEngine/UI/GodotResourceLoader.cs` | 182 |
| `LocalMousePosition` | `WidgetEventArgs` | `Vector2 LocalMousePosition` | `YamaEngine/UI/UmgWidgetSystem.cs` | 232 |
| `LocalPosition` | `HitTestResult` | `Vector2 LocalPosition` | `YamaEngine/UI/WidgetSystem.cs` | 20 |
| `LocalRotation` | `RectTransform` | `float LocalRotation` | `YamaEngine/UI/UILayoutReal.cs` | 141 |
| `LocalScale` | `RectTransform` | `Vector2 LocalScale = Vector2.One` | `YamaEngine/UI/UILayoutReal.cs` | 144 |
| `LocalSize` | `LayoutGeometry` | `Vector2 LocalSize` | `YamaEngine/UI/UmgWidgetSystem.cs` | 216 |
| `LocalToAbsolute` | `WidgetBase` | `Vector2 LocalToAbsolute(Vector2 localPoint)` | `YamaEngine/UI/WidgetBase.cs` | 384 |
| `LocalToMap` | `TileMap` | `Vector2I LocalToMap(Vector2 localPos)` | `YamaEngine/UI/TileMap.cs` | 157 |
| `LocalToWorld` | `CanvasLayerReal` | `Vector2 LocalToWorld(Vector2 localPoint, ViewportReal? viewport = null)` | `YamaEngine/UI/CanvasLayer.cs` | 151 |
| `LocalToWorld` | `RectTransform` | `Vector2 LocalToWorld(Vector2 localPos)` | `YamaEngine/UI/UILayoutReal.cs` | 268 |
| `LocalTransform` | `Node2D` | `Matrix3x2 LocalTransform` | `YamaEngine/UI/Node2D.cs` | 176 |
| `LocalTransform` | `WidgetBase` | `Matrix4x4 LocalTransform` | `YamaEngine/UI/WidgetBase.cs` | 173 |
| `Loop` | `SpriteFrames` | `bool Loop` | `YamaEngine/UI/Sprite2D.cs` | 105 |
| `Loop` | `WidgetAnimation` | `bool Loop` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1305 |
| `LoopsLeft` | `Tween` | `int LoopsLeft` | `YamaEngine/UI/Tween.cs` | 134 |
| `MakeCurrent` | `Camera2D` | `void MakeCurrent()` | `YamaEngine/UI/Sprite2D.cs` | 431 |
| `MapToLocal` | `TileMap` | `Vector2 MapToLocal(Vector2I coords)` | `YamaEngine/UI/TileMap.cs` | 151 |
| `MapToWorld` | `TileMap` | `Vector2 MapToWorld(Vector2I coords)` | `YamaEngine/UI/TileMap.cs` | 172 |
| `Margin` | `SlateBrush` | `float Margin = 8f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 80 |
| `Margin` | `WidgetBase` | `Margins Margin` | `YamaEngine/UI/WidgetBase.cs` | 168 |
| `Margins` | `Margins` | `Margins(float uniform)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 189 |
| `Margins` | `Margins` | `Margins(float h, float v)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 190 |
| `Margins` | `Margins` | `Margins(float l, float t, float r, float b)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 191 |
| `MarkDirty` | `ShaderMaterial` | `void MarkDirty()` | `YamaEngine/UI/ShaderMaterial.cs` | 156 |
| `MarkDirty` | `Widget` | `void MarkDirty()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 471 |
| `MarkLayoutDirty` | `WidgetBase` | `void MarkLayoutDirty()` | `YamaEngine/UI/WidgetBase.cs` | 377 |
| `MarkLayoutDirty` | `WidgetTree` | `void MarkLayoutDirty()` | `YamaEngine/UI/WidgetSystem.cs` | 85 |
| `Marquee` | `ProgressBarWidget` | `bool Marquee` | `YamaEngine/UI/UmgWidgetSystem.cs` | 700 |
| `MarqueeSpeed` | `ProgressBarWidget` | `float MarqueeSpeed = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 701 |
| `Mass` | `RigidBody2D` | `float Mass` | `YamaEngine/UI/RigidBody2D.cs` | 28 |
| `MaterialId` | `UIBatch` | `int MaterialId` | `YamaEngine/UI/UIRendererReal.cs` | 1300 |
| `MaterialInterface` | `Image` | `object MaterialInterface` | `YamaEngine/UI/WidgetControls.cs` | 134 |
| `MaterialName` | `DrawElement` | `string MaterialName` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1518 |
| `MaterialName` | `SlateBrush` | `string MaterialName = string.Empty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 87 |
| `Max` | `ProgressBar` | `float Max` | `YamaEngine/UI/WidgetControls.cs` | 973 |
| `Max` | `UIRect` | `Vector2 Max` | `YamaEngine/UI/UILayoutReal.cs` | 82 |
| `MaxDesiredHeight` | `SizeBox` | `float? MaxDesiredHeight` | `YamaEngine/UI/WidgetPanels.cs` | 870 |
| `MaxDesiredWidth` | `SizeBox` | `float? MaxDesiredWidth` | `YamaEngine/UI/WidgetPanels.cs` | 869 |
| `MaxLength` | `EditableTextBox` | `int MaxLength` | `YamaEngine/UI/WidgetControls.cs` | 568 |
| `MaxLength` | `InputFieldWidget` | `int MaxLength = 256` | `YamaEngine/UI/UmgWidgetSystem.cs` | 852 |
| `MaxLife` | `Particle2D` | `float MaxLife` | `YamaEngine/UI/CPUParticles2D.cs` | 35 |
| `MaxSize` | `WidgetBase` | `Vector2 MaxSize` | `YamaEngine/UI/WidgetBase.cs` | 167 |
| `MaxValue` | `Slider` | `float MaxValue` | `YamaEngine/UI/WidgetControls.cs` | 848 |
| `MaxValue` | `SliderWidget` | `float MaxValue = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 779 |
| `MaxWidth` | `DrawTextCmd` | `float MaxWidth` | `YamaEngine/UI/CanvasRenderer.cs` | 86 |
| `Maximum` | `Anchors` | `Vector2 Maximum` | `YamaEngine/UI/UmgWidgetSystem.cs` | 164 |
| `MeasureString` | `SDFFontAtlas` | `Vector2 MeasureString(string text, float fontSize)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1411 |
| `Min` | `ProgressBar` | `float Min` | `YamaEngine/UI/WidgetControls.cs` | 972 |
| `Min` | `UIRect` | `Vector2 Min` | `YamaEngine/UI/UILayoutReal.cs` | 84 |
| `MinDesiredHeight` | `SizeBox` | `float? MinDesiredHeight` | `YamaEngine/UI/WidgetPanels.cs` | 872 |
| `MinDesiredWidth` | `SizeBox` | `float? MinDesiredWidth` | `YamaEngine/UI/WidgetPanels.cs` | 871 |
| `MinHeap` | `Navigation2D` | `MinHeap(int capacity)` | `YamaEngine/UI/Navigation2D.cs` | 198 |
| `MinHeight` | `ContentSizeFitter` | `float MinHeight = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 986 |
| `MinSize` | `WidgetBase` | `Vector2 MinSize` | `YamaEngine/UI/WidgetBase.cs` | 166 |
| `MinValue` | `Slider` | `float MinValue` | `YamaEngine/UI/WidgetControls.cs` | 847 |
| `MinValue` | `SliderWidget` | `float MinValue = 0f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 778 |
| `MinWidth` | `ContentSizeFitter` | `float MinWidth = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 983 |
| `Minimum` | `Anchors` | `Vector2 Minimum` | `YamaEngine/UI/UmgWidgetSystem.cs` | 163 |
| `Mode` | `Binding` | `BindingMode Mode = BindingMode.OneWay` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1190 |
| `Mode` | `Shader` | `ShaderMode Mode` | `YamaEngine/UI/ShaderMaterial.cs` | 48 |
| `Mode` | `SpaceMode` | `SpaceMode Mode` | `YamaEngine/UI/WidgetPanels.cs` | 20 |
| `Modulate` | `CanvasItem2D` | `Vector4 Modulate` | `YamaEngine/UI/Node2D.cs` | 54 |
| `Monitorable` | `Area2D` | `bool Monitorable` | `YamaEngine/UI/Area2D.cs` | 112 |
| `Monitoring` | `Area2D` | `bool Monitoring` | `YamaEngine/UI/Area2D.cs` | 109 |
| `MotionMirroring` | `ParallaxLayer` | `Vector2 MotionMirroring` | `YamaEngine/UI/Parallax2D.cs` | 37 |
| `MotionScale` | `ParallaxLayer` | `Vector2 MotionScale` | `YamaEngine/UI/Parallax2D.cs` | 31 |
| `MouseDelta` | `WidgetEventArgs` | `Vector2 MouseDelta` | `YamaEngine/UI/UmgWidgetSystem.cs` | 231 |
| `MouseDown` | `WidgetBase` | `event Action<WidgetBase, Vector2, MouseButton>? MouseDown` | `YamaEngine/UI/WidgetBase.cs` | 183 |
| `MouseEnter` | `WidgetBase` | `event Action<WidgetBase>? MouseEnter` | `YamaEngine/UI/WidgetBase.cs` | 186 |
| `MouseLeave` | `WidgetBase` | `event Action<WidgetBase>? MouseLeave` | `YamaEngine/UI/WidgetBase.cs` | 187 |
| `MouseMove` | `WidgetBase` | `event Action<WidgetBase, Vector2>? MouseMove` | `YamaEngine/UI/WidgetBase.cs` | 188 |
| `MousePosition` | `WidgetEventArgs` | `Vector2 MousePosition` | `YamaEngine/UI/UmgWidgetSystem.cs` | 230 |
| `MouseUp` | `WidgetBase` | `event Action<WidgetBase, Vector2, MouseButton>? MouseUp` | `YamaEngine/UI/WidgetBase.cs` | 184 |
| `MoveAndSlide` | `KinematicBody2D` | `Vector2 MoveAndSlide(` | `YamaEngine/UI/KinematicBody2D.cs` | 96 |
| `MoveAndSlide` | `KinematicBody2D` | `Vector2 MoveAndSlide(Vector2 velocity, PhysicsWorld world)` | `YamaEngine/UI/KinematicBody2D.cs` | 151 |
| `Name` | `CanvasItem2D` | `string Name` | `YamaEngine/UI/Node2D.cs` | 25 |
| `Name` | `CanvasLayerReal` | `string Name` | `YamaEngine/UI/CanvasLayer.cs` | 58 |
| `Name` | `ParallaxBackground` | `string Name` | `YamaEngine/UI/Parallax2D.cs` | 77 |
| `Name` | `RectTransform` | `string Name = "UIElement"` | `YamaEngine/UI/UILayoutReal.cs` | 154 |
| `Name` | `SceneTree2D` | `string Name` | `YamaEngine/UI/Node2D.cs` | 248 |
| `Name` | `ViewportReal` | `string Name` | `YamaEngine/UI/CanvasLayer.cs` | 24 |
| `Name` | `Widget` | `string Name = "Widget"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 421 |
| `Name` | `WidgetAnimation` | `string Name = "Anim"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1303 |
| `Name` | `WidgetBase` | `string Name` | `YamaEngine/UI/WidgetBase.cs` | 107 |
| `Navigation2D` | `Navigation2D` | `Navigation2D(int width, int height)` | `YamaEngine/UI/Navigation2D.cs` | 38 |
| `NeedsLayout` | `Widget` | `bool NeedsLayout` | `YamaEngine/UI/UmgWidgetSystem.cs` | 464 |
| `NineSliceMargin` | `Image` | `float NineSliceMargin` | `YamaEngine/UI/WidgetControls.cs` | 143 |
| `Node2D` | `Node2D` | `Node2D(string name = "Node2D")` | `YamaEngine/UI/Node2D.cs` | 170 |
| `Nodes` | `UIEventTrace` | `List<string> Nodes` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 233 |
| `Normal` | `SlideCollision` | `Vector2 Normal` | `YamaEngine/UI/KinematicBody2D.cs` | 37 |
| `NormalColor` | `Button` | `Color NormalColor` | `YamaEngine/UI/WidgetControls.cs` | 206 |
| `NormalTextColor` | `TextBlockButton` | `Color NormalTextColor` | `YamaEngine/UI/WidgetControls.cs` | 392 |
| `NormalTexture` | `Button` | `string NormalTexture` | `YamaEngine/UI/WidgetControls.cs` | 211 |
| `NormalTexture` | `ImageButton` | `string NormalTexture` | `YamaEngine/UI/WidgetControls.cs` | 469 |
| `NormalTint` | `ImageButton` | `Color NormalTint` | `YamaEngine/UI/WidgetControls.cs` | 473 |
| `NormalizedTime` | `WidgetAnimationPlayer` | `float NormalizedTime` | `YamaEngine/UI/WidgetAnimation.cs` | 191 |
| `NumericOnly` | `TextBox` | `bool Multiline, ReadOnly, Password, NumericOnly` | `YamaEngine/UI/TextBox.cs` | 33 |
| `Offset` | `CanvasLayerReal` | `Vector2 Offset` | `YamaEngine/UI/CanvasLayer.cs` | 67 |
| `Offset` | `GlyphInfo` | `Vector2 Offset` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1430 |
| `Offset` | `Rectangle` | `Rectangle Offset(float dx, float dy)` | `YamaEngine/UI/WidgetBase.cs` | 553 |
| `Offset` | `Shape2D` | `Vector2 Offset` | `YamaEngine/UI/Area2D.cs` | 26 |
| `Offset` | `Sprite2D` | `Vector2 Offset` | `YamaEngine/UI/Sprite2D.cs` | 39 |
| `OffsetBottom` | `WidgetBase` | `float OffsetBottom` | `YamaEngine/UI/WidgetBase.cs` | 154 |
| `OffsetLeft` | `WidgetBase` | `float OffsetLeft` | `YamaEngine/UI/WidgetBase.cs` | 151 |
| `OffsetRight` | `WidgetBase` | `float OffsetRight` | `YamaEngine/UI/WidgetBase.cs` | 153 |
| `OffsetTop` | `WidgetBase` | `float OffsetTop` | `YamaEngine/UI/WidgetBase.cs` | 152 |
| `On` | `AdvancedUIEventRouter` | `void On(string id, UIEventPhase phase, Action<UIEvent> handler)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 253 |
| `OnAnyClick` | `WidgetSystem` | `event Action<WidgetBase, MouseButton> OnAnyClick` | `YamaEngine/UI/WidgetSystem.cs` | 202 |
| `OnBeginPlay` | `WidgetBase` | `virtual void OnBeginPlay()` | `YamaEngine/UI/WidgetBase.cs` | 213 |
| `OnCheckChanged` | `CheckBoxWidget` | `event Action<bool>? OnCheckChanged` | `YamaEngine/UI/UmgWidgetSystem.cs` | 743 |
| `OnCheckStateChanged` | `CheckBox` | `event Action<CheckBoxState> OnCheckStateChanged` | `YamaEngine/UI/WidgetControls.cs` | 1106 |
| `OnClick` | `CheckBox` | `override void OnClick(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 1113 |
| `OnClick` | `WidgetBase` | `virtual void OnClick(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetBase.cs` | 420 |
| `OnClicked` | `Button` | `event Action<Button> OnClicked` | `YamaEngine/UI/WidgetControls.cs` | 229 |
| `OnClicked` | `ButtonWidget` | `event Action? OnClicked` | `YamaEngine/UI/UmgWidgetSystem.cs` | 994 |
| `OnClicked` | `ImageButton` | `event Action<ImageButton> OnClicked` | `YamaEngine/UI/WidgetControls.cs` | 480 |
| `OnClicked` | `TextBlockButton` | `event Action<TextBlockButton> OnClicked` | `YamaEngine/UI/WidgetControls.cs` | 399 |
| `OnConstruct` | `WidgetBase` | `virtual void OnConstruct()` | `YamaEngine/UI/WidgetBase.cs` | 207 |
| `OnDestroy` | `UserWidget` | `override void OnDestroy()` | `YamaEngine/UI/WidgetControls.cs` | 1423 |
| `OnDestroy` | `WidgetBase` | `virtual void OnDestroy()` | `YamaEngine/UI/WidgetBase.cs` | 219 |
| `OnDragEnd` | `WidgetBase` | `virtual void OnDragEnd(Vector2 localPos)` | `YamaEngine/UI/WidgetBase.cs` | 446 |
| `OnDragMove` | `WidgetBase` | `virtual void OnDragMove(Vector2 localPos)` | `YamaEngine/UI/WidgetBase.cs` | 442 |
| `OnDragStart` | `WidgetBase` | `virtual void OnDragStart(Vector2 localPos)` | `YamaEngine/UI/WidgetBase.cs` | 438 |
| `OnDraw` | `Dropdown` | `void OnDraw(CanvasRenderer cr)` | `YamaEngine/UI/ProgressBar.cs` | 37 |
| `OnDraw` | `TextBox` | `void OnDraw(CanvasRenderer cr)` | `YamaEngine/UI/TextBox.cs` | 49 |
| `OnDraw` | `Toggle` | `void OnDraw(CanvasRenderer cr)` | `YamaEngine/UI/ProgressBar.cs` | 12 |
| `OnEndPlay` | `WidgetBase` | `virtual void OnEndPlay()` | `YamaEngine/UI/WidgetBase.cs` | 216 |
| `OnFocusChanged` | `WidgetSystem` | `event Action<WidgetBase> OnFocusChanged` | `YamaEngine/UI/WidgetSystem.cs` | 203 |
| `OnFocusGained` | `EditableTextBox` | `override void OnFocusGained()` | `YamaEngine/UI/WidgetControls.cs` | 625 |
| `OnFocusGained` | `WidgetBase` | `virtual void OnFocusGained()` | `YamaEngine/UI/WidgetBase.cs` | 462 |
| `OnFocusLost` | `EditableTextBox` | `override void OnFocusLost()` | `YamaEngine/UI/WidgetControls.cs` | 632 |
| `OnFocusLost` | `TextBox` | `new event Action<TextBox>? OnFocusGained, OnFocusLost` | `YamaEngine/UI/TextBox.cs` | 38 |
| `OnFocusLost` | `WidgetBase` | `virtual void OnFocusLost()` | `YamaEngine/UI/WidgetBase.cs` | 466 |
| `OnHovered` | `Button` | `event Action<Button> OnHovered` | `YamaEngine/UI/WidgetControls.cs` | 232 |
| `OnInitialize` | `UserWidget` | `override void OnInitialize()` | `YamaEngine/UI/WidgetControls.cs` | 1417 |
| `OnInitialize` | `WidgetBase` | `virtual void OnInitialize()` | `YamaEngine/UI/WidgetBase.cs` | 210 |
| `OnItemSelected` | `Dropdown` | `event Action<Dropdown, int>? OnItemSelected` | `YamaEngine/UI/ProgressBar.cs` | 31 |
| `OnKeyDown` | `EditableTextBox` | `override void OnKeyDown(InputKey key)` | `YamaEngine/UI/WidgetControls.cs` | 651 |
| `OnKeyDown` | `TextBox` | `bool OnKeyDown(Key key, char ch)` | `YamaEngine/UI/TextBox.cs` | 87 |
| `OnKeyDown` | `WidgetBase` | `virtual void OnKeyDown(InputKey key)` | `YamaEngine/UI/WidgetBase.cs` | 450 |
| `OnKeyUp` | `WidgetBase` | `virtual void OnKeyUp(InputKey key)` | `YamaEngine/UI/WidgetBase.cs` | 454 |
| `OnMouseDown` | `Button` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 280 |
| `OnMouseDown` | `ComboBox` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 1224 |
| `OnMouseDown` | `Dropdown` | `bool OnMouseDown(float mx, float my, int button)` | `YamaEngine/UI/ProgressBar.cs` | 58 |
| `OnMouseDown` | `EditableTextBox` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 639 |
| `OnMouseDown` | `ImageButton` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 506 |
| `OnMouseDown` | `ScrollDirection` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetPanels.cs` | 703 |
| `OnMouseDown` | `Slider` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 879 |
| `OnMouseDown` | `TextBlockButton` | `override void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 434 |
| `OnMouseDown` | `TextBox` | `bool OnMouseDown(float mx, float my, int button)` | `YamaEngine/UI/TextBox.cs` | 81 |
| `OnMouseDown` | `Toggle` | `bool OnMouseDown(float mx, float my, int button)` | `YamaEngine/UI/ProgressBar.cs` | 20 |
| `OnMouseDown` | `WidgetBase` | `virtual void OnMouseDown(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetBase.cs` | 412 |
| `OnMouseEnter` | `Button` | `override void OnMouseEnter()` | `YamaEngine/UI/WidgetControls.cs` | 263 |
| `OnMouseEnter` | `ImageButton` | `override void OnMouseEnter()` | `YamaEngine/UI/WidgetControls.cs` | 489 |
| `OnMouseEnter` | `TextBlockButton` | `override void OnMouseEnter()` | `YamaEngine/UI/WidgetControls.cs` | 419 |
| `OnMouseEnter` | `WidgetBase` | `virtual void OnMouseEnter()` | `YamaEngine/UI/WidgetBase.cs` | 424 |
| `OnMouseLeave` | `Button` | `override void OnMouseLeave()` | `YamaEngine/UI/WidgetControls.cs` | 271 |
| `OnMouseLeave` | `ImageButton` | `override void OnMouseLeave()` | `YamaEngine/UI/WidgetControls.cs` | 497 |
| `OnMouseLeave` | `TextBlockButton` | `override void OnMouseLeave()` | `YamaEngine/UI/WidgetControls.cs` | 426 |
| `OnMouseLeave` | `WidgetBase` | `virtual void OnMouseLeave()` | `YamaEngine/UI/WidgetBase.cs` | 429 |
| `OnMouseMove` | `ComboBox` | `override void OnMouseMove(Vector2 localPos)` | `YamaEngine/UI/WidgetControls.cs` | 1248 |
| `OnMouseMove` | `Dropdown` | `bool OnMouseMove(float mx, float my)` | `YamaEngine/UI/ProgressBar.cs` | 75 |
| `OnMouseMove` | `ScrollDirection` | `override void OnMouseMove(Vector2 localPos)` | `YamaEngine/UI/WidgetPanels.cs` | 721 |
| `OnMouseMove` | `Slider` | `override void OnMouseMove(Vector2 localPos)` | `YamaEngine/UI/WidgetControls.cs` | 887 |
| `OnMouseMove` | `WidgetBase` | `virtual void OnMouseMove(Vector2 localPos)` | `YamaEngine/UI/WidgetBase.cs` | 434 |
| `OnMouseUp` | `Button` | `override void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 292 |
| `OnMouseUp` | `ImageButton` | `override void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 515 |
| `OnMouseUp` | `ScrollDirection` | `override void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetPanels.cs` | 746 |
| `OnMouseUp` | `Slider` | `override void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 894 |
| `OnMouseUp` | `TextBlockButton` | `override void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetControls.cs` | 442 |
| `OnMouseUp` | `WidgetBase` | `virtual void OnMouseUp(Vector2 localPos, MouseButton button)` | `YamaEngine/UI/WidgetBase.cs` | 416 |
| `OnPaint` | `Border` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 1355 |
| `OnPaint` | `Button` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 304 |
| `OnPaint` | `CheckBox` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 1141 |
| `OnPaint` | `ComboBox` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 1264 |
| `OnPaint` | `EditableTextBox` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 781 |
| `OnPaint` | `Image` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 156 |
| `OnPaint` | `ProgressBar` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 1019 |
| `OnPaint` | `ScrollDirection` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetPanels.cs` | 815 |
| `OnPaint` | `Slider` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 926 |
| `OnPaint` | `SpaceMode` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetPanels.cs` | 65 |
| `OnPaint` | `TextBlock` | `override void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetControls.cs` | 75 |
| `OnPaint` | `WidgetBase` | `virtual void OnPaint(PaintContext context, Rectangle rect)` | `YamaEngine/UI/WidgetBase.cs` | 481 |
| `OnPressed` | `Button` | `event Action<Button> OnPressed` | `YamaEngine/UI/WidgetControls.cs` | 230 |
| `OnPropertyChanged` | `UserWidget` | `virtual void OnPropertyChanged(string name, object value)` | `YamaEngine/UI/WidgetControls.cs` | 1415 |
| `OnReleased` | `Button` | `event Action<Button> OnReleased` | `YamaEngine/UI/WidgetControls.cs` | 231 |
| `OnResize` | `UmgRoot` | `void OnResize(int width, int height)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1951 |
| `OnScroll` | `ScrollDirection` | `override void OnScroll(float delta)` | `YamaEngine/UI/WidgetPanels.cs` | 688 |
| `OnScroll` | `Slider` | `override void OnScroll(float delta)` | `YamaEngine/UI/WidgetControls.cs` | 900 |
| `OnScroll` | `WidgetBase` | `virtual void OnScroll(float delta)` | `YamaEngine/UI/WidgetBase.cs` | 470 |
| `OnSelectionChanged` | `ComboBox` | `event Action<int, string> OnSelectionChanged` | `YamaEngine/UI/WidgetControls.cs` | 1217 |
| `OnSelectionChanged` | `ComboBoxWidget` | `event Action<int, string>? OnSelectionChanged` | `YamaEngine/UI/UmgWidgetSystem.cs` | 922 |
| `OnSubmit` | `InputFieldWidget` | `event Action<string>? OnSubmit` | `YamaEngine/UI/UmgWidgetSystem.cs` | 855 |
| `OnSubmit` | `TextBox` | `event Action<TextBox, string>? OnTextChanged, OnSubmit` | `YamaEngine/UI/TextBox.cs` | 37 |
| `OnTextChanged` | `EditableTextBox` | `event Action<string> OnTextChanged` | `YamaEngine/UI/WidgetControls.cs` | 601 |
| `OnTextChanged` | `InputFieldWidget` | `event Action<string>? OnTextChanged` | `YamaEngine/UI/UmgWidgetSystem.cs` | 854 |
| `OnTextCommitted` | `EditableTextBox` | `event Action<string, TextCommitType> OnTextCommitted` | `YamaEngine/UI/WidgetControls.cs` | 602 |
| `OnTextInput` | `EditableTextBox` | `override void OnTextInput(char c)` | `YamaEngine/UI/WidgetControls.cs` | 718 |
| `OnTextInput` | `WidgetBase` | `virtual void OnTextInput(char c)` | `YamaEngine/UI/WidgetBase.cs` | 458 |
| `OnToggled` | `Toggle` | `event Action<Toggle, bool>? OnToggled` | `YamaEngine/UI/ProgressBar.cs` | 8 |
| `OnUIError` | `EcsUIBridge` | `event Action<int, string>? OnUIError` | `YamaEngine/UI/EcsUIBridge.cs` | 31 |
| `OnUnhovered` | `Button` | `event Action<Button> OnUnhovered` | `YamaEngine/UI/WidgetControls.cs` | 233 |
| `OnValueChanged` | `Slider` | `event Action<float> OnValueChanged` | `YamaEngine/UI/WidgetControls.cs` | 865 |
| `OnValueChanged` | `SliderWidget` | `event Action<float>? OnValueChanged` | `YamaEngine/UI/UmgWidgetSystem.cs` | 786 |
| `OneShot` | `CPUParticles2D` | `bool OneShot` | `YamaEngine/UI/CPUParticles2D.cs` | 102 |
| `OneShotEmitted` | `CPUParticles2D` | `bool OneShotEmitted` | `YamaEngine/UI/CPUParticles2D.cs` | 133 |
| `Opacity` | `DrawCmd` | `float Opacity = 1f` | `YamaEngine/UI/CanvasRenderer.cs` | 35 |
| `Opacity` | `WidgetBase` | `float Opacity` | `YamaEngine/UI/WidgetBase.cs` | 162 |
| `Options` | `ComboBox` | `List<string> Options` | `YamaEngine/UI/WidgetControls.cs` | 1199 |
| `Orientation` | `SliderWidget` | `Orientation Orientation = Orientation.Horizontal` | `YamaEngine/UI/UmgWidgetSystem.cs` | 781 |
| `Other` | `AreaEventArgs` | `Area2D Other` | `YamaEngine/UI/Area2D.cs` | 93 |
| `OutlineColor` | `SlateFontInfo` | `Color OutlineColor = Color.Black` | `YamaEngine/UI/UmgWidgetSystem.cs` | 106 |
| `OutlineColor` | `TextBlock` | `Color OutlineColor` | `YamaEngine/UI/WidgetControls.cs` | 28 |
| `OutlineSize` | `SlateFontInfo` | `float OutlineSize` | `YamaEngine/UI/UmgWidgetSystem.cs` | 105 |
| `OutlineSize` | `TextBlock` | `float OutlineSize` | `YamaEngine/UI/WidgetControls.cs` | 29 |
| `OverlappingAreas` | `Area2D` | `IReadOnlyList<Area2D> OverlappingAreas` | `YamaEngine/UI/Area2D.cs` | 115 |
| `Overlaps` | `Rectangle` | `bool Overlaps(Rectangle other)` | `YamaEngine/UI/WidgetBase.cs` | 541 |
| `Overlaps` | `UIRect` | `bool Overlaps(UIRect other)` | `YamaEngine/UI/UILayoutReal.cs` | 87 |
| `Overlay` | `Overlay` | `Overlay()` | `YamaEngine/UI/WidgetPanels.cs` | 280 |
| `OverrideHeight` | `SizeBox` | `float? OverrideHeight` | `YamaEngine/UI/WidgetPanels.cs` | 868 |
| `OverrideWidth` | `SizeBox` | `float? OverrideWidth` | `YamaEngine/UI/WidgetPanels.cs` | 867 |
| `Padding` | `SlateStyle` | `float Padding = 4f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 137 |
| `Padding` | `WidgetBase` | `Margins Padding` | `YamaEngine/UI/WidgetBase.cs` | 169 |
| `PaddingBottom` | `HorizontalLayoutGroup` | `float PaddingBottom = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 735 |
| `PaddingBottom` | `VerticalLayoutGroup` | `float PaddingBottom = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 584 |
| `PaddingLeft` | `HorizontalLayoutGroup` | `float PaddingLeft = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 736 |
| `PaddingLeft` | `VerticalLayoutGroup` | `float PaddingLeft = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 587 |
| `PaddingRight` | `HorizontalLayoutGroup` | `float PaddingRight = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 737 |
| `PaddingRight` | `VerticalLayoutGroup` | `float PaddingRight = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 590 |
| `PaddingTop` | `HorizontalLayoutGroup` | `float PaddingTop = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 734 |
| `PaddingTop` | `VerticalLayoutGroup` | `float PaddingTop = 0f` | `YamaEngine/UI/UILayoutReal.cs` | 581 |
| `Paint` | `BorderWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1109 |
| `Paint` | `ButtonWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1013 |
| `Paint` | `CheckBoxWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 759 |
| `Paint` | `ComboBoxWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 952 |
| `Paint` | `ImageWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 676 |
| `Paint` | `InputFieldWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 891 |
| `Paint` | `PanelWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 601 |
| `Paint` | `ProgressBarWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 715 |
| `Paint` | `ScrollBoxWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1155 |
| `Paint` | `SliderWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 817 |
| `Paint` | `SpacerWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 689 |
| `Paint` | `TextWidget` | `override void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 654 |
| `Paint` | `Widget` | `virtual void Paint(UmgRenderer renderer)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 525 |
| `PaintContext` | `PaintContext` | `PaintContext(CanvasRenderer renderer)` | `YamaEngine/UI/WidgetBase.cs` | 54 |
| `ParallaxBackground` | `ParallaxBackground` | `ParallaxBackground()` | `YamaEngine/UI/Parallax2D.cs` | 105 |
| `ParallaxBackground` | `ParallaxBackground` | `ParallaxBackground(string name)` | `YamaEngine/UI/Parallax2D.cs` | 106 |
| `ParallaxLayer` | `ParallaxLayer` | `ParallaxLayer(string name = "ParallaxLayer") : base(name)` | `YamaEngine/UI/Parallax2D.cs` | 42 |
| `Parallel` | `Tween` | `Tween Parallel()` | `YamaEngine/UI/Tween.cs` | 174 |
| `Parallel` | `TweenStep` | `bool Parallel` | `YamaEngine/UI/Tween.cs` | 83 |
| `ParameterCount` | `ShaderMaterial` | `int ParameterCount` | `YamaEngine/UI/ShaderMaterial.cs` | 105 |
| `Parent` | `CanvasItem2D` | `CanvasItem2D? Parent` | `YamaEngine/UI/Node2D.cs` | 57 |
| `Parent` | `RectTransform` | `RectTransform? Parent` | `YamaEngine/UI/UILayoutReal.cs` | 148 |
| `Parent` | `Widget` | `Widget? Parent` | `YamaEngine/UI/UmgWidgetSystem.cs` | 423 |
| `Parent` | `WidgetBase` | `WidgetBase? Parent` | `YamaEngine/UI/WidgetBase.cs` | 178 |
| `ParentId` | `AdvancedUIEventRouter` | `string? ParentId` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 242 |
| `Parse` | `RichTextParser` | `static List<RichTextSegment> Parse(string input, SlateFontInfo defaultFont)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1450 |
| `PasswordChar` | `TextBox` | `string PasswordChar = "*"` | `YamaEngine/UI/TextBox.cs` | 46 |
| `Path` | `GodotResourceLoader` | `string Path` | `YamaEngine/UI/GodotResourceLoader.cs` | 103 |
| `PathLength` | `Navigation2D` | `int PathLength((int X, int Y) start, (int X, int Y) end)` | `YamaEngine/UI/Navigation2D.cs` | 153 |
| `Pause` | `AnimatedSprite2D` | `void Pause()` | `YamaEngine/UI/Sprite2D.cs` | 280 |
| `Pause` | `Tween` | `void Pause()` | `YamaEngine/UI/Tween.cs` | 329 |
| `Pause` | `WidgetAnimation` | `void Pause()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1319 |
| `Pause` | `WidgetAnimationPlayer` | `void Pause()` | `YamaEngine/UI/WidgetAnimation.cs` | 207 |
| `Percent` | `ProgressBar` | `float Percent` | `YamaEngine/UI/WidgetControls.cs` | 971 |
| `Percent` | `ProgressBarWidget` | `float Percent = 0f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 695 |
| `PhysicsBody2D` | `PhysicsBody2D` | `PhysicsBody2D(string name) : base(name)` | `YamaEngine/UI/KinematicBody2D.cs` | 52 |
| `PickAutoTile` | `TileMapAutotileExtensions` | `static int PickAutoTile(this TileMap map, int layer, Vector2I coords,` | `YamaEngine/UI/TileMapAutotile.cs` | 211 |
| `PickTileForMask` | `AutoTileRules` | `int PickTileForMask(TileNeighbor actualMask)` | `YamaEngine/UI/TileMapAutotile.cs` | 95 |
| `Pivot` | `WidgetBase` | `Vector2 Pivot` | `YamaEngine/UI/WidgetBase.cs` | 122 |
| `Placeholder` | `InputFieldWidget` | `string Placeholder = "Enter text..."` | `YamaEngine/UI/UmgWidgetSystem.cs` | 845 |
| `PlaceholderColor` | `EditableTextBox` | `Color PlaceholderColor` | `YamaEngine/UI/WidgetControls.cs` | 576 |
| `PlaceholderText` | `EditableTextBox` | `string PlaceholderText` | `YamaEngine/UI/WidgetControls.cs` | 567 |
| `Play` | `AnimatedSprite2D` | `void Play(string anim)` | `YamaEngine/UI/Sprite2D.cs` | 269 |
| `Play` | `WidgetAnimation` | `void Play()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1317 |
| `Play` | `WidgetAnimationPlayer` | `void Play(string name, bool loop = false)` | `YamaEngine/UI/WidgetAnimation.cs` | 198 |
| `PlayAnimation` | `UmgRoot` | `WidgetAnimation PlayAnimation(WidgetAnimation anim)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1970 |
| `Points` | `DrawCommand` | `List<Vector2> Points` | `YamaEngine/UI/CanvasItemDraw.cs` | 59 |
| `Pop` | `Navigation2D` | `int Pop()` | `YamaEngine/UI/Navigation2D.cs` | 223 |
| `PopClip` | `CanvasRenderer` | `void PopClip()` | `YamaEngine/UI/CanvasRenderer.cs` | 212 |
| `PopClip` | `PaintContext` | `void PopClip()` | `YamaEngine/UI/WidgetBase.cs` | 76 |
| `PopClip` | `UmgPaintContext` | `void PopClip()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1557 |
| `PopClip` | `UmgRenderer` | `void PopClip()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1590 |
| `PopClipRect` | `UIRendererReal` | `void PopClipRect()` | `YamaEngine/UI/UIRendererReal.cs` | 1553 |
| `PopOpacity` | `CanvasRenderer` | `void PopOpacity()` | `YamaEngine/UI/CanvasRenderer.cs` | 186 |
| `PopOpacity` | `PaintContext` | `void PopOpacity()` | `YamaEngine/UI/WidgetBase.cs` | 87 |
| `PopOpacity` | `UmgPaintContext` | `void PopOpacity()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1542 |
| `PopOpacity` | `UmgRenderer` | `void PopOpacity()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1588 |
| `PopTransform` | `CanvasRenderer` | `void PopTransform()` | `YamaEngine/UI/CanvasRenderer.cs` | 226 |
| `Position` | `ClipRect` | `Vector2 Position` | `YamaEngine/UI/CanvasItemClip.cs` | 35 |
| `Position` | `DrawImageCmd` | `Vector2 Position` | `YamaEngine/UI/CanvasRenderer.cs` | 97 |
| `Position` | `DrawTextCmd` | `Vector2 Position` | `YamaEngine/UI/CanvasRenderer.cs` | 82 |
| `Position` | `FillRectCmd` | `Vector2 Position` | `YamaEngine/UI/CanvasRenderer.cs` | 44 |
| `Position` | `Node2D` | `Vector2 Position` | `YamaEngine/UI/Node2D.cs` | 149 |
| `Position` | `Particle2D` | `Vector2 Position` | `YamaEngine/UI/CPUParticles2D.cs` | 26 |
| `Position` | `Rect2` | `Vector2 Position` | `YamaEngine/UI/Sprite2D.cs` | 68 |
| `Position` | `Rectangle` | `Vector2 Position` | `YamaEngine/UI/WidgetBase.cs` | 523 |
| `Position` | `StrokeRectCmd` | `Vector2 Position` | `YamaEngine/UI/CanvasRenderer.cs` | 56 |
| `Position` | `UISimpleVertex` | `Vector2 Position` | `YamaEngine/UI/UIRendererReal.cs` | 56 |
| `Position` | `UIVertex` | `Vector2 Position` | `YamaEngine/UI/UIRendererReal.cs` | 31 |
| `Position` | `VisibilityRect` | `Vector2 Position` | `YamaEngine/UI/CanvasItemClip.cs` | 61 |
| `Position` | `WidgetBase` | `Vector2 Position` | `YamaEngine/UI/WidgetBase.cs` | 118 |
| `PositionSmoothingEnabled` | `Camera2D` | `bool PositionSmoothingEnabled` | `YamaEngine/UI/Sprite2D.cs` | 370 |
| `PositionSmoothingSpeed` | `Camera2D` | `float PositionSmoothingSpeed` | `YamaEngine/UI/Sprite2D.cs` | 373 |
| `PredictScreenOffset` | `ParallaxBackground` | `static Vector2 PredictScreenOffset(Vector2 cameraCenter, Vector2 motionScale, Vector2 baseOffset)` | `YamaEngine/UI/Parallax2D.cs` | 134 |
| `Prefix` | `TextResourceSerializer` | `const string Prefix = "TextResource\|"` | `YamaEngine/UI/ResourceSaver.cs` | 41 |
| `PreserveAspectRatio` | `ImageWidget` | `bool PreserveAspectRatio` | `YamaEngine/UI/UmgWidgetSystem.cs` | 668 |
| `PressedColor` | `Button` | `Color PressedColor` | `YamaEngine/UI/WidgetControls.cs` | 208 |
| `PressedTextColor` | `TextBlockButton` | `Color PressedTextColor` | `YamaEngine/UI/WidgetControls.cs` | 394 |
| `PressedTexture` | `Button` | `string PressedTexture` | `YamaEngine/UI/WidgetControls.cs` | 213 |
| `PressedTexture` | `ImageButton` | `string PressedTexture` | `YamaEngine/UI/WidgetControls.cs` | 471 |
| `PressedTint` | `ImageButton` | `Color PressedTint` | `YamaEngine/UI/WidgetControls.cs` | 475 |
| `Primitive` | `DrawCommand` | `DrawPrimitive Primitive` | `YamaEngine/UI/CanvasItemDraw.cs` | 32 |
| `ProgressBar` | `ProgressBar` | `ProgressBar()` | `YamaEngine/UI/WidgetControls.cs` | 992 |
| `Property` | `TweenStep` | `TweenProperty Property` | `YamaEngine/UI/Tween.cs` | 65 |
| `Pull` | `Binding` | `void Pull()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1194 |
| `Push` | `Binding` | `void Push()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1208 |
| `Push` | `Navigation2D` | `void Push(int item, float key)` | `YamaEngine/UI/Navigation2D.cs` | 205 |
| `PushClip` | `CanvasRenderer` | `void PushClip(Rectangle rect)` | `YamaEngine/UI/CanvasRenderer.cs` | 194 |
| `PushClip` | `PaintContext` | `void PushClip(Rectangle rect)` | `YamaEngine/UI/WidgetBase.cs` | 59 |
| `PushClip` | `UmgPaintContext` | `void PushClip(Vector2 pos, Vector2 size)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1546 |
| `PushClip` | `UmgRenderer` | `void PushClip(Vector2 pos, Vector2 size)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1589 |
| `PushClipRect` | `UIRendererReal` | `void PushClipRect(float x, float y, float w, float h)` | `YamaEngine/UI/UIRendererReal.cs` | 1542 |
| `PushOpacity` | `CanvasRenderer` | `void PushOpacity(float opacity)` | `YamaEngine/UI/CanvasRenderer.cs` | 179 |
| `PushOpacity` | `PaintContext` | `void PushOpacity(float opacity)` | `YamaEngine/UI/WidgetBase.cs` | 81 |
| `PushOpacity` | `UmgPaintContext` | `void PushOpacity(float opacity)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1537 |
| `PushOpacity` | `UmgRenderer` | `void PushOpacity(float o)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1587 |
| `PushTransform` | `CanvasRenderer` | `void PushTransform(Matrix4x4 transform)` | `YamaEngine/UI/CanvasRenderer.cs` | 220 |
| `RGBA` | `WidgetKeyframe` | `Vector4 Value;       // Position/Scale 用 XYZ，Opacity 用 X，Color 用 RGBA` | `YamaEngine/UI/WidgetAnimation.cs` | 111 |
| `Radius` | `CapsuleShape2D` | `float Radius` | `YamaEngine/UI/Area2D.cs` | 73 |
| `Radius` | `CircleShape2D` | `float Radius` | `YamaEngine/UI/Area2D.cs` | 42 |
| `Radius` | `DrawCommand` | `float Radius` | `YamaEngine/UI/CanvasItemDraw.cs` | 44 |
| `Rect2` | `Rect2` | `Rect2(float x, float y, float width, float height)` | `YamaEngine/UI/Sprite2D.cs` | 59 |
| `Rectangle` | `Rectangle` | `Rectangle(float x, float y, float w, float h)` | `YamaEngine/UI/WidgetBase.cs` | 526 |
| `Rectangle` | `Rectangle` | `Rectangle(Vector2 pos, Vector2 size)` | `YamaEngine/UI/WidgetBase.cs` | 531 |
| `Rectangle` | `Rectangle` | `static readonly Rectangle Empty = new Rectangle(0, 0, 0, 0)` | `YamaEngine/UI/WidgetBase.cs` | 536 |
| `RectangleShape2D` | `RectangleShape2D` | `RectangleShape2D()` | `YamaEngine/UI/Area2D.cs` | 59 |
| `RectangleShape2D` | `RectangleShape2D` | `RectangleShape2D(float halfWidth, float halfHeight)` | `YamaEngine/UI/Area2D.cs` | 60 |
| `RectsIntersect` | `CanvasItemClipExtensions` | `static bool RectsIntersect(Rect2 a, Rect2 b)` | `YamaEngine/UI/CanvasItemClip.cs` | 192 |
| `Reference` | `Resource` | `void Reference()` | `YamaEngine/UI/GodotResourceLoader.cs` | 36 |
| `ReferenceCount` | `Resource` | `int ReferenceCount` | `YamaEngine/UI/GodotResourceLoader.cs` | 27 |
| `Region` | `SpriteFrame` | `Rect2 Region` | `YamaEngine/UI/Sprite2D.cs` | 83 |
| `Region` | `Tile` | `Rect2 Region` | `YamaEngine/UI/TileMap.cs` | 31 |
| `RegionEnabled` | `Sprite2D` | `bool RegionEnabled` | `YamaEngine/UI/Sprite2D.cs` | 30 |
| `RegionRect` | `Sprite2D` | `Rect2 RegionRect` | `YamaEngine/UI/Sprite2D.cs` | 27 |
| `Register` | `AdvancedUIEventRouter` | `void Register(string id, string? parentId)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 248 |
| `Register` | `WidgetAnimationPlayer` | `void Register(string name, WidgetAnimation anim)` | `YamaEngine/UI/WidgetAnimation.cs` | 193 |
| `RegisterContentSizeFitter` | `UILayoutEngine` | `void RegisterContentSizeFitter(ContentSizeFitter fitter)` | `YamaEngine/UI/UILayoutReal.cs` | 535 |
| `RegisterFont` | `UIRendererReal` | `void RegisterFont(string name, FontAtlas font)` | `YamaEngine/UI/UIRendererReal.cs` | 1504 |
| `RegisterLayoutGroup` | `UILayoutEngine` | `void RegisterLayoutGroup(ILayoutGroup group)` | `YamaEngine/UI/UILayoutReal.cs` | 529 |
| `RegisterSerializer` | `ResourceSaver` | `void RegisterSerializer(IResourceSerializer serializer)` | `YamaEngine/UI/ResourceSaver.cs` | 76 |
| `Remove` | `BindingManager` | `void Remove(Binding b)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1266 |
| `RemoveAnimation` | `SpriteFrames` | `bool RemoveAnimation(string name)` | `YamaEngine/UI/Sprite2D.cs` | 150 |
| `RemoveArea` | `Area2DWorld` | `bool RemoveArea(Area2D area)` | `YamaEngine/UI/Area2D.cs` | 189 |
| `RemoveBody` | `PhysicsWorld` | `bool RemoveBody(PhysicsBody2D body)` | `YamaEngine/UI/KinematicBody2D.cs` | 227 |
| `RemoveBody` | `RigidBodyWorld` | `void RemoveBody(RigidBody2D body)` | `YamaEngine/UI/RigidBody2D.cs` | 248 |
| `RemoveCanvas` | `WidgetSystem` | `void RemoveCanvas(CanvasPanel canvas)` | `YamaEngine/UI/WidgetSystem.cs` | 235 |
| `RemoveChild` | `CanvasItem2D` | `bool RemoveChild(CanvasItem2D child)` | `YamaEngine/UI/Node2D.cs` | 75 |
| `RemoveChild` | `CanvasLayerReal` | `void RemoveChild(RectTransform child)` | `YamaEngine/UI/CanvasLayer.cs` | 111 |
| `RemoveChild` | `PanelWidget` | `virtual bool RemoveChild(Widget child)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 561 |
| `RemoveChild` | `RectTransform` | `void RemoveChild(RectTransform child)` | `YamaEngine/UI/UILayoutReal.cs` | 327 |
| `RemoveChild` | `WidgetBase` | `virtual bool RemoveChild(WidgetBase child)` | `YamaEngine/UI/WidgetBase.cs` | 280 |
| `RemoveFrame` | `SpriteFrames` | `void RemoveFrame(string name, int index)` | `YamaEngine/UI/Sprite2D.cs` | 188 |
| `RemoveFromParent` | `WidgetBase` | `void RemoveFromParent()` | `YamaEngine/UI/WidgetBase.cs` | 302 |
| `RemoveFromViewport` | `UmgRoot` | `bool RemoveFromViewport(Widget widget)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1967 |
| `RemoveFromViewport` | `WidgetSystem` | `bool RemoveFromViewport(WidgetBase widget)` | `YamaEngine/UI/WidgetSystem.cs` | 269 |
| `RemoveLayer` | `CanvasLayerStack` | `bool RemoveLayer(CanvasLayerReal layer)` | `YamaEngine/UI/CanvasLayer.cs` | 181 |
| `RemoveLayer` | `ParallaxBackground` | `bool RemoveLayer(ParallaxLayer layer)` | `YamaEngine/UI/Parallax2D.cs` | 116 |
| `RemoveRoot` | `WidgetTree` | `bool RemoveRoot(WidgetBase widget)` | `YamaEngine/UI/WidgetSystem.cs` | 65 |
| `RemoveShaderParameter` | `ShaderMaterial` | `bool RemoveShaderParameter(string name)` | `YamaEngine/UI/ShaderMaterial.cs` | 131 |
| `RemoveStatic` | `RigidBodyWorld` | `void RemoveStatic(PhysicsBody2D body)` | `YamaEngine/UI/RigidBody2D.cs` | 255 |
| `RemoveTile` | `TileSet` | `bool RemoveTile(int id)` | `YamaEngine/UI/TileMap.cs` | 61 |
| `Render` | `UmgRoot` | `void Render(RHIViewport viewport)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 2005 |
| `Render` | `WidgetSystem` | `void Render()` | `YamaEngine/UI/WidgetSystem.cs` | 589 |
| `RenderGlyph` | `GlyphRenderer` | `void RenderGlyph(char ch, FontAtlas font, Vector2 pos, float size, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 1055 |
| `RenderMode` | `UILayoutEngine` | `UICanvasRenderMode RenderMode = UICanvasRenderMode.ScreenSpaceOverlay` | `YamaEngine/UI/UILayoutReal.cs` | 415 |
| `RenderOpacity` | `Widget` | `float RenderOpacity = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 436 |
| `RenderText` | `GlyphRenderer` | `(float width, float height) RenderText(` | `YamaEngine/UI/UIRendererReal.cs` | 1085 |
| `RenderTransformAngle` | `Widget` | `float RenderTransformAngle` | `YamaEngine/UI/UmgWidgetSystem.cs` | 440 |
| `RenderTransformScale` | `Widget` | `Vector2 RenderTransformScale = Vector2.One` | `YamaEngine/UI/UmgWidgetSystem.cs` | 439 |
| `RenderTransformTranslation` | `Widget` | `Vector2 RenderTransformTranslation = Vector2.Zero` | `YamaEngine/UI/UmgWidgetSystem.cs` | 438 |
| `Renderer` | `PaintContext` | `CanvasRenderer Renderer` | `YamaEngine/UI/WidgetBase.cs` | 48 |
| `Renderer` | `UmgRoot` | `UmgRenderer Renderer` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1932 |
| `Renderer` | `WidgetSystem` | `CanvasRenderer Renderer` | `YamaEngine/UI/WidgetSystem.cs` | 175 |
| `Reset` | `RectTransform` | `void Reset()` | `YamaEngine/UI/UILayoutReal.cs` | 357 |
| `Resolve` | `AdvancedStyleSheet` | `Dictionary<string, string> Resolve(string element, IEnumerable<string> classes, UIInteractionState state)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 152 |
| `ResolveBounce` | `RigidBody2D` | `void ResolveBounce(Vector2 normal)` | `YamaEngine/UI/RigidBody2D.cs` | 182 |
| `Resource` | `GodotResourceLoader` | `T? LoadThreadedRetrieve<T>(string path) where T : Resource` | `YamaEngine/UI/GodotResourceLoader.cs` | 226 |
| `ResourcePath` | `Resource` | `string ResourcePath` | `YamaEngine/UI/GodotResourceLoader.cs` | 30 |
| `ResourceType` | `CompositeResource` | `override string ResourceType` | `YamaEngine/UI/GodotResourceLoader.cs` | 57 |
| `ResourceType` | `Resource` | `abstract string ResourceType` | `YamaEngine/UI/GodotResourceLoader.cs` | 33 |
| `ResourceType` | `TextResource` | `override string ResourceType` | `YamaEngine/UI/GodotResourceLoader.cs` | 50 |
| `ResourceType` | `TextResourceSerializer` | `string ResourceType` | `YamaEngine/UI/ResourceSaver.cs` | 40 |
| `Restart` | `CPUParticles2D` | `void Restart()` | `YamaEngine/UI/CPUParticles2D.cs` | 261 |
| `Result` | `GodotResourceLoader` | `Resource? Result` | `YamaEngine/UI/GodotResourceLoader.cs` | 105 |
| `Resume` | `AnimatedSprite2D` | `void Resume()` | `YamaEngine/UI/Sprite2D.cs` | 294 |
| `Resume` | `Tween` | `void Resume()` | `YamaEngine/UI/Tween.cs` | 332 |
| `Resume` | `WidgetAnimationPlayer` | `void Resume()` | `YamaEngine/UI/WidgetAnimation.cs` | 208 |
| `RichText` | `TextBlock` | `bool RichText` | `YamaEngine/UI/WidgetControls.cs` | 33 |
| `RichText` | `TextWidget` | `bool RichText` | `YamaEngine/UI/UmgWidgetSystem.cs` | 642 |
| `Right` | `Rectangle` | `float Right` | `YamaEngine/UI/WidgetBase.cs` | 521 |
| `Right` | `UIRect` | `float Right` | `YamaEngine/UI/UILayoutReal.cs` | 74 |
| `RightToLeft` | `GridLayoutGroup` | `bool RightToLeft` | `YamaEngine/UI/UILayoutReal.cs` | 868 |
| `RigidBody2D` | `RigidBody2D` | `RigidBody2D(string name = "RigidBody2D") : base(name)` | `YamaEngine/UI/RigidBody2D.cs` | 98 |
| `RootWidget` | `UmgRoot` | `PanelWidget RootWidget` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1918 |
| `Roots` | `SceneTree2D` | `List<Node2D> Roots` | `YamaEngine/UI/Node2D.cs` | 256 |
| `Roots` | `WidgetTree` | `IReadOnlyList<WidgetBase> Roots` | `YamaEngine/UI/WidgetSystem.cs` | 47 |
| `Rotation` | `CanvasLayerReal` | `float Rotation` | `YamaEngine/UI/CanvasLayer.cs` | 70 |
| `Rotation` | `Node2D` | `float Rotation` | `YamaEngine/UI/Node2D.cs` | 156 |
| `Rotation` | `WidgetBase` | `float Rotation` | `YamaEngine/UI/WidgetBase.cs` | 120 |
| `Route` | `AdvancedUIEventRouter` | `UIEventTrace Route(UIEvent ev)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 261 |
| `RowDefinition` | `UnitType` | `RowDefinition(UnitType unit, float value = 0)` | `YamaEngine/UI/WidgetPanels.cs` | 347 |
| `RowSpacing` | `UnitType` | `float RowSpacing` | `YamaEngine/UI/WidgetPanels.cs` | 378 |
| `Rows` | `UnitType` | `List<RowDefinition> Rows` | `YamaEngine/UI/WidgetPanels.cs` | 376 |
| `Sample` | `ColorRamp` | `Vector4 Sample(float t)` | `YamaEngine/UI/CPUParticles2D.cs` | 57 |
| `Sample` | `WidgetAnimationTrack` | `Vector4 Sample(float time)` | `YamaEngine/UI/WidgetAnimation.cs` | 137 |
| `SampleFloat` | `AdvancedUIAnimationTimeline` | `float SampleFloat(string property, double time)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 348 |
| `Save` | `ResourceSaver` | `void Save(Resource resource, string path, IResourceStorageBackend backend)` | `YamaEngine/UI/ResourceSaver.cs` | 91 |
| `Scale` | `CanvasLayerReal` | `Vector2 Scale` | `YamaEngine/UI/CanvasLayer.cs` | 73 |
| `Scale` | `DPIScale` | `float Scale` | `YamaEngine/UI/UIRendererReal.cs` | 85 |
| `Scale` | `DPIScaler` | `static float Scale(float pixels)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1899 |
| `Scale` | `DPIScaler` | `static Vector2 Scale(Vector2 pixels)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1900 |
| `Scale` | `LayoutGeometry` | `float Scale` | `YamaEngine/UI/UmgWidgetSystem.cs` | 215 |
| `Scale` | `Node2D` | `Vector2 Scale` | `YamaEngine/UI/Node2D.cs` | 163 |
| `Scale` | `WidgetBase` | `Vector2 Scale` | `YamaEngine/UI/WidgetBase.cs` | 121 |
| `ScaleFactor` | `DPIScaler` | `static float ScaleFactor` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1887 |
| `ScaleFactor` | `UILayoutEngine` | `float ScaleFactor = 1f` | `YamaEngine/UI/UILayoutReal.cs` | 427 |
| `ScaleFontSize` | `DPIScaler` | `static float ScaleFontSize(float size)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1901 |
| `ScaleMatrix` | `DPIScale` | `Matrix3x2 ScaleMatrix` | `YamaEngine/UI/UIRendererReal.cs` | 112 |
| `ScaleRect` | `DPIScale` | `(float x, float y, float w, float h) ScaleRect(float x, float y, float w, float h)` | `YamaEngine/UI/UIRendererReal.cs` | 115 |
| `ScalerMode` | `UILayoutEngine` | `CanvasScalerMode ScalerMode = CanvasScalerMode.ConstantPixelSize` | `YamaEngine/UI/UILayoutReal.cs` | 424 |
| `ScreenOffset` | `ParallaxLayer` | `Vector2 ScreenOffset` | `YamaEngine/UI/Parallax2D.cs` | 40 |
| `ScreenToWidgetLocal` | `WidgetSystem` | `Vector2 ScreenToWidgetLocal(WidgetBase widget, Vector2 screenPos)` | `YamaEngine/UI/WidgetSystem.cs` | 394 |
| `ScreenToWorld` | `Camera2D` | `Vector2 ScreenToWorld(Vector2 screen)` | `YamaEngine/UI/Sprite2D.cs` | 455 |
| `Scroll` | `WidgetBase` | `event Action<WidgetBase, float>? Scroll` | `YamaEngine/UI/WidgetBase.cs` | 197 |
| `ScrollBarWidth` | `ScrollBoxWidget` | `float ScrollBarWidth = 10f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1125 |
| `ScrollBaseOffset` | `ParallaxBackground` | `Vector2 ScrollBaseOffset` | `YamaEngine/UI/Parallax2D.cs` | 89 |
| `ScrollBox` | `ScrollDirection` | `ScrollBox()` | `YamaEngine/UI/WidgetPanels.cs` | 576 |
| `ScrollOffset` | `ParallaxBackground` | `Vector2 ScrollOffset` | `YamaEngine/UI/Parallax2D.cs` | 92 |
| `ScrollOffset` | `ScrollBoxWidget` | `float ScrollOffset` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1121 |
| `ScrollOffsetX` | `ScrollDirection` | `float ScrollOffsetX` | `YamaEngine/UI/WidgetPanels.cs` | 546 |
| `ScrollOffsetY` | `ScrollDirection` | `float ScrollOffsetY` | `YamaEngine/UI/WidgetPanels.cs` | 547 |
| `ScrollPosition` | `ScrollDirection` | `float ScrollPosition` | `YamaEngine/UI/WidgetPanels.cs` | 545 |
| `ScrollToBottom` | `ScrollDirection` | `void ScrollToBottom()` | `YamaEngine/UI/WidgetPanels.cs` | 589 |
| `ScrollToEnd` | `ScrollBoxWidget` | `void ScrollToEnd()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1135 |
| `ScrollToLeft` | `ScrollDirection` | `void ScrollToLeft()` | `YamaEngine/UI/WidgetPanels.cs` | 595 |
| `ScrollToRight` | `ScrollDirection` | `void ScrollToRight()` | `YamaEngine/UI/WidgetPanels.cs` | 601 |
| `ScrollToTop` | `ScrollDirection` | `void ScrollToTop()` | `YamaEngine/UI/WidgetPanels.cs` | 583 |
| `ScrollbarColor` | `ScrollDirection` | `Color ScrollbarColor` | `YamaEngine/UI/WidgetPanels.cs` | 556 |
| `ScrollbarTrackColor` | `ScrollDirection` | `Color ScrollbarTrackColor` | `YamaEngine/UI/WidgetPanels.cs` | 557 |
| `ScrollbarWidth` | `ScrollDirection` | `float ScrollbarWidth` | `YamaEngine/UI/WidgetPanels.cs` | 555 |
| `SelectAll` | `TextBox` | `void SelectAll()` | `YamaEngine/UI/TextBox.cs` | 113 |
| `SelectedIndex` | `ComboBox` | `int SelectedIndex` | `YamaEngine/UI/WidgetControls.cs` | 1200 |
| `SelectedIndex` | `ComboBoxWidget` | `int SelectedIndex = -1` | `YamaEngine/UI/UmgWidgetSystem.cs` | 916 |
| `SelectedItem` | `ComboBox` | `string SelectedItem` | `YamaEngine/UI/WidgetControls.cs` | 1201 |
| `SelectedItem` | `Dropdown` | `string SelectedItem` | `YamaEngine/UI/ProgressBar.cs` | 34 |
| `SelectedItemColor` | `ComboBox` | `Color SelectedItemColor` | `YamaEngine/UI/WidgetControls.cs` | 1207 |
| `SelectedOption` | `ComboBoxWidget` | `string? SelectedOption` | `YamaEngine/UI/UmgWidgetSystem.cs` | 944 |
| `SelectedText` | `EditableTextBox` | `string SelectedText` | `YamaEngine/UI/WidgetControls.cs` | 586 |
| `SelectionColor` | `EditableTextBox` | `Color SelectionColor` | `YamaEngine/UI/WidgetControls.cs` | 579 |
| `Selector` | `AdvancedStyleSheet` | `string Selector = ""` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 123 |
| `Serialize` | `TextResourceSerializer` | `string Serialize(Resource resource)` | `YamaEngine/UI/ResourceSaver.cs` | 43 |
| `SerializerCount` | `ResourceSaver` | `int SerializerCount` | `YamaEngine/UI/ResourceSaver.cs` | 73 |
| `SetAnchor` | `RectTransform` | `void SetAnchor(Vector2 anchor)` | `YamaEngine/UI/UILayoutReal.cs` | 370 |
| `SetAnimationFps` | `SpriteFrames` | `void SetAnimationFps(string name, float fps)` | `YamaEngine/UI/Sprite2D.cs` | 161 |
| `SetAutoTileRules` | `TileMapAutotileExtensions` | `static void SetAutoTileRules(this TileMap map, AutoTileRules rules)` | `YamaEngine/UI/TileMapAutotile.cs` | 132 |
| `SetCell` | `TileMap` | `void SetCell(int layer, Vector2I coords, int tileId)` | `YamaEngine/UI/TileMap.cs` | 97 |
| `SetChildIndex` | `WidgetBase` | `void SetChildIndex(WidgetBase child, int index)` | `YamaEngine/UI/WidgetBase.cs` | 336 |
| `SetClipMode` | `CanvasItemClipExtensions` | `static void SetClipMode(this CanvasItem2D item, ClipMode mode)` | `YamaEngine/UI/CanvasItemClip.cs` | 91 |
| `SetClipRect` | `CanvasItemClipExtensions` | `static void SetClipRect(this CanvasItem2D item, ClipRect rect)` | `YamaEngine/UI/CanvasItemClip.cs` | 101 |
| `SetColor` | `TextBlock` | `TextBlock SetColor(Color color)` | `YamaEngine/UI/WidgetControls.cs` | 54 |
| `SetColumnSolid` | `Navigation2D` | `void SetColumnSolid(int x, int y0, int y1)` | `YamaEngine/UI/Navigation2D.cs` | 69 |
| `SetDPI` | `DPIScaler` | `static void SetDPI(float dpi)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1904 |
| `SetDelay` | `Tween` | `Tween SetDelay(float delay)` | `YamaEngine/UI/Tween.cs` | 214 |
| `SetDirty` | `RectTransform` | `void SetDirty()` | `YamaEngine/UI/UILayoutReal.cs` | 161 |
| `SetFocus` | `TextBox` | `void SetFocus(bool focused = true)` | `YamaEngine/UI/TextBox.cs` | 111 |
| `SetFocus` | `WidgetEventSystem` | `void SetFocus(Widget widget)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 365 |
| `SetFocus` | `WidgetSystem` | `void SetFocus(WidgetBase widget)` | `YamaEngine/UI/WidgetSystem.cs` | 282 |
| `SetFontSize` | `TextBlock` | `TextBlock SetFontSize(float size)` | `YamaEngine/UI/WidgetControls.cs` | 53 |
| `SetFrameRegion` | `SpriteFrames` | `void SetFrameRegion(string name, int index, Rect2 region)` | `YamaEngine/UI/Sprite2D.cs` | 198 |
| `SetFromDPI` | `DPIScale` | `void SetFromDPI(float dpi)` | `YamaEngine/UI/UIRendererReal.cs` | 97 |
| `SetLoop` | `SpriteFrames` | `void SetLoop(string name, bool loop)` | `YamaEngine/UI/Sprite2D.cs` | 153 |
| `SetLoops` | `Tween` | `Tween SetLoops(int loops)` | `YamaEngine/UI/Tween.cs` | 223 |
| `SetMousePosition` | `WidgetSystem` | `void SetMousePosition(Vector2 position)` | `YamaEngine/UI/WidgetSystem.cs` | 555 |
| `SetParallel` | `Tween` | `Tween SetParallel(bool parallel = true)` | `YamaEngine/UI/Tween.cs` | 185 |
| `SetParent` | `CanvasItem2D` | `void SetParent(CanvasItem2D? newParent)` | `YamaEngine/UI/Node2D.cs` | 84 |
| `SetParent` | `RectTransform` | `void SetParent(RectTransform? newParent)` | `YamaEngine/UI/UILayoutReal.cs` | 338 |
| `SetPlaybackSpeed` | `WidgetAnimationPlayer` | `void SetPlaybackSpeed(float speed)` | `YamaEngine/UI/WidgetAnimation.cs` | 215 |
| `SetPointSolid` | `Navigation2D` | `void SetPointSolid(int x, int y)` | `YamaEngine/UI/Navigation2D.cs` | 53 |
| `SetRowSolid` | `Navigation2D` | `void SetRowSolid(int y, int x0, int x1)` | `YamaEngine/UI/Navigation2D.cs` | 62 |
| `SetShaderParameter` | `ShaderMaterial` | `void SetShaderParameter(string name, object value)` | `YamaEngine/UI/ShaderMaterial.cs` | 108 |
| `SetStretchAnchor` | `RectTransform` | `void SetStretchAnchor()` | `YamaEngine/UI/UILayoutReal.cs` | 378 |
| `SetTargetPosition` | `Camera2D` | `void SetTargetPosition(Vector2 target)` | `YamaEngine/UI/Sprite2D.cs` | 388 |
| `SetText` | `TextBlock` | `TextBlock SetText(string text)` | `YamaEngine/UI/WidgetControls.cs` | 52 |
| `SetText` | `YamaClipboard` | `static void SetText(string text)` | `YamaEngine/UI/TextBox.cs` | 23 |
| `SetTopLeftAnchor` | `RectTransform` | `void SetTopLeftAnchor()` | `YamaEngine/UI/UILayoutReal.cs` | 386 |
| `SetTrans` | `Tween` | `Tween SetTrans(TweenTransition trans, TweenEase ease)` | `YamaEngine/UI/Tween.cs` | 203 |
| `SetVariable` | `AdvancedStyleSheet` | `AdvancedStyleSheet SetVariable(string name, string value)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 132 |
| `SetViewportSize` | `WidgetSystem` | `void SetViewportSize(float width, float height)` | `YamaEngine/UI/WidgetSystem.cs` | 657 |
| `SetVisibilityRect` | `CanvasItemClipExtensions` | `static void SetVisibilityRect(this CanvasItem2D item, VisibilityRect rect)` | `YamaEngine/UI/CanvasItemClip.cs` | 110 |
| `Shader` | `ShaderMaterial` | `Shader? Shader` | `YamaEngine/UI/ShaderMaterial.cs` | 85 |
| `ShadowColor` | `TextBlock` | `Color ShadowColor` | `YamaEngine/UI/WidgetControls.cs` | 26 |
| `ShadowOffset` | `TextBlock` | `Vector2 ShadowOffset` | `YamaEngine/UI/WidgetControls.cs` | 27 |
| `Shape` | `Area2D` | `Shape2D? Shape` | `YamaEngine/UI/Area2D.cs` | 106 |
| `ShowPercentText` | `ProgressBar` | `bool ShowPercentText` | `YamaEngine/UI/WidgetControls.cs` | 986 |
| `ShowScrollbar` | `ScrollDirection` | `bool ShowScrollbar` | `YamaEngine/UI/WidgetPanels.cs` | 554 |
| `Size` | `ClipRect` | `Vector2 Size` | `YamaEngine/UI/CanvasItemClip.cs` | 38 |
| `Size` | `DrawCommand` | `Vector2 Size` | `YamaEngine/UI/CanvasItemDraw.cs` | 41 |
| `Size` | `DrawImageCmd` | `Vector2 Size` | `YamaEngine/UI/CanvasRenderer.cs` | 98 |
| `Size` | `FillRectCmd` | `Vector2 Size` | `YamaEngine/UI/CanvasRenderer.cs` | 45 |
| `Size` | `FontGlyph` | `Vector2 Size` | `YamaEngine/UI/UIRendererReal.cs` | 626 |
| `Size` | `GlyphInfo` | `Vector2 Size` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1431 |
| `Size` | `LayoutGeometry` | `Vector2 Size` | `YamaEngine/UI/UmgWidgetSystem.cs` | 214 |
| `Size` | `Rectangle` | `Vector2 Size` | `YamaEngine/UI/WidgetBase.cs` | 524 |
| `Size` | `RichTextSegment` | `float Size` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1442 |
| `Size` | `SlateFontInfo` | `float Size = 14f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 101 |
| `Size` | `StrokeRectCmd` | `Vector2 Size` | `YamaEngine/UI/CanvasRenderer.cs` | 57 |
| `Size` | `ViewportReal` | `Vector2 Size` | `YamaEngine/UI/CanvasLayer.cs` | 27 |
| `Size` | `VisibilityRect` | `Vector2 Size` | `YamaEngine/UI/CanvasItemClip.cs` | 64 |
| `Size` | `WidgetBase` | `Vector2 Size` | `YamaEngine/UI/WidgetBase.cs` | 119 |
| `SizeBox` | `SizeBox` | `SizeBox()` | `YamaEngine/UI/WidgetPanels.cs` | 874 |
| `SizeDelta` | `RectTransform` | `Vector2 SizeDelta` | `YamaEngine/UI/UILayoutReal.cs` | 187 |
| `SizeToContent` | `WidgetBase` | `bool SizeToContent` | `YamaEngine/UI/WidgetBase.cs` | 165 |
| `SkylineNode` | `FontAtlas` | `SkylineNode(int x, int y, int w)` | `YamaEngine/UI/UIRendererReal.cs` | 665 |
| `Sleeping` | `RigidBody2D` | `bool Sleeping` | `YamaEngine/UI/RigidBody2D.cs` | 43 |
| `SlideCollisions` | `KinematicBody2D` | `IReadOnlyList<SlideCollision> SlideCollisions` | `YamaEngine/UI/KinematicBody2D.cs` | 70 |
| `Slider` | `Slider` | `Slider()` | `YamaEngine/UI/WidgetControls.cs` | 867 |
| `Solid` | `Tile` | `bool Solid` | `YamaEngine/UI/TileMap.cs` | 34 |
| `Solve` | `AdvancedUILayoutSolver` | `IReadOnlyList<AdvancedUIRect> Solve()` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 85 |
| `SortKey` | `UIBatch` | `long SortKey` | `YamaEngine/UI/UIRendererReal.cs` | 1324 |
| `SortLayers` | `CanvasLayerStack` | `void SortLayers()` | `YamaEngine/UI/CanvasLayer.cs` | 184 |
| `Sorted` | `CanvasLayerStack` | `IReadOnlyList<CanvasLayerReal> Sorted` | `YamaEngine/UI/CanvasLayer.cs` | 167 |
| `SourcePath` | `Binding` | `string? SourcePath` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1189 |
| `SpacerWidget` | `SpacerWidget` | `SpacerWidget()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 686 |
| `SpacerWidget` | `SpacerWidget` | `SpacerWidget(float w, float h)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 687 |
| `Spacing` | `FontAtlas` | `float Spacing = 1f` | `YamaEngine/UI/UIRendererReal.cs` | 648 |
| `Spacing` | `HorizontalBox` | `float Spacing` | `YamaEngine/UI/WidgetPanels.cs` | 107 |
| `Spacing` | `HorizontalBoxWidget` | `float Spacing = 4f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1073 |
| `Spacing` | `HorizontalLayoutGroup` | `float Spacing = 5f` | `YamaEngine/UI/UILayoutReal.cs` | 731 |
| `Spacing` | `VerticalBox` | `float Spacing` | `YamaEngine/UI/WidgetPanels.cs` | 206 |
| `Spacing` | `VerticalBoxWidget` | `float Spacing = 4f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1051 |
| `Spacing` | `VerticalLayoutGroup` | `float Spacing = 5f` | `YamaEngine/UI/UILayoutReal.cs` | 578 |
| `Specificity` | `AdvancedStyleSheet` | `int Specificity` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 125 |
| `SpeedScale` | `AnimatedSprite2D` | `float SpeedScale` | `YamaEngine/UI/Sprite2D.cs` | 247 |
| `SpeedScale` | `Tween` | `float SpeedScale` | `YamaEngine/UI/Tween.cs` | 121 |
| `Spread` | `CPUParticles2D` | `float Spread` | `YamaEngine/UI/CPUParticles2D.cs` | 111 |
| `Spread` | `SDFFontAtlas` | `float Spread = 4f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1399 |
| `Sprite2D` | `Sprite2D` | `Sprite2D(string name = "Sprite2D") : base(name)` | `YamaEngine/UI/Sprite2D.cs` | 44 |
| `SpriteFrame` | `SpriteFrame` | `SpriteFrame()` | `YamaEngine/UI/Sprite2D.cs` | 88 |
| `SpriteFrame` | `SpriteFrame` | `SpriteFrame(Rect2 region, float duration)` | `YamaEngine/UI/Sprite2D.cs` | 89 |
| `Star` | `UnitType` | `static RowDefinition Star(float weight = 1f)` | `YamaEngine/UI/WidgetPanels.cs` | 354 |
| `Star` | `UnitType` | `static ColumnDefinition Star(float weight = 1f)` | `YamaEngine/UI/WidgetPanels.cs` | 372 |
| `Start` | `DrawLineCmd` | `Vector2 Start` | `YamaEngine/UI/CanvasRenderer.cs` | 69 |
| `Start` | `Tween` | `void Start()` | `YamaEngine/UI/Tween.cs` | 307 |
| `StartOffset` | `GridLayoutGroup` | `Vector2 StartOffset = Vector2.Zero` | `YamaEngine/UI/UILayoutReal.cs` | 865 |
| `StartTime` | `AnimationTrack` | `float StartTime` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1293 |
| `State` | `AdvancedStyleSheet` | `UIInteractionState? State` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 126 |
| `State` | `AnimatedSprite2D` | `SpriteAnimState State` | `YamaEngine/UI/Sprite2D.cs` | 238 |
| `State` | `CheckBox` | `CheckBoxState State` | `YamaEngine/UI/WidgetControls.cs` | 1087 |
| `State` | `Tween` | `TweenState State` | `YamaEngine/UI/Tween.cs` | 115 |
| `State` | `WidgetAnimationPlayer` | `WidgetAnimationPlaybackState State` | `YamaEngine/UI/WidgetAnimation.cs` | 188 |
| `StaticBody2D` | `StaticBody2D` | `StaticBody2D(string name = "StaticBody2D") : base(name)` | `YamaEngine/UI/KinematicBody2D.cs` | 58 |
| `StaticCount` | `RigidBodyWorld` | `int StaticCount` | `YamaEngine/UI/RigidBody2D.cs` | 241 |
| `Status` | `GodotResourceLoader` | `LoadThreadedStatus Status = LoadThreadedStatus.InProgress` | `YamaEngine/UI/GodotResourceLoader.cs` | 104 |
| `Step` | `RigidBodyWorld` | `void Step(float dt)` | `YamaEngine/UI/RigidBody2D.cs` | 261 |
| `Step` | `SliderWidget` | `float Step = 0f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 780 |
| `StepCount` | `Tween` | `int StepCount` | `YamaEngine/UI/Tween.cs` | 118 |
| `StepSize` | `Slider` | `float StepSize` | `YamaEngine/UI/WidgetControls.cs` | 850 |
| `Stop` | `AnimatedSprite2D` | `void Stop()` | `YamaEngine/UI/Sprite2D.cs` | 286 |
| `Stop` | `Tween` | `void Stop()` | `YamaEngine/UI/Tween.cs` | 335 |
| `Stop` | `WidgetAnimation` | `void Stop()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1318 |
| `Stop` | `WidgetAnimationPlayer` | `void Stop()` | `YamaEngine/UI/WidgetAnimation.cs` | 209 |
| `StopCount` | `ColorRamp` | `int StopCount` | `YamaEngine/UI/CPUParticles2D.cs` | 84 |
| `StopPropagation` | `UIEvent` | `void StopPropagation()` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 225 |
| `Stopped` | `UIEventTrace` | `bool Stopped` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 234 |
| `Stretch` | `Image` | `ImageStretch Stretch` | `YamaEngine/UI/WidgetControls.cs` | 135 |
| `StrokeRect` | `CanvasRenderer` | `void StrokeRect(Vector2 position, Vector2 size, Color color, float thickness = 1f, float cornerRadius = 0f)` | `YamaEngine/UI/CanvasRenderer.cs` | 248 |
| `StrokeRectCmd` | `StrokeRectCmd` | `StrokeRectCmd(Vector2 pos, Vector2 size, Color color, float thickness = 1f, float cornerRadius = 0f)` | `YamaEngine/UI/CanvasRenderer.cs` | 61 |
| `Style` | `UmgRoot` | `SlateStyle Style` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1934 |
| `Tag` | `WidgetBase` | `object? Tag` | `YamaEngine/UI/WidgetBase.cs` | 108 |
| `Target` | `Binding` | `Widget? Target` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1187 |
| `Target` | `ContentSizeFitter` | `RectTransform Target` | `YamaEngine/UI/UILayoutReal.cs` | 974 |
| `Target` | `GridLayoutGroup` | `RectTransform Target` | `YamaEngine/UI/UILayoutReal.cs` | 850 |
| `Target` | `HorizontalLayoutGroup` | `RectTransform Target` | `YamaEngine/UI/UILayoutReal.cs` | 728 |
| `Target` | `TweenStep` | `Node2D? Target` | `YamaEngine/UI/Tween.cs` | 62 |
| `Target` | `VerticalLayoutGroup` | `RectTransform Target` | `YamaEngine/UI/UILayoutReal.cs` | 575 |
| `TargetId` | `UIEvent` | `string TargetId` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 215 |
| `TargetProperty` | `Binding` | `string? TargetProperty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1188 |
| `TemplateMask` | `AutoTileCandidate` | `TileNeighbor TemplateMask` | `YamaEngine/UI/TileMapAutotile.cs` | 61 |
| `Text` | `Button` | `string Text` | `YamaEngine/UI/WidgetControls.cs` | 236 |
| `Text` | `ButtonWidget` | `string Text = "Button"` | `YamaEngine/UI/UmgWidgetSystem.cs` | 982 |
| `Text` | `CheckBox` | `string Text` | `YamaEngine/UI/WidgetControls.cs` | 1095 |
| `Text` | `DrawTextCmd` | `string Text = string.Empty` | `YamaEngine/UI/CanvasRenderer.cs` | 81 |
| `Text` | `EditableTextBox` | `string Text` | `YamaEngine/UI/WidgetControls.cs` | 553 |
| `Text` | `RichTextSegment` | `string Text` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1438 |
| `Text` | `TextBlock` | `string Text` | `YamaEngine/UI/WidgetControls.cs` | 20 |
| `Text` | `TextBlockButton` | `string Text` | `YamaEngine/UI/WidgetControls.cs` | 401 |
| `Text` | `TextBox` | `string Text = "", Placeholder = "Enter text...", FontName = "Default"` | `YamaEngine/UI/TextBox.cs` | 29 |
| `Text` | `TextResource` | `string Text` | `YamaEngine/UI/GodotResourceLoader.cs` | 49 |
| `Text` | `TextWidget` | `string Text = string.Empty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 634 |
| `Text` | `YamaClipboard` | `static string Text` | `YamaEngine/UI/TextBox.cs` | 18 |
| `TextBlock` | `TextBlock` | `TextBlock()` | `YamaEngine/UI/WidgetControls.cs` | 40 |
| `TextBlock` | `TextBlock` | `TextBlock(string text) : this()` | `YamaEngine/UI/WidgetControls.cs` | 46 |
| `TextBlockButton` | `TextBlockButton` | `TextBlockButton()` | `YamaEngine/UI/WidgetControls.cs` | 407 |
| `TextBox` | `TextBox` | `TextBox()` | `YamaEngine/UI/TextBox.cs` | 44 |
| `TextColor` | `Button` | `Color TextColor` | `YamaEngine/UI/WidgetControls.cs` | 216 |
| `TextColor` | `ButtonWidget` | `Color TextColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 988 |
| `TextColor` | `CheckBox` | `Color TextColor` | `YamaEngine/UI/WidgetControls.cs` | 1102 |
| `TextColor` | `ComboBox` | `Color TextColor` | `YamaEngine/UI/WidgetControls.cs` | 1205 |
| `TextColor` | `ComboBoxWidget` | `Color TextColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 918 |
| `TextColor` | `EditableTextBox` | `Color TextColor` | `YamaEngine/UI/WidgetControls.cs` | 575 |
| `TextColor` | `InputFieldWidget` | `Color TextColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 847 |
| `TextHAlign` | `TextWidget` | `HAlign TextHAlign = HAlign.Left` | `YamaEngine/UI/UmgWidgetSystem.cs` | 640 |
| `TextInput` | `WidgetBase` | `event Action<WidgetBase, char>? TextInput` | `YamaEngine/UI/WidgetBase.cs` | 194 |
| `TextShadowColor` | `Button` | `Color TextShadowColor` | `YamaEngine/UI/WidgetControls.cs` | 217 |
| `TextShadowOffset` | `Button` | `Vector2 TextShadowOffset` | `YamaEngine/UI/WidgetControls.cs` | 218 |
| `TextVAlign` | `TextWidget` | `VAlign TextVAlign = VAlign.Top` | `YamaEngine/UI/UmgWidgetSystem.cs` | 641 |
| `Texture` | `DrawImageCmd` | `object Texture` | `YamaEngine/UI/CanvasRenderer.cs` | 96 |
| `TextureId` | `UIBatch` | `int TextureId` | `YamaEngine/UI/UIRendererReal.cs` | 1303 |
| `TextureName` | `DrawElement` | `string TextureName` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1517 |
| `TextureName` | `Image` | `string TextureName` | `YamaEngine/UI/WidgetControls.cs` | 132 |
| `TextureName` | `SlateBrush` | `string TextureName = string.Empty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 76 |
| `TextureName` | `UIBatch` | `string TextureName = ""` | `YamaEngine/UI/UIRendererReal.cs` | 1306 |
| `TexturePath` | `Sprite2D` | `string TexturePath` | `YamaEngine/UI/Sprite2D.cs` | 24 |
| `TexturePath` | `Tile` | `string TexturePath` | `YamaEngine/UI/TileMap.cs` | 28 |
| `Thickness` | `DrawLineCmd` | `float Thickness` | `YamaEngine/UI/CanvasRenderer.cs` | 72 |
| `Thickness` | `SlateBorderStyle` | `float Thickness = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 115 |
| `Thickness` | `StrokeRectCmd` | `float Thickness` | `YamaEngine/UI/CanvasRenderer.cs` | 59 |
| `ThreadedTaskCount` | `GodotResourceLoader` | `int ThreadedTaskCount` | `YamaEngine/UI/GodotResourceLoader.cs` | 99 |
| `ThumbColor` | `Slider` | `Color ThumbColor` | `YamaEngine/UI/WidgetControls.cs` | 858 |
| `ThumbSize` | `Slider` | `float ThumbSize` | `YamaEngine/UI/WidgetControls.cs` | 860 |
| `Tick` | `CanvasPanelWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1041 |
| `Tick` | `ChildAlignment` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 262 |
| `Tick` | `DistributionMode` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 188 |
| `Tick` | `EcsUIBridge` | `void Tick(float deltaTime)` | `YamaEngine/UI/EcsUIBridge.cs` | 64 |
| `Tick` | `EditableTextBox` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetControls.cs` | 770 |
| `Tick` | `HorizontalBoxWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1085 |
| `Tick` | `InputFieldWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 883 |
| `Tick` | `Overlay` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 322 |
| `Tick` | `PanelWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 595 |
| `Tick` | `ProgressBar` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetControls.cs` | 1003 |
| `Tick` | `ProgressBarWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 704 |
| `Tick` | `ScrollDirection` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 762 |
| `Tick` | `SizeBox` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 920 |
| `Tick` | `SpaceMode` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 58 |
| `Tick` | `UmgRoot` | `void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1978 |
| `Tick` | `UnitType` | `override void Tick(float deltaTime)` | `YamaEngine/UI/WidgetPanels.cs` | 524 |
| `Tick` | `VerticalBoxWidget` | `override void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1063 |
| `Tick` | `Widget` | `virtual void Tick(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 522 |
| `Tick` | `WidgetAnimationPlayer` | `bool Tick(float deltaTime, out IReadOnlyList<AnimationTrack> activeTracks)` | `YamaEngine/UI/WidgetAnimation.cs` | 218 |
| `Tick` | `WidgetBase` | `virtual void Tick(float deltaTime)` | `YamaEngine/UI/WidgetBase.cs` | 484 |
| `Tile` | `Tile` | `Tile()` | `YamaEngine/UI/TileMap.cs` | 39 |
| `Tile` | `Tile` | `Tile(int id)` | `YamaEngine/UI/TileMap.cs` | 40 |
| `TileCount` | `TileSet` | `int TileCount` | `YamaEngine/UI/TileMap.cs` | 52 |
| `TileId` | `AutoTileCandidate` | `int TileId` | `YamaEngine/UI/TileMapAutotile.cs` | 58 |
| `TileMap` | `TileMap` | `TileMap(string name = "TileMap") : base(name)` | `YamaEngine/UI/TileMap.cs` | 84 |
| `TileSet` | `TileMap` | `TileSet TileSet` | `YamaEngine/UI/TileMap.cs` | 73 |
| `Time` | `AdvancedUIAnimationTimeline` | `double Time` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 326 |
| `Time` | `ShaderMaterial` | `float Time` | `YamaEngine/UI/ShaderMaterial.cs` | 99 |
| `Time` | `WidgetKeyframe` | `float Time` | `YamaEngine/UI/WidgetAnimation.cs` | 110 |
| `TimeStep` | `PhysicsWorld` | `float TimeStep` | `YamaEngine/UI/KinematicBody2D.cs` | 214 |
| `TimeStep` | `RigidBodyWorld` | `float TimeStep` | `YamaEngine/UI/RigidBody2D.cs` | 235 |
| `Timestamp` | `WidgetEventArgs` | `float Timestamp` | `YamaEngine/UI/UmgWidgetSystem.cs` | 237 |
| `Tint` | `DrawImageCmd` | `Color Tint` | `YamaEngine/UI/CanvasRenderer.cs` | 99 |
| `Tint` | `Sprite2D` | `Vector4 Tint` | `YamaEngine/UI/Sprite2D.cs` | 42 |
| `TintColor` | `Image` | `new Color TintColor` | `YamaEngine/UI/WidgetControls.cs` | 136 |
| `TintColor` | `SlateBrush` | `Color TintColor = Color.White` | `YamaEngine/UI/UmgWidgetSystem.cs` | 74 |
| `TintColor` | `WidgetBase` | `Color TintColor` | `YamaEngine/UI/WidgetBase.cs` | 163 |
| `To` | `AnimationTrack` | `float To` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1292 |
| `To` | `TweenStep` | `float To` | `YamaEngine/UI/Tween.cs` | 71 |
| `ToGlobal` | `Node2D` | `Vector2 ToGlobal(Vector2 localPoint)` | `YamaEngine/UI/Node2D.cs` | 225 |
| `ToLocal` | `Node2D` | `Vector2 ToLocal(Vector2 globalPoint)` | `YamaEngine/UI/Node2D.cs` | 229 |
| `ToLogical` | `DPIScale` | `float ToLogical(float physical)` | `YamaEngine/UI/UIRendererReal.cs` | 103 |
| `ToLogical` | `DPIScale` | `Vector2 ToLogical(Vector2 physical)` | `YamaEngine/UI/UIRendererReal.cs` | 109 |
| `ToPhysical` | `DPIScale` | `float ToPhysical(float logical)` | `YamaEngine/UI/UIRendererReal.cs` | 100 |
| `ToPhysical` | `DPIScale` | `Vector2 ToPhysical(Vector2 logical)` | `YamaEngine/UI/UIRendererReal.cs` | 106 |
| `ToString` | `Rectangle` | `override string ToString()` | `YamaEngine/UI/WidgetBase.cs` | 556 |
| `ToString` | `UIRect` | `override string ToString()` | `YamaEngine/UI/UILayoutReal.cs` | 100 |
| `ToString` | `Vector2I` | `override string ToString()` | `YamaEngine/UI/TileMap.cs` | 189 |
| `ToVector4` | `Color` | `Vector4 ToVector4()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 57 |
| `Toggle` | `Toggle` | `Toggle()` | `YamaEngine/UI/ProgressBar.cs` | 10 |
| `ToolTip` | `Widget` | `string ToolTip = string.Empty` | `YamaEngine/UI/UmgWidgetSystem.cs` | 446 |
| `TooltipText` | `WidgetBase` | `string TooltipText` | `YamaEngine/UI/WidgetBase.cs` | 109 |
| `Top` | `UIRect` | `float Top` | `YamaEngine/UI/UILayoutReal.cs` | 76 |
| `TotalEmitted` | `CPUParticles2D` | `int TotalEmitted` | `YamaEngine/UI/CPUParticles2D.cs` | 130 |
| `TotalIndexCount` | `UIBatchManager` | `int TotalIndexCount()` | `YamaEngine/UI/UIRendererReal.cs` | 1411 |
| `TotalVertexCount` | `UIBatchManager` | `int TotalVertexCount()` | `YamaEngine/UI/UIRendererReal.cs` | 1403 |
| `TrackColor` | `Slider` | `Color TrackColor` | `YamaEngine/UI/WidgetControls.cs` | 857 |
| `TrackThickness` | `Slider` | `float TrackThickness` | `YamaEngine/UI/WidgetControls.cs` | 861 |
| `TrackType` | `WidgetAnimationTrack` | `WidgetTrackType TrackType` | `YamaEngine/UI/WidgetAnimation.cs` | 125 |
| `Transform` | `DrawCmd` | `Matrix4x4 Transform = Matrix4x4.Identity` | `YamaEngine/UI/CanvasRenderer.cs` | 37 |
| `TransformCommand` | `CanvasItemDrawExtensions` | `static DrawCommand TransformCommand(DrawCommand cmd, Matrix3x2 xform)` | `YamaEngine/UI/CanvasItemDraw.cs` | 153 |
| `Transition` | `TweenStep` | `TweenTransition Transition` | `YamaEngine/UI/Tween.cs` | 77 |
| `Translate` | `Node2D` | `void Translate(Vector2 delta)` | `YamaEngine/UI/Node2D.cs` | 236 |
| `Tree` | `WidgetSystem` | `WidgetTree Tree` | `YamaEngine/UI/WidgetSystem.cs` | 174 |
| `TruncateWithEllipsis` | `TextBlock` | `bool TruncateWithEllipsis` | `YamaEngine/UI/WidgetControls.cs` | 38 |
| `TryGetGlyph` | `SDFFontAtlas` | `bool TryGetGlyph(char c, out GlyphInfo info)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1408 |
| `TweenCallback` | `Tween` | `Tween TweenCallback(Action action)` | `YamaEngine/UI/Tween.cs` | 162 |
| `TweenInterval` | `Tween` | `Tween TweenInterval(float duration)` | `YamaEngine/UI/Tween.cs` | 151 |
| `TweenPropertyStep` | `Tween` | `Tween TweenPropertyStep(Node2D target, TweenProperty property, float to, float duration)` | `YamaEngine/UI/Tween.cs` | 137 |
| `Type` | `AnimationTrack` | `AnimationTrackType Type` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1290 |
| `Type` | `DrawCmd` | `DrawCmdType Type` | `YamaEngine/UI/CanvasRenderer.cs` | 34 |
| `Type` | `DrawElement` | `DrawElementType Type` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1512 |
| `Type` | `SlateBrush` | `BrushType Type = BrushType.SolidColor` | `YamaEngine/UI/UmgWidgetSystem.cs` | 72 |
| `Type` | `UIEvent` | `string Type` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 214 |
| `UIBatch` | `UIBatch` | `UIBatch()` | `YamaEngine/UI/UIRendererReal.cs` | 1329 |
| `UIBatch` | `UIBatch` | `UIBatch(int materialId, int textureId, string texName, int blend, bool transparent)` | `YamaEngine/UI/UIRendererReal.cs` | 1331 |
| `UIClipRect` | `UIClipRect` | `UIClipRect(float x, float y, float w, float h)` | `YamaEngine/UI/UIRendererReal.cs` | 1428 |
| `UIEvent` | `UIEvent` | `UIEvent(string type, string targetId)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 219 |
| `UIRect` | `UIRect` | `UIRect(float x, float y, float w, float h)` | `YamaEngine/UI/UILayoutReal.cs` | 66 |
| `UIScaleCurve` | `DPIScaler` | `static float UIScaleCurve = 1f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1884 |
| `UISimpleVertex` | `UISimpleVertex` | `UISimpleVertex(Vector2 pos, Vector2 uv, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 60 |
| `UIVertex` | `UIVertex` | `UIVertex(Vector2 pos, Vector2 uv, Vector4 color, byte fontChannel = 3)` | `YamaEngine/UI/UIRendererReal.cs` | 36 |
| `UIVertex` | `UIVertex` | `UIVertex(Vector2 pos, Vector2 uv, Vector4 color)` | `YamaEngine/UI/UIRendererReal.cs` | 44 |
| `UV` | `UISimpleVertex` | `Vector2 UV` | `YamaEngine/UI/UIRendererReal.cs` | 57 |
| `UV` | `UIVertex` | `Vector2 UV` | `YamaEngine/UI/UIRendererReal.cs` | 32 |
| `UVMax` | `GlyphInfo` | `Vector2 UVMax` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1429 |
| `UVMin` | `GlyphInfo` | `Vector2 UVMin` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1428 |
| `UVRegion` | `Image` | `Vector4 UVRegion` | `YamaEngine/UI/WidgetControls.cs` | 137 |
| `UmgRoot` | `UmgRoot` | `UmgRoot()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1938 |
| `UncheckedColor` | `CheckBox` | `Color UncheckedColor` | `YamaEngine/UI/WidgetControls.cs` | 1099 |
| `Unhover` | `WidgetBase` | `event Action<WidgetBase>? Unhover` | `YamaEngine/UI/WidgetBase.cs` | 199 |
| `UniformCount` | `Shader` | `int UniformCount` | `YamaEngine/UI/ShaderMaterial.cs` | 68 |
| `UniformNames` | `Shader` | `IReadOnlyCollection<string> UniformNames` | `YamaEngine/UI/ShaderMaterial.cs` | 71 |
| `Unit` | `UnitType` | `UnitType Unit` | `YamaEngine/UI/WidgetPanels.cs` | 344 |
| `Unit` | `UnitType` | `UnitType Unit` | `YamaEngine/UI/WidgetPanels.cs` | 362 |
| `Unload` | `GodotResourceLoader` | `bool Unload(string path)` | `YamaEngine/UI/GodotResourceLoader.cs` | 154 |
| `Unreference` | `Resource` | `bool Unreference()` | `YamaEngine/UI/GodotResourceLoader.cs` | 39 |
| `UnregisterContentSizeFitter` | `UILayoutEngine` | `void UnregisterContentSizeFitter(ContentSizeFitter fitter)` | `YamaEngine/UI/UILayoutReal.cs` | 538 |
| `UnregisterLayoutGroup` | `UILayoutEngine` | `void UnregisterLayoutGroup(ILayoutGroup group)` | `YamaEngine/UI/UILayoutReal.cs` | 532 |
| `Update` | `AnimatedSprite2D` | `override void Update(float dt)` | `YamaEngine/UI/Sprite2D.cs` | 303 |
| `Update` | `Area2DWorld` | `void Update()` | `YamaEngine/UI/Area2D.cs` | 195 |
| `Update` | `BindingManager` | `void Update()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1269 |
| `Update` | `CPUParticles2D` | `void Update(float dt)` | `YamaEngine/UI/CPUParticles2D.cs` | 205 |
| `Update` | `Camera2D` | `void Update(float deltaTime)` | `YamaEngine/UI/Sprite2D.cs` | 419 |
| `Update` | `EcsUIBridge` | `void Update(float deltaTime, Vector2 screenSize)` | `YamaEngine/UI/EcsUIBridge.cs` | 45 |
| `Update` | `Node2D` | `virtual void Update(float dt)` | `YamaEngine/UI/Node2D.cs` | 239 |
| `Update` | `SceneTree2D` | `void Update(float dt)` | `YamaEngine/UI/Node2D.cs` | 316 |
| `Update` | `ShaderMaterial` | `void Update(float delta)` | `YamaEngine/UI/ShaderMaterial.cs` | 146 |
| `Update` | `Tween` | `void Update(float dt)` | `YamaEngine/UI/Tween.cs` | 345 |
| `Update` | `TweenFactory` | `void Update(float dt)` | `YamaEngine/UI/Tween.cs` | 469 |
| `Update` | `UmgRoot` | `void Update(float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1949 |
| `Update` | `WidgetAnimation` | `void Update(Widget target, float dt)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1322 |
| `Update` | `WidgetSystem` | `void Update(float deltaTime)` | `YamaEngine/UI/WidgetSystem.cs` | 566 |
| `UpdateFrame` | `ShaderMaterial` | `void UpdateFrame(float delta)` | `YamaEngine/UI/ShaderMaterial.cs` | 149 |
| `UpdateLayout` | `UILayoutEngine` | `void UpdateLayout()` | `YamaEngine/UI/UILayoutReal.cs` | 442 |
| `UpdateLayout` | `WidgetTree` | `void UpdateLayout()` | `YamaEngine/UI/WidgetSystem.cs` | 143 |
| `UpdateScroll` | `ParallaxBackground` | `void UpdateScroll()` | `YamaEngine/UI/Parallax2D.cs` | 122 |
| `UpdateSize` | `ContentSizeFitter` | `void UpdateSize()` | `YamaEngine/UI/UILayoutReal.cs` | 989 |
| `UpdateSleep` | `RigidBody2D` | `bool UpdateSleep()` | `YamaEngine/UI/RigidBody2D.cs` | 201 |
| `VHeight` | `FontGlyph` | `float U, V, UWidth, VHeight` | `YamaEngine/UI/UIRendererReal.cs` | 604 |
| `Value` | `AdvancedUIAnimationTimeline` | `float Value` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 327 |
| `Value` | `Slider` | `float Value` | `YamaEngine/UI/WidgetControls.cs` | 849 |
| `Value` | `SliderWidget` | `float Value = 0.5f` | `YamaEngine/UI/UmgWidgetSystem.cs` | 777 |
| `Value` | `UnitType` | `float Value` | `YamaEngine/UI/WidgetPanels.cs` | 363 |
| `Vector2I` | `Vector2I` | `Vector2I(int x, int y)` | `YamaEngine/UI/TileMap.cs` | 184 |
| `Velocity` | `KinematicBody2D` | `Vector2 Velocity` | `YamaEngine/UI/KinematicBody2D.cs` | 67 |
| `Velocity` | `Particle2D` | `Vector2 Velocity` | `YamaEngine/UI/CPUParticles2D.cs` | 29 |
| `VertexCount` | `DrawElement` | `int VertexCount` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1514 |
| `VertexCount` | `UIBatch` | `int VertexCount` | `YamaEngine/UI/UIRendererReal.cs` | 1318 |
| `VertexStart` | `DrawElement` | `int VertexStart` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1513 |
| `Vertical` | `Alignment` | `float Vertical` | `YamaEngine/UI/UmgWidgetSystem.cs` | 199 |
| `VerticalAlignment` | `TextBlock` | `VAlign VerticalAlignment` | `YamaEngine/UI/WidgetControls.cs` | 31 |
| `VerticalAlignment` | `WidgetSlot` | `VAlign VerticalAlignment = VAlign.Fill` | `YamaEngine/UI/UmgWidgetSystem.cs` | 621 |
| `VerticalBox` | `ChildAlignment` | `VerticalBox()` | `YamaEngine/UI/WidgetPanels.cs` | 211 |
| `VerticalFit` | `ContentSizeFitter` | `UIFitMode VerticalFit = UIFitMode.PreferredSize` | `YamaEngine/UI/UILayoutReal.cs` | 980 |
| `Vertices` | `GlyphRenderer` | `List<UIVertex> Vertices` | `YamaEngine/UI/UIRendererReal.cs` | 1046 |
| `Vertices` | `UIRendererReal` | `IReadOnlyList<UIVertex> Vertices` | `YamaEngine/UI/UIRendererReal.cs` | 1495 |
| `ViewHeight` | `ScrollBoxWidget` | `float ViewHeight` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1123 |
| `ViewportHeight` | `CanvasRenderer` | `float ViewportHeight` | `YamaEngine/UI/CanvasRenderer.cs` | 146 |
| `ViewportHeight` | `WidgetSystem` | `float ViewportHeight` | `YamaEngine/UI/WidgetSystem.cs` | 197 |
| `ViewportReal` | `ViewportReal` | `ViewportReal()` | `YamaEngine/UI/CanvasLayer.cs` | 35 |
| `ViewportReal` | `ViewportReal` | `ViewportReal(string name, Vector2 size)` | `YamaEngine/UI/CanvasLayer.cs` | 36 |
| `ViewportSize` | `Camera2D` | `Vector2 ViewportSize` | `YamaEngine/UI/Sprite2D.cs` | 349 |
| `ViewportSize` | `UmgRoot` | `Vector2 ViewportSize` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1936 |
| `ViewportSize` | `WidgetSystem` | `Vector2 ViewportSize` | `YamaEngine/UI/WidgetSystem.cs` | 198 |
| `ViewportWidth` | `CanvasRenderer` | `float ViewportWidth` | `YamaEngine/UI/CanvasRenderer.cs` | 145 |
| `ViewportWidth` | `WidgetSystem` | `float ViewportWidth` | `YamaEngine/UI/WidgetSystem.cs` | 196 |
| `Visibility` | `WidgetBase` | `EVisibility Visibility` | `YamaEngine/UI/WidgetBase.cs` | 160 |
| `VisibilityRect` | `VisibilityRect` | `VisibilityRect()` | `YamaEngine/UI/CanvasItemClip.cs` | 66 |
| `VisibilityRect` | `VisibilityRect` | `VisibilityRect(Vector2 position, Vector2 size)` | `YamaEngine/UI/CanvasItemClip.cs` | 67 |
| `VisibilityRect` | `VisibilityRect` | `VisibilityRect(float x, float y, float w, float h)` | `YamaEngine/UI/CanvasItemClip.cs` | 68 |
| `Visible` | `CanvasItem2D` | `bool Visible` | `YamaEngine/UI/Node2D.cs` | 28 |
| `Visible` | `CanvasLayerReal` | `bool Visible` | `YamaEngine/UI/CanvasLayer.cs` | 64 |
| `Visible` | `ParallaxBackground` | `bool Visible` | `YamaEngine/UI/Parallax2D.cs` | 83 |
| `WakeUp` | `RigidBody2D` | `void WakeUp()` | `YamaEngine/UI/RigidBody2D.cs` | 164 |
| `WheelDelta` | `WidgetEventArgs` | `float WheelDelta` | `YamaEngine/UI/UmgWidgetSystem.cs` | 234 |
| `Widget` | `HitTestResult` | `WidgetBase Widget` | `YamaEngine/UI/WidgetSystem.cs` | 18 |
| `WidgetBase` | `WidgetBase` | `WidgetBase()` | `YamaEngine/UI/WidgetBase.cs` | 202 |
| `WidgetBase` | `WidgetTree` | `List<T> FindWidgetsByType<T>() where T : WidgetBase` | `YamaEngine/UI/WidgetSystem.cs` | 127 |
| `WidgetKeyframe` | `WidgetKeyframe` | `WidgetKeyframe(float time, Vector4 value, EasingType easing = EasingType.Linear)` | `YamaEngine/UI/WidgetAnimation.cs` | 114 |
| `WidgetLocalToScreen` | `WidgetSystem` | `Vector2 WidgetLocalToScreen(WidgetBase widget, Vector2 localPos)` | `YamaEngine/UI/WidgetSystem.cs` | 400 |
| `WidgetSystem` | `WidgetSystem` | `WidgetSystem(CanvasRenderer renderer)` | `YamaEngine/UI/WidgetSystem.cs` | 206 |
| `Width` | `AdvancedUIRect` | `readonly float Width` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 11 |
| `Width` | `DrawCommand` | `float Width` | `YamaEngine/UI/CanvasItemDraw.cs` | 50 |
| `Width` | `FontAtlas` | `readonly int Width` | `YamaEngine/UI/UIRendererReal.cs` | 664 |
| `Width` | `Navigation2D` | `int Width` | `YamaEngine/UI/Navigation2D.cs` | 29 |
| `Width` | `Rect2` | `float Width` | `YamaEngine/UI/Sprite2D.cs` | 56 |
| `Width` | `WidgetBase` | `float Width` | `YamaEngine/UI/WidgetBase.cs` | 127 |
| `WithAlpha` | `Color` | `Color WithAlpha(float a)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 58 |
| `WithColumnWeight` | `AdvancedUILayoutSolver` | `AdvancedUILayoutSolver WithColumnWeight(int column, float weight)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 73 |
| `WithGap` | `AdvancedUILayoutSolver` | `AdvancedUILayoutSolver WithGap(float x, float y)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 66 |
| `WithPadding` | `AdvancedUILayoutSolver` | `AdvancedUILayoutSolver WithPadding(float left, float top, float right, float bottom)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 57 |
| `WithRowWeight` | `AdvancedUILayoutSolver` | `AdvancedUILayoutSolver WithRowWeight(int row, float weight)` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 79 |
| `WorldToLocal` | `RectTransform` | `Vector2 WorldToLocal(Vector2 worldPos)` | `YamaEngine/UI/UILayoutReal.cs` | 294 |
| `WorldToMap` | `TileMap` | `Vector2I WorldToMap(Vector2 worldPos)` | `YamaEngine/UI/TileMap.cs` | 165 |
| `WorldToScreen` | `Camera2D` | `Vector2 WorldToScreen(Vector2 world)` | `YamaEngine/UI/Sprite2D.cs` | 446 |
| `Wrap` | `TextWidget` | `bool Wrap` | `YamaEngine/UI/UmgWidgetSystem.cs` | 639 |
| `WrapText` | `DrawTextCmd` | `bool WrapText` | `YamaEngine/UI/CanvasRenderer.cs` | 87 |
| `X` | `AdvancedUIRect` | `readonly float X` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 9 |
| `X` | `FontAtlas` | `readonly int X` | `YamaEngine/UI/UIRendererReal.cs` | 662 |
| `X` | `Rect2` | `float X` | `YamaEngine/UI/Sprite2D.cs` | 54 |
| `X` | `Vector2I` | `int X` | `YamaEngine/UI/TileMap.cs` | 181 |
| `Y` | `AdvancedUIRect` | `readonly float Y` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 10 |
| `Y` | `FontAtlas` | `readonly int Y` | `YamaEngine/UI/UIRendererReal.cs` | 663 |
| `Y` | `Rect2` | `float Y` | `YamaEngine/UI/Sprite2D.cs` | 55 |
| `Y` | `Vector2I` | `int Y` | `YamaEngine/UI/TileMap.cs` | 182 |
| `YSortEnabled` | `SceneTree2D` | `bool YSortEnabled` | `YamaEngine/UI/Node2D.cs` | 253 |
| `ZIndex` | `CanvasItem2D` | `int ZIndex` | `YamaEngine/UI/Node2D.cs` | 51 |
| `ZOrder` | `Widget` | `int ZOrder` | `YamaEngine/UI/UmgWidgetSystem.cs` | 442 |
| `ZOrder` | `WidgetBase` | `int ZOrder` | `YamaEngine/UI/WidgetBase.cs` | 123 |
| `ZOrder` | `WidgetSlot` | `int ZOrder` | `YamaEngine/UI/UmgWidgetSystem.cs` | 623 |
| `Zoom` | `Camera2D` | `float Zoom` | `YamaEngine/UI/Sprite2D.cs` | 346 |
| `_flags` | `Widget` | `WidgetFlags _flags = WidgetFlags.Visible \| WidgetFlags.Enabled \| WidgetFlags.NeedsLayout` | `YamaEngine/UI/UmgWidgetSystem.cs` | 444 |
| `b` | `Vector2I` | `static Vector2I operator +(Vector2I a, Vector2I b)` | `YamaEngine/UI/TileMap.cs` | 194 |
| `b` | `Vector2I` | `static Vector2I operator -(Vector2I a, Vector2I b)` | `YamaEngine/UI/TileMap.cs` | 195 |
| `cacheMode` | `GodotResourceLoader` | `T? Load<T>(string path, CacheMode cacheMode = CacheMode.UseCache) where T : Resource` | `YamaEngine/UI/GodotResourceLoader.cs` | 124 |
| `defaultValue` | `UserWidget` | `T GetBoundProperty<T>(string name, T defaultValue = default)` | `YamaEngine/UI/WidgetControls.cs` | 1409 |
| `fallback` | `ShaderMaterial` | `T GetShaderParameter<T>(string name, T fallback = default!)` | `YamaEngine/UI/ShaderMaterial.cs` | 120 |
| `new` | `AdvancedStyleSheet` | `Dictionary<string, string> Declarations = new()` | `YamaEngine/UI/AdvancedRuntimeUI.cs` | 124 |
| `new` | `Alignment` | `static readonly Alignment TopLeft = new(0, 0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 201 |
| `new` | `Alignment` | `static readonly Alignment Center = new(0.5f, 0.5f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 202 |
| `new` | `Alignment` | `static readonly Alignment CenterTop = new(0.5f, 0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 203 |
| `new` | `Anchors` | `static readonly Anchors TopLeft = new(0, 0, 0, 0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 171 |
| `new` | `Anchors` | `static readonly Anchors StretchAll = new(0, 0, 1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 173 |
| `new` | `Anchors` | `static readonly Anchors CenterHorizontal = new(0.5f, 0.5f, 0.5f, 0.5f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 175 |
| `new` | `Anchors` | `static readonly Anchors TopStretch = new(new Vector2(0, 0), new Vector2(1, 0))` | `YamaEngine/UI/UmgWidgetSystem.cs` | 177 |
| `new` | `Anchors` | `static readonly Anchors BottomStretch = new(new Vector2(0, 1), new Vector2(1, 1))` | `YamaEngine/UI/UmgWidgetSystem.cs` | 179 |
| `new` | `BorderWidget` | `SlateBrush Background = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1095 |
| `new` | `BorderWidget` | `Color BorderColor = new(0.25f, 0.26f, 0.3f, 0.6f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1096 |
| `new` | `BorderWidget` | `Vector2 ContentPadding = new(4, 4)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1098 |
| `new` | `ButtonWidget` | `SlateFontInfo Font = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 983 |
| `new` | `ButtonWidget` | `SlateBrush NormalBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 984 |
| `new` | `ButtonWidget` | `SlateBrush HoveredBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 985 |
| `new` | `ButtonWidget` | `SlateBrush PressedBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 986 |
| `new` | `ButtonWidget` | `SlateBrush DisabledBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 987 |
| `new` | `ButtonWidget` | `Color TextShadowColor = new(0, 0, 0, 0.5f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 989 |
| `new` | `ButtonWidget` | `Vector2 TextShadowOffset = new(1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 990 |
| `new` | `ButtonWidget` | `Vector2 Padding = new(12, 6)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 991 |
| `new` | `CheckBoxWidget` | `SlateBrush CheckedBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 737 |
| `new` | `CheckBoxWidget` | `SlateBrush UncheckedBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 738 |
| `new` | `CheckBoxWidget` | `SlateFontInfo LabelFont = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 740 |
| `new` | `CheckBoxWidget` | `Vector2 BoxSize = new(16, 16)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 742 |
| `new` | `Color` | `static readonly Color White = new(1, 1, 1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 41 |
| `new` | `Color` | `static readonly Color Black = new(0, 0, 0, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 42 |
| `new` | `Color` | `static readonly Color Transparent = new(0, 0, 0, 0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 43 |
| `new` | `Color` | `static readonly Color Red = new(0.85f, 0.2f, 0.2f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 44 |
| `new` | `Color` | `static readonly Color Green = new(0.2f, 0.8f, 0.3f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 45 |
| `new` | `Color` | `static readonly Color Blue = new(0.2f, 0.45f, 0.95f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 46 |
| `new` | `Color` | `static readonly Color Gray = new(0.5f, 0.5f, 0.5f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 47 |
| `new` | `Color` | `static readonly Color LightGray = new(0.8f, 0.8f, 0.8f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 48 |
| `new` | `Color` | `static readonly Color DarkGray = new(0.2f, 0.2f, 0.22f, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 49 |
| `new` | `ComboBoxWidget` | `List<string> Options = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 915 |
| `new` | `ComboBoxWidget` | `SlateFontInfo Font = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 917 |
| `new` | `ComboBoxWidget` | `Color BackgroundColor = new(0.18f, 0.19f, 0.23f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 919 |
| `new` | `Dropdown` | `Vector4 BgColor = new(0.15f,0.15f,0.15f,1), ItemColor = new(0.2f,0.2f,0.2f,1), HoverColor = new(0.3f,0.3f,0.3f,1), TextColor = new(1,1,1,1)` | `YamaEngine/UI/ProgressBar.cs` | 30 |
| `new` | `FontAtlas` | `Dictionary<char, FontGlyph> Glyphs = new()` | `YamaEngine/UI/UIRendererReal.cs` | 639 |
| `new` | `FontAtlas` | `Dictionary<(char left, char right), float> KerningTable = new()` | `YamaEngine/UI/UIRendererReal.cs` | 654 |
| `new` | `GridLayoutGroup` | `Vector2 CellSize = new(100, 100)` | `YamaEngine/UI/UILayoutReal.cs` | 853 |
| `new` | `GridLayoutGroup` | `Vector2 Spacing = new(5, 5)` | `YamaEngine/UI/UILayoutReal.cs` | 856 |
| `new` | `ImageWidget` | `SlateBrush Brush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 666 |
| `new` | `ImageWidget` | `Vector2 ImageSize = new(64, 64)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 667 |
| `new` | `InputFieldWidget` | `StringBuilder Text = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 844 |
| `new` | `InputFieldWidget` | `SlateFontInfo Font = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 846 |
| `new` | `InputFieldWidget` | `Color PlaceholderColor = new(0.5f, 0.5f, 0.55f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 848 |
| `new` | `InputFieldWidget` | `Color BackgroundColor = new(0.18f, 0.19f, 0.23f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 849 |
| `new` | `Margins` | `static readonly Margins Zero = new(0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 192 |
| `new` | `PanelWidget` | `readonly List<Widget> Children = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 546 |
| `new` | `PanelWidget` | `readonly List<WidgetSlot> Slots = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 548 |
| `new` | `ProgressBarWidget` | `Color BackgroundColor = new(0.15f, 0.16f, 0.19f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 697 |
| `new` | `ProgressBarWidget` | `Color BorderColor = new(0.25f, 0.26f, 0.3f, 0.6f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 699 |
| `new` | `RectTransform` | `Vector2 AnchorMin = new(0.5f, 0.5f)` | `YamaEngine/UI/UILayoutReal.cs` | 123 |
| `new` | `RectTransform` | `Vector2 AnchorMax = new(0.5f, 0.5f)` | `YamaEngine/UI/UILayoutReal.cs` | 126 |
| `new` | `RectTransform` | `Vector2 OffsetMin = new(-50f, -25f)` | `YamaEngine/UI/UILayoutReal.cs` | 130 |
| `new` | `RectTransform` | `Vector2 OffsetMax = new(50f, 25f)` | `YamaEngine/UI/UILayoutReal.cs` | 133 |
| `new` | `RectTransform` | `Vector2 Pivot = new(0.5f, 0.5f)` | `YamaEngine/UI/UILayoutReal.cs` | 137 |
| `new` | `RectTransform` | `readonly List<RectTransform> Children = new()` | `YamaEngine/UI/UILayoutReal.cs` | 151 |
| `new` | `SDFFontAtlas` | `readonly Dictionary<char, GlyphInfo> Glyphs = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1400 |
| `new` | `ScrollBoxWidget` | `Color ScrollBarColor = new(0.4f, 0.4f, 0.45f, 0.8f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1124 |
| `new` | `SlateBrush` | `Vector4 UVRegion = new(0, 0, 1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 78 |
| `new` | `SlateStyle` | `SlateFontInfo DefaultFont = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 125 |
| `new` | `SlateStyle` | `Color BackgroundColor = new(0.15f, 0.16f, 0.19f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 127 |
| `new` | `SlateStyle` | `Color DisabledColor = new(0.4f, 0.4f, 0.4f, 0.6f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 128 |
| `new` | `SlateStyle` | `Color HoverColor = new(0.3f, 0.31f, 0.36f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 129 |
| `new` | `SlateStyle` | `Color PressedColor = new(0.2f, 0.22f, 0.27f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 130 |
| `new` | `SlateStyle` | `Color FocusColor = new(0.26f, 0.59f, 0.98f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 131 |
| `new` | `SlateStyle` | `SlateBrush ButtonBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 132 |
| `new` | `SlateStyle` | `SlateBrush PanelBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 133 |
| `new` | `SlateStyle` | `SlateBrush EditableTextBrush = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 134 |
| `new` | `SlateStyle` | `SlateBorderStyle Border = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 135 |
| `new` | `SliderWidget` | `Color TrackColor = new(0.2f, 0.2f, 0.25f, 1f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 783 |
| `new` | `TextBox` | `Vector4 TextColor = new(1,1,1,1), PlaceholderColor = new(0.5f,0.5f,0.5f,1), BgColor = new(0.15f,0.15f,0.15f,1), BorderColor = new(0.3f,0.3f,0.3f,1)` | `YamaEngine/UI/TextBox.cs` | 30 |
| `new` | `TextBox` | `Vector4 FocusBorderColor = new(0.2f,0.5f,0.9f,1), SelectionColor = new(0.3f,0.6f,1,0.4f)` | `YamaEngine/UI/TextBox.cs` | 31 |
| `new` | `TextWidget` | `SlateFontInfo Font = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 635 |
| `new` | `TextWidget` | `Color ShadowColor = new(0, 0, 0, 0.5f)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 637 |
| `new` | `TextWidget` | `Vector2 ShadowOffset = new(1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 638 |
| `new` | `Toggle` | `Vector4 OffColor = new(0.3f,0.3f,0.3f,1), OnColor = new(0.2f,0.6f,0.3f,1), ThumbColor = new(1,1,1,1), TextColor = new(1,1,1,1)` | `YamaEngine/UI/ProgressBar.cs` | 7 |
| `new` | `UIBatch` | `List<UIVertex> Vertices = new()` | `YamaEngine/UI/UIRendererReal.cs` | 1312 |
| `new` | `UIBatch` | `List<ushort> Indices = new()` | `YamaEngine/UI/UIRendererReal.cs` | 1315 |
| `new` | `UILayoutEngine` | `Vector2 CanvasSize = new(1920, 1080)` | `YamaEngine/UI/UILayoutReal.cs` | 418 |
| `new` | `UILayoutEngine` | `Vector2 ReferenceResolution = new(1920, 1080)` | `YamaEngine/UI/UILayoutReal.cs` | 421 |
| `new` | `UILayoutEngine` | `readonly List<ILayoutGroup> LayoutGroups = new()` | `YamaEngine/UI/UILayoutReal.cs` | 433 |
| `new` | `UILayoutEngine` | `readonly List<ContentSizeFitter> ContentSizeFitters = new()` | `YamaEngine/UI/UILayoutReal.cs` | 436 |
| `new` | `UmgPaintContext` | `readonly List<UIVertex> Vertices = new(4096)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1530 |
| `new` | `UmgPaintContext` | `readonly List<ushort> Indices = new(8192)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1531 |
| `new` | `UmgPaintContext` | `readonly List<DrawElement> Elements = new(256)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1532 |
| `new` | `UmgPaintContext` | `readonly Stack<Vector4> ClipStack = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1534 |
| `new` | `UmgPaintContext` | `readonly Stack<float> OpacityStack = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1535 |
| `new` | `Widget` | `Margins Offsets = new(0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 427 |
| `new` | `Widget` | `Vector2 DesiredSize = new(100, 32)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 431 |
| `new` | `Widget` | `Vector2 MinSize = new(1, 1)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 433 |
| `new` | `Widget` | `Vector2 MaxSize = new(4096, 4096)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 434 |
| `new` | `WidgetAnimation` | `readonly List<AnimationTrack> Tracks = new()` | `YamaEngine/UI/UmgWidgetSystem.cs` | 1309 |
| `new` | `WidgetSlot` | `Margins Padding = new(0)` | `YamaEngine/UI/UmgWidgetSystem.cs` | 622 |
| `operator` | `Vector2I` | `static bool operator ==(Vector2I a, Vector2I b)` | `YamaEngine/UI/TileMap.cs` | 191 |
| `operator` | `Vector2I` | `static bool operator !=(Vector2I a, Vector2I b)` | `YamaEngine/UI/TileMap.cs` | 192 |
| `readonly` | `TileNeighborDir` | `static readonly (TileNeighbor Bit, int Dx, int Dy)[] All =` | `YamaEngine/UI/TileMapAutotile.cs` | 38 |
| `value` | `UserWidget` | `void SetBoundProperty<T>(string name, T value)` | `YamaEngine/UI/WidgetControls.cs` | 1402 |
| `像素值或比例权重` | `UnitType` | `float Value; // 像素值或比例权重` | `YamaEngine/UI/WidgetPanels.cs` | 345 |
