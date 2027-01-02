// SceneCpuGBufferFrameSource.cs — 高级光照链的生产级 CPU G-Buffer 帧源
//
// 背景：AdvancedLightingBridge 把 ReSTIR → SVGF 收敛成可观测的 CPU 接线点，
// AdvancedLightingFrameDriver 把「主循环调用」接进 RenderScene，但
// IAdvancedLightingFrameSource 一直没有生产实现：主循环每帧调 DriveAdvancedLighting()，
// 却拿不到任何 G-Buffer，整条链空转。本文件把原型补成完整的模块实现：
//   * 从 IRenderScene 的真实 CPU 几何（EditableMesh / 资产解析器）、RenderLight
//     与 CameraData 取数，不读 GPU 缓冲、不伪造数组、不合成测量值；
//   * 真正的软件光栅化：世界变换 → 齐次裁剪空间 → 近平面 Sutherland-Hodgman 裁剪
//     → 透视除法 → 屏幕包围盒 → 重心/边缘函数逐像素 → 透视校正属性插值 + Z 缓冲；
//   * 真实时序数据：缓存上一帧 ViewProj 与每个网格的 WorldMatrix，用重投影差
//     生成逐像素 motion vector，供 ReSTIR 时序复用与 SVGF 历史重投影消费；
//   * 全部状态可观察（CpuGBufferFrameStats / Describe），纯 CPU 可回归。
//
// 口径：这是 CPU 侧 G-Buffer 生成，不是 GPU 回读，也不等于 L4 真机出图/帧时间基线。
// 没有 CPU 几何来源的 RenderMesh 会被显式计入 UnresolvedMeshes 并跳过，
// 绝不用占位像素或合成法线冒充一帧场景。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using YamaEngine.Modeling;

namespace YamaEngine.Rendering;

/// <summary>
/// 主循环逐帧喂入真实场景/相机数据的帧源契约。
/// 由 SceneRendererReal.RenderScene 在 DriveAdvancedLighting 之前调用。
/// </summary>
public interface ISceneDrivenFrameSource
{
    void CaptureFrame(IRenderScene? scene, in CameraData camera);
}

/// <summary>CPU G-Buffer 一帧的真实生成统计（可观察诊断，不是性能测量）。</summary>
public sealed class CpuGBufferFrameStats
{
    /// <summary>累计 CaptureFrame 次数。</summary>
    public int FrameIndex { get; internal set; }

    /// <summary>本帧成功参与光栅化的三角形数（含裁剪后扇形展开）。</summary>
    public int RasterizedTriangles { get; internal set; }

    /// <summary>被近平面完全裁掉的三角形数。</summary>
    public int NearClippedTriangles { get; internal set; }

    /// <summary>屏幕面积退化（含零/负面积）被跳过的三角形数。</summary>
    public int DegenerateTriangles { get; internal set; }

    /// <summary>无法取得 CPU 几何而跳过的 RenderMesh 数（不伪造）。</summary>
    public int UnresolvedMeshes { get; internal set; }

    /// <summary>通过 Z 测试写入 G-Buffer 的像素数。</summary>
    public int CoveredPixels { get; internal set; }

    /// <summary>本帧光源数。</summary>
    public int LightCount { get; internal set; }

    /// <summary>是否存在上一帧相机/世界矩阵历史（决定 motion vector 是否有效）。</summary>
    public bool HasHistory { get; internal set; }

    /// <summary>最近一次光栅化的视口尺寸。</summary>
    public int Width { get; internal set; }
    public int Height { get; internal set; }

    public string Describe()
    {
        return "frame=" + FrameIndex.ToString(CultureInfo.InvariantCulture) +
               " size=" + Width.ToString(CultureInfo.InvariantCulture) + "x" +
               Height.ToString(CultureInfo.InvariantCulture) +
               " tris=" + RasterizedTriangles.ToString(CultureInfo.InvariantCulture) +
               " nearClipped=" + NearClippedTriangles.ToString(CultureInfo.InvariantCulture) +
               " degenerate=" + DegenerateTriangles.ToString(CultureInfo.InvariantCulture) +
               " unresolved=" + UnresolvedMeshes.ToString(CultureInfo.InvariantCulture) +
               " covered=" + CoveredPixels.ToString(CultureInfo.InvariantCulture) +
               " lights=" + LightCount.ToString(CultureInfo.InvariantCulture) +
               " history=" + (HasHistory ? "1" : "0");
    }
}

