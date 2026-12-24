# 签名倒排索引 · `YamaEngine.Cel2D`

> 456 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 456 |
| 不同成员名 | 312 |
| 涉及类型 | 56 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `A` | `CelManifold2D` | `CelBody2D A` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 343 |
| `Active` | `CelParticle2D` | `bool Active` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 38 |
| `ActiveCount` | `CelParticleSystem2D` | `int ActiveCount` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 88 |
| `Add` | `CelBoneTrack2D` | `CelBoneTrack2D Add(float time, Vector2 pos, float rot, Vector2 scale)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 219 |
| `Add` | `CelLightRig2D` | `void Add(CelLight2D light)` | `YamaEngine/Cel2D/CelLight2D.cs` | 161 |
| `AddAnimatedSprite` | `CelScene2D` | `CelSpriteData AddAnimatedSprite(CelAnimationClip clip, Vector2 position, string texturePath = "", Vector2? size = null, string? layer = null, float z = 0.0f)` | `YamaEngine/Cel2D/CelGame2D.cs` | 85 |
| `AddBody` | `CelPhysicsWorld2D` | `void AddBody(CelBody2D body)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 866 |
| `AddBone` | `CelSkeleton2D` | `int AddBone(string name, int parentIndex,` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 81 |
| `AddFrame` | `CelAnimationClip` | `CelAnimationClip AddFrame(Vector4 sourceRect, float duration)` | `YamaEngine/Cel2D/CelShading2D.cs` | 154 |
| `AddFrames` | `CelAnimationClip` | `CelAnimationClip AddFrames(IEnumerable<CelAnimationFrame> frames)` | `YamaEngine/Cel2D/CelShading2D.cs` | 160 |
| `AddGrid` | `CelSpriteAtlas` | `int AddGrid(string namePrefix, int cellW, int cellH, int margin = 0, int spacing = 0)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 125 |
| `AddLayer` | `CelRenderLayers2D` | `CelRenderLayer2D AddLayer(string name, int index, bool visible = true)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 59 |
| `AddRegion` | `CelSpriteAtlas` | `CelAtlasRegion AddRegion(string name, int x, int y, int width, int height)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 99 |
| `AddSprite` | `CelScene2D` | `CelSpriteData AddSprite(string texture, Vector2 position, Vector2 size, string? layer = null, float z = 0.0f)` | `YamaEngine/Cel2D/CelGame2D.cs` | 65 |
| `AddState` | `CelAnimationStateMachine2D` | `void AddState(CelAnimState2D state)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 69 |
| `AddTrack` | `CelSkeletalClip2D` | `CelSkeletalClip2D AddTrack(CelBoneTrack2D track)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 266 |
| `AddTransition` | `CelAnimationStateMachine2D` | `void AddTransition(CelAnimTransition2D transition)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 71 |
| `AddWeight` | `CelSkinVertex2D` | `CelSkinVertex2D AddWeight(int boneIndex, float weight)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 163 |
| `AffectedByLight` | `CelRenderLayer2D` | `bool AffectedByLight` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 26 |
| `AffectsRim` | `CelLight2D` | `bool AffectsRim` | `YamaEngine/Cel2D/CelLight2D.cs` | 64 |
| `AffectsShading` | `CelLight2D` | `bool AffectsShading` | `YamaEngine/Cel2D/CelLight2D.cs` | 61 |
| `AngularDamping` | `CelBody2D` | `float AngularDamping` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 221 |
| `AngularVelocity` | `CelBody2D` | `float AngularVelocity` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 202 |
| `Animators` | `CelScene2D` | `List<CelAnimationPlayer> Animators` | `YamaEngine/Cel2D/CelGame2D.cs` | 41 |
| `Apply` | `CelSkinning2D` | `static Vector2 Apply(CelSkeleton2D skeleton, in CelSkinVertex2D v)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 173 |
| `Apply` | `CelSkinning2D` | `static void Apply(CelSkeleton2D skeleton, IReadOnlyList<CelSkinVertex2D> vertices, Vector2[] output)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 187 |
| `ApplyAngularImpulse` | `CelBody2D` | `void ApplyAngularImpulse(float impulse)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 271 |
| `ApplyForce` | `CelBody2D` | `void ApplyForce(Vector2 force)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 254 |
| `ApplyForceAtPoint` | `CelBody2D` | `void ApplyForceAtPoint(Vector2 force, Vector2 worldPoint)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 255 |
| `ApplyImpulse` | `CelBody2D` | `void ApplyImpulse(Vector2 impulse, Vector2 contactPoint)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 262 |
| `AreaRotation` | `CelLight2D` | `float AreaRotation` | `YamaEngine/Cel2D/CelLight2D.cs` | 58 |
| `AreaSize` | `CelLight2D` | `Vector2 AreaSize` | `YamaEngine/Cel2D/CelLight2D.cs` | 55 |
| `Assign` | `CelRenderLayers2D` | `void Assign(CelSpriteData sprite, string layerName, int layerIndex = 0)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 101 |
| `AtlasSize` | `CelAtlasRegion` | `readonly Vector2 AtlasSize` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 36 |
| `AtlasSize` | `CelSpriteAtlas` | `Vector2 AtlasSize` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 84 |
| `AtlasTexturePath` | `CelAtlasRegion` | `readonly string AtlasTexturePath` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 33 |
| `AtlasTexturePath` | `CelSpriteAtlas` | `string AtlasTexturePath` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 81 |
| `B` | `CelManifold2D` | `CelBody2D B` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 344 |
| `BackgroundColor` | `CelRenderFrame2D` | `Vector4 BackgroundColor` | `YamaEngine/Cel2D/CelGame2D.cs` | 169 |
| `BackgroundColor` | `CelScene2D` | `Vector4 BackgroundColor` | `YamaEngine/Cel2D/CelGame2D.cs` | 17 |
| `BandCount` | `CelToonMaterial` | `int BandCount` | `YamaEngine/Cel2D/CelShading2D.cs` | 29 |
| `BaseColor` | `CelToonMaterial` | `Vector4 BaseColor` | `YamaEngine/Cel2D/CelShading2D.cs` | 26 |
| `Batches` | `CelRenderFrame2D` | `List<CelSpriteBatch2D> Batches` | `YamaEngine/Cel2D/CelGame2D.cs` | 176 |
| `BindSprite` | `CelAnimationStateMachine2D` | `void BindSprite(CelSpriteData sprite)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 74 |
| `Bodies` | `CelPhysicsWorld2D` | `IReadOnlyList<CelBody2D> Bodies` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 850 |
| `BoneCount` | `CelSkeleton2D` | `int BoneCount` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 78 |
| `BoneIndex` | `CelBoneTrack2D` | `int BoneIndex` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 213 |
| `BoneIndex` | `CelSkinWeight2D` | `readonly int BoneIndex` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 148 |
| `Bones` | `CelSkeleton2D` | `IReadOnlyList<CelBone2D> Bones` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 77 |
| `Bottom` | `Cel9SliceBorder` | `readonly float Bottom` | `YamaEngine/Cel2D/Cel9Slice.cs` | 25 |
| `BoundSprite` | `CelAnimationStateMachine2D` | `CelSpriteData? BoundSprite` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 67 |
| `BoxBox` | `CelCollision2D` | `static bool BoxBox(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 423 |
| `Build` | `Cel9SliceBuilder` | `static List<CelQuad2D> Build(CelAtlasRegion region, float destX, float destY,` | `YamaEngine/Cel2D/Cel9Slice.cs` | 77 |
| `BuildBatches` | `CelSpriteSorter2D` | `List<CelSpriteBatch2D> BuildBatches(` | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 37 |
| `BuildFrame` | `CelGame2D` | `CelRenderFrame2D BuildFrame()` | `YamaEngine/Cel2D/CelGame2D.cs` | 206 |
| `BuildFrame` | `CelScene2D` | `CelRenderFrame2D BuildFrame()` | `YamaEngine/Cel2D/CelGame2D.cs` | 132 |
| `BuildProjection` | `Cel2DCamera` | `Matrix4x4 BuildProjection()` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 60 |
| `BuildSprites` | `Cel9SliceBuilder` | `static List<CelSpriteData> BuildSprites(CelAtlasRegion region,` | `YamaEngine/Cel2D/Cel9Slice.cs` | 156 |
| `Camera` | `CelRenderFrame2D` | `Cel2DCamera Camera` | `YamaEngine/Cel2D/CelGame2D.cs` | 168 |
| `CameraFollow` | `CelScene2D` | `CelCameraFollow2D? CameraFollow` | `YamaEngine/Cel2D/CelGame2D.cs` | 32 |
| `CapsuleBox` | `CelCollision2D` | `static bool CapsuleBox(CelBody2D cap, CelBody2D box, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 488 |
| `CapsuleCapsule` | `CelCollision2D` | `static bool CapsuleCapsule(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 459 |
| `Cel2DCamera` | `Cel2DCamera` | `Cel2DCamera(Vector2 viewportSize, Vector2 center = default, float zoom = 1f, Vector4? clearColor = null)` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 51 |
| `Cel9SliceBorder` | `Cel9SliceBorder` | `Cel9SliceBorder(float left, float top, float right, float bottom)` | `YamaEngine/Cel2D/Cel9Slice.cs` | 27 |
| `Cel9SliceBorder` | `Cel9SliceBorder` | `Cel9SliceBorder(float uniform)` | `YamaEngine/Cel2D/Cel9Slice.cs` | 35 |
| `CelAnimState2D` | `CelAnimState2D` | `CelAnimState2D()` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 17 |
| `CelAnimState2D` | `CelAnimState2D` | `CelAnimState2D(string name, CelAnimationClip clip, bool loop = true)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 19 |
| `CelAnimationClip` | `CelAnimationClip` | `CelAnimationClip()` | `YamaEngine/Cel2D/CelShading2D.cs` | 151 |
| `CelAnimationClip` | `CelAnimationClip` | `CelAnimationClip(string name)` | `YamaEngine/Cel2D/CelShading2D.cs` | 152 |
| `CelAnimationFrame` | `CelAnimationFrame` | `CelAnimationFrame()` | `YamaEngine/Cel2D/CelShading2D.cs` | 122 |
| `CelAnimationFrame` | `CelAnimationFrame` | `CelAnimationFrame(Vector4 sourceRect, float duration)` | `YamaEngine/Cel2D/CelShading2D.cs` | 123 |
| `CelAtlasRegion` | `CelAtlasRegion` | `CelAtlasRegion(string name, int x, int y, int width, int height,` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 38 |
| `CelBody2D` | `CelBody2D` | `CelBody2D(CelShape2D shape, Vector2 position, float density = 1.0f)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 228 |
| `CelBoneKeyframe2D` | `CelBoneKeyframe2D` | `CelBoneKeyframe2D(float time, Vector2 pos, float rot, Vector2 scale)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 201 |
| `CelBoneLocalTransform` | `CelBoneLocalTransform` | `CelBoneLocalTransform(Vector2 pos, float rot, Vector2 scale)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 43 |
| `CelBoneTrack2D` | `CelBoneTrack2D` | `CelBoneTrack2D(int boneIndex)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 217 |
| `CelCameraFollow2D` | `CelCameraFollow2D` | `CelCameraFollow2D()` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 57 |
| `CelCameraFollow2D` | `CelCameraFollow2D` | `CelCameraFollow2D(Vector2 viewportSize, Vector2 startPosition)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 59 |
| `CelContact2D` | `CelContact2D` | `CelContact2D(Vector2 point, float separation)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 333 |
| `CelPose2D` | `CelPose2D` | `CelPose2D(int boneCount)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 56 |
| `CelQuad2D` | `CelQuad2D` | `CelQuad2D(Vector2 position, Vector2 size, Vector4 sourceRect)` | `YamaEngine/Cel2D/Cel9Slice.cs` | 51 |
| `CelRenderLayer2D` | `CelRenderLayer2D` | `CelRenderLayer2D()` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 37 |
| `CelRenderLayer2D` | `CelRenderLayer2D` | `CelRenderLayer2D(string name, int index)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 39 |
| `CelScene2D` | `CelScene2D` | `CelScene2D()` | `YamaEngine/Cel2D/CelGame2D.cs` | 58 |
| `CelScene2D` | `CelScene2D` | `CelScene2D(string name)` | `YamaEngine/Cel2D/CelGame2D.cs` | 60 |
| `CelShading2DSystem` | `CelShading2DSystem` | `CelShading2DSystem(RHIDevice device,` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 106 |
| `CelSkeletalClip2D` | `CelSkeletalClip2D` | `CelSkeletalClip2D(string name = "Clip")` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 264 |
| `CelSkinWeight2D` | `CelSkinWeight2D` | `CelSkinWeight2D(int boneIndex, float weight)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 150 |
| `CelSpriteAtlas` | `CelSpriteAtlas` | `CelSpriteAtlas(string atlasTexturePath, Vector2 atlasSize)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 89 |
| `CelSpriteAtlas` | `CelSpriteAtlas` | `CelSpriteAtlas(string atlasTexturePath, int width, int height)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 95 |
| `CelSpriteRenderer` | `CelSpriteRenderer` | `CelSpriteRenderer(RHIDevice device, RHIFormat rtvFormat = RHIFormat.R16G16B16A16_Float)` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 79 |
| `CelTextureRef` | `CelTextureRef` | `CelTextureRef(RHIDescriptorHandle srv, Vector2 size)` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 29 |
| `Center` | `Cel2DCamera` | `Vector2 Center` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 43 |
| `Center` | `CelAtlasRegion` | `readonly Vector2 Center` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 54 |
| `Center` | `CelQuad2D` | `readonly Vector2 Center` | `YamaEngine/Cel2D/Cel9Slice.cs` | 59 |
| `Center` | `Rectangle2D` | `Vector2 Center` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 211 |
| `CircleBox` | `CelCollision2D` | `static bool CircleBox(CelBody2D circle, CelBody2D box, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 374 |
| `CircleCircle` | `CelCollision2D` | `static bool CircleCircle(Vector2 ca, float ra, Vector2 cb, float rb, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 355 |
| `Clamp01` | `CelMath2D` | `static float Clamp01(float v)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 339 |
| `ClampPosition` | `CelCameraFollow2D` | `void ClampPosition()` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 129 |
| `ClampToBounds` | `CelCameraFollow2D` | `bool ClampToBounds` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 37 |
| `Clear` | `CelLightRig2D` | `void Clear()` | `YamaEngine/Cel2D/CelLight2D.cs` | 165 |
| `Clear` | `CelParticleSystem2D` | `void Clear()` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 221 |
| `Clear` | `CelPhysicsWorld2D` | `void Clear()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 874 |
| `Clear` | `CelRenderLayers2D` | `void Clear()` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 93 |
| `Clear` | `CelSpriteAtlas` | `void Clear()` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 145 |
| `ClearColor` | `Cel2DCamera` | `Vector4 ClearColor` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 49 |
| `Clip` | `CelAnimState2D` | `CelAnimationClip Clip` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 13 |
| `Clip` | `CelAnimationPlayer` | `CelAnimationClip? Clip` | `YamaEngine/Cel2D/CelShading2D.cs` | 178 |
| `Clip` | `CelSkeletalAnimator2D` | `CelSkeletalClip2D? Clip` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 305 |
| `Clone` | `CelLight2D` | `CelLight2D Clone()` | `YamaEngine/Cel2D/CelLight2D.cs` | 131 |
| `Clone` | `CelToonMaterial` | `CelToonMaterial Clone()` | `YamaEngine/Cel2D/CelShading2D.cs` | 59 |
| `Color` | `CelLight2D` | `Vector3 Color` | `YamaEngine/Cel2D/CelLight2D.cs` | 32 |
| `Compose` | `CelMath2D` | `static Matrix3x2 Compose(Vector2 pos, float rot, Vector2 scale)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 350 |
| `ComputeInertia` | `CelBoxShape2D` | `override float ComputeInertia(float mass)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 75 |
| `ComputeInertia` | `CelCapsuleShape2D` | `override float ComputeInertia(float mass)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 106 |
| `ComputeInertia` | `CelCircleShape2D` | `override float ComputeInertia(float mass)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 57 |
| `ComputeInertia` | `CelPolygonShape2D` | `override float ComputeInertia(float mass)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 172 |
| `ComputeInertia` | `CelShape2D` | `abstract float ComputeInertia(float mass)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 35 |
| `ComputeMass` | `CelBoxShape2D` | `override float ComputeMass(float density)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 72 |
| `ComputeMass` | `CelCapsuleShape2D` | `override float ComputeMass(float density)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 98 |
| `ComputeMass` | `CelCircleShape2D` | `override float ComputeMass(float density)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 54 |
| `ComputeMass` | `CelPolygonShape2D` | `override float ComputeMass(float density)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 159 |
| `ComputeMass` | `CelShape2D` | `abstract float ComputeMass(float density)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 32 |
| `ComputeWorldBounds` | `CelBody2D` | `Rectangle2D ComputeWorldBounds()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 290 |
| `ComputeWorldVertices` | `CelBody2D` | `IReadOnlyList<Vector2> ComputeWorldVertices()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 304 |
| `Condition` | `CelAnimTransition2D` | `Func<CelAnimationStateMachine2D, bool>? Condition` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 36 |
| `Contacts` | `CelManifold2D` | `CelContact2D[] Contacts` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 347 |
| `Contains` | `CelSpriteAtlas` | `bool Contains(string name)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 120 |
| `Count` | `CelPose2D` | `int Count` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 63 |
| `Count` | `CelSpriteAtlas` | `int Count` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 87 |
| `Count` | `CelSpriteBatch2D` | `int Count` | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 122 |
| `CreateBody` | `CelPhysicsWorld2D` | `CelBody2D CreateBody(CelShape2D shape, Vector2 position, float density = 1.0f, string? name = null)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 858 |
| `CreateDefaultScene` | `CelGame2D` | `static CelScene2D CreateDefaultScene(int width = 1280, int height = 720)` | `YamaEngine/Cel2D/CelGame2D.cs` | 209 |
| `CurrentScene` | `CelGame2D` | `CelScene2D CurrentScene` | `YamaEngine/Cel2D/CelGame2D.cs` | 186 |
| `CurrentState` | `CelAnimationStateMachine2D` | `string CurrentState` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 58 |
| `CurrentStateIndex` | `CelAnimationStateMachine2D` | `int CurrentStateIndex` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 61 |
| `DeadZoneX` | `CelCameraFollow2D` | `float DeadZoneX` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 28 |
| `DeadZoneY` | `CelCameraFollow2D` | `float DeadZoneY` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 31 |
| `Density` | `CelBody2D` | `float Density` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 209 |
| `Depth` | `CelManifold2D` | `float Depth` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 346 |
| `Direction` | `CelLight2D` | `Vector2 Direction` | `YamaEngine/Cel2D/CelLight2D.cs` | 41 |
| `Direction` | `CelParticleEmitter2D` | `float? Direction` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 57 |
| `Dispose` | `CelShading2DSystem` | `void Dispose()` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 177 |
| `Dispose` | `CelSpriteRenderer` | `void Dispose()` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 290 |
| `Drag` | `CelParticle2D` | `float Drag` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 37 |
| `Drag` | `CelParticleEmitter2D` | `float Drag = 0f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 61 |
| `Draw` | `CelShading2DSystem` | `void Draw(RHICommandList cmd, RHIDescriptorHandle rtv, RHITexture target,` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 130 |
| `Draw` | `CelSpriteRenderer` | `void Draw(RHICommandList cmd, RHIDescriptorHandle rtv, RHITexture target,` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 217 |
| `Duration` | `CelAnimationClip` | `float Duration` | `YamaEngine/Cel2D/CelShading2D.cs` | 141 |
| `Duration` | `CelAnimationFrame` | `float Duration` | `YamaEngine/Cel2D/CelShading2D.cs` | 120 |
| `Duration` | `CelSkeletalClip2D` | `float Duration` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 272 |
| `EmissionRate` | `CelParticleEmitter2D` | `float EmissionRate = 60f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 48 |
| `Emissive` | `CelToonMaterial` | `Vector4 Emissive` | `YamaEngine/Cel2D/CelShading2D.cs` | 50 |
| `Emit` | `CelParticleSystem2D` | `void Emit(in CelParticleEmitter2D emitter, float deltaTime)` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 99 |
| `EmitBurst` | `CelParticleSystem2D` | `void EmitBurst(in CelParticleEmitter2D emitter, int count)` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 122 |
| `EnableBanding` | `CelRenderLayer2D` | `bool EnableBanding` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 29 |
| `EnableBanding` | `CelToonMaterial` | `bool EnableBanding` | `YamaEngine/Cel2D/CelShading2D.cs` | 53 |
| `EnableOutline` | `CelToonMaterial` | `bool EnableOutline` | `YamaEngine/Cel2D/CelShading2D.cs` | 56 |
| `Enabled` | `CelLight2D` | `bool Enabled` | `YamaEngine/Cel2D/CelLight2D.cs` | 67 |
| `EndColor` | `CelParticle2D` | `Vector4 EndColor` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 35 |
| `EndSize` | `CelParticle2D` | `float EndSize` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 30 |
| `EndSize` | `CelParticleEmitter2D` | `float EndSize = 2f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 53 |
| `EndSpeed` | `CelParticleEmitter2D` | `float EndSpeed = 0f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 51 |
| `Enter` | `CelAnimationStateMachine2D` | `bool Enter(string stateName)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 82 |
| `Evaluate` | `CelLight2D` | `float Evaluate(Vector2 worldPoint, Vector2? normal = null)` | `YamaEngine/Cel2D/CelLight2D.cs` | 75 |
| `EvaluateColor` | `CelLightRig2D` | `Vector3 EvaluateColor(Vector2 worldPoint, Vector3 baseColor)` | `YamaEngine/Cel2D/CelLight2D.cs` | 198 |
| `EvaluateRim` | `CelLightRig2D` | `float EvaluateRim(Vector2 worldPoint)` | `YamaEngine/Cel2D/CelLight2D.cs` | 184 |
| `EvaluateShading` | `CelLightRig2D` | `float EvaluateShading(Vector2 worldPoint, Vector2? normal = null)` | `YamaEngine/Cel2D/CelLight2D.cs` | 170 |
| `Falloff` | `CelLight2D` | `float Falloff` | `YamaEngine/Cel2D/CelLight2D.cs` | 52 |
| `Fire` | `CelAnimationStateMachine2D` | `bool Fire(string triggerKey)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 122 |
| `FlattenVisibleParticles` | `CelRenderLayers2D` | `IEnumerable<CelParticle2D> FlattenVisibleParticles()` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 124 |
| `FlattenVisibleSprites` | `CelRenderLayers2D` | `IEnumerable<CelSpriteData> FlattenVisibleSprites()` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 110 |
| `FlipX` | `CelSpriteData` | `bool FlipX` | `YamaEngine/Cel2D/CelShading2D.cs` | 97 |
| `FlipY` | `CelSpriteData` | `bool FlipY` | `YamaEngine/Cel2D/CelShading2D.cs` | 98 |
| `Force` | `CelBody2D` | `Vector2 Force` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 223 |
| `FrameIndex` | `CelAnimationPlayer` | `int FrameIndex` | `YamaEngine/Cel2D/CelShading2D.cs` | 180 |
| `Frames` | `CelAnimationClip` | `IReadOnlyList<CelAnimationFrame> Frames` | `YamaEngine/Cel2D/CelShading2D.cs` | 138 |
| `Friction` | `CelBody2D` | `float Friction` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 210 |
| `FromState` | `CelAnimTransition2D` | `string FromState` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 32 |
| `GameName` | `CelGame2D` | `string GameName` | `YamaEngine/Cel2D/CelGame2D.cs` | 187 |
| `GetBone` | `CelSkeleton2D` | `CelBone2D GetBone(int index)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 97 |
| `GetBoneWorldPosition` | `CelSkeleton2D` | `Vector2 GetBoneWorldPosition(int index)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 135 |
| `GetLayer` | `CelRenderLayers2D` | `CelRenderLayer2D? GetLayer(string name)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 77 |
| `GetOrCreateLayer` | `CelRenderLayers2D` | `CelRenderLayer2D GetOrCreateLayer(string name, int index)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 67 |
| `GetRegion` | `CelSpriteAtlas` | `CelAtlasRegion? GetRegion(string name)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 113 |
| `GetSourceRect` | `CelSpriteAtlas` | `Vector4 GetSourceRect(string name)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 117 |
| `GetVertices` | `CelBoxShape2D` | `override IReadOnlyList<Vector2> GetVertices()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 78 |
| `GetVertices` | `CelPolygonShape2D` | `override IReadOnlyList<Vector2> GetVertices()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 140 |
| `GetVertices` | `CelShape2D` | `virtual IReadOnlyList<Vector2> GetVertices()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 41 |
| `Gravity` | `CelParticle2D` | `Vector2 Gravity` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 36 |
| `Gravity` | `CelParticleEmitter2D` | `Vector2 Gravity` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 60 |
| `Gravity` | `CelPhysicsWorld2D` | `Vector2 Gravity` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 839 |
| `HalfHeight` | `CelBoxShape2D` | `float HalfHeight` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 65 |
| `HalfHeight` | `CelCapsuleShape2D` | `float HalfHeight` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 91 |
| `HalfWidth` | `CelBoxShape2D` | `float HalfWidth` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 64 |
| `HalftoneDensity` | `CelToonMaterial` | `float HalftoneDensity` | `YamaEngine/Cel2D/CelShading2D.cs` | 47 |
| `Height` | `CelAtlasRegion` | `readonly int Height` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 30 |
| `Height` | `Rectangle2D` | `readonly float Height` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 191 |
| `Index` | `CelRenderLayer2D` | `int Index` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 17 |
| `Inertia` | `CelBody2D` | `float Inertia` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 206 |
| `Initialize` | `CelCameraFollow2D` | `void Initialize(Vector2 worldBoundsMin, Vector2 worldBoundsMax)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 68 |
| `Initialize` | `CelShading2DSystem` | `void Initialize()` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 114 |
| `Initialize` | `CelSpriteRenderer` | `void Initialize()` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 86 |
| `Intensity` | `CelLight2D` | `float Intensity` | `YamaEngine/Cel2D/CelLight2D.cs` | 35 |
| `InverseInertia` | `CelBody2D` | `float InverseInertia` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 207 |
| `InverseMass` | `CelBody2D` | `float InverseMass` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 205 |
| `IsColliding` | `CelManifold2D` | `bool IsColliding` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 348 |
| `IsConvex` | `CelPolygonShape2D` | `override bool IsConvex` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 138 |
| `IsConvex` | `CelShape2D` | `virtual bool IsConvex` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 38 |
| `IsFinished` | `CelAnimationStateMachine2D` | `bool IsFinished` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 139 |
| `IsIn` | `CelAnimationStateMachine2D` | `bool IsIn(string stateName)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 136 |
| `IsInitialized` | `CelAnimationStateMachine2D` | `bool IsInitialized` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 64 |
| `IsInitialized` | `CelSpriteRenderer` | `bool IsInitialized` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 77 |
| `IsPlaying` | `CelSkeletalAnimator2D` | `bool IsPlaying` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 306 |
| `IsSensor` | `CelBody2D` | `bool IsSensor` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 217 |
| `IsStatic` | `CelBody2D` | `bool IsStatic` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 214 |
| `IsValid` | `CelAtlasRegion` | `readonly bool IsValid` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 51 |
| `IsValid` | `CelTextureRef` | `bool IsValid` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 27 |
| `IsZero` | `Cel9SliceBorder` | `readonly bool IsZero` | `YamaEngine/Cel2D/Cel9Slice.cs` | 38 |
| `Layers` | `CelRenderLayers2D` | `IReadOnlyList<CelRenderLayer2D> Layers` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 54 |
| `Layers` | `CelScene2D` | `CelRenderLayers2D Layers` | `YamaEngine/Cel2D/CelGame2D.cs` | 20 |
| `Left` | `Cel9SliceBorder` | `readonly float Left` | `YamaEngine/Cel2D/Cel9Slice.cs` | 22 |
| `LerpAngle` | `CelMath2D` | `static float LerpAngle(float a, float b, float t)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 342 |
| `Lifetime` | `CelParticleEmitter2D` | `float Lifetime = 1.5f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 49 |
| `LightRig` | `CelRenderFrame2D` | `CelLightRig2D? LightRig` | `YamaEngine/Cel2D/CelGame2D.cs` | 170 |
| `LightRig` | `CelScene2D` | `CelLightRig2D LightRig` | `YamaEngine/Cel2D/CelGame2D.cs` | 26 |
| `Lights` | `CelLightRig2D` | `IReadOnlyList<CelLight2D> Lights` | `YamaEngine/Cel2D/CelLight2D.cs` | 159 |
| `LinearDamping` | `CelBody2D` | `float LinearDamping` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 220 |
| `LinearVelocity` | `CelBody2D` | `Vector2 LinearVelocity` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 201 |
| `LocalBounds` | `CelBoxShape2D` | `override Rectangle2D LocalBounds` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 69 |
| `LocalBounds` | `CelCapsuleShape2D` | `override Rectangle2D LocalBounds` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 95 |
| `LocalBounds` | `CelCircleShape2D` | `override Rectangle2D LocalBounds` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 51 |
| `LocalBounds` | `CelPolygonShape2D` | `override Rectangle2D LocalBounds` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 142 |
| `LocalBounds` | `CelShape2D` | `abstract Rectangle2D LocalBounds` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 29 |
| `LocalCenter` | `CelShape2D` | `virtual Vector2 LocalCenter` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 26 |
| `LocalMatrix` | `CelBone2D` | `Matrix3x2 LocalMatrix` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 34 |
| `LocalPosition` | `CelBone2D` | `Vector2 LocalPosition` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 26 |
| `LocalScale` | `CelBone2D` | `Vector2 LocalScale = Vector2.One` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 28 |
| `Loop` | `CelAnimState2D` | `bool Loop` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 14 |
| `Loop` | `CelAnimationClip` | `bool Loop` | `YamaEngine/Cel2D/CelShading2D.cs` | 136 |
| `Loop` | `CelBoneTrack2D` | `bool Loop` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 215 |
| `Loop` | `CelParticleEmitter2D` | `bool Loop = true` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 65 |
| `Loop` | `CelSkeletalClip2D` | `bool Loop = true` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 260 |
| `Mass` | `CelBody2D` | `float Mass` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 204 |
| `Material` | `CelSpriteData` | `CelToonMaterial Material` | `YamaEngine/Cel2D/CelShading2D.cs` | 107 |
| `MaxDeltaTime` | `CelGame2D` | `float MaxDeltaTime` | `YamaEngine/Cel2D/CelGame2D.cs` | 190 |
| `MaxLife` | `CelParticle2D` | `float MaxLife` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 27 |
| `MaxParticles` | `CelParticleSystem2D` | `int MaxParticles` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 82 |
| `Mode` | `CelSpriteSorter2D` | `CelSortMode2D Mode` | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 30 |
| `Name` | `CelAnimState2D` | `string Name` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 12 |
| `Name` | `CelAnimationClip` | `string Name` | `YamaEngine/Cel2D/CelShading2D.cs` | 135 |
| `Name` | `CelAtlasRegion` | `readonly string Name` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 24 |
| `Name` | `CelBody2D` | `string Name` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 196 |
| `Name` | `CelBone2D` | `string Name = "Bone"` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 24 |
| `Name` | `CelRenderLayer2D` | `string Name` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 14 |
| `Name` | `CelScene2D` | `string Name` | `YamaEngine/Cel2D/CelGame2D.cs` | 14 |
| `Name` | `CelSkeletalClip2D` | `string Name = "Clip"` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 259 |
| `Normal` | `CelManifold2D` | `Vector2 Normal` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 345 |
| `NormalizedTime` | `CelAnimationPlayer` | `float NormalizedTime` | `YamaEngine/Cel2D/CelShading2D.cs` | 181 |
| `OnContact` | `CelPhysicsWorld2D` | `event Action<CelManifold2D>? OnContact` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 852 |
| `OnContactBegin` | `CelPhysicsWorld2D` | `event Action<CelManifold2D>? OnContactBegin` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 853 |
| `OnContactEnd` | `CelPhysicsWorld2D` | `event Action<CelManifold2D>? OnContactEnd` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 854 |
| `OnSceneChanged` | `CelGame2D` | `event Action<CelScene2D>? OnSceneChanged` | `YamaEngine/Cel2D/CelGame2D.cs` | 192 |
| `Opacity` | `CelRenderLayer2D` | `float Opacity` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 23 |
| `OutlineColor` | `CelToonMaterial` | `Vector4 OutlineColor` | `YamaEngine/Cel2D/CelShading2D.cs` | 35 |
| `OutlineWidth` | `CelToonMaterial` | `float OutlineWidth` | `YamaEngine/Cel2D/CelShading2D.cs` | 38 |
| `ParentIndex` | `CelBone2D` | `int ParentIndex = -1` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 25 |
| `ParticleMaterial` | `CelScene2D` | `CelToonMaterial? ParticleMaterial` | `YamaEngine/Cel2D/CelGame2D.cs` | 50 |
| `ParticleSprites` | `CelRenderFrame2D` | `List<CelSpriteData> ParticleSprites` | `YamaEngine/Cel2D/CelGame2D.cs` | 177 |
| `ParticleTexturePath` | `CelScene2D` | `string ParticleTexturePath` | `YamaEngine/Cel2D/CelGame2D.cs` | 47 |
| `Particles` | `CelParticleSystem2D` | `IReadOnlyList<CelParticle2D> Particles` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 87 |
| `Particles` | `CelRenderLayer2D` | `List<CelParticle2D> Particles` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 35 |
| `Particles` | `CelScene2D` | `CelParticleSystem2D Particles` | `YamaEngine/Cel2D/CelGame2D.cs` | 44 |
| `Pause` | `CelAnimationPlayer` | `void Pause()` | `YamaEngine/Cel2D/CelShading2D.cs` | 198 |
| `Pause` | `CelSkeletalAnimator2D` | `void Pause()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 317 |
| `Paused` | `CelScene2D` | `bool Paused` | `YamaEngine/Cel2D/CelGame2D.cs` | 56 |
| `Physics` | `CelScene2D` | `CelPhysicsWorld2D Physics` | `YamaEngine/Cel2D/CelGame2D.cs` | 29 |
| `Pivot` | `CelSpriteData` | `Vector2 Pivot` | `YamaEngine/Cel2D/CelShading2D.cs` | 91 |
| `Play` | `CelAnimationPlayer` | `void Play(CelAnimationClip clip)` | `YamaEngine/Cel2D/CelShading2D.cs` | 183 |
| `Play` | `CelSkeletalAnimator2D` | `void Play(CelSkeletalClip2D clip, bool restart = true)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 309 |
| `PlaybackSpeed` | `CelAnimationClip` | `float PlaybackSpeed` | `YamaEngine/Cel2D/CelShading2D.cs` | 137 |
| `PlaybackSpeed` | `CelSkeletalClip2D` | `float PlaybackSpeed = 1f` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 261 |
| `Player` | `CelAnimationStateMachine2D` | `CelAnimationPlayer Player` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 55 |
| `Player` | `CelSpriteData` | `CelAnimationPlayer? Player` | `YamaEngine/Cel2D/CelShading2D.cs` | 110 |
| `Point` | `CelContact2D` | `readonly Vector2 Point` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 330 |
| `PolygonPolygon` | `CelCollision2D` | `static bool PolygonPolygon(CelBody2D a, CelBody2D b, out Vector2 normal, out float depth, out Vector2 point)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 443 |
| `Position` | `Cel2DCamera` | `Vector2 Position` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 72 |
| `Position` | `CelBody2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 199 |
| `Position` | `CelBoneKeyframe2D` | `readonly Vector2 Position` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 198 |
| `Position` | `CelBoneLocalTransform` | `readonly Vector2 Position` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 40 |
| `Position` | `CelCameraFollow2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 16 |
| `Position` | `CelDrawItem` | `Vector2 Position` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 25 |
| `Position` | `CelLight2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelLight2D.cs` | 44 |
| `Position` | `CelParticle2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 24 |
| `Position` | `CelQuad2D` | `readonly Vector2 Position` | `YamaEngine/Cel2D/Cel9Slice.cs` | 45 |
| `Position` | `CelSkinVertex2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 160 |
| `Position` | `CelSpriteData` | `Vector2 Position` | `YamaEngine/Cel2D/CelShading2D.cs` | 85 |
| `Position` | `Rectangle2D` | `Vector2 Position` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 209 |
| `PositionCorrection` | `CelPhysicsWorld2D` | `float PositionCorrection` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 845 |
| `Projection` | `CelRenderFrame2D` | `Matrix4x4 Projection` | `YamaEngine/Cel2D/CelGame2D.cs` | 174 |
| `QuantizeBands` | `CelParticleSystem2D` | `int QuantizeBands` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 85 |
| `Radius` | `CelCapsuleShape2D` | `float Radius` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 90 |
| `Radius` | `CelCircleShape2D` | `float Radius` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 47 |
| `Radius` | `CelLight2D` | `float Radius` | `YamaEngine/Cel2D/CelLight2D.cs` | 47 |
| `Raycast` | `CelPhysicsWorld2D` | `CelBody2D? Raycast(Vector2 origin, Vector2 direction, float maxDistance, out Vector2 hitPoint, out float hitDistance)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 1004 |
| `RecomputeMass` | `CelBody2D` | `void RecomputeMass()` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 236 |
| `Rectangle2D` | `Rectangle2D` | `Rectangle2D(float x, float y, float width, float height)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 193 |
| `Rectangle2D` | `Rectangle2D` | `Rectangle2D(Vector2 position, Vector2 size)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 201 |
| `Regions` | `CelSpriteAtlas` | `IReadOnlyList<CelAtlasRegion> Regions` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 86 |
| `Remove` | `CelLightRig2D` | `void Remove(CelLight2D light)` | `YamaEngine/Cel2D/CelLight2D.cs` | 163 |
| `RemoveBody` | `CelPhysicsWorld2D` | `void RemoveBody(CelBody2D body)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 868 |
| `RemoveLayer` | `CelRenderLayers2D` | `bool RemoveLayer(string name)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 87 |
| `RestartOnEnter` | `CelAnimTransition2D` | `bool RestartOnEnter` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 39 |
| `Restitution` | `CelBody2D` | `float Restitution` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 211 |
| `Resume` | `CelAnimationPlayer` | `void Resume()` | `YamaEngine/Cel2D/CelShading2D.cs` | 199 |
| `Resume` | `CelSkeletalAnimator2D` | `void Resume()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 318 |
| `Right` | `Cel9SliceBorder` | `readonly float Right` | `YamaEngine/Cel2D/Cel9Slice.cs` | 24 |
| `RimColor` | `CelToonMaterial` | `Vector4 RimColor` | `YamaEngine/Cel2D/CelShading2D.cs` | 41 |
| `RimIntensity` | `CelToonMaterial` | `float RimIntensity` | `YamaEngine/Cel2D/CelShading2D.cs` | 44 |
| `Rotation` | `CelBody2D` | `float Rotation` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 200 |
| `Rotation` | `CelBoneKeyframe2D` | `readonly float Rotation` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 199 |
| `Rotation` | `CelBoneLocalTransform` | `readonly float Rotation` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 41 |
| `Rotation` | `CelDrawItem` | `float Rotation` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 27 |
| `Rotation` | `CelParticle2D` | `float Rotation` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 31 |
| `RotationSpeed` | `CelParticle2D` | `float RotationSpeed` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 32 |
| `RotationSpeed` | `CelParticleEmitter2D` | `float RotationSpeed = 0f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 62 |
| `SRV` | `CelTextureRef` | `readonly RHIDescriptorHandle SRV` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 25 |
| `Sample` | `CelBoneTrack2D` | `CelBoneLocalTransform Sample(float time)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 226 |
| `Sample` | `CelSkeletalClip2D` | `CelPose2D Sample(float time, int boneCount)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 285 |
| `Scale` | `CelBoneKeyframe2D` | `readonly Vector2 Scale` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 200 |
| `Scale` | `CelBoneLocalTransform` | `readonly Vector2 Scale` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 42 |
| `ScreenToWorld` | `Cel2DCamera` | `Vector2 ScreenToWorld(Vector2 screen)` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 88 |
| `Segment` | `CelCapsuleShape2D` | `(Vector2 A, Vector2 B) Segment(float halfHeightOverride = float.NaN)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 114 |
| `Separation` | `CelContact2D` | `readonly float Separation` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 331 |
| `SetPose` | `CelSkeleton2D` | `void SetPose(in CelPose2D pose)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 100 |
| `SetScene` | `CelGame2D` | `void SetScene(CelScene2D scene)` | `YamaEngine/Cel2D/CelGame2D.cs` | 194 |
| `SetStatic` | `CelBody2D` | `void SetStatic(bool isStatic)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 278 |
| `SetTransform` | `CelPose2D` | `void SetTransform(int boneIndex, Vector2 pos, float rot, Vector2 scale)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 65 |
| `SetVertices` | `CelPolygonShape2D` | `void SetVertices(IEnumerable<Vector2> vertices)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 129 |
| `ShadowTint` | `CelToonMaterial` | `Vector4 ShadowTint` | `YamaEngine/Cel2D/CelShading2D.cs` | 32 |
| `Shake` | `CelCameraFollow2D` | `void Shake(float strength, float duration)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 150 |
| `ShakeDuration` | `CelCameraFollow2D` | `float ShakeDuration` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 52 |
| `ShakeRemaining` | `CelCameraFollow2D` | `float ShakeRemaining` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 49 |
| `ShakeStrength` | `CelCameraFollow2D` | `float ShakeStrength` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 46 |
| `Shape` | `CelBody2D` | `CelShape2D Shape` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 197 |
| `Shape` | `CelParticleEmitter2D` | `CelEmitShape2D Shape = CelEmitShape2D.Point` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 63 |
| `ShapeType` | `CelBoxShape2D` | `override CelShapeType2D ShapeType` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 67 |
| `ShapeType` | `CelCapsuleShape2D` | `override CelShapeType2D ShapeType` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 93 |
| `ShapeType` | `CelCircleShape2D` | `override CelShapeType2D ShapeType` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 49 |
| `ShapeType` | `CelPolygonShape2D` | `override CelShapeType2D ShapeType` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 136 |
| `ShapeType` | `CelShape2D` | `abstract CelShapeType2D ShapeType` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 23 |
| `Size` | `CelAtlasRegion` | `readonly Vector2 Size` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 57 |
| `Size` | `CelDrawItem` | `Vector2 Size` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 26 |
| `Size` | `CelQuad2D` | `readonly Vector2 Size` | `YamaEngine/Cel2D/Cel9Slice.cs` | 46 |
| `Size` | `CelSpriteData` | `Vector2 Size` | `YamaEngine/Cel2D/CelShading2D.cs` | 94 |
| `Size` | `CelTextureRef` | `readonly Vector2 Size` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 26 |
| `Size` | `Rectangle2D` | `Vector2 Size` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 210 |
| `Slop` | `CelPhysicsWorld2D` | `float Slop` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 848 |
| `Smoothing` | `CelCameraFollow2D` | `float Smoothing` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 25 |
| `SnapOnStart` | `CelCameraFollow2D` | `bool SnapOnStart` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 43 |
| `SnapToTarget` | `CelCameraFollow2D` | `void SnapToTarget()` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 176 |
| `Sorter` | `CelScene2D` | `CelSpriteSorter2D Sorter` | `YamaEngine/Cel2D/CelGame2D.cs` | 35 |
| `SourceRect` | `CelAnimationFrame` | `Vector4 SourceRect` | `YamaEngine/Cel2D/CelShading2D.cs` | 117 |
| `SourceRect` | `CelAtlasRegion` | `readonly Vector4 SourceRect` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 60 |
| `SourceRect` | `CelQuad2D` | `readonly Vector4 SourceRect` | `YamaEngine/Cel2D/Cel9Slice.cs` | 49 |
| `SourceRect` | `CelSpriteData` | `Vector4 SourceRect` | `YamaEngine/Cel2D/CelShading2D.cs` | 88 |
| `Speed` | `CelAnimState2D` | `float Speed` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 15 |
| `Spread` | `CelParticleEmitter2D` | `float Spread = 0f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 59 |
| `Sprites` | `CelRenderLayer2D` | `List<CelSpriteData> Sprites` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 32 |
| `Sprites` | `CelScene2D` | `List<CelSpriteData> Sprites` | `YamaEngine/Cel2D/CelGame2D.cs` | 38 |
| `Sprites` | `CelSpriteBatch2D` | `List<CelSpriteData> Sprites` | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 119 |
| `StartColor` | `CelParticle2D` | `Vector4 StartColor` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 34 |
| `StartColor` | `CelParticleEmitter2D` | `Vector4 StartColor = Vector4.One` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 54 |
| `StartSize` | `CelParticle2D` | `float StartSize` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 29 |
| `StartSize` | `CelParticleEmitter2D` | `float StartSize = 8f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 52 |
| `StartSpeed` | `CelParticleEmitter2D` | `float StartSpeed = 60f` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 50 |
| `State` | `CelAnimationPlayer` | `CelPlaybackState State` | `YamaEngine/Cel2D/CelShading2D.cs` | 179 |
| `Stop` | `CelAnimationPlayer` | `void Stop()` | `YamaEngine/Cel2D/CelShading2D.cs` | 191 |
| `Stop` | `CelSkeletalAnimator2D` | `void Stop()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 316 |
| `SubSteps` | `CelPhysicsWorld2D` | `int SubSteps` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 842 |
| `Tag` | `CelBody2D` | `object? Tag` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 226 |
| `Target` | `CelCameraFollow2D` | `Vector2 Target` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 13 |
| `Test` | `CelCollision2D` | `static bool Test(CelBody2D a, CelBody2D b, out CelManifold2D manifold)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 531 |
| `TextureKey` | `CelSpriteBatch2D` | `object? TextureKey` | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 116 |
| `TexturePath` | `CelSpriteData` | `string TexturePath` | `YamaEngine/Cel2D/CelShading2D.cs` | 82 |
| `Time` | `CelBoneKeyframe2D` | `readonly float Time` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 197 |
| `Time` | `CelRenderFrame2D` | `float Time` | `YamaEngine/Cel2D/CelGame2D.cs` | 171 |
| `Time` | `CelScene2D` | `float Time` | `YamaEngine/Cel2D/CelGame2D.cs` | 53 |
| `Time` | `CelSkeletalAnimator2D` | `float Time` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 307 |
| `Tint` | `CelSpriteData` | `Vector4 Tint` | `YamaEngine/Cel2D/CelShading2D.cs` | 101 |
| `ToSprite` | `Cel9SliceBuilder` | `static CelSpriteData ToSprite(string texturePath, in CelQuad2D quad, CelToonMaterial? material = null)` | `YamaEngine/Cel2D/Cel9Slice.cs` | 142 |
| `ToSpriteData` | `CelParticleSystem2D` | `List<CelSpriteData> ToSpriteData(string texturePath, CelToonMaterial? baseMaterial = null)` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 192 |
| `ToState` | `CelAnimTransition2D` | `string ToState` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 33 |
| `Top` | `Cel9SliceBorder` | `readonly float Top` | `YamaEngine/Cel2D/Cel9Slice.cs` | 23 |
| `Torque` | `CelBody2D` | `float Torque` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 224 |
| `TransformPoint` | `CelSkeleton2D` | `Vector2 TransformPoint(int boneIndex, Vector2 localPoint)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 141 |
| `Transforms` | `CelPose2D` | `readonly CelBoneLocalTransform[] Transforms` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 54 |
| `TriggerKey` | `CelAnimTransition2D` | `string? TriggerKey` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 42 |
| `TryGetRegion` | `CelSpriteAtlas` | `bool TryGetRegion(string name, out CelAtlasRegion region)` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 121 |
| `Type` | `CelLight2D` | `CelLightType2D Type` | `YamaEngine/Cel2D/CelLight2D.cs` | 29 |
| `Update` | `CelAnimationPlayer` | `Vector4 Update(float deltaTime)` | `YamaEngine/Cel2D/CelShading2D.cs` | 202 |
| `Update` | `CelAnimationStateMachine2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 95 |
| `Update` | `CelCameraFollow2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 80 |
| `Update` | `CelGame2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelGame2D.cs` | 200 |
| `Update` | `CelParticleSystem2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 161 |
| `Update` | `CelPhysicsWorld2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 882 |
| `Update` | `CelScene2D` | `void Update(float deltaTime)` | `YamaEngine/Cel2D/CelGame2D.cs` | 106 |
| `Update` | `CelShading2DSystem` | `void Update(float deltaTime, IEnumerable<CelSpriteData> sprites)` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 117 |
| `Update` | `CelSkeletalAnimator2D` | `CelPose2D? Update(float deltaTime, int boneCount)` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 321 |
| `UseDeadZone` | `CelCameraFollow2D` | `bool UseDeadZone` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 34 |
| `Velocity` | `CelParticle2D` | `Vector2 Velocity` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 25 |
| `Vertices` | `CelPolygonShape2D` | `IReadOnlyList<Vector2> Vertices` | `YamaEngine/Cel2D/CelPhysics2D.cs` | 127 |
| `Viewport` | `CelRenderFrame2D` | `Vector2 Viewport` | `YamaEngine/Cel2D/CelGame2D.cs` | 173 |
| `ViewportSize` | `Cel2DCamera` | `Vector2 ViewportSize` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 40 |
| `ViewportSize` | `CelCameraFollow2D` | `Vector2 ViewportSize` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 19 |
| `Visible` | `CelRenderLayer2D` | `bool Visible` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 20 |
| `VisibleUpTo` | `CelRenderLayers2D` | `IEnumerable<CelSpriteData> VisibleUpTo(string layerName)` | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 138 |
| `Weight` | `CelSkinWeight2D` | `readonly float Weight` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 149 |
| `Width` | `CelAtlasRegion` | `readonly int Width` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 29 |
| `Width` | `Rectangle2D` | `readonly float Width` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 190 |
| `WorldBounds` | `CelCameraFollow2D` | `Rectangle2D WorldBounds` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 40 |
| `WorldMatrix` | `CelBone2D` | `Matrix3x2 WorldMatrix = Matrix3x2.Identity` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 31 |
| `WorldToScreen` | `Cel2DCamera` | `Vector2 WorldToScreen(Vector2 world)` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 79 |
| `X` | `CelAtlasRegion` | `readonly int X` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 27 |
| `X` | `Rectangle2D` | `readonly float X` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 188 |
| `Y` | `CelAtlasRegion` | `readonly int Y` | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 28 |
| `Y` | `Rectangle2D` | `readonly float Y` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 189 |
| `Z` | `CelDrawItem` | `float Z` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 28 |
| `Z` | `CelSpriteData` | `float Z` | `YamaEngine/Cel2D/CelShading2D.cs` | 104 |
| `Zoom` | `Cel2DCamera` | `float Zoom` | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 46 |
| `Zoom` | `CelCameraFollow2D` | `float Zoom` | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 22 |
| `Zoom` | `CelRenderFrame2D` | `float Zoom` | `YamaEngine/Cel2D/CelGame2D.cs` | 172 |
| `new` | `CelBoneTrack2D` | `readonly List<CelBoneKeyframe2D> Keyframes = new()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 214 |
| `new` | `CelParticleEmitter2D` | `Vector4 EndColor = new(1f, 1f, 1f, 0f)` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 55 |
| `new` | `CelParticleEmitter2D` | `Vector2 ShapeRadius = new(0f, 0f);   // Circle=半径, Box=半宽高, Line=半长` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 64 |
| `new` | `CelScene2D` | `Cel2DCamera Camera = new()` | `YamaEngine/Cel2D/CelGame2D.cs` | 23 |
| `new` | `CelSkeletalClip2D` | `readonly List<CelBoneTrack2D> Tracks = new()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 262 |
| `new` | `CelSkinVertex2D` | `readonly List<CelSkinWeight2D> Weights = new()` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 161 |
| `rgba` | `CelDrawItem` | `Vector4 Color;       // 色调 rgba` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 30 |
| `rgba` | `CelInstance` | `Vector4 Color;     // 色调 rgba` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 43 |
| `v1` | `CelDrawItem` | `Vector4 UvRect;      // u0,v0,u1,v1` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 29 |
| `v1` | `CelInstance` | `Vector4 UvRect;    // u0,v0,u1,v1` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 42 |
| `x` | `CelFrameCB` | `Vector4 Viewport;      // 16 字节: x=屏宽, y=屏高, z=时间, w=保留` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 52 |
| `x` | `CelFrameCB` | `Vector4 Texel;         // 16 字节: x=1/texW, y=1/texH, z=保留, w=保留` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 53 |
| `x` | `CelInstance` | `Vector4 Shading;   // x=色阶, y=描边宽, z=边缘光, w=网点` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 44 |
| `y` | `CelInstance` | `Vector4 PosSize;   // x,y=中心; z,w=尺寸` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 41 |
| `字节` | `CelFrameCB` | `Matrix4x4 Proj;        // 64 字节` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 51 |
| `已存活时间` | `CelParticle2D` | `float Life;          // 已存活时间` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 26 |
| `弧度` | `CelBone2D` | `float LocalRotation;      // 弧度` | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 27 |
| `当前尺寸` | `CelParticle2D` | `float Size;          // 当前尺寸` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 28 |
| `当前颜色` | `CelParticle2D` | `Vector4 Color;       // 当前颜色` | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 33 |
| `描边宽度` | `CelDrawItem` | `float OutlineWidth;  // 描边宽度(纹素)` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 32 |
| `网点密度` | `CelDrawItem` | `float Halftone;      // 网点密度(0=关)` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 34 |
| `赛璐璐量化色阶` | `CelDrawItem` | `float BandCount;     // 赛璐璐量化色阶` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 31 |
| `边缘光强度` | `CelDrawItem` | `float RimIntensity;  // 边缘光强度` | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 33 |
