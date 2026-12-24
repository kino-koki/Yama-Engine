# API 参考 · Cel2D

> 源码目录 `Cel2D` 下 14 个 C# 文件、63 个类型声明、456 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 63 |
| 公开/受保护成员 | 456 |
| 带 XML/行注释的类型 | 57 |
| 源码行数（含注释与空行） | 3876 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Cel2D` — 63 个类型

## 类型与成员

### 源文件 `YamaEngine/Cel2D/Cel9Slice.cs`

该文件 166 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.Cel9SliceBorder`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/Cel9Slice.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>九宫格边框宽度（像素，图集内）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Left` | 22 |  |
| `readonly float Top` | 23 |  |
| `readonly float Right` | 24 |  |
| `readonly float Bottom` | 25 |  |
| `Cel9SliceBorder(float left, float top, float right, float bottom)` | 27 |  |
| `Cel9SliceBorder(float uniform)` | 35 |  |
| `readonly bool IsZero` | 38 |  |

#### `YamaEngine.Cel2D.CelQuad2D`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/Cel9Slice.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>九宫格输出的一块（位置矩形 + UV 矩形）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector2 Position` | 45 | summary>目标位置矩形（世界像素，左上原点）。</summary> |
| `readonly Vector2 Size` | 46 |  |
| `readonly Vector4 SourceRect` | 49 | summary>UV 矩形（x=u0,y=v0,z=u1,w=v1）。</summary> |
| `CelQuad2D(Vector2 position, Vector2 size, Vector4 sourceRect)` | 51 |  |
| `readonly Vector2 Center` | 59 | summary>中心坐标（世界像素）。</summary> |

#### `YamaEngine.Cel2D.Cel9SliceBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cel2D/Cel9Slice.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 九宫格构建器：把图集区域按边框拆成 9 块，映射到目标矩形。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<CelQuad2D> Build(CelAtlasRegion region, float destX, float destY,` | 77 | summary> |
| `static CelSpriteData ToSprite(string texturePath, in CelQuad2D quad, CelToonMaterial? material = null)` | 142 | summary>便捷：把 quad 转成 CelSpriteData（默认材质，用于 CelShading2DSystem 渲染）。</summary> |
| `static List<CelSpriteData> BuildSprites(CelAtlasRegion region,` | 156 | summary>便捷：一次构建并转成精灵列表。</summary> |

### 源文件 `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs`

该文件 154 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelAnimState2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelAnimationStateMachine2D.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 动画状态机状态：持有动画片段与可选循环。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 12 |  |
| `CelAnimationClip Clip` | 13 |  |
| `bool Loop` | 14 |  |
| `float Speed` | 15 |  |
| `CelAnimState2D()` | 17 |  |
| `CelAnimState2D(string name, CelAnimationClip clip, bool loop = true)` | 19 |  |

#### `YamaEngine.Cel2D.CelAnimTransition2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelAnimationStateMachine2D.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 动画状态转换：由条件决定是否切换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FromState` | 32 |  |
| `string ToState` | 33 |  |
| `Func<CelAnimationStateMachine2D, bool>? Condition` | 36 | summary>条件（返回 true 则触发转换）。</summary> |
| `bool RestartOnEnter` | 39 | summary>转换后是否从新状态开头播放。</summary> |
| `string? TriggerKey` | 42 | summary>触发该转换（无条件，供外部调用）。</summary> |

#### `YamaEngine.Cel2D.CelAnimationStateMachine2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelAnimationStateMachine2D.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 动画状态机：驱动 <see cref="CelAnimationPlayer"/> 在多个片段间切换。 / 用于赛璐璐二次元角色（待机/行走/攻击/受击…）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelAnimationPlayer Player` | 55 |  |
| `string CurrentState` | 58 | summary>当前状态名。</summary> |
| `int CurrentStateIndex` | 61 | summary>当前状态索引（用于外部判断）。</summary> |
| `bool IsInitialized` | 64 | summary>是否已初始化（进入首个状态）。</summary> |
| `CelSpriteData? BoundSprite` | 67 | summary>绑定精灵（播放器驱动其 SourceRect）。</summary> |
| `void AddState(CelAnimState2D state)` | 69 |  |
| `void AddTransition(CelAnimTransition2D transition)` | 71 |  |
| `void BindSprite(CelSpriteData sprite)` | 74 | summary>绑定精灵：状态机播放时更新其 SourceRect。</summary> |
| `bool Enter(string stateName)` | 82 | summary>进入指定状态。</summary> |
| `void Update(float deltaTime)` | 95 | summary>推进状态机（评估转换 + 动画）。</summary> |
| `bool Fire(string triggerKey)` | 122 | summary>触发带 TriggerKey 的转换。</summary> |
| `bool IsIn(string stateName)` | 136 | summary>检查是否处于某状态。</summary> |
| `bool IsFinished` | 139 | summary>当前状态是否已播放完毕（非循环片段结束时）。</summary> |

### 源文件 `YamaEngine/Cel2D/CelCameraFollow2D.cs`

