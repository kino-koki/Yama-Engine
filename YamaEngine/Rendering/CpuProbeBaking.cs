// CpuProbeBaking.cs — GI 探针烘焙的完整 CPU 算法模块
//
// 背景：GlobalIlluminationProbe.cs 里有一条「探针烘焙 → Cubemap → SH → 辐照度体积」
// 的声明链，但多个关键节点是占位：
//   * ProbeBaker.RenderCubemapFaces 只清屏，TODO 明写「真实场景渲染管线…将场景绘制到该面」；
//   * ProjectCubemapToSH 只 Dispatch 一个计算着色器，CPU 侧没有任何 cubemap→SH 数据；
//   * IrradianceVolume.SampleIrradiance 恒返回 Vector3.One * 0.3f；
//   * ProbeBlending.SampleCubemapPlaceholder 恒返回 (0.3,0.3,0.4)；
//   * GlobalIlluminationProbeSystem.Update 传全零的 Matrix4x4[6] 当 6 面视图矩阵。
// 本文件把整条链做成可回归的真实模块：
//   1. CpuCubemap：6 面真实像素数据 + 方向↔面/UV 精确互逆映射 + 双线性采样 +
//      真实 6 面 LookAt 视图矩阵 + 立体角微元 dω；
//   2. CpuProbeBakeScene：用真实 EditableMesh 三角形做 Möller-Trumbore 射线求交，
//      逐 texel 生成命中/天空辐射度（光照参数由调用方给，默认全零，不合成场景）；
//   3. CpuProbeBaking：立体角加权的 cubemap → SH9/SH4 投影，写入 GIProbe；
//   4. CpuIrradianceVolume：SH 系数的 3D 体积，三线性插值 + 余弦卷积辐照度重建。
//
// 口径：这是 CPU 侧确定性烘焙与查询，不是 GPU Cubemap 回读，也不等于真机出图/帧时间基线。
// 未烘焙、未提供光源/几何时所有结果严格为 0，不用常量环境色冒充采样。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using YamaEngine.Modeling;

namespace YamaEngine.Rendering;

/// <summary>6 面顺序（与 CreateRTV 的 face 索引一致）。</summary>
public enum CpuCubeFace
{
    PositiveX = 0,
    NegativeX = 1,
    PositiveY = 2,
    NegativeY = 3,
    PositiveZ = 4,
    NegativeZ = 5,
}

/// <summary>
/// 真实 CPU Cubemap：6 面 × res² 的 RGB 辐射度像素，方向↔(face,u,v) 精确互逆，
/// 双线性采样，以及标准 cubemap 立体角微元与 6 面视图矩阵。
/// </summary>
public sealed class CpuCubemap
{
    /// <summary>每面边长（texel）。</summary>
    public int Resolution { get; }

    /// <summary>6 面连续像素数据，索引 = face*res² + y*res + x。</summary>
    private readonly Vector3[] _pixels;

    public CpuCubemap(int resolution)
    {
        Resolution = Math.Clamp(resolution, 1, 256);
        _pixels = new Vector3[6 * Resolution * Resolution];
    }

    private int TexelIndex(int face, int x, int y)
        => face * Resolution * Resolution + y * Resolution + x;

    /// <summary>直接写 texel（越界返回 false）。</summary>
    public bool SetTexel(int face, int x, int y, Vector3 radiance)
    {
        if (face < 0 || face > 5 || x < 0 || y < 0 || x >= Resolution || y >= Resolution)
            return false;
        _pixels[TexelIndex(face, x, y)] = radiance;
        return true;
    }

    /// <summary>读 texel（越界返回 false）。</summary>
    public bool GetTexel(int face, int x, int y, out Vector3 radiance)
    {
        radiance = Vector3.Zero;
        if (face < 0 || face > 5 || x < 0 || y < 0 || x >= Resolution || y >= Resolution)
            return false;
        radiance = _pixels[TexelIndex(face, x, y)];
        return true;
    }

