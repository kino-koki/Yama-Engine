# API 参考 · UI

> 源码目录 `UI` 下 31 个 C# 文件、230 个类型声明、1753 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 31 |
| 类型声明 | 230 |
| 公开/受保护成员 | 1753 |
| 带 XML/行注释的类型 | 204 |
| 源码行数（含注释与空行） | 14487 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.UI` — 230 个类型

## 类型与成员

### 源文件 `YamaEngine/UI/AdvancedRuntimeUI.cs`

该文件 381 行；下列 10 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.UI.AdvancedUIRect`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float X` | 9 |  |
| `readonly float Y` | 10 |  |
| `readonly float Width` | 11 |  |
| `readonly float Height` | 12 |  |
| `AdvancedUIRect(float x, float y, float width, float height)` | 14 |  |

#### `YamaEngine.UI.AdvancedUILayoutSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AdvancedUILayoutSolver CreateGrid(float width, float height, int columns, int rows)` | 52 |  |
| `AdvancedUILayoutSolver WithPadding(float left, float top, float right, float bottom)` | 57 |  |
| `AdvancedUILayoutSolver WithGap(float x, float y)` | 66 |  |
| `AdvancedUILayoutSolver WithColumnWeight(int column, float weight)` | 73 |  |
| `AdvancedUILayoutSolver WithRowWeight(int row, float weight)` | 79 |  |
| `IReadOnlyList<AdvancedUIRect> Solve()` | 85 |  |

#### `YamaEngine.UI.UIInteractionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.AdvancedStyleSheet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Selector = ""` | 123 |  |
| `Dictionary<string, string> Declarations = new()` | 124 |  |
| `int Specificity` | 125 |  |
| `UIInteractionState? State` | 126 |  |
| `AdvancedStyleSheet SetVariable(string name, string value)` | 132 |  |
| `AdvancedStyleSheet AddRule(string selector, Dictionary<string, string> declarations)` | 138 |  |
| `Dictionary<string, string> Resolve(string element, IEnumerable<string> classes, UIInteractionState state)` | 152 |  |

#### `YamaEngine.UI.UIEventPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.UIEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Type` | 214 |  |
| `string TargetId` | 215 |  |
| `bool IsPropagationStopped` | 216 |  |
| `Dictionary<string, object> Data` | 217 |  |
| `UIEvent(string type, string targetId)` | 219 |  |
| `void StopPropagation()` | 225 |  |

#### `YamaEngine.UI.UIEventTrace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Nodes` | 233 |  |
| `bool Stopped` | 234 |  |

#### `YamaEngine.UI.AdvancedUIEventRouter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id = ""` | 241 |  |
| `string? ParentId` | 242 |  |
| `void Register(string id, string? parentId)` | 248 |  |
| `void On(string id, UIEventPhase phase, Action<UIEvent> handler)` | 253 |  |
| `UIEventTrace Route(UIEvent ev)` | 261 |  |

#### `YamaEngine.UI.UIEasingKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.AdvancedUIAnimationTimeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/AdvancedRuntimeUI.cs:322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Time` | 326 |  |
| `float Value` | 327 |  |
| `UIEasingKind Ease` | 328 |  |
| `AdvancedUIAnimationTimeline(bool loop = false)` | 334 |  |
| `AdvancedUIAnimationTimeline AddFloatTrack(string property, double time, float value, UIEasingKind easing = UIEasingKind.Linear)` | 339 |  |
| `float SampleFloat(string property, double time)` | 348 |  |

### 源文件 `YamaEngine/UI/Area2D.cs`

该文件 284 行；下列 9 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.Shape2D`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/Area2D.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>碰撞形状基类（对应 Godot 的 Shape2D）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract ShapeKind Kind` | 23 | summary>形状类型。</summary> |
| `Vector2 Offset` | 26 | summary>形状在 Area2D 本地空间内的偏移。</summary> |
| `Vector2 GetGlobalCenter(Vector2 areaGlobalPos)` | 29 | summary>求形状在给定 Area2D 全局位置下的世界中心。</summary> |

#### `YamaEngine.UI.ShapeKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Area2D.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>形状类型枚举。</summary>

#### `YamaEngine.UI.CircleShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Area2D.cs:37`
- 继承/泛型尾缀：`: Shape2D`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>圆形碰撞形状（对应 Godot CircleShape2D）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ShapeKind Kind` | 39 |  |
| `float Radius` | 42 | summary>半径。</summary> |
| `CircleShape2D()` | 44 |  |
| `CircleShape2D(float radius)` | 45 |  |

#### `YamaEngine.UI.RectangleShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Area2D.cs:49`
- 继承/泛型尾缀：`: Shape2D`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>矩形碰撞形状（对应 Godot RectangleShape2D）。Extents 为半宽/半高。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ShapeKind Kind` | 51 |  |
| `float HalfWidth` | 54 | summary>半宽（对应 Godot RectangleShape2D.extents.x）。</summary> |
| `float HalfHeight` | 57 | summary>半高。</summary> |
| `RectangleShape2D()` | 59 |  |
| `RectangleShape2D(float halfWidth, float halfHeight)` | 60 |  |

#### `YamaEngine.UI.CapsuleShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Area2D.cs:68`
- 继承/泛型尾缀：`: Shape2D`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>胶囊碰撞形状（对应 Godot CapsuleShape2D）。竖直方向为主轴。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ShapeKind Kind` | 70 |  |
| `float Radius` | 73 | summary>半径。</summary> |
| `float Height` | 76 | summary>总高度（包含两个半圆端）。</summary> |
| `CapsuleShape2D()` | 78 |  |
| `CapsuleShape2D(float radius, float height)` | 79 |  |

#### `YamaEngine.UI.AreaEventKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Area2D.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>区域事件类型。</summary>

#### `YamaEngine.UI.AreaEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Area2D.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>区域事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Area2D Other` | 93 | summary>触发事件的对方区域。</summary> |
| `AreaEventKind Kind` | 96 | summary>事件类型。</summary> |

#### `YamaEngine.UI.Area2D`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/Area2D.cs:103`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 碰撞区域（对应 Godot Area2D）。检测与其他 Area2D 的重叠， / 每帧对比前后 overlap 集合产生 entered/exited 事件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Shape2D? Shape` | 106 | summary>碰撞形状（对应 Area2D 的 CollisionShape2D 子节点持有形状）。</summary> |
| `bool Monitoring` | 109 | summary>是否主动检测其他区域（对应 Godot monitoring）。</summary> |
| `bool Monitorable` | 112 | summary>是否可被其他区域检测（对应 Godot monitorable）。</summary> |
| `IReadOnlyList<Area2D> OverlappingAreas` | 115 | summary>当前帧重叠的区域集合（由 Area2DWorld.Update 计算）。</summary> |
| `event Action<AreaEventArgs>? AreaEntered` | 121 | summary>area_entered 事件（对应 Godot 的 area_entered 信号）。</summary> |
| `event Action<AreaEventArgs>? AreaExited` | 124 | summary>area_exited 事件（对应 Godot 的 area_exited 信号）。</summary> |
| `Area2D(string name = "Area2D") : base(name)` | 126 |  |
| `Vector2 GetShapeGlobalCenter()` | 163 | summary>求本区域形状的全局中心。</summary> |

#### `YamaEngine.UI.Area2DWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Area2D.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Area2D 重叠世界（对应 Godot 2D 物理空间的 Area2D 部分）。 / 每帧注册所有活动 Area2D，计算两两重叠，并触发 entered/exited 事件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AreaCount` | 179 | summary>注册的区域数。</summary> |
| `void AddArea(Area2D area)` | 182 | summary>注册一个区域。</summary> |
| `bool RemoveArea(Area2D area)` | 189 | summary>移除一个区域。</summary> |
| `void Update()` | 195 | summary> |

### 源文件 `YamaEngine/UI/Button.cs`

该文件 6 行；下列 3 个类型声明。

#### `YamaEngine.UI.ButtonState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Button.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.ButtonStyle`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Button.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.ClickType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Button.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

### 源文件 `YamaEngine/UI/CPUParticles2D.cs`

该文件 272 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.Particle2D`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/CPUParticles2D.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单个 2D 粒子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 26 | summary>世界坐标位置。</summary> |
| `Vector2 Velocity` | 29 | summary>速度。</summary> |
| `float Life` | 32 | summary>已存活时间。</summary> |
| `float MaxLife` | 35 | summary>总寿命（秒）。</summary> |
| `Vector4 Color` | 38 | summary>当前颜色（随生命周期渐变）。</summary> |
| `bool Alive` | 41 | summary>是否存活。</summary> |

#### `YamaEngine.UI.ColorRamp`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CPUParticles2D.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>颜色渐变点（生命周期归一化 t → RGBA）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddStop(float t, Vector4 color)` | 50 | summary>添加渐变点（t 归一化 0..1）。</summary> |
| `Vector4 Sample(float t)` | 57 | summary>采样颜色（线性插值）。</summary> |
| `int StopCount` | 84 | summary>渐变点数。</summary> |

#### `YamaEngine.UI.CPUParticles2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CPUParticles2D.cs:90`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 粒子发射器（对应 Godot CPUParticles2D）。发射、积分、寿命管理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Emitting` | 93 | summary>是否发射中（false 时已有粒子继续走完生命周期，不再新增）。</summary> |
| `int Amount` | 96 | summary>目标最大粒子数。</summary> |
| `float Lifetime` | 99 | summary>粒子寿命（秒）。</summary> |
| `bool OneShot` | 102 | summary>一次性发射模式（对应 Godot one_shot）。</summary> |
| `float Explosiveness` | 105 | summary>爆发程度（0=连续，1=一次性全发射，对应 Godot explosiveness）。</summary> |
| `Vector2 Direction` | 108 | summary>发射方向（单位向量，对应 Godot direction）。</summary> |
| `float Spread` | 111 | summary>发射锥角（度，0=直线，对应 Godot spread）。</summary> |
| `float InitialVelocityMin` | 114 | summary>初速度范围（对应 Godot initial_velocity_min/max）。</summary> |
| `float InitialVelocityMax` | 115 |  |
| `Vector2 Gravity` | 118 | summary>粒子重力（对应 Godot gravity）。</summary> |
| `Vector4 Color` | 121 | summary>粒子基色（对应 Godot color）。</summary> |
| `ColorRamp? ColorRamp` | 124 | summary>颜色渐变（对应 Godot color_ramp），null 时用固定 Color。</summary> |
| `int AliveCount` | 127 | summary>存活粒子数。</summary> |
| `int TotalEmitted` | 130 | summary>累计发射数（测试用）。</summary> |
| `bool OneShotEmitted` | 133 | summary>是否所有 one-shot 粒子已发射完。</summary> |
| `CPUParticles2D(string name = "CPUParticles2D") : base(name)` | 139 |  |
| `IReadOnlyList<Particle2D> GetParticles()` | 145 | summary>取存活粒子列表（测试/渲染用）。</summary> |
| `void Update(float dt)` | 205 | summary>推进粒子系统（发射 + 积分 + 寿命回收）。</summary> |
| `void Restart()` | 261 | summary>重置发射器（清空所有粒子，one-shot 状态复位）。</summary> |

### 源文件 `YamaEngine/UI/CanvasItemClip.cs`

该文件 238 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.ClipMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/CanvasItemClip.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>裁剪模式（对应 Godot CanvasItem.clip_children）。</summary>

#### `YamaEngine.UI.ClipRect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasItemClip.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 裁剪矩形（对应 Godot 的 clip 范围）。局部空间定义，全局通过 Node2D 变换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 35 | summary>局部空间左上角。</summary> |
| `Vector2 Size` | 38 | summary>局部空间尺寸（宽高）。</summary> |
| `ClipRect()` | 40 |  |
| `ClipRect(Vector2 position, Vector2 size)` | 41 |  |
| `ClipRect(float x, float y, float w, float h)` | 42 |  |
| `Vector2 End` | 45 | summary>局部 AABB 右下角。</summary> |
| `Vector2 Center` | 48 | summary>局部中心。</summary> |
| `bool IsValid` | 51 | summary>是否有效（尺寸非负）。</summary> |

#### `YamaEngine.UI.VisibilityRect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasItemClip.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 可见性矩形（对应 Godot VisibilityRect / get_visibility_rect）。 / 局部空间 AABB，用于视锥剔除判定。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 61 | summary>局部空间左上角。</summary> |
| `Vector2 Size` | 64 | summary>局部空间尺寸。</summary> |
| `VisibilityRect()` | 66 |  |
| `VisibilityRect(Vector2 position, Vector2 size)` | 67 |  |
| `VisibilityRect(float x, float y, float w, float h)` | 68 |  |
| `Vector2 End` | 71 | summary>局部 AABB 右下角。</summary> |
| `Vector2 Center` | 74 | summary>局部中心。</summary> |

#### `YamaEngine.UI.CanvasItemClipExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/CanvasItemClip.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 裁剪扩展（给 CanvasItem2D / Node2D 加 clip_contents、clip_mode、clip_rect、visibility_rect）。 / 用外部字典存储数据，避免修改 CanvasItem2D 基类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ClipMode GetClipMode(this CanvasItem2D item)` | 88 | summary>裁剪模式（默认 Disabled）。</summary> |
| `static void SetClipMode(this CanvasItem2D item, ClipMode mode)` | 91 |  |
| `static ClipRect? GetClipRect(this CanvasItem2D item)` | 98 | summary>裁剪矩形（局部空间）。null 表示未设置（默认按 Size 或可见矩形推断）。</summary> |
| `static void SetClipRect(this CanvasItem2D item, ClipRect rect)` | 101 |  |
| `static void ClearClipRect(this CanvasItem2D item)` | 104 |  |
| `static VisibilityRect? GetVisibilityRect(this CanvasItem2D item)` | 107 | summary>可见性矩形（局部空间）。null 时用默认 (0,0,32,32)。</summary> |
| `static void SetVisibilityRect(this CanvasItem2D item, VisibilityRect rect)` | 110 |  |
| `static void ClearVisibilityRect(this CanvasItem2D item)` | 113 |  |
| `static void ClearClipData(this CanvasItem2D item)` | 116 | summary>清理节点的所有裁剪数据（节点销毁时调用）。</summary> |
| `static Rect2? GetGlobalClipRect(this Node2D node)` | 127 | summary> |
| `static Rect2 GetGlobalVisibilityRect(this Node2D node)` | 154 | summary> |
| `static bool IsClippedByAncestors(this CanvasItem2D item)` | 168 | summary> |
| `static bool RectsIntersect(Rect2 a, Rect2 b)` | 192 | summary>AABB 相交测试。</summary> |
| `static Rect2? Intersect(Rect2 a, Rect2 b)` | 203 | summary>AABB 求交（返回交集矩形；不相交返回 null）。</summary> |
| `static Rect2? GetEffectiveVisibleRect(this Node2D node)` | 217 | summary> |

### 源文件 `YamaEngine/UI/CanvasItemDraw.cs`