该文件 213 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Cel2D.CelCameraFollow2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelCameraFollow2D.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 相机跟随控制器：平滑跟随目标、死区、边界钳制、缩放与震动。 / 纯数据层：输出偏移给 <see cref="Cel2DCamera"/> 使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Target` | 13 | summary>跟随目标世界位置。</summary> |
| `Vector2 Position` | 16 | summary>当前相机中心（世界坐标）。字段：类内直接写回成员。</summary> |
| `Vector2 ViewportSize` | 19 | summary>视口尺寸（像素）。</summary> |
| `float Zoom` | 22 | summary>缩放（1 = 1:1 像素）。</summary> |
| `float Smoothing` | 25 | summary>跟随平滑（0..1，越大跟随越快；0 = 瞬移）。</summary> |
| `float DeadZoneX` | 28 | summary>死区半宽（像素）。目标在死区内不移动相机。</summary> |
| `float DeadZoneY` | 31 | summary>死区半高（像素）。</summary> |
| `bool UseDeadZone` | 34 | summary>是否启用死区。</summary> |
| `bool ClampToBounds` | 37 | summary>是否启用边界钳制。</summary> |
| `Rectangle2D WorldBounds` | 40 | summary>世界边界（左 / 上 / 右 / 下）。仅在 ClampToBounds 时有效。</summary> |
| `bool SnapOnStart` | 43 | summary>是否在初始化时瞬移到目标。</summary> |
| `float ShakeStrength` | 46 | summary>当前震动强度（像素）。</summary> |
| `float ShakeRemaining` | 49 | summary>震动剩余时间（秒）。</summary> |
| `float ShakeDuration` | 52 | summary>震动持续时间（秒）。</summary> |
| `CelCameraFollow2D()` | 57 |  |
| `CelCameraFollow2D(Vector2 viewportSize, Vector2 startPosition)` | 59 |  |
| `void Initialize(Vector2 worldBoundsMin, Vector2 worldBoundsMax)` | 68 | summary>初始化并（可选）瞬移到目标。</summary> |
| `void Update(float deltaTime)` | 80 | summary>每帧推进相机逻辑。</summary> |
| `void ClampPosition()` | 129 | summary>将相机钳制在世界边界内。</summary> |
| `void Shake(float strength, float duration)` | 150 | summary>触发一次相机震动。</summary> |
| `void SnapToTarget()` | 176 | summary>重置相机到目标（瞬移）。</summary> |

#### `YamaEngine.Cel2D.Rectangle2D`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelCameraFollow2D.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 矩形（X / Y 为左上角，W / H 为宽高）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float X` | 188 |  |
| `readonly float Y` | 189 |  |
| `readonly float Width` | 190 |  |
| `readonly float Height` | 191 |  |
| `Rectangle2D(float x, float y, float width, float height)` | 193 |  |
| `Rectangle2D(Vector2 position, Vector2 size)` | 201 |  |
| `Vector2 Position` | 209 |  |
| `Vector2 Size` | 210 |  |
| `Vector2 Center` | 211 |  |

### 源文件 `YamaEngine/Cel2D/CelGame2D.cs`

该文件 224 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelScene2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelGame2D.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 游戏场景：持有相机、灯光、层、物理、精灵与动画，并负责更新。 / 纯逻辑层：Update 推进动画 / 粒子 / 物理 / 相机跟随；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 14 |  |
| `Vector4 BackgroundColor` | 17 | summary>场景背景色。</summary> |
| `CelRenderLayers2D Layers` | 20 | summary>分层渲染（背景→前景）。</summary> |
| `Cel2DCamera Camera = new()` | 23 | summary>相机（世界→屏幕投影）。字段而非属性：结构体成员需可写回。</summary> |
| `CelLightRig2D LightRig` | 26 | summary>灯光组。</summary> |
| `CelPhysicsWorld2D Physics` | 29 | summary>物理世界（可选，默认有）。</summary> |
| `CelCameraFollow2D? CameraFollow` | 32 | summary>相机跟随控制器（可选）。</summary> |
| `CelSpriteSorter2D Sorter` | 35 | summary>精灵排序器。</summary> |
| `List<CelSpriteData> Sprites` | 38 | summary>顶层精灵（未分层时使用）。</summary> |
| `List<CelAnimationPlayer> Animators` | 41 | summary>动画播放器。</summary> |
| `CelParticleSystem2D Particles` | 44 | summary>粒子系统（默认有）。</summary> |
| `string ParticleTexturePath` | 47 | summary>粒子纹理路径（空则不绘制粒子）。</summary> |
| `CelToonMaterial? ParticleMaterial` | 50 | summary>粒子材质（默认关闭描边的赛璐璐量化材质）。</summary> |
| `float Time` | 53 | summary>当前时间（秒）。</summary> |
| `bool Paused` | 56 | summary>是否暂停更新。</summary> |
| `CelScene2D()` | 58 |  |
| `CelScene2D(string name)` | 60 |  |
| `CelSpriteData AddSprite(string texture, Vector2 position, Vector2 size, string? layer = null, float z = 0.0f)` | 65 | summary> |
| `CelSpriteData AddAnimatedSprite(CelAnimationClip clip, Vector2 position, string texturePath = "", Vector2? size = null, string? layer = null, float z = 0.0f)` | 85 | summary> |
| `void Update(float deltaTime)` | 106 | summary>更新场景逻辑。</summary> |
| `CelRenderFrame2D BuildFrame()` | 132 | summary> |

#### `YamaEngine.Cel2D.CelRenderFrame2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelGame2D.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 一帧渲染快照（相机 + 批次 + 粒子 + 灯光），由渲染层消费。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Cel2DCamera Camera` | 168 |  |
| `Vector4 BackgroundColor` | 169 |  |
| `CelLightRig2D? LightRig` | 170 |  |
| `float Time` | 171 |  |
| `float Zoom` | 172 |  |
| `Vector2 Viewport` | 173 |  |
| `Matrix4x4 Projection` | 174 |  |
| `List<CelSpriteBatch2D> Batches` | 176 |  |
| `List<CelSpriteData> ParticleSprites` | 177 |  |

#### `YamaEngine.Cel2D.CelGame2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelGame2D.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 游戏管理器：持有当前场景，驱动更新循环，提供场景切换与创建辅助。 / 纯逻辑层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelScene2D CurrentScene` | 186 |  |
| `string GameName` | 187 |  |
| `float MaxDeltaTime` | 190 | summary>每帧最大 deltaTime（防止卡顿跳帧，秒）。</summary> |
| `event Action<CelScene2D>? OnSceneChanged` | 192 |  |
| `void SetScene(CelScene2D scene)` | 194 |  |
| `void Update(float deltaTime)` | 200 |  |
| `CelRenderFrame2D BuildFrame()` | 206 |  |
| `static CelScene2D CreateDefaultScene(int width = 1280, int height = 720)` | 209 | summary>默认相机（视口尺寸）。</summary> |