    /// <summary>整张 cubemap 清成同一辐射度（例如天空环境色）。</summary>
    public void Clear(Vector3 radiance)
    {
        for (int i = 0; i < _pixels.Length; i++) _pixels[i] = radiance;
    }

    /// <summary>像素总和（诊断/能量守恒用）。</summary>
    public Vector3 Sum()
    {
        Vector3 s = Vector3.Zero;
        for (int i = 0; i < _pixels.Length; i++) s += _pixels[i];
        return s;
    }

    /// <summary>
    /// texel 中心对应的方向（归一化）。u,v ∈ [-1,1]，
    /// 采用标准 cubemap 轴映射：+X/-X/+Y/-Y/+Z/-Z。
    /// </summary>
    public static Vector3 TexelDirection(int face, int x, int y, int res)
    {
        float u = -1f + (x + 0.5f) * 2f / res;
        float v = -1f + (y + 0.5f) * 2f / res;
        return Direction(face, u, v);
    }

    /// <summary>(face,u,v) → 单位方向；u,v 为面内 [-1,1] 坐标。</summary>
    public static Vector3 Direction(int face, float u, float v)
    {
        Vector3 d = face switch
        {
            0 => new Vector3(1f, -v, -u),   // +X
            1 => new Vector3(-1f, -v, u),   // -X
            2 => new Vector3(u, 1f, v),     // +Y
            3 => new Vector3(u, -1f, -v),   // -Y
            4 => new Vector3(u, -v, 1f),    // +Z
            5 => new Vector3(-u, -v, -1f),  // -Z
            _ => Vector3.UnitZ,
        };
        float len = d.Length();
        return len > 1e-9f ? d / len : Vector3.UnitZ;
    }

    /// <summary>
    /// 单位方向 → (face, u, v)，与 Direction 严格互逆。
    /// 取绝对值最大的轴定面，其余两轴除以该轴绝对值投影到 [-1,1]。
    /// </summary>
    public static (int Face, float U, float V) FaceAndUV(Vector3 direction)
    {
        var d = direction.LengthSquared() > 1e-12f ? Vector3.Normalize(direction) : Vector3.UnitZ;
        float ax = MathF.Abs(d.X), ay = MathF.Abs(d.Y), az = MathF.Abs(d.Z);
        if (ax >= ay && ax >= az)
        {
            return d.X > 0f
                ? (0, -d.Z / ax, -d.Y / ax)
                : (1, d.Z / ax, -d.Y / ax);
        }
        if (ay >= az)
        {
            return d.Y > 0f
                ? (2, d.X / ay, d.Z / ay)
                : (3, d.X / ay, -d.Z / ay);
        }
        return d.Z > 0f
            ? (4, d.X / az, -d.Y / az)
            : (5, -d.X / az, -d.Y / az);
    }

    /// <summary>
    /// cubemap 面 texel 的立体角微元：dω = dA / (1+u²+v²)^{3/2}，
    /// 其中 dA = 4/res²（u,v 面为 [-1,1]²，均分 res² 个 texel）。
    /// 全 6 面求和收敛到 4π。
    /// </summary>
    public static float SolidAngle(int face, int x, int y, int res)
    {
        float u = -1f + (x + 0.5f) * 2f / res;
        float v = -1f + (y + 0.5f) * 2f / res;
        float dA = 4f / (res * res);
        float q = 1f + u * u + v * v;
        return dA / (q * MathF.Sqrt(q));
    }