该文件 172 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.DrawPrimitive`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/CanvasItemDraw.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制基元类型（对应 Godot 的各种 draw_* 方法）。</summary>

#### `YamaEngine.UI.DrawCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasItemDraw.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单条绘制命令（本地空间，颜色为 RGBA 0~1 浮点）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DrawPrimitive Primitive` | 32 | summary>基元类型。</summary> |
| `Vector2 A` | 35 | summary>主点：线起点 / 矩形左上 / 圆心 / 折线与多边形主列表。</summary> |
| `Vector2 B` | 38 | summary>次点：线终点（Line 专用）。</summary> |
| `Vector2 Size` | 41 | summary>矩形尺寸（Rect 专用）。</summary> |
| `float Radius` | 44 | summary>半径（Circle 专用）。</summary> |
| `int CircleSegments` | 47 | summary>圆近似段数（Circle 专用，默认 16）。</summary> |
| `float Width` | 50 | summary>线宽（描边用，像素单位）。</summary> |
| `Vector4 Color` | 53 | summary>颜色 RGBA。</summary> |
| `bool Filled` | 56 | summary>是否填充（false = 仅描边）。</summary> |
| `List<Vector2> Points` | 59 | summary>折线/多边形顶点（本地空间）。</summary> |

#### `YamaEngine.UI.CanvasItemDrawExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/CanvasItemDraw.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / CanvasItem2D 的即时绘制扩展（对应 Godot CanvasItem.draw_*）。 / 命令在本地空间录入，GetWorldCommand 返回按全局变换转换后的副本。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DrawCommand DrawLine(` | 69 | summary>画线段（对应 draw_line）。</summary> |
| `static DrawCommand DrawRect(` | 86 | summary>画矩形（对应 draw_rect）。position 为左上角。</summary> |
| `static DrawCommand DrawCircle(` | 104 | summary>画圆（对应 draw_circle）。</summary> |
| `static DrawCommand DrawPolyline(` | 122 | summary>画折线（对应 draw_polyline，不闭合）。</summary> |
| `static DrawCommand DrawColoredPolygon(` | 138 | summary>画填充多边形（对应 draw_colored_polygon）。</summary> |
| `static DrawCommand TransformCommand(DrawCommand cmd, Matrix3x2 xform)` | 153 | summary>把一条命令按矩阵转到世界空间（返回新命令，不修改原命令）。</summary> |

### 源文件 `YamaEngine/UI/CanvasLayer.cs`

该文件 225 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.ViewportReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasLayer.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 视口（对应 Godot Viewport）：为 CanvasLayer 提供 follow_viewport 的相机变换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 24 | summary>视口名。</summary> |
| `Vector2 Size` | 27 | summary>视口尺寸（像素）。</summary> |
| `Vector2 CameraPosition` | 30 | summary>相机世界位置。</summary> |
| `float CameraZoom` | 33 | summary>相机缩放（zoom）。</summary> |
| `ViewportReal()` | 35 |  |
| `ViewportReal(string name, Vector2 size)` | 36 |  |

#### `YamaEngine.UI.CanvasLayerReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasLayer.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Canvas 渲染层：独立于 CanvasItem 树的变换层。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 58 | summary>层名。</summary> |
| `int Layer` | 61 | summary>层序号（升序渲染，值小在底层）。</summary> |
| `bool Visible` | 64 | summary>整层可见性（false 时子节点全部跳过渲染）。</summary> |
| `Vector2 Offset` | 67 | summary>层平移偏移（像素）。</summary> |
| `float Rotation` | 70 | summary>层旋转（弧度）。</summary> |
| `Vector2 Scale` | 73 | summary>层缩放。</summary> |
| `bool FollowViewportEnabled` | 76 | summary>是否跟随视口变换（视差/背景层）。</summary> |
| `float FollowViewportScale` | 79 | summary>跟随视口时的缩放因子（叠加在视口变换之上）。</summary> |
| `ViewportReal? CustomViewport` | 82 | summary>自定义视口（null 则用默认视口）。</summary> |
| `RectTransform? LayerRoot` | 85 | summary>层根 RectTransform（层的变换锚点，可空）。</summary> |
| `int ChildCount` | 88 | summary>该层的直接子节点数。</summary> |
| `CanvasLayerReal(string name = "CanvasLayer")` | 90 |  |
| `CanvasLayerReal(string name, int layer) : this(name)` | 95 |  |
| `void AddChild(RectTransform child)` | 101 | summary>添加子节点到层根。</summary> |
| `void RemoveChild(RectTransform child)` | 111 | summary>移除子节点。</summary> |
| `Matrix3x2 GetTransform(ViewportReal? viewport = null)` | 120 | summary> |
| `Vector2 LocalToWorld(Vector2 localPoint, ViewportReal? viewport = null)` | 151 | summary>用层的变换矩阵把局部点转为世界点。</summary> |

#### `YamaEngine.UI.CanvasLayerStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasLayer.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / CanvasLayer 容器（对应 SceneTree 的 CanvasLayer 管理）。 / 负责层的注册、按 Layer 排序、可见层查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 164 | summary>已注册的层数量。</summary> |
| `IReadOnlyList<CanvasLayerReal> Sorted` | 167 | summary>按 Layer 升序的只读视图。</summary> |
| `ViewportReal? DefaultViewport` | 170 | summary>默认视口（follow_viewport 时使用）。</summary> |
| `void AddLayer(CanvasLayerReal layer)` | 173 | summary>注册一个层。</summary> |
| `bool RemoveLayer(CanvasLayerReal layer)` | 181 | summary>注销一个层。</summary> |
| `void SortLayers()` | 184 | summary>按 Layer 升序排序（值小先渲染，在底层）。</summary> |
| `List<CanvasLayerReal> GetVisibleLayers()` | 188 | summary>返回 Visible=true 的层，保持当前顺序。</summary> |
| `CanvasLayerReal? GetLayerByValue(int layerValue)` | 197 | summary>按 Layer 值查找层（未找到返回 null）。</summary> |
| `CanvasLayerReal? GetLayerByName(string name)` | 205 | summary>按名查找层。</summary> |
| `List<string> GetRenderOrder()` | 216 | summary> |

### 源文件 `YamaEngine/UI/CanvasRenderer.cs`

该文件 386 行；下列 9 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.DrawCmdType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制命令类型。</summary>

#### `YamaEngine.UI.DrawCmd`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制命令基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DrawCmdType Type` | 34 |  |
| `float Opacity = 1f` | 35 |  |
| `Rectangle ClipRect = Rectangle.Empty` | 36 |  |
| `Matrix4x4 Transform = Matrix4x4.Identity` | 37 |  |
| `DrawCmd(DrawCmdType type)` | 38 |  |

#### `YamaEngine.UI.FillRectCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:42`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>填充矩形命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 44 |  |
| `Vector2 Size` | 45 |  |
| `Color Color` | 46 |  |
| `float CornerRadius` | 47 |  |
| `FillRectCmd(Vector2 pos, Vector2 size, Color color, float cornerRadius = 0f)` | 48 |  |

#### `YamaEngine.UI.StrokeRectCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:54`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>描边矩形命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 56 |  |
| `Vector2 Size` | 57 |  |
| `Color Color` | 58 |  |
| `float Thickness` | 59 |  |
| `float CornerRadius` | 60 |  |
| `StrokeRectCmd(Vector2 pos, Vector2 size, Color color, float thickness = 1f, float cornerRadius = 0f)` | 61 |  |

#### `YamaEngine.UI.DrawLineCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:67`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制直线命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Start` | 69 |  |
| `Vector2 End` | 70 |  |
| `Color Color` | 71 |  |
| `float Thickness` | 72 |  |
| `DrawLineCmd(Vector2 start, Vector2 end, Color color, float thickness = 1f)` | 73 |  |

#### `YamaEngine.UI.DrawTextCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:79`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制文本命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text = string.Empty` | 81 |  |
| `Vector2 Position` | 82 |  |
| `float FontSize = 14f` | 83 |  |
| `Color Color` | 84 |  |
| `string FontName = "Default"` | 85 |  |
| `float MaxWidth` | 86 |  |
| `bool WrapText` | 87 |  |
| `DrawTextCmd(string text, Vector2 pos, Color color, float fontSize = 14f, string fontName = "Default")` | 88 |  |

#### `YamaEngine.UI.DrawImageCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:94`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绘制图片命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object Texture` | 96 |  |
| `Vector2 Position` | 97 |  |
| `Vector2 Size` | 98 |  |
| `Color Tint` | 99 |  |
| `DrawImageCmd(object texture, Vector2 pos, Vector2 size, Color tint)` | 100 |  |

#### `YamaEngine.UI.ClipRectCmd`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:106`
- 继承/泛型尾缀：`: DrawCmd`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>裁剪矩形命令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Rectangle Clip` | 108 |  |
| `ClipRectCmd(Rectangle clip) : base(DrawCmdType.ClipRect)` | 109 |  |

#### `YamaEngine.UI.CanvasRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/CanvasRenderer.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Canvas 渲染器：收集 UI 绘制命令，支持裁剪/透明度/变换层级， / 最终批量提交渲染后端。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentOpacity` | 136 | summary>当前累计透明度。</summary> |
| `Rectangle CurrentClip` | 139 | summary>当前裁剪矩形。</summary> |
| `Matrix4x4 CurrentTransform` | 142 | summary>当前变换矩阵。</summary> |
| `float ViewportWidth` | 145 | summary>视口尺寸。</summary> |
| `float ViewportHeight` | 146 |  |
| `int CommandCount` | 152 | summary>命令数量（调试用）。</summary> |
| `void BeginFrame()` | 155 | summary>开始新帧（清空命令缓冲）。</summary> |
| `void EndFrame()` | 166 | summary>结束帧（可在此处执行实际渲染或提交批次）。</summary> |
| `void ClearCommands()` | 174 | summary>清空命令（不结束帧）。</summary> |
| `void PushOpacity(float opacity)` | 179 | summary>压入透明度层级。</summary> |
| `void PopOpacity()` | 186 | summary>弹出透明度层级。</summary> |
| `void PushClip(Rectangle rect)` | 194 | summary>压入裁剪矩形（与已有裁剪取交集）。</summary> |
| `void PopClip()` | 212 | summary>弹出裁剪矩形。</summary> |
| `void PushTransform(Matrix4x4 transform)` | 220 | summary>压入变换矩阵（与已有矩阵累乘）。</summary> |
| `void PopTransform()` | 226 | summary>弹出变换矩阵。</summary> |
| `void FillRect(Vector2 position, Vector2 size, Color color, float cornerRadius = 0f)` | 234 | summary>填充矩形。</summary> |
| `void FillRect(Rectangle rect, Color color, float cornerRadius = 0f)` | 242 | summary>填充矩形（使用 Rectangle）。</summary> |
| `void StrokeRect(Vector2 position, Vector2 size, Color color, float thickness = 1f, float cornerRadius = 0f)` | 248 | summary>描边矩形。</summary> |
| `void DrawLine(Vector2 start, Vector2 end, Color color, float thickness = 1f)` | 256 | summary>绘制直线。</summary> |
| `void DrawText(string text, Vector2 position, Color color, float fontSize = 14f, string fontName = "Default")` | 264 | summary>绘制文本。</summary> |
| `void DrawTextWrapped(string text, Vector2 position, Color color, float maxWidth, float fontSize = 14f, string fontName = "Default")` | 272 | summary>绘制文本（自动换行）。</summary> |
| `void DrawImage(object texture, Vector2 position, Vector2 size, Color tint)` | 280 | summary>绘制图片。</summary> |
| `void DrawText(Vector2 position, Vector2 size, string text, string fontName,` | 290 | summary>绘制文本（带对齐/换行等完整参数）。</summary> |
| `void DrawTexture(Vector2 position, Vector2 size, string textureName, Vector4 uvRegion, Color color)` | 300 | summary>绘制纹理（按资源名解析）。</summary> |
| `void DrawNineSlice(Vector2 position, Vector2 size, string textureName, Vector4 uvRegion, float margin, Color color)` | 308 | summary>九宫格绘制纹理。</summary> |
| `void FillRoundedRect(Vector2 position, Vector2 size, float cornerRadius, Color color)` | 316 | summary>填充圆角矩形。</summary> |
| `void DrawRect(Vector2 position, Vector2 size, float thickness, Color color)` | 324 | summary>绘制矩形描边。</summary> |
| `void DrawRect(float x, float y, float w, float h, Vector4 color)` | 334 | summary>填充矩形（旧控件便捷重载，颜色为 Vector4）。</summary> |
| `void DrawRect(float x, float y, float w, float h, Vector4 color, float cornerRadius)` | 338 | summary>填充圆角矩形（旧控件便捷重载，颜色为 Vector4）。</summary> |
| `void DrawRectOutline(float x, float y, float w, float h, Vector4 color, float thickness, float cornerRadius)` | 342 | summary>绘制矩形描边（旧控件便捷重载，颜色为 Vector4）。</summary> |
| `void DrawCircle(Vector2 center, float radius, Vector4 color)` | 346 | summary>绘制圆形（以正方形近似渲染圆形图元）。</summary> |
| `void DrawPill(float x, float y, float w, float h, Vector4 color)` | 352 | summary>绘制胶囊/药丸形。</summary> |
| `void DrawText(string text, float x, float y, Vector4 color, float fontSize)` | 356 | summary>绘制文本（旧控件便捷重载，位置为两浮点，颜色为 Vector4）。</summary> |
| `IReadOnlyList<DrawCmd> GetCommands()` | 384 | summary>获取只读命令列表（供调试/测试）。</summary> |

### 源文件 `YamaEngine/UI/EcsUIBridge.cs`

该文件 287 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.UI.EcsUIBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/EcsUIBridge.cs:25`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / ECS UI 系统桥接器。将 ECS 实体上的 <see cref="UICanvasComponent"/> 和 <see cref="UIElementComponent"/> 驱动为实际 UI Widget。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int, string>? OnUIError` | 31 |  |
| `EcsUIBridge(EntityComponentSystem ecs)` | 33 |  |
| `void Dispose()` | 38 |  |
| `void Update(float deltaTime, Vector2 screenSize)` | 45 | summary>更新所有 ECS UI 实体。应在每帧渲染前调用。</summary> |
| `void Tick(float deltaTime)` | 64 | summary>Tick 所有 Canvas 的 Widget 动画。应在每帧调用。</summary> |
| `CanvasPanelWidget? GetCanvas(int entityId)` | 252 | summary>获取指定 Canvas 实体对应的 CanvasPanelWidget（如果存在）。</summary> |
| `IEnumerable<CanvasPanelWidget> GetAllCanvases()` | 259 | summary>获取所有活跃的 Canvas。</summary> |
| `void Cleanup()` | 262 | summary>清理已销毁实体的 Widget。</summary> |

### 源文件 `YamaEngine/UI/GodotResourceLoader.cs`

该文件 238 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Threading`

#### `YamaEngine.UI.Resource`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>带引用计数的资源基类（对应 Godot Resource 的 refcount 语义）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ReferenceCount` | 27 | summary>当前引用计数。</summary> |
| `string ResourcePath` | 30 | summary>资源路径（加载来源，对应 Godot resource_path）。</summary> |
| `abstract string ResourceType` | 33 | summary>资源类型名（对应 Godot get_class）。</summary> |
| `void Reference()` | 36 | summary>增加引用（对应 Godot reference()）。</summary> |
| `bool Unreference()` | 39 | summary>减少引用，返回是否降到 0（对应 Godot unreference()）。</summary> |

#### `YamaEngine.UI.TextResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:47`
- 继承/泛型尾缀：`: Resource`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>简单文本资源（测试用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 49 |  |
| `override string ResourceType` | 50 |  |

#### `YamaEngine.UI.CompositeResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:54`
- 继承/泛型尾缀：`: Resource`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>带依赖的复合资源（测试用）：持有子资源列表。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Resource> Children` | 56 |  |
| `override string ResourceType` | 57 |  |

#### `YamaEngine.UI.IResourceBackend`

- 类别：`public interface`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>资源后端（对应 Godot 的文件系统 / .res 解析）。可插拔，测试用内存后端。</summary>

#### `YamaEngine.UI.LoadThreadedStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>加载状态（对应 Godot LoadThreadedStatus）。</summary>

#### `YamaEngine.UI.CacheMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>缓存模式（对应 Godot ResourceLoader.CacheMode）。</summary>

#### `YamaEngine.UI.GodotResourceLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/GodotResourceLoader.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Godot 3 风格资源加载器。引用计数 + 缓存 + 依赖 + 分帧线程加载状态机。 / 后端（IResourceBackend）可插拔，测试注入内存后端即可。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CacheCount` | 96 | summary>缓存资源数。</summary> |
| `int ThreadedTaskCount` | 99 | summary>线程加载任务数（进行中 + 待取）。</summary> |
| `string Path` | 103 |  |
| `LoadThreadedStatus Status = LoadThreadedStatus.InProgress` | 104 |  |
| `Resource? Result` | 105 |  |
| `string? Error` | 106 |  |
| `GodotResourceLoader(IResourceBackend backend)` | 111 |  |
| `T? Load<T>(string path, CacheMode cacheMode = CacheMode.UseCache) where T : Resource` | 124 | summary> |
| `bool HasCached(string path)` | 147 | summary>是否已缓存该路径。</summary> |
| `int GetCachedRefCount(string path)` | 150 | summary>取缓存引用计数（未缓存返回 0）。</summary> |
| `bool Unload(string path)` | 154 | summary>卸载缓存（对应 Godot ResourceLoader 取消持有引用）。返回是否真降到 0。</summary> |
| `void ClearCache()` | 162 | summary>清除所有缓存引用。</summary> |
| `void LoadThreadedRequest(string path)` | 174 | summary>发起线程加载请求（对应 load_threaded_request）。重复请求同路径无副作用。</summary> |
| `void LoadThreadedTick(bool completeAll = true)` | 182 | summary>推进一帧：每个 InProgress 任务执行一小步（对应 Godot 后台线程分片）。 |
| `LoadThreadedStatus LoadThreadedGetStatus(string path)` | 218 | summary>取线程加载状态（对应 load_threaded_get_status）。</summary> |
| `string? LoadThreadedGetError(string path)` | 222 | summary>取线程加载错误信息（失败时）。</summary> |
| `T? LoadThreadedRetrieve<T>(string path) where T : Resource` | 226 | summary>取回已完成资源（对应 load_threaded_get_resource），同时清除任务记录。</summary> |
| `void ClearThreadedTasks()` | 236 | summary>清理所有线程加载任务记录（不释放资源）。</summary> |

### 源文件 `YamaEngine/UI/KinematicBody2D.cs`

该文件 290 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.CollisionNormal`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>碰撞法线方向分类。</summary>

#### `YamaEngine.UI.SlideCollision`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>一次滑动碰撞信息（对应 Godot KinematicCollision2D）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicsBody2D Collider` | 34 | summary>碰撞到的对方（StaticBody2D 或 KinematicBody2D）。</summary> |
| `Vector2 Normal` | 37 | summary>碰撞法线（指向对方表面的单位向量）。</summary> |
| `CollisionNormal Classification` | 40 | summary>法线分类。</summary> |

#### `YamaEngine.UI.PhysicsBody2D`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:44`
- 继承/泛型尾缀：`: Area2D`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>物理体基类（StaticBody2D 和 KinematicBody2D 共同父类）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint CollisionLayer` | 47 | summary>碰撞层掩码（本物体属于哪些层）。</summary> |
| `uint CollisionMask` | 50 | summary>碰撞遮罩（本物体检测哪些层）。</summary> |
| `PhysicsBody2D(string name) : base(name)` | 52 |  |

#### `YamaEngine.UI.StaticBody2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:56`
- 继承/泛型尾缀：`: PhysicsBody2D`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>静态碰撞体（对应 Godot StaticBody2D）。地形、平台、墙。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StaticBody2D(string name = "StaticBody2D") : base(name)` | 58 |  |

#### `YamaEngine.UI.KinematicBody2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:64`
- 继承/泛型尾缀：`: PhysicsBody2D`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 运动学碰撞体（对应 Godot KinematicBody2D）。由代码驱动，逐轴滑动碰撞。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Velocity` | 67 | summary>上一帧速度（供外部读取）。</summary> |
| `IReadOnlyList<SlideCollision> SlideCollisions` | 70 | summary>最近一次 move_and_slide 后的碰撞列表。</summary> |
| `CollisionNormal LastFloorState` | 73 | summary>上帧移动后的法线分类（供 is_on_floor 等查询）。</summary> |
| `Vector2 FloorNormal` | 79 | summary>地板方向（默认 (0,-1) 屏幕坐标下地板朝上，即法线 (0,-1)）。</summary> |
| `KinematicBody2D(string name = "KinematicBody2D") : base(name)` | 85 |  |
| `Vector2 MoveAndSlide(` | 96 | summary> |
| `Vector2 MoveAndSlide(Vector2 velocity, PhysicsWorld world)` | 151 | summary>简化的 move_and_slide（地板方向默认 (0,-1)，屏幕坐标 Y 向下）。</summary> |
| `bool IsOnFloor` | 174 | summary>是否在地板上（对应 Godot is_on_floor）。</summary> |
| `bool IsOnWall` | 177 | summary>是否在墙上（对应 Godot is_on_wall）。</summary> |
| `bool IsOnCeiling` | 188 | summary>是否在天花板上（对应 Godot is_on_ceiling）。</summary> |
| `int GetSlideCount` | 199 | summary>滑动碰撞数（对应 Godot get_slide_count）。</summary> |
| `SlideCollision? GetSlideCollision(int i)` | 202 | summary>第 i 个滑动碰撞（对应 Godot get_slide_collision）。</summary> |

#### `YamaEngine.UI.PhysicsWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/KinematicBody2D.cs:209`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 物理世界：持有所有 PhysicsBody2D，提供 AABB 重叠投射。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeStep` | 214 | summary>物理步长（秒/帧，默认 1/60）。</summary> |
| `int BodyCount` | 217 | summary>注册的物理体数。</summary> |
| `void AddBody(PhysicsBody2D body)` | 220 | summary>注册物理体。</summary> |
| `bool RemoveBody(PhysicsBody2D body)` | 227 | summary>移除物理体。</summary> |
| `PhysicsBody2D? CastOverlap(PhysicsBody2D self, Vector2 testPosition, Shape2D? shape, uint mask)` | 233 | summary> |

### 源文件 `YamaEngine/UI/Navigation2D.cs`

该文件 243 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.Navigation2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Navigation2D.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>2D 网格导航（对应 Godot Navigation2D / AStar2D 的网格模式）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 29 | summary>网格宽度（列数）。</summary> |
| `int Height` | 32 | summary>网格高度（行数）。</summary> |
| `int CellCount` | 35 | summary>格子总数。</summary> |
| `Navigation2D(int width, int height)` | 38 | summary>构造 W×H 网格，初始全通行。</summary> |
| `bool IsInBounds(int x, int y)` | 50 | summary>是否在网格范围内。</summary> |
| `void SetPointSolid(int x, int y)` | 53 | summary>标记格子为障碍（对应 Godot set_point_disabled）。</summary> |
| `void ClearPointSolid(int x, int y)` | 56 | summary>清除格子障碍。</summary> |
| `bool IsPointSolid(int x, int y)` | 59 | summary>格子是否为障碍。</summary> |
| `void SetRowSolid(int y, int x0, int x1)` | 62 | summary>批量设置一行障碍（如墙壁）。</summary> |
| `void SetColumnSolid(int x, int y0, int y1)` | 69 | summary>批量设置一列障碍。</summary> |
| `List<(int X, int Y)> IdPath(int startX, int startY, int endX, int endY)` | 79 | summary> |
| `List<Vector2> GetSimplePath(` | 138 | summary> |
| `int PathLength((int X, int Y) start, (int X, int Y) end)` | 153 | summary>路径长度（跳数 = id_path.Count - 1）。</summary> |
| `int Count` | 196 |  |
| `MinHeap(int capacity)` | 198 |  |
| `void Push(int item, float key)` | 205 |  |
| `int Pop()` | 223 |  |

### 源文件 `YamaEngine/UI/Node2D.cs`

该文件 332 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.CanvasItem2D`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/Node2D.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 节点基类（对应 Godot CanvasItem）：可见性传播 + Z-index + 调制色。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 25 | summary>节点名。</summary> |
| `bool Visible` | 28 | summary>自身可见性（最终可见 = 自身 && 所有祖先可见）。</summary> |
| `bool IsVisibleInTree` | 35 | summary>沿树传播的最终可见性（对应 Godot is_visible_in_tree）。</summary> |
| `int ZIndex` | 51 | summary>Z-index（同层内升序绘制，值小在底层）。</summary> |
| `Vector4 Modulate` | 54 | summary>调制色（乘法叠加到自身与子节点）。</summary> |
| `CanvasItem2D? Parent` | 57 | summary>父节点。</summary> |
| `List<CanvasItem2D> Children` | 60 | summary>子节点列表。</summary> |
| `int ChildCount` | 63 | summary>子节点数。</summary> |
| `void AddChild(CanvasItem2D child)` | 66 | summary>添加子节点（自动解除旧父）。</summary> |
| `bool RemoveChild(CanvasItem2D child)` | 75 | summary>移除子节点。</summary> |
| `void SetParent(CanvasItem2D? newParent)` | 84 | summary>设置父节点。</summary> |
| `Vector4 GetEffectiveModulate()` | 96 | summary>沿树累积的调制色（对应 Godot get_modulate 累积）。</summary> |
| `void CollectVisibleSorted(List<CanvasItem2D> result)` | 109 | summary>递归收集可见子树中按 Z-index 升序的节点（渲染顺序）。</summary> |
| `List<DrawCommand> DrawCommands` | 121 | summary> |
| `void ClearDrawCommands()` | 124 | summary>清空绘制命令（每帧开始时调用，对应 Godot immediate-mode 重建）。</summary> |
| `List<DrawCommand> GetWorldDrawCommands()` | 127 | summary>返回按全局变换转换到世界空间的绘制命令副本（不影响本地命令）。</summary> |

#### `YamaEngine.UI.Node2D`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/Node2D.cs:142`
- 继承/泛型尾缀：`: CanvasItem2D`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 变换节点（对应 Godot Node2D）：本地变换 + 全局变换（父链累积）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 149 | summary>本地位置。</summary> |
| `float Rotation` | 156 | summary>本地旋转（弧度）。</summary> |
| `Vector2 Scale` | 163 | summary>本地缩放。</summary> |
| `Node2D(string name = "Node2D")` | 170 | summary>构造。</summary> |
| `Matrix3x2 LocalTransform` | 176 | summary>本地变换矩阵（TR 顺序：先旋转后平移，缩放内嵌）。</summary> |
| `Matrix3x2 GlobalTransform` | 188 | summary>全局变换矩阵（父链累积，对应 Godot get_global_transform）。</summary> |
| `Vector2 GlobalPosition` | 201 | summary>全局位置（对应 Godot global_position）。</summary> |
| `Vector2 ToGlobal(Vector2 localPoint)` | 225 | summary>用全局变换把本地点转为世界点。</summary> |
| `Vector2 ToLocal(Vector2 globalPoint)` | 229 | summary>用全局变换的逆把世界点转为本地点。</summary> |
| `void Translate(Vector2 delta)` | 236 | summary>平移（本地坐标累加）。</summary> |
| `virtual void Update(float dt)` | 239 | summary>每帧更新（子类可 override 并调 base.Update）。SceneTree2D.Update 递归调用。</summary> |

#### `YamaEngine.UI.SceneTree2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Node2D.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 节点树根（对应 SceneTree 的 2D 部分）：持有根节点、收集渲染顺序。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 248 | summary>树名。</summary> |
| `bool YSortEnabled` | 253 | summary> |
| `List<Node2D> Roots` | 256 | summary>根节点列表（可多个顶层节点）。</summary> |
| `void AddRoot(Node2D node)` | 259 | summary>添加根节点。</summary> |
| `List<CanvasItem2D> GetRenderOrder()` | 265 | summary> |
| `void Update(float dt)` | 316 | summary> |

### 源文件 `YamaEngine/UI/Parallax2D.cs`

该文件 137 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.ParallaxLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Parallax2D.cs:25`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 视差层（对应 Godot ParallaxLayer）：挂在 ParallaxBackground 下， / 由 ParallaxBackground.UpdateScroll 每帧设置位置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 MotionScale` | 31 | summary> |
| `Vector2 MotionMirroring` | 37 | summary> |
| `Vector2 ScreenOffset` | 40 | summary>上一帧 ApplyScroll 写入的屏幕偏移。</summary> |
| `ParallaxLayer(string name = "ParallaxLayer") : base(name)` | 42 |  |

#### `YamaEngine.UI.ParallaxBackground`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Parallax2D.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 视差背景容器（对应 Godot ParallaxBackground）： / 跟踪 Camera2D，每帧计算 ScrollOffset 并推送到所有 ParallaxLayer。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 77 | summary>背景名称。</summary> |
| `int Layer` | 80 | summary>渲染层号（配合 CanvasLayerStack 排序）。</summary> |
| `bool Visible` | 83 | summary>是否可见。</summary> |
| `Camera2D? Camera` | 86 | summary>跟踪的相机（为 null 时 UpdateScroll 不生效）。</summary> |
| `Vector2 ScrollBaseOffset` | 89 | summary>滚动基准偏移（对应 Godot scroll_base_offset）。</summary> |
| `Vector2 ScrollOffset` | 92 | summary>当前滚动偏移（每帧 UpdateScroll 更新，= -camera_center）。</summary> |
| `bool IgnoreCameraZoom` | 95 | summary>是否忽略相机缩放（相机 zoom 变化时背景不额外移动）。</summary> |
| `int LayerCount` | 100 | summary>视差层数量。</summary> |
| `IReadOnlyList<ParallaxLayer> Layers` | 103 | summary>只读层列表。</summary> |
| `ParallaxBackground()` | 105 |  |
| `ParallaxBackground(string name)` | 106 |  |
| `void AddLayer(ParallaxLayer layer)` | 109 | summary>添加视差层。</summary> |
| `bool RemoveLayer(ParallaxLayer layer)` | 116 | summary>移除视差层。</summary> |
| `void UpdateScroll()` | 122 | summary> |
| `static Vector2 PredictScreenOffset(Vector2 cameraCenter, Vector2 motionScale, Vector2 baseOffset)` | 134 | summary> |

### 源文件 `YamaEngine/UI/ProgressBar.cs`

该文件 85 行；下列 2 个类型声明。

#### `YamaEngine.UI.Toggle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ProgressBar.cs:4`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsOn; public string Label = "Toggle"` | 6 |  |
| `Vector4 OffColor = new(0.3f,0.3f,0.3f,1), OnColor = new(0.2f,0.6f,0.3f,1), ThumbColor = new(1,1,1,1), TextColor = new(1,1,1,1)` | 7 |  |
| `event Action<Toggle, bool>? OnToggled` | 8 |  |
| `Toggle()` | 10 |  |
| `void OnDraw(CanvasRenderer cr)` | 12 |  |
| `bool OnMouseDown(float mx, float my, int button)` | 20 |  |

#### `YamaEngine.UI.Dropdown`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ProgressBar.cs:27`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string[] Items = Array.Empty<string>(); public int SelectedIndex = -1` | 29 |  |
| `Vector4 BgColor = new(0.15f,0.15f,0.15f,1), ItemColor = new(0.2f,0.2f,0.2f,1), HoverColor = new(0.3f,0.3f,0.3f,1), TextColor = new(1,1,1,1)` | 30 |  |
| `event Action<Dropdown, int>? OnItemSelected` | 31 |  |
| `string SelectedItem` | 34 |  |
| `Dropdown()` | 35 |  |
| `void OnDraw(CanvasRenderer cr)` | 37 |  |
| `bool OnMouseDown(float mx, float my, int button)` | 58 |  |
| `bool OnMouseMove(float mx, float my)` | 75 |  |

### 源文件 `YamaEngine/UI/ResourceSaver.cs`

该文件 106 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.UI.IResourceStorageBackend`

- 类别：`public interface`
- 声明位置：`YamaEngine/UI/ResourceSaver.cs:18`
- 继承/泛型尾缀：`: IResourceBackend`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>可写存储后端（在 IResourceBackend 基础上加 Write，对应 Godot 文件系统写）。</summary>

#### `YamaEngine.UI.IResourceSerializer`

- 类别：`public interface`
- 声明位置：`YamaEngine/UI/ResourceSaver.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>资源序列化器（对应 Godot ResourceFormatSaver）。按 ResourceType 分派。</summary>

#### `YamaEngine.UI.TextResourceSerializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ResourceSaver.cs:38`
- 继承/泛型尾缀：`: IResourceSerializer`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / TextResource 序列化器。文本格式："TextResource\|&lt;content&gt;"。 / 内容中的换行替换为转义序列，保证单行可解析。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ResourceType` | 40 |  |
| `const string Prefix = "TextResource\|"` | 41 |  |
| `string Serialize(Resource resource)` | 43 |  |
| `static TextResource? Deserialize(string data)` | 53 | summary>从文本反序列化为 TextResource（供 backend.Load 使用）。</summary> |

#### `YamaEngine.UI.ResourceSaver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ResourceSaver.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Godot 3 风格资源保存器。按 ResourceType 选序列化器写入存储后端。 / 与 GodotResourceLoader 共用存储后端即可实现 round-trip。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SerializerCount` | 73 | summary>已注册序列化器数。</summary> |
| `void RegisterSerializer(IResourceSerializer serializer)` | 76 | summary>注册序列化器（按 ResourceType 索引，重名覆盖）。</summary> |
| `bool HasSerializer(string resourceType)` | 83 | summary>是否已注册某类型的序列化器。</summary> |
| `void Save(Resource resource, string path, IResourceStorageBackend backend)` | 91 | summary> |

### 源文件 `YamaEngine/UI/RigidBody2D.cs`

该文件 393 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.RigidBody2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/RigidBody2D.cs:25`
- 继承/泛型尾缀：`: PhysicsBody2D`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 刚体（对应 Godot RigidBody2D）。受重力驱动，可施加力/冲量，与静态体碰撞反弹。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Mass` | 28 | summary>质量（千克，对应 Godot mass）。</summary> |
| `float GravityScale` | 31 | summary>重力缩放（对应 Godot gravity_scale，1=正常重力，0=无重力）。</summary> |
| `Vector2 LinearVelocity` | 34 | summary>线速度（像素/秒，对应 Godot linear_velocity）。</summary> |
| `float Bounce` | 37 | summary>弹性系数（0=完全不弹，1=完全弹性，对应 Godot bounce）。</summary> |
| `float Friction` | 40 | summary>摩擦系数（切向速度每步乘以 (1-friction) 衰减，对应 Godot friction）。</summary> |
| `bool Sleeping` | 43 | summary>是否休眠（速度低于阈值时为 true，对应 Godot sleeping）。</summary> |
| `bool CanSleep` | 46 | summary>是否允许休眠（对应 Godot can_sleep）。</summary> |
| `float LinearVelocitySleepThreshold` | 49 | summary>进入休眠的线速度阈值（默认 20 px/s，对应 Godot linear_velocity sleep threshold）。</summary> |
| `IReadOnlyList<Vector2> ContactNormals` | 52 | summary>本步累积的碰撞法线（供外部读取，对应 Godot contact monitor）。</summary> |
| `float AngularVelocity` | 57 | summary>角速度（弧度/秒，逆时针为正，对应 Godot angular_velocity）。</summary> |
| `float InertiaOverride` | 60 | summary>转动惯量覆盖（>0 时使用此值；=0 时由质量+形状自动计算，对应 Godot inertia 覆盖）。</summary> |
| `float AngularVelocitySleepThreshold` | 63 | summary>进入休眠的角速度阈值（对应 Godot angular_velocity sleep threshold）。</summary> |
| `float Inertia` | 66 | summary>转动惯量 I：覆盖值优先，否则由质量+形状自动计算（2D 标量惯量）。</summary> |
| `RigidBody2D(string name = "RigidBody2D") : base(name)` | 98 |  |
| `float GetWeight(Vector2 gravity)` | 101 | summary>重量 = mass * \|gravity\|（对应 Godot weight）。gravity 默认向下。</summary> |
| `void ApplyImpulse(Vector2 impulse)` | 107 | summary> |
| `void ApplyCentralImpulse(Vector2 impulse)` | 115 | summary>施加中心冲量（对应 Godot apply_central_impulse，无旋转=同 ApplyImpulse）。</summary> |
| `void ApplyImpulseAtOffset(Vector2 impulse, Vector2 offset)` | 121 | summary> |
| `void ApplyTorque(float torque, float dt)` | 129 | summary>施加持续扭矩（对应 Godot apply_torque，本步内有效；角加速度 = torque/I）。</summary> |
| `void ApplyAngularImpulse(float angularImpulse)` | 138 | summary>施加角冲量（对应 Godot apply_torque_impulse；角速度 += angularImpulse/I）。</summary> |
| `void IntegrateRotation(float dt)` | 147 | summary>旋转积分：angle += angularVelocity * dt（弧度，逆时针为正）。</summary> |
| `void ApplyForce(Vector2 force, float dt)` | 156 | summary>施加持续的力（对应 Godot apply_force，本步内有效，Step 前调用）。</summary> |
| `void WakeUp()` | 164 | summary>唤醒刚体（对应 Godot 忙碌时唤醒）。</summary> |
| `void IntegrateGravity(Vector2 gravity, float dt)` | 167 | summary>重力积分：velocity += gravity * gravity_scale * dt。</summary> |
| `void IntegratePosition(float dt)` | 173 | summary>位移积分：position += velocity * dt。</summary> |
| `void ResolveBounce(Vector2 normal)` | 182 | summary> |
| `bool UpdateSleep()` | 201 | summary>休眠判定（线速度+角速度低于阈值且允许休眠）。返回是否刚进入休眠。</summary> |

#### `YamaEngine.UI.RigidBodyWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/RigidBody2D.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 刚体物理世界：持有 RigidBody2D 与 StaticBody2D，每步积分重力 + 碰撞反弹。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Gravity` | 232 | summary>重力加速度（默认 (0, 980) 屏幕向下，对应 Godot 2D 默认重力）。</summary> |
| `float TimeStep` | 235 | summary>物理步长（秒/帧）。</summary> |
| `int BodyCount` | 238 | summary>注册的刚体数。</summary> |
| `int StaticCount` | 241 | summary>注册的静态体数。</summary> |
| `void AddBody(RigidBody2D body)` | 243 |  |
| `void RemoveBody(RigidBody2D body)` | 248 |  |
| `void AddStatic(PhysicsBody2D body)` | 250 |  |
| `void RemoveStatic(PhysicsBody2D body)` | 255 |  |
| `void Step(float dt)` | 261 | summary> |

### 源文件 `YamaEngine/UI/ShaderMaterial.cs`

该文件 161 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.ShaderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/ShaderMaterial.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>着色器类型（对应 Godot Shader.Mode）。</summary>

#### `YamaEngine.UI.ShaderUniformType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/ShaderMaterial.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>uniform 参数类型（简化为运行时值装箱的判别）。</summary>

#### `YamaEngine.UI.Shader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ShaderMaterial.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>着色器源码资源（对应 Godot Shader）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Code` | 45 | summary>着色器代码（GLSL/HLSL 源，测试可为占位）。</summary> |
| `ShaderMode Mode` | 48 | summary>着色器类型。</summary> |
| `Shader DeclareUniform(string name, ShaderUniformType type)` | 54 | summary>声明 uniform（对应 shader 里的 uniform 声明）。</summary> |
| `bool HasUniform(string name)` | 61 | summary>是否存在该 uniform 声明。</summary> |
| `ShaderUniformType? GetUniformType(string name)` | 64 | summary>取 uniform 类型（不存在返回 null）。</summary> |
| `int UniformCount` | 68 | summary>uniform 声明数量。</summary> |
| `IReadOnlyCollection<string> UniformNames` | 71 | summary>所有 uniform 名（稳定枚举）。</summary> |

#### `YamaEngine.UI.ShaderMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/ShaderMaterial.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 着色器材质（对应 Godot ShaderMaterial）。持有 Shader + uniform 参数 + 脏标记 + TIME。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Shader? Shader` | 85 | summary>绑定的着色器程序。</summary> |
| `float Time` | 99 | summary>累计时间（对应 Godot 内建 TIME uniform，Update 推进）。</summary> |
| `bool IsDirty` | 102 | summary>是否有未上传的参数变更（脏标记）。</summary> |
| `int ParameterCount` | 105 | summary>已设置的参数个数（不含未设置的声明）。</summary> |
| `void SetShaderParameter(string name, object value)` | 108 | summary>设置 uniform 参数（按名，装箱存值，触发脏标记）。</summary> |
| `object? GetShaderParameter(string name)` | 116 | summary>取 uniform 参数（未设置返回 null，对应 Godot get_shader_parameter 的默认 null）。</summary> |
| `T GetShaderParameter<T>(string name, T fallback = default!)` | 120 | summary>取 uniform 参数（强类型，未设置或类型不符返回默认）。</summary> |
| `bool HasShaderParameter(string name)` | 128 | summary>是否存在该参数（已显式设置）。</summary> |
| `bool RemoveShaderParameter(string name)` | 131 | summary>移除参数（回到默认，触发脏标记）。</summary> |
| `void ClearShaderParameters()` | 139 | summary>清空所有参数。</summary> |
| `void Update(float delta)` | 146 | summary>推进累计时间（对应 Godot 每帧 TIME += delta）。</summary> |
| `void UpdateFrame(float delta)` | 149 | summary>推进时间并标记一帧需要重新上传（TIME 每帧变化）。</summary> |
| `void MarkDirty()` | 156 | summary>手动标记脏（外部修改底层资源后调用）。</summary> |
| `void ClearDirty()` | 159 | summary>标记参数已上传（渲染层上传 uniform 后调用，清除脏标记）。</summary> |

### 源文件 `YamaEngine/UI/Sprite2D.cs`

该文件 497 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.UI.Sprite2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:21`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 精灵（对应 Godot Sprite2D）：纹理区域 + 翻转 + 偏移。 / 位置/旋转/缩放由继承的 Node2D 提供。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TexturePath` | 24 | summary>纹理路径（标识用，测试可空字符串）。</summary> |
| `Rect2 RegionRect` | 27 | summary>纹理区域（源矩形，UV 或像素；默认整张）。</summary> |
| `bool RegionEnabled` | 30 | summary>是否使用区域（false 时忽略 RegionRect）。</summary> |
| `bool FlipH` | 33 | summary>水平翻转。</summary> |
| `bool FlipV` | 36 | summary>垂直翻转。</summary> |
| `Vector2 Offset` | 39 | summary>绘制偏移（相对节点原点，受 Node2D 变换影响）。</summary> |
| `Vector4 Tint` | 42 | summary>调制色（CanvasItem2D 的 Modulate 别名，精灵着色）。</summary> |
| `Sprite2D(string name = "Sprite2D") : base(name)` | 44 |  |
| `Vector2 GetCenterGlobal()` | 47 | summary>精灵中心的世界坐标（含 Offset，经全局变换）。</summary> |

#### `YamaEngine.UI.Rect2`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>2D 矩形（RegionRect 用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X` | 54 |  |
| `float Y` | 55 |  |
| `float Width` | 56 |  |
| `float Height` | 57 |  |
| `Rect2(float x, float y, float width, float height)` | 59 |  |
| `bool IsEmpty` | 65 | summary>宽高为零视为空矩形。</summary> |
| `Vector2 Position` | 68 | summary>左上角（X,Y）。</summary> |
| `Vector2 End` | 71 | summary>右下角（X+Width, Y+Height）。</summary> |
| `Vector2 Center` | 74 | summary>中心点。</summary> |

#### `YamaEngine.UI.SpriteFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 单个动画帧（对应 Godot AtlasTexture / SpriteFrames 帧）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Rect2 Region` | 83 | summary>源区域。</summary> |
| `float Duration` | 86 | summary>帧时长（秒）。</summary> |
| `SpriteFrame()` | 88 |  |
| `SpriteFrame(Rect2 region, float duration)` | 89 |  |

#### `YamaEngine.UI.SpriteFrames`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 精灵帧库（对应 Godot SpriteFrames）：命名动画 → 帧列表 + FPS。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SpriteFrame> Frames` | 103 |  |
| `float Fps` | 104 |  |
| `bool Loop` | 105 |  |
| `int AnimationCount` | 111 | summary>动画数量。</summary> |
| `bool HasAnimation(string name)` | 114 | summary>是否含指定动画。</summary> |
| `SpriteFrames AddAnimation(string name, float fps = 10f, bool loop = true)` | 117 | summary>添加动画（重名覆盖）。</summary> |
| `SpriteFrames AddFrame(string name, Rect2 region, float duration = 0.1f)` | 124 | summary>向动画追加一帧。</summary> |
| `IReadOnlyList<string> GetAnimationNames()` | 147 | summary>列出所有动画名（稳定顺序）。</summary> |
| `bool RemoveAnimation(string name)` | 150 | summary>移除动画（返回是否成功删除）。</summary> |
| `void SetLoop(string name, bool loop)` | 153 | summary>设置动画是否循环。</summary> |
| `void SetAnimationFps(string name, float fps)` | 161 | summary>设置动画 FPS。</summary> |
| `float GetAnimationFps(string name)` | 169 | summary>取动画 FPS（不存在返回 0）。</summary> |
| `bool GetAnimationLoop(string name)` | 172 | summary>取动画是否循环（不存在返回 false）。</summary> |
| `int GetFrameCount(string name)` | 175 | summary>取动画帧数（不存在返回 0）。</summary> |
| `SpriteFrames InsertFrame(string name, int index, Rect2 region, float duration = 0.1f)` | 178 | summary>在指定位置插入一帧（对应 Godot add_frame 的 atPosition）。</summary> |
| `void RemoveFrame(string name, int index)` | 188 | summary>移除指定索引的帧。</summary> |
| `void SetFrameRegion(string name, int index, Rect2 region)` | 198 | summary>设置指定索引帧的区域。</summary> |
| `Rect2 GetFrameRegion(string name, int index)` | 207 | summary>取指定索引帧的区域。</summary> |
| `void Clear()` | 216 | summary>清空所有动画。</summary> |

#### `YamaEngine.UI.SpriteAnimState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>精灵动画播放状态。</summary>

#### `YamaEngine.UI.AnimatedSprite2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:225`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 动画精灵（对应 Godot AnimatedSprite2D）：播放 SpriteFrames 中的命名动画。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Animation` | 235 | summary>当前动画名。</summary> |
| `SpriteAnimState State` | 238 | summary>播放状态。</summary> |
| `int FrameIndex` | 241 | summary>当前帧索引。</summary> |
| `int FrameCount` | 244 | summary>当前帧数（无动画为 0）。</summary> |
| `float SpeedScale` | 247 | summary>播放速度倍率。</summary> |
| `int FinishedCount` | 250 | summary>非循环动画播完次数（frame_changed 完成回调计数）。</summary> |
| `Rect2 CurrentRegion` | 253 | summary>当前帧区域（无帧返回空 Rect2）。</summary> |
| `AnimatedSprite2D(SpriteFrames frames, string name = "AnimatedSprite2D") : base(name)` | 263 |  |
| `void Play(string anim)` | 269 | summary>播放指定动画（从头开始）。</summary> |
| `void Pause()` | 280 | summary>暂停（保持帧）。</summary> |
| `void Stop()` | 286 | summary>停止（复位到 0 帧）。</summary> |
| `void Resume()` | 294 | summary>恢复播放。</summary> |
| `override void Update(float dt)` | 303 | summary> |

#### `YamaEngine.UI.Camera2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Sprite2D.cs:343`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 2D 相机（对应 Godot Camera2D）：世界→屏幕投影 + 缩放 + 世界边界 + 当前相机。 / 相机作为 Node2D 挂在场景树中，其全局变换决定观察中心。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Zoom` | 346 | summary>缩放倍率（>1 放大，视野变小）。</summary> |
| `Vector2 ViewportSize` | 349 | summary>视口尺寸（像素，用于投影与边界计算）。</summary> |
| `bool LimitEnabled` | 352 | summary>是否启用位置边界限制。</summary> |
| `float LimitLeft` | 355 | summary>世界左边界。</summary> |
| `float LimitTop` | 358 | summary>世界上边界。</summary> |
| `float LimitRight` | 361 | summary>世界右边界。</summary> |
| `float LimitBottom` | 364 | summary>世界下边界。</summary> |
| `bool PositionSmoothingEnabled` | 370 | summary>是否启用平滑跟随（对应 Godot position_smoothing_enabled）。</summary> |
| `float PositionSmoothingSpeed` | 373 | summary>平滑跟随速度（对应 Godot position_smoothing_speed，越大跟随越快）。</summary> |
| `bool DragMarginEnabled` | 379 | summary>是否启用拖拽边距（对应 Godot drag_margin_enabled）。</summary> |
| `float DragMarginH` | 382 | summary>水平拖拽边距（相对视野半宽的比例，对应 Godot drag_margin_h）。</summary> |
| `float DragMarginV` | 385 | summary>垂直拖拽边距（相对视野半高的比例，对应 Godot drag_margin_v）。</summary> |
| `void SetTargetPosition(Vector2 target)` | 388 | summary>设置相机要平滑跟随到的世界坐标目标（对应 Godot set_target_position）。</summary> |
| `Vector2 GetTargetPosition()` | 391 | summary>获取当前平滑跟随目标。</summary> |
| `Vector2 ComputeDragTarget()` | 398 | summary> |
| `void Update(float deltaTime)` | 419 | summary> |
| `Camera2D(string name = "Camera2D") : base(name)` | 428 |  |
| `void MakeCurrent()` | 431 | summary>设为当前相机。</summary> |
| `static Camera2D? Current` | 434 | summary>当前活动相机（未设置时为 null）。</summary> |
| `static void ClearCurrent()` | 437 | summary>清空当前相机。</summary> |
| `Vector2 GetCenter()` | 440 | summary>观察中心的世界坐标（相机全局位置）。</summary> |
| `Vector2 WorldToScreen(Vector2 world)` | 446 | summary> |
| `Vector2 ScreenToWorld(Vector2 screen)` | 455 | summary>屏幕→世界反投影（含相机旋转）。</summary> |
| `float HalfWidth` | 470 | summary>视野半宽（世界单位）。</summary> |
| `float HalfHeight` | 473 | summary>视野半高（世界单位）。</summary> |
| `(float minX, float minY, float maxX, float maxY) GetVisibleBounds()` | 479 | summary> |

### 源文件 `YamaEngine/UI/TextBox.cs`

该文件 121 行；下列 3 个类型声明。
文件级 using（1）：`YamaEngine.UI`

#### `YamaEngine.UI.Modifier`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/TextBox.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>按键修饰符（兼容器旧控件）。</summary>

#### `YamaEngine.UI.YamaClipboard`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/TextBox.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>剪贴板访问（引擎 UI 本地实现，避免依赖 WinForms）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Text` | 18 |  |
| `static void SetText(string text)` | 23 |  |
| `static string GetText()` | 24 |  |

#### `YamaEngine.UI.TextBox`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/TextBox.cs:27`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text = "", Placeholder = "Enter text...", FontName = "Default"` | 29 |  |
| `Vector4 TextColor = new(1,1,1,1), PlaceholderColor = new(0.5f,0.5f,0.5f,1), BgColor = new(0.15f,0.15f,0.15f,1), BorderColor = new(0.3f,0.3f,0.3f,1)` | 30 |  |
| `Vector4 FocusBorderColor = new(0.2f,0.5f,0.9f,1), SelectionColor = new(0.3f,0.6f,1,0.4f)` | 31 |  |
| `float FontSize = 14; public int MaxLength = 256` | 32 |  |
| `bool Multiline, ReadOnly, Password, NumericOnly` | 33 |  |
| `string AllowedChars = ""` | 34 |  |
| `bool HasFocus` | 35 |  |
| `bool CanFocus = true` | 36 |  |
| `event Action<TextBox, string>? OnTextChanged, OnSubmit` | 37 |  |
| `new event Action<TextBox>? OnFocusGained, OnFocusLost` | 38 |  |
| `TextBox()` | 44 |  |
| `string PasswordChar = "*"` | 46 |  |
| `string DisplayText` | 47 |  |
| `void OnDraw(CanvasRenderer cr)` | 49 |  |
| `bool OnMouseDown(float mx, float my, int button)` | 81 |  |
| `bool OnKeyDown(Key key, char ch)` | 87 |  |
| `void SetFocus(bool focused = true)` | 111 |  |
| `void SelectAll()` | 113 |  |
| `void Clear()` | 114 |  |

### 源文件 `YamaEngine/UI/TileMap.cs`

该文件 197 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.Tile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/TileMap.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单个瓦片定义（对应 Godot TileSet 的一个 tile）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 25 | summary>瓦片 id（在 TileSet 内唯一）。</summary> |
| `string TexturePath` | 28 | summary>纹理路径。</summary> |
| `Rect2 Region` | 31 | summary>纹理区域（源矩形，本地像素）。</summary> |
| `bool Solid` | 34 | summary>瓦片是否阻挡移动（供导航用，非碰撞）。</summary> |
| `Dictionary<string, object> CustomData` | 37 | summary>自定义数据键值（对应 Godot tile custom data）。</summary> |
| `Tile()` | 39 |  |
| `Tile(int id)` | 40 |  |

#### `YamaEngine.UI.TileSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/TileMap.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>瓦片集合（对应 Godot TileSet）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 CellSize` | 49 | summary>网格单元尺寸（像素，默认 16×16）。</summary> |
| `int TileCount` | 52 | summary>瓦片数量。</summary> |
| `void AddTile(Tile tile)` | 55 | summary>添加或更新瓦片。</summary> |
| `Tile? GetTile(int id)` | 58 | summary>按 id 获取瓦片（无则 null）。</summary> |
| `bool RemoveTile(int id)` | 61 | summary>移除瓦片。</summary> |
| `bool HasTile(int id)` | 64 | summary>是否存在该 id。</summary> |

#### `YamaEngine.UI.TileMap`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/TileMap.cs:70`
- 继承/泛型尾缀：`: Node2D`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 瓦片地图（对应 Godot TileMap）。网格放置 + 层 + 坐标转换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TileSet TileSet` | 73 | summary>瓦片集合。</summary> |
| `Vector2 CellSize` | 76 | summary>网格单元尺寸（像素，优先用 TileSet.CellSize）。</summary> |
| `int LayerCount` | 79 | summary>层数（对应 Godot TileMap 的 layer_count）。</summary> |
| `TileMap(string name = "TileMap") : base(name)` | 84 |  |
| `int AddLayer()` | 90 | summary>添加一个新层，返回层索引。</summary> |
| `void SetCell(int layer, Vector2I coords, int tileId)` | 97 | summary>设置某层某格的瓦片（对应 Godot set_cell）。</summary> |
| `int GetCell(int layer, Vector2I coords)` | 111 | summary>获取某层某格的瓦片 id（空格返回 -1，对应 Godot get_cell）。</summary> |
| `void EraseCell(int layer, Vector2I coords)` | 118 | summary>擦除某层某格（对应 Godot erase_cell）。</summary> |
| `void ClearLayer(int layer)` | 121 | summary>清空整层（对应 Godot clear_layer）。</summary> |
| `int GetUsedCellsCount(int layer)` | 128 | summary>某层使用的格子数。</summary> |
| `bool HasCell(int layer, Vector2I coords)` | 135 | summary>某层是否在给定格子有瓦片。</summary> |
| `List<Vector2I> GetUsedCells(int layer)` | 142 | summary>某层所有已用格子坐标。</summary> |
| `Vector2 MapToLocal(Vector2I coords)` | 151 | summary>格子坐标 → 本地坐标（格子左上角对应 Godot map_to_local）。</summary> |
| `Vector2I LocalToMap(Vector2 localPos)` | 157 | summary>本地坐标 → 格子坐标（向下取整，对应 Godot local_to_map）。</summary> |
| `Vector2I WorldToMap(Vector2 worldPos)` | 165 | summary>世界坐标 → 格子坐标（考虑 TileMap 的全局变换）。</summary> |
| `Vector2 MapToWorld(Vector2I coords)` | 172 | summary>格子坐标 → 世界坐标（TileMap 无旋转/缩放时 = 全局位置 + 本地）。</summary> |

#### `YamaEngine.UI.Vector2I`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/UI/TileMap.cs:179`
- 继承/泛型尾缀：`: IEquatable<Vector2I>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>整数二维向量（格子坐标）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X` | 181 |  |
| `int Y` | 182 |  |
| `Vector2I(int x, int y)` | 184 |  |
| `bool Equals(Vector2I other)` | 186 |  |
| `override bool Equals(object? obj)` | 187 |  |
| `override int GetHashCode()` | 188 |  |
| `override string ToString()` | 189 |  |
| `static bool operator ==(Vector2I a, Vector2I b)` | 191 |  |
| `static bool operator !=(Vector2I a, Vector2I b)` | 192 |  |
| `static Vector2I operator +(Vector2I a, Vector2I b)` | 194 |  |
| `static Vector2I operator -(Vector2I a, Vector2I b)` | 195 |  |

### 源文件 `YamaEngine/UI/TileMapAutotile.cs`

该文件 220 行；下列 5 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.UI.TileNeighbor`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/TileMapAutotile.cs:21`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.TileNeighborDir`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/TileMapAutotile.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>8 个方向（位掩码 → 坐标偏移）。顺序与 TileNeighbor 位一致。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly (TileNeighbor Bit, int Dx, int Dy)[] All =` | 38 | summary>所有方向及其位值 + 偏移（供掩码计算枚举）。</summary> |

#### `YamaEngine.UI.AutoTileCandidate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/TileMapAutotile.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 自动瓦片候选（对应 Godot TileSet 里一个 tile 的 peering bits 模板）。 / TemplateMask 声明该瓦片"期望"哪些方向有同类邻居；实际掩码 ⊇ 模板即匹配。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TileId` | 58 | summary>目标瓦片 id（填入格子的瓦片）。</summary> |
| `TileNeighbor TemplateMask` | 61 | summary>模板掩码（声明期望的邻居方向）。</summary> |
| `AutoTileCandidate()` | 63 |  |
| `AutoTileCandidate(int tileId, TileNeighbor templateMask)` | 64 |  |

#### `YamaEngine.UI.AutoTileRules`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/TileMapAutotile.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 地形自动瓦片规则集（对应 Godot TileSet 的 autotile 集合）。 / 一个地形规则 = 一组候选瓦片 + 匹配算法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CandidateCount` | 80 | summary>候选瓦片数量。</summary> |
| `void AddCandidate(int tileId, TileNeighbor templateMask)` | 83 | summary>添加候选模板瓦片。</summary> |
| `IReadOnlyList<AutoTileCandidate> Candidates` | 87 | summary>取所有候选（只读）。</summary> |
| `int PickTileForMask(TileNeighbor actualMask)` | 95 | summary> |

#### `YamaEngine.UI.TileMapAutotileExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/TileMapAutotile.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / TileMap 自动瓦片扩展（对应 Godot autotile 的运行时填充能力）。 / 用扩展方法 + 外部字典存规则，不侵入 TileMap 基类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetAutoTileRules(this TileMap map, AutoTileRules rules)` | 132 | summary>设置某 TileMap 的自动瓦片规则集。</summary> |
| `static AutoTileRules? GetAutoTileRules(this TileMap map)` | 136 | summary>取自动瓦片规则集（无则 null）。</summary> |
| `static void ClearAutoTileRules(this TileMap map)` | 140 | summary>清除规则绑定。</summary> |
| `static TileNeighbor GetAutoTileMask(` | 148 | summary> |
| `static int AutoFillLayer(` | 167 | summary> |
| `static int PickAutoTile(this TileMap map, int layer, Vector2I coords,` | 211 | summary>取某格当前自动瓦片规则对应的瓦片 id（不写入，仅查询）。</summary> |

### 源文件 `YamaEngine/UI/Tween.cs`

该文件 483 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.TweenTransition`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Tween.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>过渡类型（对应 Godot Tween.TRANS_*）。</summary>

#### `YamaEngine.UI.TweenEase`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Tween.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>缓动方向（对应 Godot Tween.EASE_*）。</summary>

#### `YamaEngine.UI.TweenProperty`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Tween.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>补间的目标属性（对应 Godot tween_property 的 property 路径）。</summary>

#### `YamaEngine.UI.TweenStepKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Tween.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>补间步骤类型（对应 Godot tween_property / tween_interval / tween_callback）。</summary>

#### `YamaEngine.UI.TweenStep`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Tween.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>一条属性补间步骤。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TweenStepKind Kind` | 59 | summary>步骤类型。</summary> |
| `Node2D? Target` | 62 | summary>目标节点（Property 用）。</summary> |
| `TweenProperty Property` | 65 | summary>要补间的属性（Property 用）。</summary> |
| `float From` | 68 | summary>起始值（Start 时从属性读快照）。</summary> |
| `float To` | 71 | summary>目标值（Property 用）。</summary> |
| `float Duration` | 74 | summary>时长（秒）。</summary> |
| `TweenTransition Transition` | 77 | summary>过渡类型。</summary> |
| `TweenEase Ease` | 80 | summary>缓动方向。</summary> |
| `bool Parallel` | 83 | summary>是否与前一步并行（对应 tween.parallel()）。</summary> |
| `float Elapsed` | 86 | summary>已推进时间。</summary> |
| `bool Done` | 89 | summary>是否已完成。</summary> |
| `Action? Action` | 92 | summary>回调动作（Callback 用）。</summary> |

#### `YamaEngine.UI.Tween`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Tween.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 属性补间播放器（对应 Godot 的 Tween）。驱动 Node2D 的位置/旋转/缩放/透明度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action? Finished` | 112 | summary>补间完成事件（对应 Godot Tween.finished 信号）。</summary> |
| `TweenState State` | 115 | summary>补间播放器状态。</summary> |
| `int StepCount` | 118 | summary>总步骤数。</summary> |
| `float SpeedScale` | 121 | summary>速度倍数（0=暂停）。</summary> |
| `bool IsRunning` | 128 | summary>是否在播放。</summary> |
| `int FinishedCount` | 131 | summary>完成轮次计数（每完成一轮 +1）。</summary> |
| `int LoopsLeft` | 134 | summary>剩余循环次数（-1 = 无限循环）。</summary> |
| `Tween TweenPropertyStep(Node2D target, TweenProperty property, float to, float duration)` | 137 | summary>追加一条属性补间步骤（顺序，接在前序完成后）。</summary> |
| `Tween TweenInterval(float duration)` | 151 | summary>追加纯等待步骤（对应 Godot tween_interval）。</summary> |
| `Tween TweenCallback(Action action)` | 162 | summary>追加回调步骤（对应 Godot tween_callback）。</summary> |
| `Tween Parallel()` | 174 | summary>把最后一步改为与前一步并行（对应 tween.parallel()）。</summary> |
| `Tween SetParallel(bool parallel = true)` | 185 | summary> |
| `Tween Chain()` | 194 | summary> |
| `Tween SetTrans(TweenTransition trans, TweenEase ease)` | 203 | summary>设置最后一步的过渡与缓动。</summary> |
| `Tween SetDelay(float delay)` | 214 | summary>设置起始延迟（对应 Godot set_delay，Start 后先等 delay 再走步骤）。</summary> |
| `Tween SetLoops(int loops)` | 223 | summary>设置循环次数（0=不循环，-1=无限循环）。</summary> |
| `void Kill()` | 230 | summary>终止补间（对应 Godot kill()），状态置 Done，不再推进。</summary> |
| `static float EaseValue(float t, TweenTransition trans, TweenEase ease)` | 277 | summary>缓动插值：返回 [0,1] 进度的过渡曲线值。</summary> |
| `void Start()` | 307 | summary>开始播放（读各步起始值快照，并快照原始起始值供循环复位）。</summary> |
| `void Pause()` | 329 | summary>暂停。</summary> |
| `void Resume()` | 332 | summary>恢复。</summary> |
| `void Stop()` | 335 | summary>停止并复位。</summary> |
| `void Update(float dt)` | 345 | summary> |

#### `YamaEngine.UI.TweenState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/Tween.cs:451`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>Tween 播放状态。</summary>

#### `YamaEngine.UI.TweenFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/Tween.cs:456`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Tween 工厂（对应 Godot Node.create_tween()）。持有活动 Tween 集合并统一 Update。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Tween CreateTween()` | 461 | summary>创建并注册一个新 Tween。</summary> |
| `void Update(float dt)` | 469 | summary>每帧推进所有活动 Tween，清理已完成的。</summary> |
| `int ActiveCount` | 481 | summary>活动 Tween 数（未 Done 的）。</summary> |

### 源文件 `YamaEngine/UI/UILayoutReal.cs`

该文件 1157 行；下列 14 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.UICanvasRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>Canvas 渲染模式。</summary>

#### `YamaEngine.UI.UIChildAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>子元素对齐方式。</summary>

#### `YamaEngine.UI.UIGridConstraint`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>网格约束模式。</summary>

#### `YamaEngine.UI.UIFitMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>内容大小适配模式。</summary>

#### `YamaEngine.UI.UIRect`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>UI 矩形（左上角坐标 + 宽高）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Width, Height` | 64 |  |
| `UIRect(float x, float y, float w, float h)` | 66 |  |
| `float Left` | 72 | summary>左边。</summary> |
| `float Right` | 74 | summary>右边。</summary> |
| `float Top` | 76 | summary>上边。</summary> |
| `float Bottom` | 78 | summary>下边。</summary> |
| `Vector2 Center` | 80 | summary>中心点。</summary> |
| `Vector2 Max` | 82 | summary>最大点。</summary> |
| `Vector2 Min` | 84 | summary>最小点。</summary> |
| `bool Overlaps(UIRect other)` | 87 | summary>两个矩形是否重叠。</summary> |
| `bool Contains(Vector2 point)` | 94 | summary>是否包含某个点。</summary> |
| `override string ToString()` | 100 |  |

#### `YamaEngine.UI.RectTransform`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UI 元素变换。类似 Unity 的 RectTransform，包含锚点、Pivot、偏移、旋转、缩放。 / 最终位置计算公式：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 AnchorMin = new(0.5f, 0.5f)` | 123 | summary>锚点最小值（归一化 0-1）。确定元素最小边相对于父元素的位置。</summary> |
| `Vector2 AnchorMax = new(0.5f, 0.5f)` | 126 | summary>锚点最大值（归一化 0-1）。确定元素最大边相对于父元素的位置。</summary> |
| `Vector2 OffsetMin = new(-50f, -25f)` | 130 | summary>最小边偏移（像素）。从锚点最小位置偏移的距离。</summary> |
| `Vector2 OffsetMax = new(50f, 25f)` | 133 | summary>最大边偏移（像素）。从锚点最大位置偏移的距离。</summary> |
| `Vector2 Pivot = new(0.5f, 0.5f)` | 137 | summary>Pivot（归一化 0-1）。旋转和缩放的中心点。</summary> |
| `float LocalRotation` | 141 | summary>局部旋转角度（弧度，绕 Z 轴）。</summary> |
| `Vector2 LocalScale = Vector2.One` | 144 | summary>局部缩放。</summary> |
| `RectTransform? Parent` | 148 | summary>父元素变换。</summary> |
| `readonly List<RectTransform> Children = new()` | 151 | summary>子元素列表。</summary> |
| `string Name = "UIElement"` | 154 | summary>元素的名称（调试用）。</summary> |
| `void SetDirty()` | 161 | summary>标记需要重新计算。</summary> |
| `bool IsDirty` | 164 | summary>是否脏标记。</summary> |
| `Vector2 AnchoredPosition` | 170 | summary> |
| `Vector2 SizeDelta` | 187 | summary>元素大小（从偏移计算）。</summary> |
| `UIRect GetRect()` | 206 | summary> |
| `Vector2 GetWorldCenter()` | 235 | summary> |
| `Vector2 GetPivotWorldPosition()` | 256 | summary>Pivot 的世界坐标。</summary> |
| `Vector2 LocalToWorld(Vector2 localPos)` | 268 | summary> |
| `Vector2 WorldToLocal(Vector2 worldPos)` | 294 | summary> |
| `void AddChild(RectTransform child)` | 317 | summary>添加子元素。</summary> |
| `void RemoveChild(RectTransform child)` | 327 | summary>移除子元素。</summary> |
| `void SetParent(RectTransform? newParent)` | 338 | summary>设置父元素。</summary> |
| `void InvalidateChildren()` | 347 | summary>使所有子元素标记为脏。</summary> |
| `void Reset()` | 357 | summary>重置为默认状态。</summary> |
| `void SetAnchor(Vector2 anchor)` | 370 | summary>设置锚点（min 和 max 相同 → 固定锚点）。</summary> |
| `void SetStretchAnchor()` | 378 | summary>拉伸锚点（四角锚定到父元素边缘）。</summary> |
| `void SetTopLeftAnchor()` | 386 | summary>设置左上角锚点。</summary> |

#### `YamaEngine.UI.UILayoutEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UI 布局引擎。管理 Canvas、锚点系统、布局组、坐标转换。 / 锚点系统核心公式：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UICanvasRenderMode RenderMode = UICanvasRenderMode.ScreenSpaceOverlay` | 415 | summary>Canvas 渲染模式。</summary> |
| `Vector2 CanvasSize = new(1920, 1080)` | 418 | summary>Canvas 尺寸（像素）。</summary> |
| `Vector2 ReferenceResolution = new(1920, 1080)` | 421 | summary>参考分辨率（用于自适应缩放）。</summary> |
| `CanvasScalerMode ScalerMode = CanvasScalerMode.ConstantPixelSize` | 424 | summary>缩放模式。</summary> |
| `float ScaleFactor = 1f` | 427 | summary>缩放因子。</summary> |
| `RectTransform? CanvasRoot` | 430 | summary>Canvas 根 RectTransform。</summary> |
| `readonly List<ILayoutGroup> LayoutGroups = new()` | 433 | summary>布局组列表（注册的自动布局组）。</summary> |
| `readonly List<ContentSizeFitter> ContentSizeFitters = new()` | 436 | summary>内容大小适配器列表。</summary> |
| `DPIScale DpiScale` | 439 | summary>DPI 缩放因子。</summary> |
| `void UpdateLayout()` | 442 | summary>更新整个布局树。</summary> |
| `UIRect GetFinalRect(RectTransform transform)` | 512 | summary> |
| `void RegisterLayoutGroup(ILayoutGroup group)` | 529 | summary>注册布局组。</summary> |
| `void UnregisterLayoutGroup(ILayoutGroup group)` | 532 | summary>注销布局组。</summary> |
| `void RegisterContentSizeFitter(ContentSizeFitter fitter)` | 535 | summary>注册内容大小适配器。</summary> |
| `void UnregisterContentSizeFitter(ContentSizeFitter fitter)` | 538 | summary>注销内容大小适配器。</summary> |

#### `YamaEngine.UI.CanvasScalerMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>Canvas 缩放模式。</summary>

#### `YamaEngine.UI.ILayoutGroup`

- 类别：`public interface`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>布局组接口。</summary>

#### `YamaEngine.UI.VerticalLayoutGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:572`
- 继承/泛型尾缀：`: ILayoutGroup`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 垂直布局组：子元素从上到下排列。 / 布局算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RectTransform Target` | 575 | summary>目标 RectTransform。</summary> |
| `float Spacing = 5f` | 578 | summary>子元素间距（像素）。</summary> |
| `float PaddingTop = 0f` | 581 | summary>上边距。</summary> |
| `float PaddingBottom = 0f` | 584 | summary>下边距。</summary> |
| `float PaddingLeft = 0f` | 587 | summary>左边距。</summary> |
| `float PaddingRight = 0f` | 590 | summary>右边距。</summary> |
| `UIChildAlignment ChildAlignment = UIChildAlignment.TopLeft` | 593 | summary>子元素水平对齐方式。</summary> |
| `bool ControlChildWidth = true` | 596 | summary>是否控制子元素宽度（拉伸填满）。</summary> |
| `bool ControlChildHeight` | 599 | summary>是否控制子元素高度（使用子元素自身大小）。</summary> |
| `float ChildMinHeight = 20f` | 602 | summary>子元素最小高度（受控时）。</summary> |
| `float ChildMinWidth = 100f` | 605 | summary>子元素最小宽度（受控时）。</summary> |
| `void CalculateLayout()` | 615 | summary> |

#### `YamaEngine.UI.HorizontalLayoutGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:725`
- 继承/泛型尾缀：`: ILayoutGroup`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 水平布局组：子元素从左到右排列。 / 布局算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RectTransform Target` | 728 | summary>目标 RectTransform。</summary> |
| `float Spacing = 5f` | 731 | summary>子元素间距。</summary> |
| `float PaddingTop = 0f` | 734 | summary>上/下/左/右边距。</summary> |
| `float PaddingBottom = 0f` | 735 |  |
| `float PaddingLeft = 0f` | 736 |  |
| `float PaddingRight = 0f` | 737 |  |
| `UIChildAlignment ChildAlignment = UIChildAlignment.TopLeft` | 740 | summary>子元素对齐方式。</summary> |
| `bool ControlChildHeight = true` | 743 | summary>是否控制子元素高度。</summary> |
| `bool ControlChildWidth` | 746 | summary>是否控制子元素宽度。</summary> |
| `float ChildMinWidth = 20f` | 748 |  |
| `float ChildMinHeight = 100f` | 749 |  |
| `void CalculateLayout()` | 752 | summary>计算水平布局。</summary> |

#### `YamaEngine.UI.GridLayoutGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:847`
- 继承/泛型尾缀：`: ILayoutGroup`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 网格布局组：子元素按网格排列。 / 布局算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RectTransform Target` | 850 | summary>目标 RectTransform。</summary> |
| `Vector2 CellSize = new(100, 100)` | 853 | summary>单元格大小。</summary> |
| `Vector2 Spacing = new(5, 5)` | 856 | summary>单元格间距。</summary> |
| `UIGridConstraint Constraint = UIGridConstraint.FixedColumnCount` | 859 | summary>约束模式。</summary> |
| `int ConstraintCount = 4` | 862 | summary>约束数量（列数或行数）。</summary> |
| `Vector2 StartOffset = Vector2.Zero` | 865 | summary>起始位置偏移。</summary> |
| `bool RightToLeft` | 868 | summary>是否从右到左排列。</summary> |
| `bool BottomToTop` | 871 | summary>是否从下到上排列。</summary> |
| `UIChildAlignment ChildAlignment = UIChildAlignment.MiddleCenter` | 874 | summary>子元素对齐方式。</summary> |
| `void CalculateLayout()` | 877 | summary>计算网格布局。</summary> |

#### `YamaEngine.UI.ContentSizeFitter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:971`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 内容大小适配器。根据子元素自动调整目标 RectTransform 的大小。 / 算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RectTransform Target` | 974 | summary>目标 RectTransform。</summary> |
| `UIFitMode HorizontalFit = UIFitMode.PreferredSize` | 977 | summary>水平适配模式。</summary> |
| `UIFitMode VerticalFit = UIFitMode.PreferredSize` | 980 | summary>垂直适配模式。</summary> |
| `float MinWidth = 0f` | 983 | summary>最小宽度。</summary> |
| `float MinHeight = 0f` | 986 | summary>最小高度。</summary> |
| `void UpdateSize()` | 989 | summary>更新目标大小。</summary> |

#### `YamaEngine.UI.LayoutUtility`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/UILayoutReal.cs:1044`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>布局计算辅助工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GetMinWidth(RectTransform rect)` | 1047 | summary>获取子元素的最小宽度。</summary> |
| `static float GetMinHeight(RectTransform rect)` | 1054 | summary>获取子元素的最小高度。</summary> |
| `static float GetPreferredSizeWidth(RectTransform rect)` | 1061 | summary>获取子元素的首选宽度。</summary> |
| `static float GetPreferredSizeHeight(RectTransform rect)` | 1068 | summary>获取子元素的首选高度。</summary> |
| `static float GetFlexibleSize(RectTransform rect)` | 1075 | summary>获取子元素的弹性大小（可用于弹性布局）。</summary> |
| `static void ConvertStretchToAnchor(RectTransform rect)` | 1084 | summary>将锚点从四角锚定模式转换为固定锚点模式。</summary> |
| `static void ConvertAnchorToStretch(RectTransform rect)` | 1106 | summary>将固定锚点转换为拉伸模式。</summary> |
| `static int GetLayoutDepth(RectTransform node)` | 1134 | summary>计算布局深度（从根到指定节点的层级）。</summary> |
| `static int GetTotalChildCount(RectTransform node)` | 1147 | summary>计算子节点总数。</summary> |

### 源文件 `YamaEngine/UI/UIRendererReal.cs`

该文件 1692 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.UIVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>UI 顶点（位置/UV/颜色/字体通道）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 31 |  |
| `Vector2 UV` | 32 |  |
| `Vector4 Color` | 33 |  |
| `byte FontChannel; // 0=R, 1=G, 2=B, 3=A（SDF字体通道）` | 34 |  |
| `UIVertex(Vector2 pos, Vector2 uv, Vector4 color, byte fontChannel = 3)` | 36 |  |
| `UIVertex(Vector2 pos, Vector2 uv, Vector4 color)` | 44 |  |

#### `YamaEngine.UI.UISimpleVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>UI 顶点（简化版，使用 System.Numerics.Vector4 作为颜色）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 56 |  |
| `Vector2 UV` | 57 |  |
| `Vector4 Color` | 58 |  |
| `UISimpleVertex(Vector2 pos, Vector2 uv, Vector4 color)` | 60 |  |

#### `YamaEngine.UI.UITextAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>文本对齐方式。</summary>

#### `YamaEngine.UI.UITextWrapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>UI 文本换行模式。</summary>

#### `YamaEngine.UI.DPIScale`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / DPI 缩放器。将逻辑像素转换为物理像素，维护缩放因子与缩放矩阵。 / 公式: physical = logical * (currentDPI / baseDPI)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale` | 85 | summary>缩放因子（1.0 = 96 DPI 基准）。</summary> |
| `const float BaseDPI = 96f` | 88 | summary>基础 DPI（Windows 标准 96）。</summary> |
| `float CurrentDPI` | 91 | summary>当前 DPI。</summary> |
| `DPIScale()` | 93 |  |
| `DPIScale(float scale)` | 94 |  |
| `void SetFromDPI(float dpi)` | 97 | summary>从系统 DPI 设置缩放因子。</summary> |
| `float ToPhysical(float logical)` | 100 | summary>逻辑像素→物理像素。</summary> |
| `float ToLogical(float physical)` | 103 | summary>物理像素→逻辑像素。</summary> |
| `Vector2 ToPhysical(Vector2 logical)` | 106 | summary>逻辑坐标→物理坐标。</summary> |
| `Vector2 ToLogical(Vector2 physical)` | 109 | summary>物理坐标→逻辑坐标。</summary> |
| `Matrix3x2 ScaleMatrix` | 112 | summary>缩放矩阵（3x2，用于着色器投影矩阵）。</summary> |
| `(float x, float y, float w, float h) ScaleRect(float x, float y, float w, float h)` | 115 | summary>缩放矩形。</summary> |

#### `YamaEngine.UI.UIVertexGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UI 顶点生成器。将几何图元转换为三角形网格（顶点列表 + 索引列表）。 / 所有方法使用真实数学公式生成顶点位置和索引。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void GenerateQuad(` | 133 | summary> |
| `static void GenerateQuad(` | 153 | summary>生成矩形（默认 UV 0-1）。</summary> |
| `static void GenerateRoundedRect(` | 170 | summary> |
| `static void GenerateCircle(` | 245 | summary> |
| `static void GenerateEllipse(` | 281 | summary> |
| `static void GenerateArc(` | 317 | summary> |
| `static void GenerateLine(` | 367 | summary> |
| `static void GeneratePath(` | 399 | summary> |
| `static void GeneratePolygon(` | 476 | summary> |

#### `YamaEngine.UI.FontGlyph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:598`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 字形数据。描述单个字符在字体图集中的位置、尺寸和渲染参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `char Character` | 601 | summary>字符编码。</summary> |
| `float U, V, UWidth, VHeight` | 604 | summary>图集中的 UV 矩形（归一化 0-1）。</summary> |
| `float Advance` | 607 | summary>字符水平前进距离（逻辑像素）。</summary> |
| `byte[]? Bitmap` | 610 | summary>字形位图（灰度，8bpp，可选）。</summary> |
| `int BitmapWidth` | 613 | summary>字形像素尺寸（宽×高）。</summary> |
| `int BitmapHeight` | 614 |  |
| `float BearingX` | 617 | summary>水平偏移（bearing）：字形左边界到原点的距离。</summary> |
| `float BearingY` | 620 | summary>垂直偏移（bearing）：基线到字形顶部的距离。</summary> |
| `bool IsValid` | 623 | summary>字形是否有效。</summary> |
| `Vector2 Size` | 626 | summary>获取字形尺寸向量。</summary> |

#### `YamaEngine.UI.FontAtlas`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:632`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 字体图集。将所有字形的位图打包到一张纹理上，使用 Skyline 算法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AtlasWidth = 512` | 635 | summary>图集纹理尺寸（宽×高，像素）。</summary> |
| `int AtlasHeight = 512` | 636 |  |
| `Dictionary<char, FontGlyph> Glyphs = new()` | 639 | summary>字形字典（字符→字形数据）。</summary> |
| `float LineHeight = 16f` | 642 | summary>行高（逻辑像素）。</summary> |
| `float Baseline = 12f` | 645 | summary>基线位置（从顶部到基线的距离）。</summary> |
| `float Spacing = 1f` | 648 | summary>字符间距（额外间距，逻辑像素）。</summary> |
| `float FontSize = 14f` | 651 | summary>字体大小（逻辑像素）。</summary> |
| `Dictionary<(char left, char right), float> KerningTable = new()` | 654 | summary>Kerning 表（字符对→调整量）。</summary> |
| `byte[]? AtlasBitmap` | 657 | summary>图集位图数据（RGBA，可选，用于 CPU 渲染）。</summary> |
| `readonly int X` | 662 |  |
| `readonly int Y` | 663 |  |
| `readonly int Width` | 664 |  |
| `SkylineNode(int x, int y, int w)` | 665 |  |
| `void BuildBuiltinFont(float fontSize)` | 671 | summary>构建 5x7 点阵字体的字形表（ASCII 32-126）。</summary> |
| `FontGlyph GetGlyph(char c)` | 1017 | summary>获取字形（找不到返回默认方块字形）。</summary> |
| `float GetKerning(char left, char right)` | 1026 | summary>获取字符对的 Kerning 调整量。</summary> |

#### `YamaEngine.UI.GlyphRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:1040`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 字形渲染器。将文本字符串渲染为 UI 顶点和索引。 / 支持逐字符布局、换行、对齐、Kerning。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<UIVertex> Vertices` | 1046 | summary>当前生成的顶点列表（引用）。</summary> |
| `List<ushort> Indices` | 1048 | summary>当前生成的索引列表（引用）。</summary> |
| `void RenderGlyph(char ch, FontAtlas font, Vector2 pos, float size, Vector4 color)` | 1055 | summary> |
| `(float width, float height) RenderText(` | 1085 | summary> |
| `void Clear()` | 1283 | summary>清除生成的顶点和索引。</summary> |

#### `YamaEngine.UI.UIBatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:1297`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UI 渲染批处理。将使用相同材质和纹理的 UI 元素合并为一次 DrawCall。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaterialId` | 1300 | summary>材质标识。</summary> |
| `int TextureId` | 1303 | summary>纹理标识。</summary> |
| `string TextureName = ""` | 1306 | summary>纹理名称（调试用）。</summary> |
| `int BlendMode` | 1309 | summary>混合模式。</summary> |
| `List<UIVertex> Vertices = new()` | 1312 | summary>顶点数据。</summary> |
| `List<ushort> Indices = new()` | 1315 | summary>索引数据。</summary> |
| `int VertexCount` | 1318 | summary>顶点数量。</summary> |
| `int IndexCount` | 1321 | summary>索引数量。</summary> |
| `long SortKey` | 1324 | summary>排序键（用于渲染排序）。</summary> |
| `bool IsTransparent` | 1327 | summary>是否透明。</summary> |
| `UIBatch()` | 1329 |  |
| `UIBatch(int materialId, int textureId, string texName, int blend, bool transparent)` | 1331 |  |
| `void Clear()` | 1355 | summary>清空批次。</summary> |

#### `YamaEngine.UI.UIBatchManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:1365`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UI 批处理管理器。收集 UI 绘制命令，按材质/纹理/透明度排序后分批输出。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<UIBatch> Batches` | 1371 | summary>所有批次列表。</summary> |
| `void BeginFrame()` | 1374 | summary>开始新的帧。</summary> |
| `UIBatch GetBatch(int materialId, int textureId, string texName, int blend, bool transparent)` | 1383 | summary> |
| `void EndFrame()` | 1394 | summary>结束帧：排序并输出批次列表。</summary> |
| `int TotalVertexCount()` | 1403 | summary>获取总顶点数。</summary> |
| `int TotalIndexCount()` | 1411 | summary>获取总索引数。</summary> |

#### `YamaEngine.UI.UIClipRect`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:1424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>裁剪矩形（像素坐标）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Width, Height` | 1426 |  |
| `UIClipRect(float x, float y, float w, float h)` | 1428 |  |
| `bool IsValid` | 1434 | summary>裁剪矩形是否有效。</summary> |
| `static UIClipRect Intersect(UIClipRect a, UIClipRect b)` | 1437 | summary>与另一个裁剪矩形取交集。</summary> |
| `bool Contains(float px, float py)` | 1449 | summary>点是否在裁剪矩形内。</summary> |

#### `YamaEngine.UI.UIRendererReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UIRendererReal.cs:1464`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 真实 UI 渲染器。提供即时模式 UI 绘制接口。 / 支持：矩形/圆角矩形/圆形/椭圆/弧/线段/文本/图像绘制，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DPIScale DpiScale` | 1478 |  |
| `float CanvasWidth = 1920f` | 1485 |  |
| `float CanvasHeight = 1080f` | 1486 |  |
| `string DefaultFontName = "Default"` | 1492 |  |
| `IReadOnlyList<UIVertex> Vertices` | 1495 | summary>顶点列表。</summary> |
| `IReadOnlyList<ushort> Indices` | 1498 | summary>索引列表。</summary> |
| `IReadOnlyList<UIBatch> Batches` | 1501 | summary>批处理列表。</summary> |
| `void RegisterFont(string name, FontAtlas font)` | 1504 | summary>注册字体。</summary> |
| `FontAtlas GetFont(string name)` | 1510 | summary>获取字体。</summary> |
| `void BuildDefaultFont(float fontSize = 14f)` | 1516 | summary>构建并注册默认 5x7 点阵字体。</summary> |
| `void BeginDraw()` | 1524 | summary>开始绘制帧。</summary> |
| `void EndDraw()` | 1535 | summary>结束绘制帧，排序并生成分组。</summary> |
| `void PushClipRect(float x, float y, float w, float h)` | 1542 | summary>推入裁剪矩形。</summary> |
| `void PopClipRect()` | 1553 | summary>弹出裁剪矩形。</summary> |
| `UIClipRect GetCurrentClip()` | 1560 | summary>获取当前裁剪矩形。</summary> |
| `void DrawRect(float x, float y, float w, float h, Vector4 color)` | 1565 | summary>绘制矩形。</summary> |
| `void DrawImage(float x, float y, float w, float h, int textureId, string texName)` | 1573 | summary>绘制带纹理的矩形。</summary> |
| `void DrawRoundedRect(float x, float y, float w, float h, float radius, int cornerSegments, Vector4 color)` | 1592 | summary>绘制圆角矩形。</summary> |
| `void DrawCircle(float cx, float cy, float radius, int segments, Vector4 color)` | 1600 | summary>绘制圆形。</summary> |
| `void DrawEllipse(float cx, float cy, float rx, float ry, int segments, Vector4 color)` | 1608 | summary>绘制椭圆。</summary> |
| `void DrawArc(float cx, float cy, float radius, float startAngle, float sweepAngle, int segments, float thickness, Vector4 color)` | 1616 | summary>绘制弧。</summary> |
| `void DrawLine(float x0, float y0, float x1, float y1, float thickness, Vector4 color)` | 1624 | summary>绘制线段。</summary> |
| `void DrawText(string text, string fontName, float x, float y, float size, Vector4 color,` | 1632 | summary>绘制文本（使用指定字体）。</summary> |
| `void DrawText(string text, float x, float y, float size, Vector4 color,` | 1656 | summary>绘制文本（使用默认字体）。</summary> |
| `void DrawPath(List<Vector2> points, float width, Vector4 color)` | 1665 | summary>绘制路径。</summary> |
| `void DrawPolygon(List<Vector2> points, Vector4 color)` | 1676 | summary>绘制填充多边形。</summary> |
| `string GetStats()` | 1687 | summary>获取当前帧统计信息。</summary> |

### 源文件 `YamaEngine/UI/UmgWidgetSystem.cs`

该文件 2033 行；下列 51 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`, `YamaEngine.RHI`

#### `YamaEngine.UI.Color`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>线性 RGBA 颜色 (各分量 0~1)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float R, G, B, A` | 38 |  |
| `Color(float r, float g, float b, float a = 1f)` | 39 |  |
| `static readonly Color White = new(1, 1, 1, 1)` | 41 |  |
| `static readonly Color Black = new(0, 0, 0, 1)` | 42 |  |
| `static readonly Color Transparent = new(0, 0, 0, 0)` | 43 |  |
| `static readonly Color Red = new(0.85f, 0.2f, 0.2f, 1)` | 44 |  |
| `static readonly Color Green = new(0.2f, 0.8f, 0.3f, 1)` | 45 |  |
| `static readonly Color Blue = new(0.2f, 0.45f, 0.95f, 1)` | 46 |  |
| `static readonly Color Gray = new(0.5f, 0.5f, 0.5f, 1)` | 47 |  |
| `static readonly Color LightGray = new(0.8f, 0.8f, 0.8f, 1)` | 48 |  |
| `static readonly Color DarkGray = new(0.2f, 0.2f, 0.22f, 1)` | 49 |  |
| `static Color FromSRGB(byte r, byte g, byte b, byte a = 255)` | 52 | summary>从 sRGB 0~255 整数构造线性颜色。</summary> |
| `Vector4 ToVector4()` | 57 |  |
| `Color WithAlpha(float a)` | 58 |  |
| `static Color Lerp(Color a, Color b, float t)` | 59 |  |

#### `YamaEngine.UI.BrushType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>笔刷类型, 决定控件表面如何绘制。</summary>

#### `YamaEngine.UI.SlateBrush`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Slate 笔刷: 描述控件表面的填充方式。 / 支持纯色、纹理、九宫格、UI 材质与线性渐变。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BrushType Type = BrushType.SolidColor` | 72 |  |
| `Color TintColor = Color.White` | 74 | summary>纯色或TintColor。</summary> |
| `string TextureName = string.Empty` | 76 | summary>纹理资源名 (由资源管理器解析)。</summary> |
| `Vector4 UVRegion = new(0, 0, 1, 1)` | 78 | summary>纹理在图集中的 UV 区域。</summary> |
| `float Margin = 8f` | 80 | summary>九宫格边距 (像素)。</summary> |
| `Color GradientStart = Color.White` | 82 | summary>渐变起止色。</summary> |
| `Color GradientEnd = Color.Gray` | 83 |  |
| `float GradientAngle = 90f` | 85 | summary>渐变方向 (角度, 0=水平, 90=垂直)。</summary> |
| `string MaterialName = string.Empty` | 87 | summary>UI 材质名 (用于描边/发光等特效)。</summary> |
| `Vector2 DrawScale = Vector2.One` | 89 | summary>绘制时附加缩放。</summary> |

#### `YamaEngine.UI.SlateFontInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>字体描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FontName = "Default"` | 99 |  |
| `float Size = 14f` | 101 | summary>字号 (设计 DPI 下, 单位像素)。</summary> |
| `bool Bold` | 102 |  |
| `bool Italic` | 103 |  |
| `float OutlineSize` | 105 | summary>SDF 字体轮廓 (描边) 宽度。</summary> |
| `Color OutlineColor = Color.Black` | 106 |  |
| `float LetterSpacing` | 108 | summary>字间距。</summary> |

#### `YamaEngine.UI.SlateBorderStyle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>边框样式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Color Color = Color.Black` | 114 |  |
| `float Thickness = 1f` | 115 |  |
| `float CornerRadius` | 116 |  |
| `SlateBrush? Brush` | 117 |  |

#### `YamaEngine.UI.SlateStyle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Slate 样式集: 集中管理控件外观参数, 支持主题切换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SlateFontInfo DefaultFont = new()` | 125 |  |
| `Color ForegroundColor = Color.White` | 126 |  |
| `Color BackgroundColor = new(0.15f, 0.16f, 0.19f, 1f)` | 127 |  |
| `Color DisabledColor = new(0.4f, 0.4f, 0.4f, 0.6f)` | 128 |  |
| `Color HoverColor = new(0.3f, 0.31f, 0.36f, 1f)` | 129 |  |
| `Color PressedColor = new(0.2f, 0.22f, 0.27f, 1f)` | 130 |  |
| `Color FocusColor = new(0.26f, 0.59f, 0.98f, 1f)` | 131 |  |
| `SlateBrush ButtonBrush = new()` | 132 |  |
| `SlateBrush PanelBrush = new()` | 133 |  |
| `SlateBrush EditableTextBrush = new()` | 134 |  |
| `SlateBorderStyle Border = new()` | 135 |  |
| `float CornerRadius = 3f` | 136 |  |
| `float Padding = 4f` | 137 |  |
| `static SlateStyle Dark` | 140 | summary>深色主题预设。</summary> |
| `static SlateStyle Light` | 142 | summary>浅色主题预设。</summary> |

#### `YamaEngine.UI.Anchors`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 锚点: 定义控件四条边相对于父容器的位置比例 (0~1)。 / Minimum 对应左/上, Maximum 对应右/下。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Minimum` | 163 |  |
| `Vector2 Maximum` | 164 |  |
| `Anchors(float min, float max)` | 166 |  |
| `Anchors(float minX, float minY, float maxX, float maxY)` | 167 |  |
| `Anchors(Vector2 min, Vector2 max)` | 168 |  |
| `static readonly Anchors TopLeft = new(0, 0, 0, 0)` | 171 | summary>左上角锚定。</summary> |
| `static readonly Anchors StretchAll = new(0, 0, 1, 1)` | 173 | summary>铺满父容器。</summary> |
| `static readonly Anchors CenterHorizontal = new(0.5f, 0.5f, 0.5f, 0.5f)` | 175 | summary>水平居中。</summary> |
| `static readonly Anchors TopStretch = new(new Vector2(0, 0), new Vector2(1, 0))` | 177 | summary>顶部水平拉伸。</summary> |
| `static readonly Anchors BottomStretch = new(new Vector2(0, 1), new Vector2(1, 1))` | 179 | summary>底部水平拉伸。</summary> |

#### `YamaEngine.UI.Margins`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 控件相对父容器的偏移 (像素)。 / Left/Top/Right/Bottom 对应四条边到锚点的距离。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Left, Top, Right, Bottom` | 188 |  |
| `Margins(float uniform)` | 189 |  |
| `Margins(float h, float v)` | 190 |  |
| `Margins(float l, float t, float r, float b)` | 191 |  |
| `static readonly Margins Zero = new(0)` | 192 |  |

#### `YamaEngine.UI.Alignment`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>控件对齐方式 (相对其自身尺寸的锚点)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Horizontal` | 198 |  |
| `float Vertical` | 199 |  |
| `Alignment(float h, float v)` | 200 |  |
| `static readonly Alignment TopLeft = new(0, 0)` | 201 |  |
| `static readonly Alignment Center = new(0.5f, 0.5f)` | 202 |  |
| `static readonly Alignment CenterTop = new(0.5f, 0)` | 203 |  |

#### `YamaEngine.UI.LayoutGeometry`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>控件经布局后的绝对几何 (屏幕空间像素)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 AbsolutePosition` | 213 |  |
| `Vector2 Size` | 214 |  |
| `float Scale` | 215 |  |
| `Vector2 LocalSize` | 216 |  |

#### `YamaEngine.UI.HAlign`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>水平/垂直对齐枚举, 用于盒子布局。</summary>

#### `YamaEngine.UI.VAlign`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.WidgetEventArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>控件事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 MousePosition` | 230 |  |
| `Vector2 MouseDelta` | 231 |  |
| `Vector2 LocalMousePosition` | 232 |  |
| `MouseButton Button` | 233 |  |
| `float WheelDelta` | 234 |  |
| `int KeyCode` | 235 |  |
| `char Char` | 236 |  |
| `float Timestamp` | 237 |  |

#### `YamaEngine.UI.EventRouting`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 控件事件路由方式: 冒泡 (Bubble) 或隧道 (Tunnel)。 / /summary>

#### `YamaEngine.UI.WidgetEventSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:248`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 控件事件系统: 维护各类回调列表, 支持冒泡传递。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Widget? FocusedWidget` | 259 | summary>当前持有键盘焦点的控件。</summary> |
| `bool DispatchMouseDown(Widget root, Vector2 mousePos, MouseButton button)` | 262 | summary>分发鼠标按下事件。</summary> |
| `bool DispatchMouseUp(Widget root, Vector2 mousePos, MouseButton button)` | 286 | summary>分发鼠标抬起事件。</summary> |
| `void DispatchMouseMove(Widget root, Vector2 mousePos)` | 306 | summary>分发鼠标移动事件。</summary> |
| `void DispatchMouseWheel(Widget root, Vector2 mousePos, float delta)` | 341 | summary>分发鼠标滚轮事件。</summary> |
| `bool DispatchKeyDown(int keyCode)` | 349 | summary>分发键盘按键事件。</summary> |
| `bool DispatchCharInput(char c)` | 357 | summary>分发字符输入事件。</summary> |
| `void SetFocus(Widget widget)` | 365 | summary>设置键盘焦点。</summary> |
| `void BeginDrag(Widget widget, Vector2 start)` | 373 | summary>开始拖拽。</summary> |
| `void EndDrag()` | 374 |  |
| `Widget? HitTest(Widget widget, Vector2 point)` | 377 | summary>命中测试: 自顶向下查找鼠标所在的最上层可见控件。</summary> |

#### `YamaEngine.UI.WidgetFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:403`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`

#### `YamaEngine.UI.Widget`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:418`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Widget 基类: 所有 UI 控件的根。 / 维护父子关系、布局参数、可见性与事件虚方法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Widget"` | 421 | summary>控件名 (便于调试与查找)。</summary> |
| `Widget? Parent` | 423 | summary>父控件。</summary> |
| `Anchors Anchors = Anchors.TopLeft` | 425 | summary>锚点。</summary> |
| `Margins Offsets = new(0)` | 427 | summary>偏移边距。</summary> |
| `Alignment Alignment = Alignment.TopLeft` | 429 | summary>对齐。</summary> |
| `Vector2 DesiredSize = new(100, 32)` | 431 | summary>期望尺寸 (设计像素)。</summary> |
| `Vector2 MinSize = new(1, 1)` | 433 | summary>最小/最大尺寸约束。</summary> |
| `Vector2 MaxSize = new(4096, 4096)` | 434 |  |
| `float RenderOpacity = 1f` | 436 | summary>渲染透明度 (0~1)。</summary> |
| `Vector2 RenderTransformTranslation = Vector2.Zero` | 438 | summary>渲染变换 (缩放/旋转/平移)。</summary> |
| `Vector2 RenderTransformScale = Vector2.One` | 439 |  |
| `float RenderTransformAngle` | 440 |  |
| `int ZOrder` | 442 | summary>Z 顺序 (同层内排序)。</summary> |
| `WidgetFlags _flags = WidgetFlags.Visible \| WidgetFlags.Enabled \| WidgetFlags.NeedsLayout` | 444 | summary>标签位。</summary> |
| `string ToolTip = string.Empty` | 446 | summary>工具提示文本。</summary> |
| `object? DataContext` | 448 | summary>数据上下文 (用于数据绑定)。</summary> |
| `LayoutGeometry CachedGeometry` | 451 | summary>布局缓存几何。</summary> |
| `bool IsVisible` | 454 |  |
| `bool IsEnabled` | 459 |  |
| `bool NeedsLayout` | 464 |  |
| `void MarkDirty()` | 471 | summary>标记自身及祖先需要重新布局。</summary> |
| `virtual Vector2 ComputeDesiredSize(Vector2 available)` | 478 | summary>计算期望尺寸 (子类重写)。</summary> |
| `virtual void Arrange(Vector2 slotPosition, Vector2 slotSize, float scale)` | 481 | summary>布局: 根据父容器分配的区域计算自身几何。</summary> |
| `virtual void HandleMouseDown(WidgetEventArgs e)` | 508 |  |
| `virtual void HandleMouseUp(WidgetEventArgs e)` | 509 |  |
| `virtual void HandleClick(WidgetEventArgs e)` | 510 |  |
| `virtual void HandleMouseMove(WidgetEventArgs e)` | 511 |  |
| `virtual void HandleMouseEnter(WidgetEventArgs e)` | 512 |  |
| `virtual void HandleMouseLeave(WidgetEventArgs e)` | 513 |  |
| `virtual void HandleMouseWheel(WidgetEventArgs e)` | 514 |  |
| `virtual void HandleKeyDown(WidgetEventArgs e)` | 515 |  |
| `virtual void HandleCharInput(WidgetEventArgs e)` | 516 |  |
| `virtual void HandleFocusReceived(WidgetEventArgs e)` | 517 |  |
| `virtual void HandleFocusLost(WidgetEventArgs e)` | 518 |  |
| `virtual void HandleDrag(WidgetEventArgs e)` | 519 |  |
| `virtual void Tick(float dt)` | 522 | summary>每帧 Tick (动画/逻辑更新)。</summary> |
| `virtual void Paint(UmgRenderer renderer)` | 525 | summary>渲染 (子类实现具体绘制)。</summary> |
| `virtual Widget? FindChild(string name)` | 528 | summary>在子树中按名称查找控件。</summary> |

#### `YamaEngine.UI.LeafWidget`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:538`
- 继承/泛型尾缀：`: Widget`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 叶子控件基类: 不可含子节点的控件 (如 Text、Image)。 / /summary>

#### `YamaEngine.UI.PanelWidget`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:543`
- 继承/泛型尾缀：`: Widget`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 容器控件基类: 可含子节点, 负责子节点布局与裁剪。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<Widget> Children = new()` | 546 | summary>子控件列表 (绘制顺序即列表顺序)。</summary> |
| `readonly List<WidgetSlot> Slots = new()` | 548 | summary>子控件槽位信息 (布局参数)。</summary> |
| `virtual Widget AddChild(Widget child, WidgetSlot? slot = null)` | 551 | summary>添加子控件。</summary> |
| `virtual bool RemoveChild(Widget child)` | 561 | summary>移除子控件。</summary> |
| `virtual void ClearChildren()` | 573 | summary>清空子控件。</summary> |
| `override Widget? FindChild(string name)` | 581 |  |
| `virtual void ArrangeChildren(float scale)` | 593 | summary>容器布局: 子类重写以定义子节点排列规则。</summary> |
| `override void Tick(float dt)` | 595 |  |
| `override void Paint(UmgRenderer renderer)` | 601 |  |

#### `YamaEngine.UI.WidgetSlot`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:618`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>子控件槽位: 描述子控件在容器中的布局参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HAlign HorizontalAlignment = HAlign.Fill` | 620 |  |
| `VAlign VerticalAlignment = VAlign.Fill` | 621 |  |
| `Margins Padding = new(0)` | 622 |  |
| `int ZOrder` | 623 |  |
| `float SizeRule; // 0=自动, 1=填充` | 624 |  |

#### `YamaEngine.UI.TextWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:632`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>文本控件 (支持 SDF 字体渲染)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text = string.Empty` | 634 |  |
| `SlateFontInfo Font = new()` | 635 |  |
| `Color Color = Color.White` | 636 |  |
| `Color ShadowColor = new(0, 0, 0, 0.5f)` | 637 |  |
| `Vector2 ShadowOffset = new(1, 1)` | 638 |  |
| `bool Wrap` | 639 |  |
| `HAlign TextHAlign = HAlign.Left` | 640 |  |
| `VAlign TextVAlign = VAlign.Top` | 641 |  |
| `bool RichText` | 642 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 644 |  |
| `override void Paint(UmgRenderer renderer)` | 654 |  |

#### `YamaEngine.UI.ImageWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:664`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>图片控件 (支持纯色/纹理/9-Slice)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SlateBrush Brush = new()` | 666 |  |
| `Vector2 ImageSize = new(64, 64)` | 667 |  |
| `bool PreserveAspectRatio` | 668 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 670 |  |
| `override void Paint(UmgRenderer renderer)` | 676 |  |

#### `YamaEngine.UI.SpacerWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:684`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>间隔控件: 仅占位, 不绘制。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpacerWidget()` | 686 |  |
| `SpacerWidget(float w, float h)` | 687 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 688 |  |
| `override void Paint(UmgRenderer renderer)` | 689 |  |

#### `YamaEngine.UI.ProgressBarWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:693`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>进度条控件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Percent = 0f` | 695 |  |
| `Color BarColor = Color.Blue` | 696 |  |
| `Color BackgroundColor = new(0.15f, 0.16f, 0.19f, 1f)` | 697 |  |
| `float BorderThickness = 1f` | 698 |  |
| `Color BorderColor = new(0.25f, 0.26f, 0.3f, 0.6f)` | 699 |  |
| `bool Marquee` | 700 |  |
| `float MarqueeSpeed = 1f` | 701 |  |
| `override void Tick(float dt)` | 704 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 709 |  |
| `override void Paint(UmgRenderer renderer)` | 715 |  |

#### `YamaEngine.UI.CheckBoxWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:734`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>复选框控件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsChecked` | 736 |  |
| `SlateBrush CheckedBrush = new()` | 737 |  |
| `SlateBrush UncheckedBrush = new()` | 738 |  |
| `string Label = string.Empty` | 739 |  |
| `SlateFontInfo LabelFont = new()` | 740 |  |
| `Color LabelColor = Color.White` | 741 |  |
| `Vector2 BoxSize = new(16, 16)` | 742 |  |
| `event Action<bool>? OnCheckChanged` | 743 |  |
| `override void HandleClick(WidgetEventArgs e)` | 745 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 752 |  |
| `override void Paint(UmgRenderer renderer)` | 759 |  |

#### `YamaEngine.UI.SliderWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:775`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>滑块控件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Value = 0.5f` | 777 |  |
| `float MinValue = 0f` | 778 |  |
| `float MaxValue = 1f` | 779 |  |
| `float Step = 0f` | 780 |  |
| `Orientation Orientation = Orientation.Horizontal` | 781 |  |
| `Color BarColor = Color.Blue` | 782 |  |
| `Color TrackColor = new(0.2f, 0.2f, 0.25f, 1f)` | 783 |  |
| `float HandleSize = 12f` | 784 |  |
| `bool IsDragging` | 785 |  |
| `event Action<float>? OnValueChanged` | 786 |  |
| `override void HandleMouseDown(WidgetEventArgs e)` | 788 |  |
| `override void HandleMouseUp(WidgetEventArgs e)` | 794 |  |
| `override void HandleMouseMove(WidgetEventArgs e)` | 795 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 811 |  |
| `override void Paint(UmgRenderer renderer)` | 817 |  |

#### `YamaEngine.UI.Orientation`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:839`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>朝向枚举。</summary>

#### `YamaEngine.UI.InputFieldWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:842`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>输入框控件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StringBuilder Text = new()` | 844 |  |
| `string Placeholder = "Enter text..."` | 845 |  |
| `SlateFontInfo Font = new()` | 846 |  |
| `Color TextColor = Color.White` | 847 |  |
| `Color PlaceholderColor = new(0.5f, 0.5f, 0.55f, 1f)` | 848 |  |
| `Color BackgroundColor = new(0.18f, 0.19f, 0.23f, 1f)` | 849 |  |
| `Color CaretColor = Color.White` | 850 |  |
| `bool IsPassword` | 851 |  |
| `int MaxLength = 256` | 852 |  |
| `float CaretBlinkTime` | 853 |  |
| `event Action<string>? OnTextChanged` | 854 |  |
| `event Action<string>? OnSubmit` | 855 |  |
| `override void HandleClick(WidgetEventArgs e)` | 857 |  |
| `override void HandleCharInput(WidgetEventArgs e)` | 861 |  |
| `override void HandleKeyDown(WidgetEventArgs e)` | 870 |  |
| `override void Tick(float dt)` | 883 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 885 |  |
| `override void Paint(UmgRenderer renderer)` | 891 |  |

#### `YamaEngine.UI.ComboBoxWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:913`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>下拉选择框控件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Options = new()` | 915 |  |
| `int SelectedIndex = -1` | 916 |  |
| `SlateFontInfo Font = new()` | 917 |  |
| `Color TextColor = Color.White` | 918 |  |
| `Color BackgroundColor = new(0.18f, 0.19f, 0.23f, 1f)` | 919 |  |
| `bool IsDropdownOpen` | 920 |  |
| `float ItemHeight = 22f` | 921 |  |
| `event Action<int, string>? OnSelectionChanged` | 922 |  |
| `override void HandleClick(WidgetEventArgs e)` | 924 |  |
| `string? SelectedOption` | 944 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 946 |  |
| `override void Paint(UmgRenderer renderer)` | 952 |  |

#### `YamaEngine.UI.ButtonWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:980`
- 继承/泛型尾缀：`: LeafWidget`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>按钮控件: 含可选文本/图标, 支持按下/悬停态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text = "Button"` | 982 |  |
| `SlateFontInfo Font = new()` | 983 |  |
| `SlateBrush NormalBrush = new()` | 984 |  |
| `SlateBrush HoveredBrush = new()` | 985 |  |
| `SlateBrush PressedBrush = new()` | 986 |  |
| `SlateBrush DisabledBrush = new()` | 987 |  |
| `Color TextColor = Color.White` | 988 |  |
| `Color TextShadowColor = new(0, 0, 0, 0.5f)` | 989 |  |
| `Vector2 TextShadowOffset = new(1, 1)` | 990 |  |
| `Vector2 Padding = new(12, 6)` | 991 |  |
| `bool IsHovered` | 992 |  |
| `bool IsPressed` | 993 |  |
| `event Action? OnClicked` | 994 |  |
| `override void HandleMouseEnter(WidgetEventArgs e)` | 996 |  |
| `override void HandleMouseLeave(WidgetEventArgs e)` | 997 |  |
| `override void HandleMouseDown(WidgetEventArgs e)` | 998 |  |
| `override void HandleMouseUp(WidgetEventArgs e)` | 999 |  |
| `override void HandleClick(WidgetEventArgs e)` | 1000 |  |
| `override Vector2 ComputeDesiredSize(Vector2 available)` | 1006 |  |
| `override void Paint(UmgRenderer renderer)` | 1013 |  |

#### `YamaEngine.UI.CanvasPanelWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1032`
- 继承/泛型尾缀：`: PanelWidget`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>画布面板: 子控件用绝对锚点自由定位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override void ArrangeChildren(float scale)` | 1034 |  |
| `override void Tick(float dt)` | 1041 |  |

#### `YamaEngine.UI.VerticalBoxWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1049`
- 继承/泛型尾缀：`: PanelWidget`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>垂直盒子: 子控件自上而下堆叠。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Spacing = 4f` | 1051 |  |
| `override void ArrangeChildren(float scale)` | 1052 |  |
| `override void Tick(float dt)` | 1063 |  |

#### `YamaEngine.UI.HorizontalBoxWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1071`
- 继承/泛型尾缀：`: PanelWidget`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>水平盒子: 子控件从左到右堆叠。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Spacing = 4f` | 1073 |  |
| `override void ArrangeChildren(float scale)` | 1074 |  |
| `override void Tick(float dt)` | 1085 |  |

#### `YamaEngine.UI.BorderWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1093`
- 继承/泛型尾缀：`: PanelWidget`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>边框控件: 仅含一个子控件, 周围绘制边框与背景。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SlateBrush Background = new()` | 1095 |  |
| `Color BorderColor = new(0.25f, 0.26f, 0.3f, 0.6f)` | 1096 |  |
| `float BorderThickness = 1f` | 1097 |  |
| `Vector2 ContentPadding = new(4, 4)` | 1098 |  |
| `float CornerRadius` | 1099 |  |
| `override void ArrangeChildren(float scale)` | 1101 |  |
| `override void Paint(UmgRenderer renderer)` | 1109 |  |

#### `YamaEngine.UI.ScrollBoxWidget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1119`
- 继承/泛型尾缀：`: PanelWidget`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>滚动盒子: 内容超出可视区时可滚动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ScrollOffset` | 1121 |  |
| `float ContentHeight` | 1122 |  |
| `float ViewHeight` | 1123 |  |
| `Color ScrollBarColor = new(0.4f, 0.4f, 0.45f, 0.8f)` | 1124 |  |
| `float ScrollBarWidth = 10f` | 1125 |  |
| `bool AutoScrollToBottom` | 1126 |  |
| `override void HandleMouseWheel(WidgetEventArgs e)` | 1129 |  |
| `void ScrollToEnd()` | 1135 |  |
| `override void ArrangeChildren(float scale)` | 1140 |  |
| `override void Paint(UmgRenderer renderer)` | 1155 |  |

#### `YamaEngine.UI.BindingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绑定方向。</summary>

#### `YamaEngine.UI.Binding`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 数据绑定: 将控件属性绑定到 DataContext 的属性路径, / 当源变化时刷新控件; TwoWay 模式下控件变化回写源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Widget? Target` | 1187 |  |
| `string? TargetProperty` | 1188 |  |
| `string? SourcePath` | 1189 |  |
| `BindingMode Mode = BindingMode.OneWay` | 1190 |  |
| `object? LastValue` | 1191 |  |
| `void Pull()` | 1194 | summary>从源读取值并写入目标控件属性 (反射)。</summary> |
| `void Push()` | 1208 | summary>从控件读取值回写源 (TwoWay)。</summary> |

#### `YamaEngine.UI.BindingManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>绑定管理器: 集中刷新所有绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Add(Binding b)` | 1265 |  |
| `void Remove(Binding b)` | 1266 |  |
| `void Clear()` | 1267 |  |
| `void Update()` | 1269 | summary>每帧拉取所有 OneWay 绑定。</summary> |
| `int Count` | 1277 |  |

#### `YamaEngine.UI.AnimationTrackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>动画轨道类型。</summary>

#### `YamaEngine.UI.AnimationTrack`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单条动画轨道。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimationTrackType Type` | 1290 |  |
| `float From` | 1291 |  |
| `float To` | 1292 |  |
| `float StartTime` | 1293 |  |
| `float Duration` | 1294 |  |
| `EasingType Easing` | 1295 |  |

#### `YamaEngine.UI.WidgetAnimation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 控件动画: 基于时间轴驱动淡入淡出、滑动、缩放、旋转。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Anim"` | 1303 |  |
| `float Duration = 0.3f` | 1304 |  |
| `bool Loop` | 1305 |  |
| `bool AutoPlay` | 1306 |  |
| `bool IsPlaying` | 1307 |  |
| `float CurrentTime` | 1308 |  |
| `readonly List<AnimationTrack> Tracks = new()` | 1309 |  |
| `WidgetAnimation AddTrack(AnimationTrackType type, float from, float to, float start, float dur, EasingType ease = EasingType.EaseInOut)` | 1311 |  |
| `void Play()` | 1317 |  |
| `void Stop()` | 1318 |  |
| `void Pause()` | 1319 |  |
| `void Update(Widget target, float dt)` | 1322 | summary>推进动画并应用到目标控件。</summary> |

#### `YamaEngine.UI.SDFFontAtlas`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / SDF (Signed Distance Field) 字体图集。 / 使用距离场纹理可在任意缩放下保持文字边缘清晰,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FontName = "Default"` | 1393 |  |
| `string AtlasTextureName = "Font_Atlas"` | 1395 | summary>距离场纹理名 (由资源管理器解析为 RHITexture)。</summary> |
| `int AtlasWidth = 1024` | 1396 |  |
| `int AtlasHeight = 1024` | 1397 |  |
| `float BaseSize = 32f` | 1398 |  |
| `float Spread = 4f` | 1399 |  |
| `readonly Dictionary<char, GlyphInfo> Glyphs = new()` | 1400 |  |
| `void AddGlyph(char c, Vector2 uvMin, Vector2 uvMax, Vector2 offset, Vector2 size, float advance)` | 1403 | summary>注册一个字形的图集信息。</summary> |
| `bool TryGetGlyph(char c, out GlyphInfo info)` | 1408 |  |
| `Vector2 MeasureString(string text, float fontSize)` | 1411 | summary>计算字符串在给定字号下的布局尺寸。</summary> |

#### `YamaEngine.UI.GlyphInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1426`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单个字形信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 UVMin` | 1428 |  |
| `Vector2 UVMax` | 1429 |  |
| `Vector2 Offset` | 1430 |  |
| `Vector2 Size` | 1431 |  |
| `float Advance` | 1432 |  |

#### `YamaEngine.UI.RichTextSegment`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1436`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>富文本片段 (含样式)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 1438 |  |
| `Color Color` | 1439 |  |
| `bool Bold` | 1440 |  |
| `bool Italic` | 1441 |  |
| `float Size` | 1442 |  |
| `string Link` | 1443 |  |

#### `YamaEngine.UI.RichTextParser`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>富文本解析器: 将含标记的字符串解析为片段列表。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<RichTextSegment> Parse(string input, SlateFontInfo defaultFont)` | 1450 | summary>解析形如 "&lt;color=red&gt;红字&lt;/color&gt;普通" 的标记文本。</summary> |

#### `YamaEngine.UI.DrawElementType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1507`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>UI 顶点 (位置 + UV + 颜色)。</summary> / summary>绘制元素类型。</summary>

#### `YamaEngine.UI.DrawElement`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1510`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单个绘制元素 (一个批次)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DrawElementType Type` | 1512 |  |
| `int VertexStart` | 1513 |  |
| `int VertexCount` | 1514 |  |
| `int IndexStart` | 1515 |  |
| `int IndexCount` | 1516 |  |
| `string TextureName` | 1517 |  |
| `string MaterialName` | 1518 |  |
| `float Depth` | 1519 |  |
| `Vector4 ClipRect` | 1520 |  |
| `bool HasClip` | 1521 |  |

#### `YamaEngine.UI.UmgPaintContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1528`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 绘制上下文: 在一棵控件树渲染前, 收集所有 UI 顶点与绘制元素, / 再由 UmgRenderer 合并成 RHI 绘制调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<UIVertex> Vertices = new(4096)` | 1530 |  |
| `readonly List<ushort> Indices = new(8192)` | 1531 |  |
| `readonly List<DrawElement> Elements = new(256)` | 1532 |  |
| `float CurrentOpacity = 1f` | 1533 |  |
| `readonly Stack<Vector4> ClipStack = new()` | 1534 |  |
| `readonly Stack<float> OpacityStack = new()` | 1535 |  |
| `void PushOpacity(float opacity)` | 1537 |  |
| `void PopOpacity()` | 1542 |  |
| `void PushClip(Vector2 pos, Vector2 size)` | 1546 |  |
| `void PopClip()` | 1557 |  |
| `bool HasClip` | 1558 |  |
| `Vector4 CurrentClip` | 1559 |  |

#### `YamaEngine.UI.UmgRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UMG 渲染器: 把控件树输出的顶点/元素上传到 RHI 顶点缓冲, / 按纹理/材质合并绘制调用, 执行实际的 GPU 绘制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DrawCallCount` | 1582 | summary>当前帧绘制调用数 (供性能统计)。</summary> |
| `UmgPaintContext Context` | 1585 | summary>绘制上下文 (供控件写入顶点)。</summary> |
| `void PushOpacity(float o)` | 1587 |  |
| `void PopOpacity()` | 1588 |  |
| `void PushClip(Vector2 pos, Vector2 size)` | 1589 |  |
| `void PopClip()` | 1590 |  |
| `void Initialize(RHIDevice device, RHICommandList cmdList)` | 1593 | summary>绑定 RHI 设备与命令表, 创建 UI 管线。</summary> |
| `void DrawRect(Vector2 pos, Vector2 size, Color color, float borderThickness, Color borderColor)` | 1626 | summary>绘制填充矩形。</summary> |
| `void DrawBrush(Vector2 pos, Vector2 size, SlateBrush brush)` | 1666 | summary>绘制笔刷 (纯色/纹理/9-Slice/渐变/材质)。</summary> |
| `void DrawNineSlice(Vector2 pos, Vector2 size, SlateBrush brush)` | 1714 | summary> |
| `void DrawText(Vector2 pos, Vector2 size, string text, SlateFontInfo font, Color color,` | 1777 | summary>绘制文本 (简化: 每字符一个纹理矩形)。</summary> |
| `void Flush(RHIViewport viewport)` | 1812 | summary>结束一帧: 上传顶点/索引缓冲, 提交绘制调用。</summary> |

#### `YamaEngine.UI.DPIScaler`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1877`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / DPI 缩放管理器: 根据屏幕 DPI 计算缩放因子, / 自动调整字号与控件尺寸, 保证不同分辨率下 UI 一致。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float BaseDPI = 96f` | 1880 | summary>基准 DPI (96 = 100%)。</summary> |
| `static float CurrentDPI = 96f` | 1882 | summary>当前屏幕 DPI。</summary> |
| `static float UIScaleCurve = 1f` | 1884 | summary>缩放曲线 (DPI 比例 -> UI 比例), 可自定义。</summary> |
| `static float ScaleFactor` | 1887 | summary>当前 UI 缩放因子。</summary> |
| `static float Scale(float pixels)` | 1899 | summary>按 DPI 缩放像素值。</summary> |
| `static Vector2 Scale(Vector2 pixels)` | 1900 |  |
| `static float ScaleFontSize(float size)` | 1901 |  |
| `static void SetDPI(float dpi)` | 1904 | summary>设置屏幕 DPI (由窗口系统查询后调用)。</summary> |

#### `YamaEngine.UI.UmgRoot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/UmgWidgetSystem.cs:1915`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / UMG 根系统: 管理一棵 UI 树, 驱动布局、事件、绑定、动画与渲染。 / 是 UI 系统对外的主入口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PanelWidget RootWidget` | 1918 | summary>根控件 (通常是一个铺满屏幕的 CanvasPanel)。</summary> |
| `WidgetEventSystem Events` | 1928 | summary>事件系统。</summary> |
| `BindingManager Bindings` | 1930 | summary>绑定管理器。</summary> |
| `UmgRenderer Renderer` | 1932 | summary>渲染器。</summary> |
| `SlateStyle Style` | 1934 | summary>当前样式。</summary> |
| `Vector2 ViewportSize` | 1936 | summary>视口尺寸。</summary> |
| `UmgRoot()` | 1938 |  |
| `void Initialize(RHIDevice device, int width, int height)` | 1944 |  |
| `void Update(float dt)` | 1949 |  |
| `void OnResize(int width, int height)` | 1951 |  |
| `void Dispose()` | 1956 |  |
| `Widget AddToViewport(Widget widget)` | 1959 | summary>添加顶层控件到根画布。</summary> |
| `bool RemoveFromViewport(Widget widget)` | 1967 | summary>移除顶层控件。</summary> |
| `WidgetAnimation PlayAnimation(WidgetAnimation anim)` | 1970 | summary>注册控件动画。</summary> |
| `void Tick(float dt)` | 1978 | summary>每帧更新: 布局 -> 事件 -> 绑定 -> 动画 -> 渲染收集。</summary> |
| `void Render(RHIViewport viewport)` | 2005 | summary>渲染: 收集绘制元素并提交到 RHI。</summary> |
| `bool HandleMouseDown(Vector2 pos, MouseButton button)` | 2012 |  |
| `bool HandleMouseUp(Vector2 pos, MouseButton button)` | 2013 |  |
| `void HandleMouseMove(Vector2 pos)` | 2014 |  |
| `void HandleMouseWheel(Vector2 pos, float delta)` | 2015 |  |
| `bool HandleKeyDown(int keyCode)` | 2016 |  |
| `bool HandleCharInput(char c)` | 2017 |  |
| `string GetStatsSummary()` | 2020 | summary>统计摘要。</summary> |

### 源文件 `YamaEngine/UI/WidgetAnimation.cs`

该文件 245 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.EasingType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>缓动函数类型。</summary>

#### `YamaEngine.UI.WidgetEasing`

- 类别：`public static class`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>缓动函数工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Evaluate(EasingType type, float t)` | 53 |  |

#### `YamaEngine.UI.WidgetTrackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>动画轨道类型 — Widget 的哪个属性被动画化。</summary>

#### `YamaEngine.UI.WidgetKeyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>单个关键帧（时间-值对）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 110 |  |
| `Vector4 Value;       // Position/Scale 用 XYZ，Opacity 用 X，Color 用 RGBA` | 111 |  |
| `EasingType Easing` | 112 |  |
| `WidgetKeyframe(float time, Vector4 value, EasingType easing = EasingType.Linear)` | 114 |  |

#### `YamaEngine.UI.WidgetAnimationTrack`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>动画轨道：一条属性的时间线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WidgetTrackType TrackType` | 125 |  |
| `List<WidgetKeyframe> Keyframes` | 126 |  |
| `float Duration` | 128 |  |
| `Vector4 Sample(float time)` | 137 |  |
| `void AddKeyframe(float time, Vector4 value, EasingType easing = EasingType.Linear)` | 157 |  |

#### `YamaEngine.UI.WidgetAnimationPlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>动画播放状态。</summary>

#### `YamaEngine.UI.WidgetAnimationPlayer`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetAnimation.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>Widget 动画播放器 — 管理动画的播放/暂停/停止/循环。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WidgetAnimationPlaybackState State` | 188 |  |
| `float CurrentTime` | 189 |  |
| `float Duration` | 190 |  |
| `float NormalizedTime` | 191 |  |
| `void Register(string name, WidgetAnimation anim)` | 193 |  |
| `void Play(string name, bool loop = false)` | 198 |  |
| `void Pause()` | 207 |  |
| `void Resume()` | 208 |  |
| `void Stop()` | 209 |  |
| `void SetPlaybackSpeed(float speed)` | 215 |  |
| `bool Tick(float deltaTime, out IReadOnlyList<AnimationTrack> activeTracks)` | 218 | summary>每帧更新动画时间，返回当前帧所有轨道的采样结果。</summary> |

### 源文件 `YamaEngine/UI/WidgetBase.cs`

该文件 568 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Input`

#### `YamaEngine.UI.ClippingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>控件裁剪模式。</summary>

#### `YamaEngine.UI.SizePolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>尺寸策略。</summary>

#### `YamaEngine.UI.EVisibility`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>可见性状态。</summary>

#### `YamaEngine.UI.PaintContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 绘制上下文: 提供给 OnPaint 方法的绘制环境, / 包含 CanvasRenderer 引用、裁剪区域、透明度、变换矩阵栈。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CanvasRenderer Renderer` | 48 |  |
| `float CurrentOpacity` | 51 |  |
| `Rectangle CurrentClipRect` | 52 |  |
| `PaintContext(CanvasRenderer renderer)` | 54 |  |
| `void PushClip(Rectangle rect)` | 59 |  |
| `void PopClip()` | 76 |  |
| `void PushOpacity(float opacity)` | 81 |  |
| `void PopOpacity()` | 87 |  |
| `bool HasClip` | 92 |  |

#### `YamaEngine.UI.WidgetBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：103
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Widget 基类 — 所有 UI 控件的根抽象类。 / 提供完整的生命周期管理、变换系统、布局系统、事件系统和渲染管线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 107 |  |
| `object? Tag` | 108 |  |
| `string TooltipText` | 109 |  |
| `bool IsConstructed` | 112 |  |
| `bool IsInitialized` | 113 |  |
| `bool IsPlaying` | 114 |  |
| `bool IsDestroyed` | 115 |  |
| `Vector2 Position` | 118 |  |
| `Vector2 Size` | 119 |  |
| `float Rotation` | 120 |  |
| `Vector2 Scale` | 121 |  |
| `Vector2 Pivot` | 122 |  |
| `int ZOrder` | 123 |  |
| `float Width` | 127 | summary>宽度（映射到 Size.X）。</summary> |
| `float Height` | 133 | summary>高度（映射到 Size.Y）。</summary> |
| `float GlobalX` | 139 | summary>屏幕绝对 X（布局矩形原点 X）。</summary> |
| `float GlobalY` | 141 | summary>屏幕绝对 Y（布局矩形原点 Y）。</summary> |
| `bool ContainsPoint(float x, float y)` | 144 | summary>命中测试：判断屏幕坐标是否落在控件内。</summary> |
| `Vector2 AnchorMin` | 147 |  |
| `Vector2 AnchorMax` | 148 |  |
| `float OffsetLeft` | 151 |  |
| `float OffsetTop` | 152 |  |
| `float OffsetRight` | 153 |  |
| `float OffsetBottom` | 154 |  |
| `Alignment Alignment` | 157 | summary>对齐方式（0=起始，0.5=居中，1=末端）。</summary> |
| `EVisibility Visibility` | 160 |  |
| `bool IsEnabled` | 161 |  |
| `float Opacity` | 162 |  |
| `Color TintColor` | 163 |  |
| `ClippingMode Clipping` | 164 |  |
| `bool SizeToContent` | 165 |  |
| `Vector2 MinSize` | 166 |  |
| `Vector2 MaxSize` | 167 |  |
| `Margins Margin` | 168 |  |
| `Margins Padding` | 169 |  |
| `Rectangle CachedRect` | 172 |  |
| `Matrix4x4 LocalTransform` | 173 |  |
| `Matrix4x4 AbsoluteTransform` | 174 |  |
| `bool LayoutDirty` | 175 |  |
| `WidgetBase? Parent` | 178 |  |
| `IReadOnlyList<WidgetBase> Children` | 180 |  |
| `event Action<WidgetBase, Vector2, MouseButton>? MouseDown` | 183 |  |
| `event Action<WidgetBase, Vector2, MouseButton>? MouseUp` | 184 |  |
| `event Action<WidgetBase, Vector2, MouseButton>? Click` | 185 |  |
| `event Action<WidgetBase>? MouseEnter` | 186 |  |
| `event Action<WidgetBase>? MouseLeave` | 187 |  |
| `event Action<WidgetBase, Vector2>? MouseMove` | 188 |  |
| `event Action<WidgetBase, Vector2>? DragStart` | 189 |  |
| `event Action<WidgetBase, Vector2>? DragMove` | 190 |  |
| `event Action<WidgetBase, Vector2>? DragEnd` | 191 |  |
| `event Action<WidgetBase, InputKey>? KeyDown` | 192 |  |
| `event Action<WidgetBase, InputKey>? KeyUp` | 193 |  |
| `event Action<WidgetBase, char>? TextInput` | 194 |  |
| `event Action<WidgetBase>? FocusGained` | 195 |  |
| `event Action<WidgetBase>? FocusLost` | 196 |  |
| `event Action<WidgetBase, float>? Scroll` | 197 |  |
| `event Action<WidgetBase>? Hover` | 198 |  |
| `event Action<WidgetBase>? Unhover` | 199 |  |
| `WidgetBase()` | 202 |  |
| `virtual void OnConstruct()` | 207 | summary>构造时调用。用于初始化内部数据。</summary> |
| `virtual void OnInitialize()` | 210 | summary>初始化时调用。用于创建子 Widget。</summary> |
| `virtual void OnBeginPlay()` | 213 | summary>游戏开始时调用。</summary> |
| `virtual void OnEndPlay()` | 216 | summary>游戏结束时调用。</summary> |
| `virtual void OnDestroy()` | 219 | summary>销毁时调用。清理资源。</summary> |
| `void Construct()` | 221 |  |
| `void Initialize()` | 228 |  |
| `void BeginPlay()` | 238 |  |
| `void EndPlay()` | 248 |  |
| `void Destroy()` | 257 |  |
| `virtual void AddChild(WidgetBase child)` | 268 |  |
| `virtual bool RemoveChild(WidgetBase child)` | 280 |  |
| `void ClearChildren()` | 290 |  |
| `void RemoveFromParent()` | 302 |  |
| `WidgetBase? FindChild(string name)` | 307 |  |
| `List<WidgetBase> GetAllChildren()` | 318 |  |
| `int GetChildIndex(WidgetBase child)` | 334 |  |
| `void SetChildIndex(WidgetBase child, int index)` | 336 |  |
| `virtual Vector2 ComputeDesiredSize(Vector2 availableSize)` | 347 |  |
| `virtual void Arrange(Rectangle finalRect)` | 352 |  |
| `void MarkLayoutDirty()` | 377 |  |
| `Vector2 LocalToAbsolute(Vector2 localPoint)` | 384 | summary>将本地坐标转换为绝对（屏幕）坐标。</summary> |
| `Vector2 AbsoluteToLocal(Vector2 absolutePoint)` | 390 | summary>将绝对（屏幕）坐标转换为本地坐标。</summary> |
| `virtual void ArrangeChildren()` | 397 | summary>子类重写以定义子控件排列规则。</summary> |
| `virtual Rectangle GetScreenRect()` | 400 | summary>计算此控件的屏幕空间矩形（用于命中测试）。</summary> |
| `virtual void OnMouseDown(Vector2 localPos, MouseButton button)` | 412 |  |
| `virtual void OnMouseUp(Vector2 localPos, MouseButton button)` | 416 |  |
| `virtual void OnClick(Vector2 localPos, MouseButton button)` | 420 |  |
| `virtual void OnMouseEnter()` | 424 |  |
| `virtual void OnMouseLeave()` | 429 |  |
| `virtual void OnMouseMove(Vector2 localPos)` | 434 |  |
| `virtual void OnDragStart(Vector2 localPos)` | 438 |  |
| `virtual void OnDragMove(Vector2 localPos)` | 442 |  |
| `virtual void OnDragEnd(Vector2 localPos)` | 446 |  |
| `virtual void OnKeyDown(InputKey key)` | 450 |  |
| `virtual void OnKeyUp(InputKey key)` | 454 |  |
| `virtual void OnTextInput(char c)` | 458 |  |
| `virtual void OnFocusGained()` | 462 |  |
| `virtual void OnFocusLost()` | 466 |  |
| `virtual void OnScroll(float delta)` | 470 |  |
| `virtual void OnPaint(PaintContext context, Rectangle rect)` | 481 | summary> |
| `virtual void Tick(float deltaTime)` | 484 | summary>每帧更新逻辑（动画、状态等）。</summary> |
| `virtual bool IsHitTestVisible` | 487 | summary>是否命中此控件（用于命中测试）。</summary> |
| `virtual float GetDrawOrder()` | 500 | summary>获取此控件的绘制顺序值（全局 ZOrder）。</summary> |

#### `YamaEngine.UI.Rectangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:518`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>二维矩形（浮点精度）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Width, Height` | 520 |  |
| `float Right` | 521 |  |
| `float Bottom` | 522 |  |
| `Vector2 Position` | 523 |  |
| `Vector2 Size` | 524 |  |
| `Rectangle(float x, float y, float w, float h)` | 526 |  |
| `Rectangle(Vector2 pos, Vector2 size)` | 531 |  |
| `static readonly Rectangle Empty = new Rectangle(0, 0, 0, 0)` | 536 |  |
| `bool Contains(Vector2 point)` | 538 |  |
| `bool Overlaps(Rectangle other)` | 541 |  |
| `Rectangle Intersect(Rectangle other)` | 544 |  |
| `Rectangle Offset(float dx, float dy)` | 553 |  |
| `Rectangle Inflate(float dx, float dy)` | 554 |  |
| `override string ToString()` | 556 |  |

#### `YamaEngine.UI.MouseButton`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetBase.cs:560`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>鼠标按钮枚举。</summary>

### 源文件 `YamaEngine/UI/WidgetControls.cs`

该文件 1429 行；下列 16 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`, `YamaEngine.Input`

#### `YamaEngine.UI.TextBlock`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:18`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 文本控件 — 显示格式化文本。 / 相当于 UE TextBlock / Unity Text。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 20 |  |
| `string FontName` | 21 |  |
| `float FontSize` | 22 |  |
| `bool Bold` | 23 |  |
| `bool Italic` | 24 |  |
| `Color Color` | 25 |  |
| `Color ShadowColor` | 26 |  |
| `Vector2 ShadowOffset` | 27 |  |
| `Color OutlineColor` | 28 |  |
| `float OutlineSize` | 29 |  |
| `HAlign HorizontalAlignment` | 30 |  |
| `VAlign VerticalAlignment` | 31 |  |
| `bool AutoWrap` | 32 |  |
| `bool RichText` | 33 |  |
| `float LineSpacing` | 34 |  |
| `float LetterSpacing` | 35 |  |
| `bool TruncateWithEllipsis` | 38 | summary>文本截断模式（省略号）。</summary> |
| `TextBlock()` | 40 |  |
| `TextBlock(string text) : this()` | 46 |  |
| `TextBlock SetText(string text)` | 52 | summary>设置文本（链式调用）。</summary> |
| `TextBlock SetFontSize(float size)` | 53 |  |
| `TextBlock SetColor(Color color)` | 54 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 56 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 75 |  |

#### `YamaEngine.UI.ImageStretch`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>图片拉伸模式。</summary>

#### `YamaEngine.UI.Image`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:129`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 图片控件 — 显示纹理或纯色。 / 相当于 UE Image / Unity Image。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TextureName` | 132 | summary>纹理资源名（由资源管理器解析）。</summary> |
| `object MaterialInterface` | 134 | summary>材质接口。</summary> |
| `ImageStretch Stretch` | 135 |  |
| `new Color TintColor` | 136 |  |
| `Vector4 UVRegion` | 137 |  |
| `float CornerRadius` | 140 |  |
| `float NineSliceMargin` | 143 |  |
| `Image()` | 145 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 150 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 156 |  |

#### `YamaEngine.UI.ClickMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>按钮点击触发方式。</summary>

#### `YamaEngine.UI.Button`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:203`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 按钮控件 — 支持多状态样式和点击事件。 / 相当于 UE Button / Unity Button。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Color NormalColor` | 206 |  |
| `Color HoveredColor` | 207 |  |
| `Color PressedColor` | 208 |  |
| `Color DisabledColor` | 209 |  |
| `string NormalTexture` | 211 |  |
| `string HoveredTexture` | 212 |  |
| `string PressedTexture` | 213 |  |
| `string DisabledTexture` | 214 |  |
| `Color TextColor` | 216 |  |
| `Color TextShadowColor` | 217 |  |
| `Vector2 TextShadowOffset` | 218 |  |
| `ClickMethod ClickMethod` | 220 |  |
| `float CornerRadius` | 221 |  |
| `ButtonState CurrentState` | 224 |  |
| `bool IsHovered` | 225 |  |
| `bool IsPressed` | 226 |  |
| `event Action<Button> OnClicked` | 229 |  |
| `event Action<Button> OnPressed` | 230 |  |
| `event Action<Button> OnReleased` | 231 |  |
| `event Action<Button> OnHovered` | 232 |  |
| `event Action<Button> OnUnhovered` | 233 |  |
| `string Text` | 236 |  |
| `float FontSize` | 237 |  |
| `string FontName` | 238 |  |
| `string ImageTexture` | 241 |  |
| `Vector2 ImageSize` | 242 |  |
| `float ImageTextSpacing` | 243 |  |
| `Button()` | 245 |  |
| `Button(string text) : this()` | 250 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 255 |  |
| `override void OnMouseEnter()` | 263 |  |
| `override void OnMouseLeave()` | 271 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 280 |  |
| `override void OnMouseUp(Vector2 localPos, MouseButton button)` | 292 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 304 |  |

#### `YamaEngine.UI.TextBlockButton`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:389`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 文本按钮 — Button + TextBlock 的组合便捷类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly TextBlock Label` | 391 |  |
| `Color NormalTextColor` | 392 |  |
| `Color HoveredTextColor` | 393 |  |
| `Color PressedTextColor` | 394 |  |
| `bool IsHovered` | 396 |  |
| `bool IsPressed` | 397 |  |
| `event Action<TextBlockButton> OnClicked` | 399 |  |
| `string Text` | 401 |  |
| `TextBlockButton()` | 407 |  |
| `override void OnMouseEnter()` | 419 |  |
| `override void OnMouseLeave()` | 426 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 434 |  |
| `override void OnMouseUp(Vector2 localPos, MouseButton button)` | 442 |  |
| `override void ArrangeChildren()` | 451 |  |

#### `YamaEngine.UI.ImageButton`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:465`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 图片按钮 — Button + Image 的组合便捷类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Image Icon` | 467 |  |
| `string NormalTexture` | 469 |  |
| `string HoveredTexture` | 470 |  |
| `string PressedTexture` | 471 |  |
| `Color NormalTint` | 473 |  |
| `Color HoveredTint` | 474 |  |
| `Color PressedTint` | 475 |  |
| `bool IsHovered` | 477 |  |
| `bool IsPressed` | 478 |  |
| `event Action<ImageButton> OnClicked` | 480 |  |
| `ImageButton()` | 482 |  |
| `override void OnMouseEnter()` | 489 |  |
| `override void OnMouseLeave()` | 497 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 506 |  |
| `override void OnMouseUp(Vector2 localPos, MouseButton button)` | 515 |  |
| `override void ArrangeChildren()` | 525 |  |

#### `YamaEngine.UI.TextCommitType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>文本提交类型。</summary>

#### `YamaEngine.UI.EditableTextBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:549`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 可编辑文本框 — 支持光标、选中、剪贴板和密码输入。 / 相当于 UE EditableTextBox / Unity InputField。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 553 |  |
| `string PlaceholderText` | 567 |  |
| `int MaxLength` | 568 |  |
| `bool IsPassword` | 569 |  |
| `bool IsMultiline` | 570 |  |
| `string FontName` | 573 |  |
| `float FontSize` | 574 |  |
| `Color TextColor` | 575 |  |
| `Color PlaceholderColor` | 576 |  |
| `Color BackgroundColor` | 577 |  |
| `Color CaretColor` | 578 |  |
| `Color SelectionColor` | 579 |  |
| `int CursorIndex` | 583 |  |
| `bool HasSelection` | 585 |  |
| `string SelectedText` | 586 |  |
| `float CaretBlinkRate` | 598 |  |
| `event Action<string> OnTextChanged` | 601 |  |
| `event Action<string, TextCommitType> OnTextCommitted` | 602 |  |
| `EditableTextBox()` | 608 |  |
| `EditableTextBox(string text) : this()` | 613 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 618 |  |
| `override void OnFocusGained()` | 625 |  |
| `override void OnFocusLost()` | 632 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 639 |  |
| `override void OnKeyDown(InputKey key)` | 651 |  |
| `override void OnTextInput(char c)` | 718 |  |
| `string CutSelectedText()` | 752 | summary>剪切选中的文本。</summary> |
| `void InsertText(string text)` | 760 | summary>在光标处插入文本。</summary> |
| `override void Tick(float deltaTime)` | 770 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 781 |  |

#### `YamaEngine.UI.Slider`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:845`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 滑块控件 — 拖拽选择数值。 / 相当于 UE Slider / Unity Slider。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinValue` | 847 |  |
| `float MaxValue` | 848 |  |
| `float Value` | 849 |  |
| `float StepSize` | 850 |  |
| `bool IsVertical` | 853 | summary>方向。</summary> |
| `Color FillColor` | 856 |  |
| `Color TrackColor` | 857 |  |
| `Color ThumbColor` | 858 |  |
| `float ThumbSize` | 860 |  |
| `float TrackThickness` | 861 |  |
| `event Action<float> OnValueChanged` | 865 |  |
| `Slider()` | 867 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 872 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 879 |  |
| `override void OnMouseMove(Vector2 localPos)` | 887 |  |
| `override void OnMouseUp(Vector2 localPos, MouseButton button)` | 894 |  |
| `override void OnScroll(float delta)` | 900 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 926 |  |

#### `YamaEngine.UI.ProgressBar`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:969`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 进度条控件 — 显示百分比进度。 / 相当于 UE ProgressBar / Unity Slider(disable)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Percent` | 971 |  |
| `float Min` | 972 |  |
| `float Max` | 973 |  |
| `Color FillColor` | 975 |  |
| `Color BackgroundColor` | 976 |  |
| `Color BorderColor` | 977 |  |
| `float BorderThickness` | 979 |  |
| `float CornerRadius` | 980 |  |
| `int FillDirection` | 983 | summary>填充方向（0=左到右, 1=右到左, 2=下到上, 3=上到下）。</summary> |
| `bool ShowPercentText` | 986 | summary>在进度条上叠加百分比文字。</summary> |
| `float AnimSpeed` | 989 | summary>动画过渡速度（每秒变化比例）。</summary> |
| `ProgressBar()` | 992 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 998 |  |
| `override void Tick(float deltaTime)` | 1003 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 1019 |  |

#### `YamaEngine.UI.CheckBoxState`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:1074`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>复选框状态。</summary>

#### `YamaEngine.UI.CheckBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:1085`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 复选框控件 — 支持三态。 / 相当于 UE CheckBox / Unity Toggle。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CheckBoxState State` | 1087 |  |
| `bool IsChecked` | 1088 |  |
| `bool IsThreeState` | 1093 |  |
| `string Text` | 1095 |  |
| `float FontSize` | 1096 |  |
| `Color CheckedColor` | 1098 |  |
| `Color UncheckedColor` | 1099 |  |
| `Color IndeterminateColor` | 1100 |  |
| `Color CheckMarkColor` | 1101 |  |
| `Color TextColor` | 1102 |  |
| `float BoxSize` | 1104 |  |
| `event Action<CheckBoxState> OnCheckStateChanged` | 1106 |  |
| `CheckBox()` | 1108 |  |
| `override void OnClick(Vector2 localPos, MouseButton button)` | 1113 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 1135 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 1141 |  |

#### `YamaEngine.UI.ComboBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:1197`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 下拉选择框 — 选项列表选择。 / 相当于 UE ComboBox / Unity Dropdown。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Options` | 1199 |  |
| `int SelectedIndex` | 1200 |  |
| `string SelectedItem` | 1201 |  |
| `Color BackgroundColor` | 1203 |  |
| `Color DropdownBackgroundColor` | 1204 |  |
| `Color TextColor` | 1205 |  |
| `Color HoveredItemColor` | 1206 |  |
| `Color SelectedItemColor` | 1207 |  |
| `float FontSize` | 1209 |  |
| `float ItemHeight` | 1210 |  |
| `float DropdownMaxHeight` | 1211 |  |
| `bool IsOpen` | 1213 |  |
| `event Action<int, string> OnSelectionChanged` | 1217 |  |
| `ComboBox()` | 1219 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 1224 |  |
| `override void OnMouseMove(Vector2 localPos)` | 1248 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 1259 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 1264 |  |

#### `YamaEngine.UI.Border`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:1326`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 边框控件 — 带背景和边框的容器。 / 相当于 UE Border / Unity Panel + Image。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Color BackgroundColor` | 1328 |  |
| `string BackgroundTexture` | 1329 |  |
| `float CornerRadius` | 1330 |  |
| `float BorderThickness` | 1331 |  |
| `Color BorderColor` | 1332 |  |
| `Border()` | 1334 |  |
| `override void ArrangeChildren()` | 1339 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 1355 |  |

#### `YamaEngine.UI.UserWidget`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/UI/WidgetControls.cs:1390`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 用户自定义 Widget — 类似 UE UserWidget。 / 提供蓝图/代码自定义的基类，支持 Construct/Destruct 虚方法和绑定变量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new virtual void Construct()` | 1393 | summary>构造时调用，类似于 UE 的 Construct。</summary> |
| `virtual void Destruct()` | 1396 | summary>销毁时调用，类似于 UE 的 Destruct。</summary> |
| `Dictionary<string, object> BoundProperties` | 1399 | summary>绑定变量字典。</summary> |
| `void SetBoundProperty<T>(string name, T value)` | 1402 | summary>设置绑定属性的值并触发更新。</summary> |
| `T GetBoundProperty<T>(string name, T defaultValue = default)` | 1409 | summary>获取绑定属性的值。</summary> |
| `virtual void OnPropertyChanged(string name, object value)` | 1415 | summary>属性变化时回调，子类重写以响应。</summary> |
| `override void OnInitialize()` | 1417 |  |
| `override void OnDestroy()` | 1423 |  |

### 源文件 `YamaEngine/UI/WidgetPanels.cs`

该文件 927 行；下列 16 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.UI.CanvasPanel`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:16`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 画布面板 — 绝对定位子 Widget，无自动布局。 / 相当于 UE Canvas / Unity Canvas。

#### `YamaEngine.UI.SpaceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpaceMode Mode` | 20 |  |
| `CanvasPanel()` | 22 |  |
| `override void ArrangeChildren()` | 27 |  |
| `override void Tick(float deltaTime)` | 58 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 65 |  |

#### `YamaEngine.UI.HorizontalBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:105`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 水平盒子 — 子元素水平排列。 / 相当于 UE HorizontalBox / Unity Horizontal Layout Group。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Spacing` | 107 |  |

#### `YamaEngine.UI.ChildAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new ChildAlignment Alignment` | 110 |  |

#### `YamaEngine.UI.DistributionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistributionMode Distribution` | 113 |  |
| `HorizontalBox()` | 115 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 121 |  |
| `override void ArrangeChildren()` | 141 |  |
| `override void Tick(float deltaTime)` | 188 |  |

#### `YamaEngine.UI.VerticalBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:204`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 垂直盒子 — 子元素垂直排列。 / 相当于 UE VerticalBox / Unity Vertical Layout Group。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Spacing` | 206 |  |

#### `YamaEngine.UI.ChildAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `new ChildAlignment Alignment` | 209 |  |
| `VerticalBox()` | 211 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 217 |  |
| `override void ArrangeChildren()` | 237 |  |
| `override void Tick(float deltaTime)` | 262 |  |

#### `YamaEngine.UI.Overlay`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:278`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 叠层面板 — 所有子元素叠放在相同 ZOrder 层，拉伸至父容器尺寸。 / 相当于 UE Overlay / Unity Overlay。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Overlay()` | 280 |  |
| `override void ArrangeChildren()` | 285 |  |
| `override void Tick(float deltaTime)` | 322 |  |

#### `YamaEngine.UI.GridPanel`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:338`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 网格面板 — 按行列排列子元素。 / 相当于 UE GridPanel / Unity Grid Layout Group。

#### `YamaEngine.UI.RowDefinition`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>行定义：固定像素 / 比例 / Auto。</summary>

#### `YamaEngine.UI.UnitType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnitType Unit` | 344 |  |
| `float Value; // 像素值或比例权重` | 345 |  |
| `RowDefinition(UnitType unit, float value = 0)` | 347 |  |
| `static RowDefinition Fixed(float pixels)` | 353 |  |
| `static RowDefinition Star(float weight = 1f)` | 354 |  |
| `static RowDefinition Auto()` | 355 |  |

#### `YamaEngine.UI.ColumnDefinition`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary>列定义。</summary>

#### `YamaEngine.UI.UnitType`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:361`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnitType Unit` | 362 |  |
| `float Value` | 363 |  |
| `ColumnDefinition(UnitType unit, float value = 0)` | 365 |  |
| `static ColumnDefinition Fixed(float pixels)` | 371 |  |
| `static ColumnDefinition Star(float weight = 1f)` | 372 |  |
| `static ColumnDefinition Auto()` | 373 |  |
| `List<RowDefinition> Rows` | 376 |  |
| `List<ColumnDefinition> Columns` | 377 |  |
| `float RowSpacing` | 378 |  |
| `float ColumnSpacing` | 379 |  |
| `GridPanel()` | 384 |  |
| `void AddChild(WidgetBase child, int row, int col)` | 390 | summary>添加子 Widget 并指定行列位置。</summary> |
| `(int row, int col) GetChildPosition(WidgetBase child)` | 397 | summary>获取子 Widget 的行列位置。</summary> |
| `override void ArrangeChildren()` | 402 |  |
| `override void Tick(float deltaTime)` | 524 |  |

#### `YamaEngine.UI.ScrollBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:540`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 滚动盒子 — 内容超出可视区时可滚动。 / 相当于 UE ScrollBox / Unity ScrollRect。

#### `YamaEngine.UI.ScrollDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.UI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScrollDirection Direction` | 544 |  |
| `float ScrollPosition` | 545 |  |
| `float ScrollOffsetX` | 546 |  |
| `float ScrollOffsetY` | 547 |  |
| `float ContentWidth` | 550 |  |
| `float ContentHeight` | 551 |  |
| `bool ShowScrollbar` | 554 |  |
| `float ScrollbarWidth` | 555 |  |
| `Color ScrollbarColor` | 556 |  |
| `Color ScrollbarTrackColor` | 557 |  |
| `bool BounceEffect` | 560 |  |
| `float BounceStiffness` | 561 |  |
| `bool Inertia` | 564 |  |
| `float InertiaDeceleration` | 565 |  |
| `bool AutoScrollToBottom` | 570 |  |
| `ScrollBox()` | 576 |  |
| `void ScrollToTop()` | 583 | summary>滚动到顶部。</summary> |
| `void ScrollToBottom()` | 589 | summary>滚动到底部。</summary> |
| `void ScrollToLeft()` | 595 | summary>滚动到左侧。</summary> |
| `void ScrollToRight()` | 601 | summary>滚动到右侧。</summary> |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 609 |  |
| `override void ArrangeChildren()` | 624 |  |
| `override void OnScroll(float delta)` | 688 |  |
| `override void OnMouseDown(Vector2 localPos, MouseButton button)` | 703 |  |
| `override void OnMouseMove(Vector2 localPos)` | 721 |  |
| `override void OnMouseUp(Vector2 localPos, MouseButton button)` | 746 |  |
| `override void Tick(float deltaTime)` | 762 |  |
| `override void OnPaint(PaintContext context, Rectangle rect)` | 815 |  |

#### `YamaEngine.UI.SizeBox`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetPanels.cs:865`
- 继承/泛型尾缀：`: WidgetBase`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 尺寸盒子 — 限制子 Widget 的最大/最小宽高。 / 相当于 UE SizeBox / Unity Aspect Ratio Fitter。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float? OverrideWidth` | 867 |  |
| `float? OverrideHeight` | 868 |  |
| `float? MaxDesiredWidth` | 869 |  |
| `float? MaxDesiredHeight` | 870 |  |
| `float? MinDesiredWidth` | 871 |  |
| `float? MinDesiredHeight` | 872 |  |
| `SizeBox()` | 874 |  |
| `override Vector2 ComputeDesiredSize(Vector2 availableSize)` | 879 |  |
| `override void ArrangeChildren()` | 897 |  |
| `override void Tick(float deltaTime)` | 920 |  |

### 源文件 `YamaEngine/UI/WidgetSystem.cs`

该文件 682 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Input`

#### `YamaEngine.UI.HitTestResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/UI/WidgetSystem.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / 命中测试结果：包含命中的 Widget、本地坐标和距离。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WidgetBase Widget` | 18 | summary>命中的 Widget（最上层可交互的）。</summary> |
| `Vector2 LocalPosition` | 20 | summary>在 Widget 局部空间中的坐标。</summary> |
| `float Distance` | 22 | summary>命中点到 Widget 中心的距离（用于排序优先）。</summary> |
| `bool IsValid` | 24 |  |
| `static readonly HitTestResult Invalid = default` | 26 |  |
| `HitTestResult(WidgetBase widget, Vector2 localPos, float distance = 0)` | 28 |  |

#### `YamaEngine.UI.WidgetTree`

- 类别：`public class`
- 声明位置：`YamaEngine/UI/WidgetSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Widget 树 — 管理根 Widget 列表，维护绘制顺序和布局更新标记。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WidgetBase> Roots` | 47 |  |
| `bool IsLayoutDirty` | 50 | summary>布局是否需要重新计算。</summary> |
| `void AddRoot(WidgetBase widget)` | 53 | summary>添加根 Widget。</summary> |
| `bool RemoveRoot(WidgetBase widget)` | 65 | summary>移除根 Widget。</summary> |
| `void Clear()` | 76 | summary>清空所有根 Widget。</summary> |
| `void MarkLayoutDirty()` | 85 | summary>标记布局为脏。</summary> |
| `List<WidgetBase> GetSortedRoots()` | 91 | summary>按 ZOrder 排序后的所有根 Widget。</summary> |
| `int GetTotalWidgetCount()` | 99 | summary>获取树中所有 Widget 的总数。</summary> |
| `WidgetBase FindWidgetByName(string name)` | 116 | summary>在树中按名称查找 Widget。</summary> |
| `List<T> FindWidgetsByType<T>() where T : WidgetBase` | 127 | summary>在树中按类型查找所有 Widget。</summary> |
| `void UpdateLayout()` | 143 | summary>执行布局更新（递归）。</summary> |

#### `YamaEngine.UI.WidgetSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/UI/WidgetSystem.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.UI`
- 源码注释摘要：summary> / Widget 系统 — UI 系统的顶层入口。 / 管理多个 Canvas、焦点、命中测试、输入事件分发和全局 Update/Render。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static WidgetSystem Instance` | 170 |  |
| `WidgetTree Tree` | 174 |  |
| `CanvasRenderer Renderer` | 175 |  |
| `WidgetBase FocusedWidget` | 179 | summary>当前拥有键盘焦点的 Widget。</summary> |
| `WidgetBase HoveredWidget` | 182 | summary>当前鼠标悬停的 Widget。</summary> |
| `float ViewportWidth` | 196 |  |
| `float ViewportHeight` | 197 |  |
| `Vector2 ViewportSize` | 198 |  |
| `event Action<WidgetBase, MouseButton> OnAnyClick` | 202 | summary>全局输入事件（可用于 UI 音效/分析）。</summary> |
| `event Action<WidgetBase> OnFocusChanged` | 203 |  |
| `WidgetSystem(CanvasRenderer renderer)` | 206 |  |
| `void Initialize(float viewportWidth, float viewportHeight)` | 214 | summary>初始化 Widget 系统。</summary> |
| `CanvasPanel CreateCanvas(string name = "Canvas")` | 226 | summary>创建并添加一个新的 CanvasPanel 作为根 Canvas。</summary> |
| `void RemoveCanvas(CanvasPanel canvas)` | 235 | summary>移除一个 Canvas。</summary> |
| `List<CanvasPanel> GetCanvases()` | 241 | summary>获取所有 Canvas。</summary> |
| `WidgetBase AddToViewport(WidgetBase widget)` | 255 | summary>添加 Widget 到视口（添加到第一个 Canvas 或创建默认 Canvas）。</summary> |
| `bool RemoveFromViewport(WidgetBase widget)` | 269 | summary>从视口移除 Widget。</summary> |
| `void SetFocus(WidgetBase widget)` | 282 | summary>设置键盘焦点到指定 Widget。</summary> |
| `void ClearFocus()` | 293 | summary>清除键盘焦点。</summary> |
| `void FocusNextWidget()` | 304 | summary>Tab 导航到下一个可聚焦 Widget。</summary> |
| `void FocusPreviousWidget()` | 315 | summary>Tab 导航到上一个可聚焦 Widget。</summary> |
| `HitTestResult HitTest(Vector2 screenPosition, WidgetBase root = null)` | 350 | summary> |
| `Vector2 ScreenToWidgetLocal(WidgetBase widget, Vector2 screenPos)` | 394 | summary>将屏幕坐标转换为指定 Widget 的本地坐标。</summary> |
| `Vector2 WidgetLocalToScreen(WidgetBase widget, Vector2 localPos)` | 400 | summary>将 Widget 本地坐标转换为屏幕坐标。</summary> |
| `void DispatchMouseDown(MouseButton button, Vector2 screenPosition)` | 408 | summary>分发鼠标按下事件。</summary> |
| `void DispatchMouseUp(MouseButton button, Vector2 screenPosition)` | 427 | summary>分发鼠标抬起事件。</summary> |
| `void DispatchMouseMove(Vector2 screenPosition)` | 456 | summary>分发鼠标移动事件。</summary> |
| `void DispatchMouseWheel(Vector2 screenPosition, float delta)` | 501 | summary>分发鼠标滚轮事件。</summary> |
| `void DispatchKeyDown(InputKey key)` | 513 | summary>分发键盘按下事件。</summary> |
| `void DispatchKeyUp(InputKey key)` | 527 | summary>分发键盘抬起事件。</summary> |
| `void DispatchTextInput(char c)` | 533 | summary>分发字符输入事件。</summary> |
| `void DispatchTouchDown(int touchId, Vector2 position)` | 539 | summary>分发触摸事件（转换为鼠标事件）。</summary> |
| `void DispatchTouchUp(int touchId, Vector2 position)` | 544 |  |
| `void DispatchTouchMove(int touchId, Vector2 position)` | 549 |  |
| `void SetMousePosition(Vector2 position)` | 555 | summary>设置鼠标位置（由外部输入系统调用）。</summary> |
| `void Update(float deltaTime)` | 566 | summary> |
| `void Render()` | 589 | summary> |
| `void SetViewportSize(float width, float height)` | 657 | summary>设置视口尺寸（窗口大小变化时调用）。</summary> |
| `string GetStats()` | 676 | summary>获取系统统计信息。</summary> |