### 源文件 `YamaEngine/Cel2D/CelLight2D.cs`

该文件 227 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelLightType2D`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cel2D/CelLight2D.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 赛璐璐灯光类型。 / /summary>

#### `YamaEngine.Cel2D.CelLight2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelLight2D.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 赛璐璐灯光。影响受光体的量化明暗与边缘光。 / 纯数据层：只携带参数，由 <see cref="CelShading2DSystem"/> 采样后参与着色。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelLightType2D Type` | 29 | summary>灯光类型。</summary> |
| `Vector3 Color` | 32 | summary>灯光颜色（RGB）。</summary> |
| `float Intensity` | 35 | summary>灯光强度（0 表示关闭）。</summary> |
| `Vector2 Direction` | 41 | summary> |
| `Vector2 Position` | 44 | summary>点光 / 区域光世界坐标。</summary> |
| `float Radius` | 47 | summary>点光衰减半径（像素）。超过该半径不再受光。</summary> |
| `float Falloff` | 52 | summary> |
| `Vector2 AreaSize` | 55 | summary>区域光尺寸（宽 / 高，像素）。仅 <see cref="CelLightType2D.Area"/>。</summary> |
| `float AreaRotation` | 58 | summary>区域光旋转角（弧度）。仅 Area 类型。</summary> |
| `bool AffectsShading` | 61 | summary>该灯光是否影响受光体量化（否则仅影响边缘光/高光）。</summary> |
| `bool AffectsRim` | 64 | summary>该灯光是否参与边缘光（Rim）计算。</summary> |
| `bool Enabled` | 67 | summary>是否启用。</summary> |
| `float Evaluate(Vector2 worldPoint, Vector2? normal = null)` | 75 | summary> |
| `CelLight2D Clone()` | 131 | summary>深拷贝。</summary> |

#### `YamaEngine.Cel2D.CelLightRig2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelLight2D.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 灯光集合管理器：持有灯光列表，并提供聚合求值。 / 纯数据层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<CelLight2D> Lights` | 159 |  |
| `void Add(CelLight2D light)` | 161 |  |
| `void Remove(CelLight2D light)` | 163 |  |
| `void Clear()` | 165 |  |
| `float EvaluateShading(Vector2 worldPoint, Vector2? normal = null)` | 170 | summary> |
| `float EvaluateRim(Vector2 worldPoint)` | 184 | summary> |
| `Vector3 EvaluateColor(Vector2 worldPoint, Vector3 baseColor)` | 198 | summary> |

### 源文件 `YamaEngine/Cel2D/CelParticleSystem2D.cs`

该文件 252 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelParticle2D`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cel2D/CelParticleSystem2D.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>单个 2D 粒子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 24 |  |
| `Vector2 Velocity` | 25 |  |
| `float Life;          // 已存活时间` | 26 |  |
| `float MaxLife` | 27 |  |
| `float Size;          // 当前尺寸` | 28 |  |
| `float StartSize` | 29 |  |
| `float EndSize` | 30 |  |
| `float Rotation` | 31 |  |
| `float RotationSpeed` | 32 |  |
| `Vector4 Color;       // 当前颜色` | 33 |  |
| `Vector4 StartColor` | 34 |  |
| `Vector4 EndColor` | 35 |  |
| `Vector2 Gravity` | 36 |  |
| `float Drag` | 37 |  |
| `bool Active` | 38 |  |

#### `YamaEngine.Cel2D.CelEmitShape2D`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cel2D/CelParticleSystem2D.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>发射形状。</summary>

#### `YamaEngine.Cel2D.CelParticleEmitter2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelParticleSystem2D.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>粒子发射器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float EmissionRate = 60f` | 48 | summary>每秒发射数。</summary> |
| `float Lifetime = 1.5f` | 49 |  |
| `float StartSpeed = 60f` | 50 |  |
| `float EndSpeed = 0f` | 51 |  |
| `float StartSize = 8f` | 52 |  |
| `float EndSize = 2f` | 53 |  |
| `Vector4 StartColor = Vector4.One` | 54 |  |
| `Vector4 EndColor = new(1f, 1f, 1f, 0f)` | 55 |  |
| `float? Direction` | 57 | summary>发射方向（角度，弧度）；null 表示全向。</summary> |
| `float Spread = 0f` | 59 | summary>扩散角（弧度）。</summary> |
| `Vector2 Gravity` | 60 |  |
| `float Drag = 0f` | 61 |  |
| `float RotationSpeed = 0f` | 62 |  |
| `CelEmitShape2D Shape = CelEmitShape2D.Point` | 63 |  |
| `Vector2 ShapeRadius = new(0f, 0f);   // Circle=半径, Box=半宽高, Line=半长` | 64 |  |
| `bool Loop = true` | 65 |  |

#### `YamaEngine.Cel2D.CelParticleSystem2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelParticleSystem2D.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 赛璐璐粒子系统：发射 + 更新 + 转为渲染精灵。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxParticles` | 82 | summary>粒子数量上限（防止池爆炸）。</summary> |
| `int QuantizeBands` | 85 | summary>全局色阶量化（0 = 禁用，>0 叠加到粒子材质）。</summary> |
| `IReadOnlyList<CelParticle2D> Particles` | 87 |  |
| `int ActiveCount` | 88 |  |
| `void Emit(in CelParticleEmitter2D emitter, float deltaTime)` | 99 | summary>持续发射（按速率）。</summary> |
| `void EmitBurst(in CelParticleEmitter2D emitter, int count)` | 122 | summary>一次爆发 N 个。</summary> |
| `void Update(float deltaTime)` | 161 | summary>推进所有粒子。</summary> |
| `List<CelSpriteData> ToSpriteData(string texturePath, CelToonMaterial? baseMaterial = null)` | 192 | summary>转为精灵渲染列表（供 CelShading2DSystem.Draw）。</summary> |
| `void Clear()` | 221 |  |