    /// <summary>
    /// 方向采样：反投影到 face/uv，转成 texel 坐标后做双线性插值。
    /// 不做跨面混合（面边界处采用 clamp-to-edge，与常见 cubemap 硬件行为近似）。
    /// </summary>
    public Vector3 Sample(Vector3 direction)
    {
        var (face, u, v) = FaceAndUV(direction);
        float fx = Math.Clamp((u * 0.5f + 0.5f) * Resolution - 0.5f, 0f, Resolution - 1f);
        float fy = Math.Clamp((v * 0.5f + 0.5f) * Resolution - 0.5f, 0f, Resolution - 1f);
        int x0 = (int)MathF.Floor(fx), y0 = (int)MathF.Floor(fy);
        int x1 = Math.Min(x0 + 1, Resolution - 1), y1 = Math.Min(y0 + 1, Resolution - 1);
        float tx = fx - x0, ty = fy - y0;
        var a = _pixels[TexelIndex(face, x0, y0)];
        var b = _pixels[TexelIndex(face, x1, y0)];
        var c = _pixels[TexelIndex(face, x0, y1)];
        var d = _pixels[TexelIndex(face, x1, y1)];
        return Vector3.Lerp(Vector3.Lerp(a, b, tx), Vector3.Lerp(c, d, tx), ty);
    }

    /// <summary>
    /// 以 center 为眼点生成真实 6 面 LookAt 视图矩阵（行向量约定，与 CameraData.UpdateMatrices 一致）。
    /// 每面 FOV 恒为 90°，接近平面由调用方在投影矩阵中提供。
    /// </summary>
    public static Matrix4x4[] BuildViewMatrices(Vector3 center)
    {
        var mats = new Matrix4x4[6];
        Vector3[] forwards =
        {
            Vector3.UnitX, -Vector3.UnitX,
            Vector3.UnitY, -Vector3.UnitY,
            Vector3.UnitZ, -Vector3.UnitZ,
        };
        Vector3[] ups =
        {
            Vector3.UnitY, Vector3.UnitY,
            -Vector3.UnitZ, Vector3.UnitZ,
            Vector3.UnitY, Vector3.UnitY,
        };
        for (int i = 0; i < 6; i++)
            mats[i] = Matrix4x4.CreateLookAt(center, center + forwards[i], ups[i]);
        return mats;
    }

    /// <summary>视图矩阵是否含有有效变换（用于识别「全零矩阵占位」）。</summary>
    public static bool IsValidViewMatrix(in Matrix4x4 m)
        => m.M11 != 0f || m.M22 != 0f || m.M33 != 0f || m.M44 != 0f;
}

/// <summary>参与 CPU 烘焙的一条真实网格实例。</summary>
public sealed class CpuProbeBakeMesh
{
    public EditableMesh Mesh = null!;
    public Matrix4x4 World = Matrix4x4.Identity;
    public Vector3 Albedo = new(0.8f, 0.8f, 0.8f);

    public CpuProbeBakeMesh() { }

    public CpuProbeBakeMesh(EditableMesh mesh, Matrix4x4? world = null, Vector3? albedo = null)
    {
        Mesh = mesh;
        World = world ?? Matrix4x4.Identity;
        Albedo = albedo ?? new Vector3(0.8f, 0.8f, 0.8f);
    }
}

/// <summary>CPU 探针烘焙的可观察诊断（不是性能测量）。</summary>
public sealed class CpuProbeBakeStats
{
    public int RenderedCubemaps { get; internal set; }
    public long RenderedTexels { get; internal set; }
    public long RayHits { get; internal set; }
    public int Projections { get; internal set; }
    public int BakedProbes { get; internal set; }
    public int Triangles { get; internal set; }
    public float SolidAngleSum { get; internal set; }
    public Vector3 LastCubemapSum { get; internal set; }