/// <summary>
/// 生产级 IAdvancedLightingFrameSource：把场景 CPU 几何、光源与相机光栅化成
/// 一帧 G-Buffer（法线 / 世界位置 / 深度 / 运动矢量）并送进高级光照链。
/// 不持有 RHIDevice / RHICommandList，纯 CPU 确定性。
/// </summary>
public sealed class SceneCpuGBufferFrameSource : IAdvancedLightingFrameSource, ISceneDrivenFrameSource
{
    /// <summary>裁剪空间的最小 w，低于此值视为在近平面之后，需要裁剪。</summary>
    private const float NearW = 1e-5f;

    /// <summary>边缘函数/面积判定的最小屏幕面积（像素平方）。</summary>
    private const float MinTriangleArea = 1e-6f;

    /// <summary>背景像素深度（远平面），Z 测试取更小值。</summary>
    private const float FarDepth = 1f;

    private readonly Func<string, EditableMesh?>? _meshResolver;
    private readonly Dictionary<object, Matrix4x4> _prevWorld = new();
    private readonly CpuGBufferFrameStats _stats = new();

    private IRenderScene? _scene;
    private CameraData? _camera;
    private Matrix4x4 _viewProj;
    private Matrix4x4 _prevViewProj;
    private bool _hasHistory;

    /// <summary>本帧光栅化统计快照。</summary>
    public CpuGBufferFrameStats Stats => _stats;

    /// <summary>
    /// meshResolver 可选：把 RenderMesh.MeshAssetPath 解析成真实 CPU 网格。
    /// 未提供时只光栅化 RenderSceneSnapshot.SkinnedMeshes 携带的 EditableMesh，
    /// 其余网格计入 UnresolvedMeshes 而不伪造。
    /// </summary>
    public SceneCpuGBufferFrameSource(Func<string, EditableMesh?>? meshResolver = null)
    {
        _meshResolver = meshResolver;
    }

    /// <summary>由主循环每帧调用：登记真实场景与相机，并推进时序历史。</summary>
    public void CaptureFrame(IRenderScene? scene, in CameraData camera)
    {
        // 上一帧历史：仅当上一帧确实登记过相机才有效。
        if (_camera != null)
        {
            _prevViewProj = _viewProj;
            _hasHistory = true;
        }

        _scene = scene;
        _camera = camera;
        _viewProj = camera?.ViewProjMatrix ?? Matrix4x4.Identity;
        _stats.FrameIndex++;
        _stats.HasHistory = _hasHistory;
    }

    /// <summary>
    /// 生成一帧 G-Buffer。返回 null 表示尚未 CaptureFrame 或尺寸非法；
    /// 返回非 null 时所有数组长度严格为 width*height，空像素 depth=1 表示背景。
    /// </summary>
    public AdvancedLightingFrameInput? GetFrame(int width, int height)
    {
        if (_camera == null || width <= 0 || height <= 0) return null;
        long count = (long)width * height;
        if (count > 16_777_216) return null; // 与 AdvancedLightingFrameInput.Validate 同上限
        int n = (int)count;

        var input = new AdvancedLightingFrameInput
        {
            Width = width,
            Height = height,
            Normals = new Vector3[n],
            WorldPositions = new Vector3[n],
            Depth = new float[n],
            MotionVectors = new Vector2[n],
            Lights = BuildGpuLights(_scene),
        };
        for (int i = 0; i < n; i++) input.Depth[i] = FarDepth;

        var depthBuffer = input.Depth; // Z 缓冲直接复用输出数组，避免两份状态漂移
        _stats.Width = width;
        _stats.Height = height;
        _stats.LightCount = input.Lights.Length;
        _stats.RasterizedTriangles = 0;
        _stats.NearClippedTriangles = 0;
        _stats.DegenerateTriangles = 0;
        _stats.UnresolvedMeshes = 0;
        _stats.CoveredPixels = 0;
        _stats.HasHistory = _hasHistory;

        if (_scene != null) RasterizeScene(_scene, input, depthBuffer, width, height);

        int covered = 0;
        for (int i = 0; i < n; i++)
            if (depthBuffer[i] < FarDepth) covered++;
        _stats.CoveredPixels = covered;
        return input;
    }