### 源文件 `YamaEngine/Cel2D/CelPhysics2D.cs`

该文件 1138 行；下列 11 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelShapeType2D`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 碰撞形状类型。</summary>

#### `YamaEngine.Cel2D.CelShape2D`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 形状基类（纯数据）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract CelShapeType2D ShapeType` | 23 |  |
| `virtual Vector2 LocalCenter` | 26 | summary>形状局部质心（用于绕质心旋转）。</summary> |
| `abstract Rectangle2D LocalBounds` | 29 | summary>形状包围盒（局部坐标）。</summary> |
| `abstract float ComputeMass(float density)` | 32 | summary>质量（密度 1 时的质量）。</summary> |
| `abstract float ComputeInertia(float mass)` | 35 | summary>绕质心的转动惯量。</summary> |
| `virtual bool IsConvex` | 38 | summary>形状是否凸。</summary> |
| `virtual IReadOnlyList<Vector2> GetVertices()` | 41 | summary>计算局部坐标系下的顶点（仅凸多边形类）。</summary> |

#### `YamaEngine.Cel2D.CelCircleShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:45`
- 继承/泛型尾缀：`: CelShape2D`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>圆形。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 47 |  |
| `override CelShapeType2D ShapeType` | 49 |  |
| `override Rectangle2D LocalBounds` | 51 |  |
| `override float ComputeMass(float density)` | 54 |  |
| `override float ComputeInertia(float mass)` | 57 |  |

#### `YamaEngine.Cel2D.CelBoxShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:62`
- 继承/泛型尾缀：`: CelShape2D`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>轴对齐盒（局部空间，质心在中心）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HalfWidth` | 64 |  |
| `float HalfHeight` | 65 |  |
| `override CelShapeType2D ShapeType` | 67 |  |
| `override Rectangle2D LocalBounds` | 69 |  |
| `override float ComputeMass(float density)` | 72 |  |
| `override float ComputeInertia(float mass)` | 75 |  |
| `override IReadOnlyList<Vector2> GetVertices()` | 78 |  |

#### `YamaEngine.Cel2D.CelCapsuleShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:88`
- 继承/泛型尾缀：`: CelShape2D`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>胶囊体（竖直方向，由半径 + 半长定义）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 90 |  |
| `float HalfHeight` | 91 |  |
| `override CelShapeType2D ShapeType` | 93 |  |
| `override Rectangle2D LocalBounds` | 95 |  |
| `override float ComputeMass(float density)` | 98 |  |
| `override float ComputeInertia(float mass)` | 106 |  |
| `(Vector2 A, Vector2 B) Segment(float halfHeightOverride = float.NaN)` | 114 | summary>胶囊体中轴端点（局部坐标）。</summary> |

#### `YamaEngine.Cel2D.CelPolygonShape2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:123`
- 继承/泛型尾缀：`: CelShape2D`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>凸多边形（局部坐标顶点，顺时针）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<Vector2> Vertices` | 127 |  |
| `void SetVertices(IEnumerable<Vector2> vertices)` | 129 |  |
| `override CelShapeType2D ShapeType` | 136 |  |
| `override bool IsConvex` | 138 |  |
| `override IReadOnlyList<Vector2> GetVertices()` | 140 |  |
| `override Rectangle2D LocalBounds` | 142 |  |
| `override float ComputeMass(float density)` | 159 |  |
| `override float ComputeInertia(float mass)` | 172 |  |

#### `YamaEngine.Cel2D.CelBody2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 刚体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 196 |  |
| `CelShape2D Shape` | 197 |  |
| `Vector2 Position` | 199 |  |
| `float Rotation` | 200 |  |
| `Vector2 LinearVelocity` | 201 |  |
| `float AngularVelocity` | 202 |  |
| `float Mass` | 204 |  |
| `float InverseMass` | 205 |  |
| `float Inertia` | 206 |  |
| `float InverseInertia` | 207 |  |
| `float Density` | 209 |  |
| `float Friction` | 210 |  |
| `float Restitution` | 211 |  |
| `bool IsStatic` | 214 | summary>静态体（不可移动）。</summary> |
| `bool IsSensor` | 217 | summary>是否为传感器（只触发回调，不产生物理响应）。</summary> |
| `float LinearDamping` | 220 | summary>线性阻尼（每秒衰减比例）。</summary> |
| `float AngularDamping` | 221 |  |
| `Vector2 Force` | 223 |  |
| `float Torque` | 224 |  |
| `object? Tag` | 226 |  |
| `CelBody2D(CelShape2D shape, Vector2 position, float density = 1.0f)` | 228 |  |
| `void RecomputeMass()` | 236 |  |
| `void ApplyForce(Vector2 force)` | 254 |  |
| `void ApplyForceAtPoint(Vector2 force, Vector2 worldPoint)` | 255 |  |
| `void ApplyImpulse(Vector2 impulse, Vector2 contactPoint)` | 262 |  |
| `void ApplyAngularImpulse(float impulse)` | 271 |  |
| `void SetStatic(bool isStatic)` | 278 |  |
| `Rectangle2D ComputeWorldBounds()` | 290 | summary>世界空间 AABB。</summary> |
| `IReadOnlyList<Vector2> ComputeWorldVertices()` | 304 | summary>世界空间顶点（凸多边形）。</summary> |

#### `YamaEngine.Cel2D.CelContact2D`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>碰撞接触点信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector2 Point` | 330 |  |
| `readonly float Separation` | 331 |  |
| `CelContact2D(Vector2 point, float separation)` | 333 |  |

#### `YamaEngine.Cel2D.CelManifold2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>碰撞流形（法线从 A 指向 B）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelBody2D A` | 343 |  |
| `CelBody2D B` | 344 |  |
| `Vector2 Normal` | 345 |  |
| `float Depth` | 346 |  |
| `CelContact2D[] Contacts` | 347 |  |
| `bool IsColliding` | 348 |  |