    public string Describe()
    {
        return "cubemaps=" + RenderedCubemaps.ToString(CultureInfo.InvariantCulture) +
               " texels=" + RenderedTexels.ToString(CultureInfo.InvariantCulture) +
               " hits=" + RayHits.ToString(CultureInfo.InvariantCulture) +
               " projections=" + Projections.ToString(CultureInfo.InvariantCulture) +
               " probes=" + BakedProbes.ToString(CultureInfo.InvariantCulture) +
               " tris=" + Triangles.ToString(CultureInfo.InvariantCulture) +
               " solidAngle=" + SolidAngleSum.ToString("F5", CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// 真实 CPU 场景：以探针位置为眼点，对 6 面每个 texel 发射射线，与 EditableMesh
/// 三角形做 Möller-Trumbore 求交，按最近命中的法线/反照率做直接光 + 天空着色；
/// 未命中方向给出调用方提供的天空/环境背景。默认光照与天空全零，不合成场景。
/// </summary>
public sealed class CpuProbeBakeScene
{
    private readonly List<(Vector3 A, Vector3 B, Vector3 C, Vector3 Normal, Vector3 Albedo)> _triangles = new();
    private readonly CpuProbeBakeStats _stats = new();

    /// <summary>光照射方向（指向光源的反向，与注入光照约定一致）。</summary>
    public Vector3 LightDirection = -Vector3.UnitY;
    /// <summary>直接光颜色/强度。</summary>
    public Vector3 LightColor = Vector3.Zero;
    /// <summary>天空颜色（线性 HDR）。</summary>
    public Vector3 SkyColor = Vector3.Zero;
    /// <summary>环境乘数。</summary>
    public float Ambient = 0f;

    /// <summary>诊断统计。</summary>
    public CpuProbeBakeStats Stats => _stats;

    /// <summary>已展开的世界空间三角形数。</summary>
    public int TriangleCount => _triangles.Count;

    /// <summary>清空并重建真实几何（不做任何程序化补面）。</summary>
    public void SetMeshes(IReadOnlyList<CpuProbeBakeMesh>? meshes)
    {
        _triangles.Clear();
        if (meshes == null) { _stats.Triangles = 0; return; }
        foreach (var inst in meshes)
        {
            if (inst?.Mesh == null) continue;
            var mesh = inst.Mesh;
            int vc = mesh.Vertices?.Count ?? 0;
            if (vc == 0 || mesh.Faces == null) continue;
            bool hasNormals = mesh.Normals != null && mesh.Normals.Count >= vc;
            bool invOk = Matrix4x4.Invert(inst.World, out var invWorld);
            var normalMatrix = invOk ? Matrix4x4.Transpose(invWorld) : inst.World;

            foreach (var face in mesh.Faces)
            {
                if (!face.IsValidFor(vc)) continue;
                var a = Vector3.Transform(mesh.Vertices![face.A], inst.World);
                var b = Vector3.Transform(mesh.Vertices[face.B], inst.World);
                var c = Vector3.Transform(mesh.Vertices[face.C], inst.World);
                var fn = Vector3.Cross(b - a, c - a);
                if (fn.LengthSquared() < 1e-12f) continue;
                Vector3 normal = Vector3.Normalize(fn);
                if (hasNormals)
                {
                    var ln = mesh.Normals![face.A] + mesh.Normals[face.B] + mesh.Normals[face.C];
                    if (ln.LengthSquared() > 1e-12f)
                    {
                        var wn = Vector3.TransformNormal(Vector3.Normalize(ln), normalMatrix);
                        if (wn.LengthSquared() > 1e-12f) normal = Vector3.Normalize(wn);
                    }
                }
                _triangles.Add((a, b, c, normal, inst.Albedo));
            }
        }
        _stats.Triangles = _triangles.Count;
    }

    /// <summary>天空在该方向的可见度近似（上半球更强）。</summary>
    private static float SkyUp(Vector3 dir)
    {
        var n = dir.LengthSquared() > 1e-12f ? Vector3.Normalize(dir) : Vector3.UnitY;
        return Math.Max(0f, n.Y) * 0.5f + 0.5f;
    }

    /// <summary>渲染一张以 origin 为眼点的真实 cubemap。</summary>
    public CpuCubemap Render(Vector3 origin, int resolution)
    {
        var cube = new CpuCubemap(resolution);
        int res = cube.Resolution;
        var l = LightDirection.LengthSquared() > 1e-12f ? Vector3.Normalize(-LightDirection) : Vector3.UnitY;
        for (int face = 0; face < 6; face++)
        {
            for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                var dir = CpuCubemap.TexelDirection(face, x, y, res);
                Vector3 radiance;
                if (TryTrace(origin, dir, out _, out Vector3 normal, out Vector3 albedo))
                {
                    float ndl = Math.Max(0f, Vector3.Dot(normal, l));
                    radiance = albedo * (ndl * LightColor + SkyColor * SkyUp(normal) + new Vector3(Ambient));
                    _stats.RayHits++;
                }
                else
                {
                    radiance = SkyColor * SkyUp(dir) + new Vector3(Ambient);
                }
                cube.SetTexel(face, x, y, radiance);
            }
        }
        _stats.RenderedCubemaps++;
        _stats.RenderedTexels += 6L * res * res;
        float solidSum = 0f;
        for (int face = 0; face < 6; face++)
        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
            solidSum += CpuCubemap.SolidAngle(face, x, y, res);
        _stats.SolidAngleSum = solidSum;
        _stats.LastCubemapSum = cube.Sum();
        return cube;
    }

    /// <summary>Möller-Trumbore 射线-三角形求交，返回最近命中（双面，不剔除背面）。</summary>
    private bool TryTrace(Vector3 origin, Vector3 dir, out float bestT,
        out Vector3 normal, out Vector3 albedo)
    {
        bestT = float.MaxValue;
        normal = Vector3.Zero;
        albedo = Vector3.Zero;
        bool hit = false;
        foreach (var tri in _triangles)
        {
            var e1 = tri.B - tri.A;
            var e2 = tri.C - tri.A;
            var p = Vector3.Cross(dir, e2);
            float det = Vector3.Dot(e1, p);
            if (MathF.Abs(det) < 1e-9f) continue;
            float inv = 1f / det;
            var s = origin - tri.A;
            float u = Vector3.Dot(s, p) * inv;
            if (u < 0f || u > 1f) continue;
            var q = Vector3.Cross(s, e1);
            float v = Vector3.Dot(dir, q) * inv;
            if (v < 0f || u + v > 1f) continue;
            float t = Vector3.Dot(e2, q) * inv;
            if (t <= 1e-5f || t >= bestT) continue;
            bestT = t;
            normal = tri.Normal;
            albedo = tri.Albedo;
            hit = true;
        }
        return hit;
    }
}

/// <summary>把 CPU cubemap / 探针网格 / 辐照度体积串起来的完整算法入口。</summary>
public static class CpuProbeBaking
{
    /// <summary>
    /// 立体角加权的 cubemap → SH 投影：coeff_lm = ∫ L(ω) Y_lm(ω) dω。
    /// 逐 texel 用精确 dω 累加，并把离散总和校准到 4π（消除面采样离散误差）。
    /// 返回 27 float（SH9 容量，SH4 时只填前 12）。
    /// </summary>
    public static float[] ProjectCubemapToSH(CpuCubemap cubemap, SHOrder order)
    {
        var sh = new float[SphericalHarmonics.SH9Count * 3];
        int res = cubemap.Resolution;
        double solidSum = 0.0;
        // 先算 Σdω，再按 4π/Σdω 校准，避免两遍投影。
        for (int face = 0; face < 6; face++)
        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
            solidSum += CpuCubemap.SolidAngle(face, x, y, res);
        float correction = solidSum > 1e-12 ? (float)(4.0 * Math.PI / solidSum) : 0f;

        for (int face = 0; face < 6; face++)
        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
        {
            if (!cubemap.GetTexel(face, x, y, out var radiance)) continue;
            float dOmega = CpuCubemap.SolidAngle(face, x, y, res) * correction;
            var dir = CpuCubemap.TexelDirection(face, x, y, res);
            SphericalHarmonics.Project(sh, dir, radiance * dOmega, order);
        }
        return sh;
    }

    /// <summary>把投影结果写入探针（clear=false 时按给定权重与已有 SH 做时间累积）。</summary>
    public static void WriteProbeSH(ref GIProbe probe, ReadOnlySpan<float> sh, SHOrder order,
        float blend = 1f)
    {
        probe.SetSH(sh, order, blend);
    }

    /// <summary>
    /// 完整烘焙单个探针：渲染真实 cubemap → SH 投影 → 写入 GIProbe。
    /// 返回该探针的 SH 系数快照（27 float）。
    /// </summary>
    public static float[] BakeProbe(ProbeGrid grid, int probeIndex, CpuProbeBakeScene scene,
        int resolution, SHOrder order, float blend = 1f)
    {
        if (probeIndex < 0 || probeIndex >= grid.ProbeCount)
            throw new ArgumentOutOfRangeException(nameof(probeIndex));
        ref var probe = ref grid.GetProbe(probeIndex);
        var cube = scene.Render(probe.Position, resolution);
        var sh = ProjectCubemapToSH(cube, order);
        probe.SetSH(sh, order, blend);
        probe.IsActive = 1;
        probe.AccumulatedSamples++;
        scene.Stats.Projections++;
        scene.Stats.BakedProbes++;
        return sh;
    }

    /// <summary>烘焙网格内所有活跃探针（确定性顺序，便于回归）。</summary>
    public static int BakeGrid(ProbeGrid grid, CpuProbeBakeScene scene,
        int resolution, SHOrder order)
    {
        int baked = 0;
        for (int i = 0; i < grid.ProbeCount; i++)
        {
            ref var probe = ref grid.GetProbe(i);
            if (probe.IsActive == 0) continue;
            BakeProbe(grid, i, scene, resolution, order);
            baked++;
        }
        return baked;
    }
}

/// <summary>
/// SH 系数的 CPU 3D 体积：每体素 27 float（SH9），三线性插值后按仓库既有
/// SphericalHarmonics.EvaluateIrradiance 的余弦卷积口径重建漫反射辐照度。
/// 未写入任何 SH 时结果严格为 0。
/// </summary>
public sealed class CpuIrradianceVolume
{
    private const int CoeffCount = 27;
    private readonly float[] _sh;

    public Vector3i Resolution { get; }
    public Vector3 Extent { get; set; }
    public Vector3 Origin { get; set; }
    public SHOrder Order { get; }

    /// <summary>已写入的体素数。</summary>
    public int WrittenVoxels { get; private set; }
    /// <summary>三线性采样次数。</summary>
    public int Samples { get; private set; }

    public CpuIrradianceVolume(Vector3i resolution, Vector3 extent, SHOrder order = SHOrder.Order3)
    {
        int rx = Math.Clamp(resolution.X, 1, 32), ry = Math.Clamp(resolution.Y, 1, 32),
            rz = Math.Clamp(resolution.Z, 1, 32);
        Resolution = new Vector3i(rx, ry, rz);
        Extent = extent;
        Order = order;
        _sh = new float[rx * ry * rz * CoeffCount];
    }

    private int Base(int x, int y, int z)
        => ((z * Resolution.Y + y) * Resolution.X + x) * CoeffCount;

    /// <summary>写入一个体素的 SH9 系数（越界返回 false）。</summary>
    public bool SetVoxelSH(int x, int y, int z, ReadOnlySpan<float> sh)
    {
        if (x < 0 || y < 0 || z < 0 || x >= Resolution.X || y >= Resolution.Y || z >= Resolution.Z)
            return false;
        int b = Base(x, y, z);
        int n = Math.Min(sh.Length, CoeffCount);
        for (int i = 0; i < n; i++) _sh[b + i] = sh[i];
        for (int i = n; i < CoeffCount; i++) _sh[b + i] = 0f;
        WrittenVoxels++;
        return true;
    }

    /// <summary>读取一个体素的 SH9 系数（越界返回 false）。</summary>
    public bool GetVoxelSH(int x, int y, int z, Span<float> dest)
    {
        if (x < 0 || y < 0 || z < 0 || x >= Resolution.X || y >= Resolution.Y || z >= Resolution.Z)
            return false;
        int b = Base(x, y, z);
        int n = Math.Min(dest.Length, CoeffCount);
        for (int i = 0; i < n; i++) dest[i] = _sh[b + i];
        return true;
    }

    /// <summary>世界坐标 → 连续体素坐标（体素中心位于整数 +0.5）。</summary>
    private Vector3 ToVoxel(Vector3 world)
    {
        var e = new Vector3(Math.Max(Extent.X, 1e-5f), Math.Max(Extent.Y, 1e-5f), Math.Max(Extent.Z, 1e-5f));
        var local = (world - Origin + e) / (e * 2f);
        return new Vector3(local.X * Resolution.X - 0.5f,
                           local.Y * Resolution.Y - 0.5f,
                           local.Z * Resolution.Z - 0.5f);
    }

    /// <summary>三线性插值 27 个 SH 系数到指定世界位置。</summary>
    public void SampleSH(Vector3 worldPos, Span<float> dest)
    {
        Samples++;
        int n = Math.Min(dest.Length, CoeffCount);
        var p = ToVoxel(worldPos);
        float fx = Math.Clamp(p.X, 0f, Resolution.X - 1f);
        float fy = Math.Clamp(p.Y, 0f, Resolution.Y - 1f);
        float fz = Math.Clamp(p.Z, 0f, Resolution.Z - 1f);
        int x0 = (int)MathF.Floor(fx), y0 = (int)MathF.Floor(fy), z0 = (int)MathF.Floor(fz);
        int x1 = Math.Min(x0 + 1, Resolution.X - 1), y1 = Math.Min(y0 + 1, Resolution.Y - 1),
            z1 = Math.Min(z0 + 1, Resolution.Z - 1);
        float tx = fx - x0, ty = fy - y0, tz = fz - z0;

        Span<float> acc = stackalloc float[CoeffCount];
        acc.Clear();
        for (int dz = 0; dz < 2; dz++)
        for (int dy = 0; dy < 2; dy++)
        for (int dx = 0; dx < 2; dx++)
        {
            float w = (dx == 0 ? 1f - tx : tx) * (dy == 0 ? 1f - ty : ty) * (dz == 0 ? 1f - tz : tz);
            if (w <= 0f) continue;
            int b = Base(dx == 0 ? x0 : x1, dy == 0 ? y0 : y1, dz == 0 ? z0 : z1);
            for (int i = 0; i < CoeffCount; i++) acc[i] += _sh[b + i] * w;
        }
        for (int i = 0; i < n; i++) dest[i] = acc[i];
    }

    /// <summary>三线性 SH 插值 + 余弦卷积辐照度重建（仓库既有口径）。</summary>
    public Vector3 SampleIrradiance(Vector3 worldPos, Vector3 normal)
    {
        Span<float> sh = stackalloc float[CoeffCount];
        SampleSH(worldPos, sh);
        return SphericalHarmonics.EvaluateIrradiance(sh, normal, Order);
    }

    /// <summary>
    /// 把 ProbeGrid 的 SH 系数写入同分辨率体积（构成「场景→cubemap→SH→体积→采样」闭环）。
    /// 网格分辨率与体积分辨率不一致时返回 false，不静默重采样。
    /// </summary>
    public bool BuildFromProbeGrid(ProbeGrid grid)
    {
        if ((int)grid.Resolution.X != Resolution.X ||
            (int)grid.Resolution.Y != Resolution.Y ||
            (int)grid.Resolution.Z != Resolution.Z)
            return false;
        Origin = grid.Origin;
        Extent = grid.Extent;
        Span<float> tmp = stackalloc float[CoeffCount];
        int written = 0;
        for (int z = 0; z < Resolution.Z; z++)
        for (int y = 0; y < Resolution.Y; y++)
        for (int x = 0; x < Resolution.X; x++)
        {
            int idx = x + y * Resolution.X + z * Resolution.X * Resolution.Y;
            ref var probe = ref grid.GetProbe(idx);
            probe.CopySHTo(tmp);
            if (SetVoxelSH(x, y, z, tmp)) written++;
        }
        return written == Resolution.X * Resolution.Y * Resolution.Z;
    }
}