    /// <summary>登记口径的可观察诊断文本（不是性能测量）。</summary>
    public string Describe() => _stats.Describe();

    // ══════════════════════════════════════════════════════════════
    //  光源 / 几何收集
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// RenderLight → GPULight。LightType 与 ReSTIR 的 (LightType)light.Type 一致：
    /// Directional=0 / Point=1 / Spot=2；未知类型按 Point 处理并保留原始字段名可查。
    /// </summary>
    private static GPULight[] BuildGpuLights(IRenderScene? scene)
    {
        var lights = scene?.Lights;
        if (lights == null || lights.Count == 0) return Array.Empty<GPULight>();
        int count = Math.Min(lights.Count, 4096); // 与 Validate 的上限一致
        var result = new GPULight[count];
        for (int i = 0; i < count; i++)
        {
            var l = lights[i];
            if (l == null) { result[i] = default; continue; }

            var world = l.WorldMatrix;
            // 行向量约定：光源照射方向为世界矩阵 Z 轴的反向（-Z），
            // 与渲染器 _currentLightDirection 的朝向约定一致；退化矩阵回退到 -Z。
            Vector3 direction = -Vector3.UnitZ;
            var candidate = Vector3.TransformNormal(Vector3.UnitZ, world);
            if (candidate.LengthSquared() > 1e-12f) direction = -Vector3.Normalize(candidate);

            int type = l.LightType switch
            {
                "Directional" => 0,
                "Point" => 1,
                "Spot" => 2,
                _ => 1,
            };
            result[i] = new GPULight
            {
                Position = world.Translation,
                Range = Math.Max(0f, l.Range),
                Direction = direction,
                SpotAngle = type == 2 ? MathF.PI * 0.25f : 0f,
                Color = l.Color,
                Intensity = Math.Max(0f, l.Intensity),
                Type = type,
                CastShadows = l.CastsShadows ? 1 : 0,
            };
        }
        return result;
    }