#### `YamaEngine.Cel2D.CelCollision2D`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:352`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 碰撞检测器（纯几何）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool CircleCircle(Vector2 ca, float ra, Vector2 cb, float rb, out Vector2 normal, out float depth, out Vector2 point)` | 355 |  |
| `static bool CircleBox(CelBody2D circle, CelBody2D box, out Vector2 normal, out float depth, out Vector2 point)` | 374 |  |
| `static bool BoxBox(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | 423 |  |
| `static bool PolygonPolygon(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | 443 |  |
| `static bool CapsuleCapsule(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | 459 |  |
| `static bool CapsuleBox(CelBody2D cap, CelBody2D box, out Vector2 normal, out float depth, out Vector2 point)` | 488 |  |
| `static bool Test(CelBody2D a, CelBody2D b, out CelManifold2D manifold)` | 531 |  |

#### `YamaEngine.Cel2D.CelPhysicsWorld2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelPhysics2D.cs:834`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 物理世界：积分 + 宽相位 + 窄相位 + 冲量求解。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Gravity` | 839 |  |
| `int SubSteps` | 842 | summary>每帧子步数（稳定性）。</summary> |
| `float PositionCorrection` | 845 | summary>位置校正系数（Baumgarte，0..1）。</summary> |
| `float Slop` | 848 | summary>允许穿透深度（像素，用于位置校正阈值）。</summary> |
| `IReadOnlyList<CelBody2D> Bodies` | 850 |  |
| `event Action<CelManifold2D>? OnContact` | 852 |  |
| `event Action<CelManifold2D>? OnContactBegin` | 853 |  |
| `event Action<CelManifold2D>? OnContactEnd` | 854 |  |
| `CelBody2D CreateBody(CelShape2D shape, Vector2 position, float density = 1.0f, string? name = null)` | 858 |  |
| `void AddBody(CelBody2D body)` | 866 |  |
| `void RemoveBody(CelBody2D body)` | 868 |  |
| `void Clear()` | 874 |  |
| `void Update(float deltaTime)` | 882 | summary>推进一帧。</summary> |
| `CelBody2D? Raycast(Vector2 origin, Vector2 direction, float maxDistance, out Vector2 hitPoint, out float hitDistance)` | 1004 | summary>射线检测（圆 / 盒 / 胶囊 / 多边形）。</summary> |

### 源文件 `YamaEngine/Cel2D/CelRenderLayers2D.cs`

该文件 160 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelRenderLayer2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelRenderLayers2D.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 渲染层：为赛璐璐二次元场景提供前后层分组。 / 层顺序：索引越小越靠后（背景），越大越靠前（前景/UI）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 14 | summary>层名称（用于查找）。</summary> |
| `int Index` | 17 | summary>层索引（0 = 最底）。越大越靠前。</summary> |
| `bool Visible` | 20 | summary>是否启用（禁用层不参与绘制）。</summary> |
| `float Opacity` | 23 | summary>该层整体透明度（0..1）。</summary> |
| `bool AffectedByLight` | 26 | summary>该层是否受灯光影响（如 UI / 特效层可关）。</summary> |
| `bool EnableBanding` | 29 | summary>该层是否启用赛璐璐量化（如 UI 层可关）。</summary> |
| `List<CelSpriteData> Sprites` | 32 | summary>该层内的精灵。</summary> |
| `List<CelParticle2D> Particles` | 35 | summary>该层内的 2D 粒子（可选）。</summary> |
| `CelRenderLayer2D()` | 37 |  |
| `CelRenderLayer2D(string name, int index)` | 39 |  |

#### `YamaEngine.Cel2D.CelRenderLayers2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelRenderLayers2D.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 渲染层管理器：按层分组精灵，支持层排序、可见性、透明与逐层过滤。 / 纯数据层；<see cref="CelShading2DSystem"/> 消费其分组结果绘制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<CelRenderLayer2D> Layers` | 54 |  |
| `CelRenderLayer2D AddLayer(string name, int index, bool visible = true)` | 59 | summary> |
| `CelRenderLayer2D GetOrCreateLayer(string name, int index)` | 67 | summary>获取或创建层。</summary> |
| `CelRenderLayer2D? GetLayer(string name)` | 77 |  |
| `bool RemoveLayer(string name)` | 87 |  |
| `void Clear()` | 93 |  |
| `void Assign(CelSpriteData sprite, string layerName, int layerIndex = 0)` | 101 | summary> |
| `IEnumerable<CelSpriteData> FlattenVisibleSprites()` | 110 | summary> |
| `IEnumerable<CelParticle2D> FlattenVisibleParticles()` | 124 | summary> |
| `IEnumerable<CelSpriteData> VisibleUpTo(string layerName)` | 138 | summary> |

### 源文件 `YamaEngine/Cel2D/CelShading2D.cs`

该文件 231 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelToonMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>赛璐璐着色参数（量化色阶、描边、边缘光、网点）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 BaseColor` | 26 | summary>基础色调乘子。</summary> |
| `int BandCount` | 29 | summary>赛璐璐量化色阶数（2~8）。2 = 高对比硬阴影，8 = 柔和过渡。</summary> |
| `Vector4 ShadowTint` | 32 | summary>阴影色调（叠加在暗部，如冷色阴影）。</summary> |
| `Vector4 OutlineColor` | 35 | summary>描边颜色（赛璐璐线稿色）。</summary> |
| `float OutlineWidth` | 38 | summary>描边宽度（纹素单位，0 = 关闭）。</summary> |
| `Vector4 RimColor` | 41 | summary>边缘光颜色。</summary> |
| `float RimIntensity` | 44 | summary>边缘光强度（0 = 关闭）。</summary> |
| `float HalftoneDensity` | 47 | summary>半调网点密度（0 = 关闭，>0 在阴影区叠加网点）。</summary> |
| `Vector4 Emissive` | 50 | summary>自发光（提亮暗部，如眼部高光）。</summary> |
| `bool EnableBanding` | 53 | summary>是否启用赛璐璐色阶量化。</summary> |
| `bool EnableOutline` | 56 | summary>是否启用描边。</summary> |
| `CelToonMaterial Clone()` | 59 | summary>拷贝构造。</summary> |

#### `YamaEngine.Cel2D.CelSpriteData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 精灵数据（纯数据，不含 GPU 纹理句柄；纹理由渲染层按资源名解析）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TexturePath` | 82 | summary>精灵资源路径（纹理）。</summary> |
| `Vector2 Position` | 85 | summary>世界位置（像素坐标，精灵中心）。</summary> |
| `Vector4 SourceRect` | 88 | summary>源矩形 UV（x=u0,y=v0,z=u1,w=v1；默认整图）。</summary> |
| `Vector2 Pivot` | 91 | summary>枢轴（0~1，默认中心）。</summary> |
| `Vector2 Size` | 94 | summary>世界尺寸。</summary> |
| `bool FlipX` | 97 | summary>水平/垂直翻转。</summary> |
| `bool FlipY` | 98 |  |
| `Vector4 Tint` | 101 | summary>色调乘子。</summary> |
| `float Z` | 104 | summary>z 序（越大越靠前）。</summary> |
| `CelToonMaterial Material` | 107 | summary>赛璐璐材质。</summary> |
| `CelAnimationPlayer? Player` | 110 | summary>动画播放器（可空）。</summary> |

#### `YamaEngine.Cel2D.CelAnimationFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>单帧动画数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 SourceRect` | 117 | summary>本帧源矩形 UV。</summary> |
| `float Duration` | 120 | summary>本帧时长（秒）。</summary> |
| `CelAnimationFrame()` | 122 |  |
| `CelAnimationFrame(Vector4 sourceRect, float duration)` | 123 |  |

#### `YamaEngine.Cel2D.CelAnimationClip`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>逐帧二次元动画剪辑。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 135 |  |
| `bool Loop` | 136 |  |
| `float PlaybackSpeed` | 137 |  |
| `IReadOnlyList<CelAnimationFrame> Frames` | 138 |  |
| `float Duration` | 141 | summary>总时长。</summary> |
| `CelAnimationClip()` | 151 |  |
| `CelAnimationClip(string name)` | 152 |  |
| `CelAnimationClip AddFrame(Vector4 sourceRect, float duration)` | 154 |  |
| `CelAnimationClip AddFrames(IEnumerable<CelAnimationFrame> frames)` | 160 |  |

#### `YamaEngine.Cel2D.CelPlaybackState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>动画播放状态。</summary>

#### `YamaEngine.Cel2D.CelAnimationPlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2D.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>逐帧动画播放器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelAnimationClip? Clip` | 178 |  |
| `CelPlaybackState State` | 179 |  |
| `int FrameIndex` | 180 |  |
| `float NormalizedTime` | 181 |  |
| `void Play(CelAnimationClip clip)` | 183 |  |
| `void Stop()` | 191 |  |
| `void Pause()` | 198 |  |
| `void Resume()` | 199 |  |
| `Vector4 Update(float deltaTime)` | 202 | summary>推进动画，返回当前帧源矩形 UV。</summary> |

### 源文件 `YamaEngine/Cel2D/CelShading2DSystem.cs`

该文件 179 行；下列 3 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Cel2D.CelTextureRef`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelShading2DSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>已解析的赛璐璐纹理引用（SRV 句柄 + 纹理尺寸，用于描边/网点 UV 计算）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RHIDescriptorHandle SRV` | 25 |  |
| `readonly Vector2 Size` | 26 |  |
| `bool IsValid` | 27 |  |
| `CelTextureRef(RHIDescriptorHandle srv, Vector2 size)` | 29 |  |

#### `YamaEngine.Cel2D.Cel2DCamera`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cel2D/CelShading2DSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 正交相机（像素空间，原点左上，Y 向下）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 ViewportSize` | 40 | summary>视口尺寸（像素）。</summary> |
| `Vector2 Center` | 43 | summary>相机中心（像素坐标）。</summary> |
| `float Zoom` | 46 | summary>缩放（1 = 1:1）。</summary> |
| `Vector4 ClearColor` | 49 | summary>背景色。</summary> |
| `Cel2DCamera(Vector2 viewportSize, Vector2 center = default, float zoom = 1f, Vector4? clearColor = null)` | 51 |  |
| `Matrix4x4 BuildProjection()` | 60 | summary>构建像素空间正交投影（Y 向下）。</summary> |
| `Vector2 Position` | 72 | summary>相机世界位置（Center 别名，方便跟随）。</summary> |
| `Vector2 WorldToScreen(Vector2 world)` | 79 | summary>世界坐标 → 屏幕坐标（像素）。</summary> |
| `Vector2 ScreenToWorld(Vector2 screen)` | 88 | summary>屏幕坐标（像素） → 世界坐标。</summary> |

#### `YamaEngine.Cel2D.CelShading2DSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelShading2DSystem.cs:100`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 赛璐璐 2D 系统：管理精灵/动画，按纹理批量绘制。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelShading2DSystem(RHIDevice device,` | 106 |  |
| `void Initialize()` | 114 |  |
| `void Update(float deltaTime, IEnumerable<CelSpriteData> sprites)` | 117 | summary>推进所有精灵动画，更新其源矩形。</summary> |
| `void Draw(RHICommandList cmd, RHIDescriptorHandle rtv, RHITexture target,` | 130 | summary> |
| `void Dispose()` | 177 |  |

### 源文件 `YamaEngine/Cel2D/CelSkeletalAnimation.cs`

该文件 358 行；下列 12 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelBone2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>2D 骨骼（静态定义 + 局部变换）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Bone"` | 24 |  |
| `int ParentIndex = -1` | 25 |  |
| `Vector2 LocalPosition` | 26 |  |
| `float LocalRotation;      // 弧度` | 27 |  |
| `Vector2 LocalScale = Vector2.One` | 28 |  |
| `Matrix3x2 WorldMatrix = Matrix3x2.Identity` | 31 |  |
| `Matrix3x2 LocalMatrix` | 34 | summary>局部 TRS 矩阵。</summary> |

#### `YamaEngine.Cel2D.CelBoneLocalTransform`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>单个骨骼的局部变换快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector2 Position` | 40 |  |
| `readonly float Rotation` | 41 |  |
| `readonly Vector2 Scale` | 42 |  |
| `CelBoneLocalTransform(Vector2 pos, float rot, Vector2 scale)` | 43 |  |

#### `YamaEngine.Cel2D.CelPose2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>一帧完整姿势（每根骨骼一个局部变换）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly CelBoneLocalTransform[] Transforms` | 54 |  |
| `CelPose2D(int boneCount)` | 56 |  |
| `int Count` | 63 |  |
| `void SetTransform(int boneIndex, Vector2 pos, float rot, Vector2 scale)` | 65 |  |

#### `YamaEngine.Cel2D.CelSkeleton2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>骨骼骨架：静态层级 + 应用姿势计算世界矩阵。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<CelBone2D> Bones` | 77 |  |
| `int BoneCount` | 78 |  |
| `int AddBone(string name, int parentIndex,` | 81 | summary>添加骨骼（parentIndex 必须 < 当前 count，即父先于子）。</summary> |
| `CelBone2D GetBone(int index)` | 97 |  |
| `void SetPose(in CelPose2D pose)` | 100 | summary>应用姿势，计算所有骨骼的世界矩阵（父先于子）。</summary> |
| `Vector2 GetBoneWorldPosition(int index)` | 135 | summary>骨骼世界原点（用于渲染/挂点）。</summary> |
| `Vector2 TransformPoint(int boneIndex, Vector2 localPoint)` | 141 |  |

#### `YamaEngine.Cel2D.CelSkinWeight2D`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>蒙皮权重。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int BoneIndex` | 148 |  |
| `readonly float Weight` | 149 |  |
| `CelSkinWeight2D(int boneIndex, float weight)` | 150 |  |

#### `YamaEngine.Cel2D.CelSkinVertex2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>蒙皮顶点（局部 + 权重，线性混合骨骼）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 160 |  |
| `readonly List<CelSkinWeight2D> Weights = new()` | 161 |  |
| `CelSkinVertex2D AddWeight(int boneIndex, float weight)` | 163 |  |

#### `YamaEngine.Cel2D.CelSkinning2D`

- 类别：`public static class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>线性蒙皮：把绑定姿势顶点按骨骼世界矩阵变换并混合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 Apply(CelSkeleton2D skeleton, in CelSkinVertex2D v)` | 173 |  |
| `static void Apply(CelSkeleton2D skeleton, IReadOnlyList<CelSkinVertex2D> vertices, Vector2[] output)` | 187 |  |

#### `YamaEngine.Cel2D.CelBoneKeyframe2D`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>骨骼关键帧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Time` | 197 |  |
| `readonly Vector2 Position` | 198 |  |
| `readonly float Rotation` | 199 |  |
| `readonly Vector2 Scale` | 200 |  |
| `CelBoneKeyframe2D(float time, Vector2 pos, float rot, Vector2 scale)` | 201 |  |

#### `YamaEngine.Cel2D.CelBoneTrack2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>单根骨骼的关键帧轨道（按时间升序）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex` | 213 |  |
| `readonly List<CelBoneKeyframe2D> Keyframes = new()` | 214 |  |
| `bool Loop` | 215 |  |
| `CelBoneTrack2D(int boneIndex)` | 217 |  |
| `CelBoneTrack2D Add(float time, Vector2 pos, float rot, Vector2 scale)` | 219 |  |
| `CelBoneLocalTransform Sample(float time)` | 226 | summary>在 time 处采样（返回插值后的局部变换）。</summary> |

#### `YamaEngine.Cel2D.CelSkeletalClip2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>骨骼动画剪辑。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Clip"` | 259 |  |
| `bool Loop = true` | 260 |  |
| `float PlaybackSpeed = 1f` | 261 |  |
| `readonly List<CelBoneTrack2D> Tracks = new()` | 262 |  |
| `CelSkeletalClip2D(string name = "Clip")` | 264 |  |
| `CelSkeletalClip2D AddTrack(CelBoneTrack2D track)` | 266 |  |
| `float Duration` | 272 |  |
| `CelPose2D Sample(float time, int boneCount)` | 285 | summary>采样整个剪辑到姿势。</summary> |

#### `YamaEngine.Cel2D.CelSkeletalAnimator2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:299`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>骨骼动画播放器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelSkeletalClip2D? Clip` | 305 |  |
| `bool IsPlaying` | 306 |  |
| `float Time` | 307 |  |
| `void Play(CelSkeletalClip2D clip, bool restart = true)` | 309 |  |
| `void Stop()` | 316 |  |
| `void Pause()` | 317 |  |
| `void Resume()` | 318 |  |
| `CelPose2D? Update(float deltaTime, int boneCount)` | 321 | summary>推进并返回当前姿势。</summary> |

#### `YamaEngine.Cel2D.CelMath2D`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Cel2D/CelSkeletalAnimation.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Clamp01(float v)` | 339 |  |
| `static float LerpAngle(float a, float b, float t)` | 342 | summary>角度插值（最短弧）。</summary> |
| `static Matrix3x2 Compose(Vector2 pos, float rot, Vector2 scale)` | 350 |  |

### 源文件 `YamaEngine/Cel2D/CelSpriteAtlas.cs`

该文件 151 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelAtlasRegion`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteAtlas.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary>图集中的一个区域（子图）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Name` | 24 | summary>区域名。</summary> |
| `readonly int X` | 27 | summary>区域像素矩形（图集内）。</summary> |
| `readonly int Y` | 28 |  |
| `readonly int Width` | 29 |  |
| `readonly int Height` | 30 |  |
| `readonly string AtlasTexturePath` | 33 | summary>所属图集纹理路径。</summary> |
| `readonly Vector2 AtlasSize` | 36 | summary>图集总尺寸（用于归一化 UV）。</summary> |
| `CelAtlasRegion(string name, int x, int y, int width, int height,` | 38 |  |
| `readonly bool IsValid` | 51 | summary>区域是否有效（落在图集内）。</summary> |
| `readonly Vector2 Center` | 54 | summary>区域中心（像素）。</summary> |
| `readonly Vector2 Size` | 57 | summary>区域尺寸（像素）。</summary> |
| `readonly Vector4 SourceRect` | 60 | summary>归一化 UV 矩形（x=u0,y=v0,z=u1,w=v1），供 CelSpriteData.SourceRect 使用。</summary> |

#### `YamaEngine.Cel2D.CelSpriteAtlas`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSpriteAtlas.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 赛璐璐 2D 精灵图集：管理区域、提供按名查询与网格生成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AtlasTexturePath` | 81 | summary>图集纹理路径。</summary> |
| `Vector2 AtlasSize` | 84 | summary>图集总尺寸。</summary> |
| `IReadOnlyList<CelAtlasRegion> Regions` | 86 |  |
| `int Count` | 87 |  |
| `CelSpriteAtlas(string atlasTexturePath, Vector2 atlasSize)` | 89 |  |
| `CelSpriteAtlas(string atlasTexturePath, int width, int height)` | 95 |  |
| `CelAtlasRegion AddRegion(string name, int x, int y, int width, int height)` | 99 | summary>添加一个区域。</summary> |
| `CelAtlasRegion? GetRegion(string name)` | 113 | summary>按名查询区域；不存在返回 null。</summary> |
| `Vector4 GetSourceRect(string name)` | 117 | summary>按名查询区域 UV；不存在返回整图。</summary> |
| `bool Contains(string name)` | 120 |  |
| `bool TryGetRegion(string name, out CelAtlasRegion region)` | 121 |  |
| `int AddGrid(string namePrefix, int cellW, int cellH, int margin = 0, int spacing = 0)` | 125 | summary>把图集按网格切分（每格 cellW×cellH），自动命名 name_0, name_1, ...。</summary> |
| `void Clear()` | 145 | summary>删除全部区域。</summary> |

### 源文件 `YamaEngine/Cel2D/CelSpriteRenderer.cs`

该文件 299 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Cel2D.CelDrawItem`

- 类别：`public struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Cel2D`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 25 |  |
| `Vector2 Size` | 26 |  |
| `float Rotation` | 27 |  |
| `float Z` | 28 |  |
| `Vector4 UvRect;      // u0,v0,u1,v1` | 29 |  |
| `Vector4 Color;       // 色调 rgba` | 30 |  |
| `float BandCount;     // 赛璐璐量化色阶` | 31 |  |
| `float OutlineWidth;  // 描边宽度(纹素)` | 32 |  |
| `float RimIntensity;  // 边缘光强度` | 33 |  |
| `float Halftone;      // 网点密度(0=关)` | 34 |  |

#### `YamaEngine.Cel2D.CelInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Cel2D`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 PosSize;   // x,y=中心; z,w=尺寸` | 41 |  |
| `Vector4 UvRect;    // u0,v0,u1,v1` | 42 |  |
| `Vector4 Color;     // 色调 rgba` | 43 |  |
| `Vector4 Shading;   // x=色阶, y=描边宽, z=边缘光, w=网点` | 44 |  |

#### `YamaEngine.Cel2D.CelFrameCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 Proj;        // 64 字节` | 51 |  |
| `Vector4 Viewport;      // 16 字节: x=屏宽, y=屏高, z=时间, w=保留` | 52 |  |
| `Vector4 Texel;         // 16 字节: x=1/texW, y=1/texH, z=保留, w=保留` | 53 |  |

#### `YamaEngine.Cel2D.CelSpriteRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:60`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 赛璐璐 2D 精灵渲染器。 / 按纹理分批：一次 Draw 绑定一个纹理 SRV，绘制该纹理下所有实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 77 |  |
| `CelSpriteRenderer(RHIDevice device, RHIFormat rtvFormat = RHIFormat.R16G16B16A16_Float)` | 79 |  |
| `void Initialize()` | 86 | summary>创建管线、根签名与缓冲。</summary> |

#### `YamaEngine.Cel2D.CelInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`

#### `YamaEngine.Cel2D.VSOut`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Cel2D/CelSpriteRenderer.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Cel2D`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Draw(RHICommandList cmd, RHIDescriptorHandle rtv, RHITexture target,` | 217 | summary> |
| `void Dispose()` | 290 |  |

### 源文件 `YamaEngine/Cel2D/CelSpriteSorter2D.cs`

该文件 124 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Cel2D.CelSortMode2D`

- 类别：`public enum`
- 声明位置：`YamaEngine/Cel2D/CelSpriteSorter2D.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 精灵排序策略。 / /summary>

#### `YamaEngine.Cel2D.CelSpriteSorter2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSpriteSorter2D.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 2D 精灵排序 + 批处理器。 / 将精灵列表排序并分组为可一次绘制的批次，供 <see cref="CelShading2DSystem"/> 消费。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CelSortMode2D Mode` | 30 | summary>当前排序策略。</summary> |
| `List<CelSpriteBatch2D> BuildBatches(` | 37 | summary> |

#### `YamaEngine.Cel2D.CelSpriteBatch2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Cel2D/CelSpriteSorter2D.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Cel2D`
- 源码注释摘要：summary> / 一个可一次绘制的精灵批次（共享纹理）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? TextureKey` | 116 | summary>纹理引用键（可为 null 表示无纹理 / 纯色）。</summary> |
| `List<CelSpriteData> Sprites` | 119 | summary>批次内精灵（已排序）。</summary> |
| `int Count` | 122 | summary>批次数量。</summary> |