    private void RasterizeScene(IRenderScene scene, AdvancedLightingFrameInput input,
        float[] depthBuffer, int width, int height)
    {
        // 1) RenderSceneSnapshot.SkinnedMeshes 自带真实 CPU 网格与 WorldMatrix。
        if (scene is RenderSceneSnapshot snapshot && snapshot.SkinnedMeshes != null)
        {
            foreach (var skinned in snapshot.SkinnedMeshes)
            {
                if (skinned == null || !skinned.IsVisible || skinned.Mesh == null) continue;
                var key = (object)skinned;
                var prev = _hasHistory && _prevWorld.TryGetValue(key, out var pw) ? pw : skinned.WorldMatrix;
                RasterizeMesh(skinned.Mesh, skinned.WorldMatrix, prev, input, depthBuffer, width, height);
                _prevWorld[key] = skinned.WorldMatrix;
            }
        }

        // 2) 普通 RenderMesh 只有 RHI 缓冲句柄，必须有 CPU 网格解析器才能取真实几何。
        if (scene.Meshes != null)
        {
            foreach (var mesh in scene.Meshes)
            {
                if (mesh == null || !mesh.IsVisible) continue;
                EditableMesh? cpu = _meshResolver?.Invoke(mesh.MeshAssetPath);
                if (cpu == null) { _stats.UnresolvedMeshes++; continue; }
                var key = (object)mesh;
                var prev = _hasHistory && _prevWorld.TryGetValue(key, out var pw) ? pw : mesh.WorldMatrix;
                RasterizeMesh(cpu, mesh.WorldMatrix, prev, input, depthBuffer, width, height);
                _prevWorld[key] = mesh.WorldMatrix;
            }
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  软件光栅化
    // ══════════════════════════════════════════════════════════════

    /// <summary>裁剪空间顶点：齐次坐标 + 需透视校正插值的属性。</summary>
    private struct ClipVertex
    {
        public Vector4 Clip;
        public Vector3 World;
        public Vector3 Normal;
        public Vector3 PrevWorld;
    }

    private void RasterizeMesh(EditableMesh mesh, Matrix4x4 world, Matrix4x4 prevWorld,
        AdvancedLightingFrameInput input, float[] depthBuffer, int width, int height)
    {
        int vertexCount = mesh.Vertices?.Count ?? 0;
        if (vertexCount == 0 || mesh.Faces == null || mesh.Faces.Count == 0) return;

        bool hasNormals = mesh.Normals != null && mesh.Normals.Count >= vertexCount;
        // 行向量约定：法线按世界矩阵的逆转置等价形式（Vector3.TransformNormal(v, Inverse(world))）变换。
        bool normalMatrixOk = Matrix4x4.Invert(world, out var invWorld);

        var clipVerts = new ClipVertex[vertexCount];
        for (int i = 0; i < vertexCount; i++)
        {
            var local = mesh.Vertices![i];
            var wp = Vector3.Transform(local, world);
            var wpPrev = Vector3.Transform(local, prevWorld);
            Vector3 normal = Vector3.UnitZ;
            if (hasNormals)
            {
                var ln = mesh.Normals![i];
                if (normalMatrixOk)
                {
                    var wn = Vector3.TransformNormal(ln, invWorld);
                    if (wn.LengthSquared() > 1e-12f) normal = Vector3.Normalize(wn);
                }
                else if (ln.LengthSquared() > 1e-12f)
                {
                    normal = Vector3.Normalize(ln);
                }
            }
            clipVerts[i] = new ClipVertex
            {
                Clip = Vector4.Transform(new Vector4(wp, 1f), _viewProj),
                World = wp,
                Normal = normal,
                PrevWorld = wpPrev,
            };
        }

        foreach (var face in mesh.Faces)
        {
            if (!face.IsValidFor(vertexCount)) { _stats.DegenerateTriangles++; continue; }
            var poly = ClipNearPlane(new[]
            {
                clipVerts[face.A], clipVerts[face.B], clipVerts[face.C]
            });
            if (poly == null) { _stats.NearClippedTriangles++; continue; }

            // 近平面裁剪可能产出四边形，按扇形拆成三角形。
            for (int k = 1; k + 1 < poly.Length; k++)
                RasterizeTriangle(poly[0], poly[k], poly[k + 1], input, depthBuffer, width, height);
        }
    }

    /// <summary>
    /// Sutherland-Hodgman：对 w >= NearW 半空间裁剪，属性在线性齐次空间插值
    /// （透视除法之后仍保持正确，因为裁剪在齐次空间完成）。
    /// 返回 null 表示三角形完全在近平面之后。
    /// </summary>
    private static ClipVertex[]? ClipNearPlane(ClipVertex[] tri)
    {
        var poly = new List<ClipVertex>(4);
        for (int i = 0; i < tri.Length; i++)
        {
            var a = tri[i];
            var b = tri[(i + 1) % tri.Length];
            bool aIn = a.Clip.W >= NearW;
            bool bIn = b.Clip.W >= NearW;
            if (aIn) poly.Add(a);
            if (aIn != bIn)
            {
                float denom = b.Clip.W - a.Clip.W;
                if (MathF.Abs(denom) < 1e-12f) return null;
                float t = (NearW - a.Clip.W) / denom;
                poly.Add(LerpClipVertex(a, b, t));
            }
        }
        return poly.Count < 3 ? null : poly.ToArray();
    }

    private static ClipVertex LerpClipVertex(in ClipVertex a, in ClipVertex b, float t)
        => new()
        {
            Clip = Vector4.Lerp(a.Clip, b.Clip, t),
            World = Vector3.Lerp(a.World, b.World, t),
            Normal = Vector3.Lerp(a.Normal, b.Normal, t),
            PrevWorld = Vector3.Lerp(a.PrevWorld, b.PrevWorld, t),
        };

    private void RasterizeTriangle(in ClipVertex c0, in ClipVertex c1, in ClipVertex c2,
        AdvancedLightingFrameInput input, float[] depthBuffer, int width, int height)
    {
        float w0 = c0.Clip.W, w1 = c1.Clip.W, w2 = c2.Clip.W;
        if (w0 < NearW || w1 < NearW || w2 < NearW) return;

        // 透视除法 → NDC → 屏幕（Y 向下翻转，与 G-Buffer 行主序一致）
        float sx0 = (c0.Clip.X / w0 * 0.5f + 0.5f) * width;
        float sy0 = (0.5f - c0.Clip.Y / w0 * 0.5f) * height;
        float sx1 = (c1.Clip.X / w1 * 0.5f + 0.5f) * width;
        float sy1 = (0.5f - c1.Clip.Y / w1 * 0.5f) * height;
        float sx2 = (c2.Clip.X / w2 * 0.5f + 0.5f) * width;
        float sy2 = (0.5f - c2.Clip.Y / w2 * 0.5f) * height;
        float ndcZ0 = c0.Clip.Z / w0, ndcZ1 = c1.Clip.Z / w1, ndcZ2 = c2.Clip.Z / w2;

        float area = Edge(sx1, sy1, sx2, sy2, sx0, sy0);
        if (MathF.Abs(area) < MinTriangleArea) { _stats.DegenerateTriangles++; return; }
        // 统一成正向面积，重心符号固定（不做背面剔除：双面几何同样要写 G-Buffer）
        float sign = area > 0f ? 1f : -1f;
        area *= sign;

        int minX = Math.Max(0, (int)MathF.Floor(MathF.Min(sx0, MathF.Min(sx1, sx2))));
        int maxX = Math.Min(width - 1, (int)MathF.Ceiling(MathF.Max(sx0, MathF.Max(sx1, sx2))));
        int minY = Math.Max(0, (int)MathF.Floor(MathF.Min(sy0, MathF.Min(sy1, sy2))));
        int maxY = Math.Min(height - 1, (int)MathF.Ceiling(MathF.Max(sy0, MathF.Max(sy1, sy2))));
        if (minX > maxX || minY > maxY) { _stats.DegenerateTriangles++; return; }

        _stats.RasterizedTriangles++;
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float b0 = Edge(sx1, sy1, sx2, sy2, px, py) * sign / area;
                float b1 = Edge(sx2, sy2, sx0, sy0, px, py) * sign / area;
                float b2 = 1f - b0 - b1;
                if (b0 < 0f || b1 < 0f || b2 < 0f) continue;

                // 屏幕空间深度是线性的（NDC Z 在屏幕空间仿射），可直接重心插值。
                float depth = b0 * ndcZ0 + b1 * ndcZ1 + b2 * ndcZ2;
                if (depth < 0f || depth >= FarDepth) continue;
                int idx = y * width + x;
                if (depth >= depthBuffer[idx]) continue;

                // 透视校正属性插值：权重 = bary / w，再按 1/sum 归一。
                float p0 = b0 / w0, p1 = b1 / w1, p2 = b2 / w2;
                float sum = p0 + p1 + p2;
                if (sum < 1e-12f) continue;
                float inv = 1f / sum;
                var worldPos = (c0.World * p0 + c1.World * p1 + c2.World * p2) * inv;
                var normal = (c0.Normal * p0 + c1.Normal * p1 + c2.Normal * p2) * inv;
                var prevWorld = (c0.PrevWorld * p0 + c1.PrevWorld * p1 + c2.PrevWorld * p2) * inv;
                if (normal.LengthSquared() > 1e-12f) normal = Vector3.Normalize(normal);

                depthBuffer[idx] = depth;
                input.WorldPositions[idx] = worldPos;
                input.Normals[idx] = normal;

                // 运动矢量（像素/帧）：当前世界位置用上一帧矩阵重投影后的位置
                // 与当前像素之差。首帧无历史时严格为 0，不合成位移。
                if (_hasHistory)
                {
                    var prevClip = Vector4.Transform(new Vector4(prevWorld, 1f), _prevViewProj);
                    if (prevClip.W > NearW)
                    {
                        float prevX = (prevClip.X / prevClip.W * 0.5f + 0.5f) * width;
                        float prevY = (0.5f - prevClip.Y / prevClip.W * 0.5f) * height;
                        var mv = new Vector2(prevX - px, prevY - py);
                        if (float.IsFinite(mv.X) && float.IsFinite(mv.Y))
                            input.MotionVectors[idx] = mv;
                    }
                }
            }
        }
    }

    /// <summary>二维边缘函数（叉积）。</summary>
    private static float Edge(float ax, float ay, float bx, float by, float px, float py)
        => (bx - ax) * (py - ay) - (by - ay) * (px - ax);
}
