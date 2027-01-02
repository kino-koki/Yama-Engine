// ProbeFieldCpuVoxelScene.cs — ProbeField 体素 GI 的完整 CPU 算法模块
//
// 背景：ProbeFieldVoxelScene 原本只有 RHI 3D 纹理句柄，ConeTrace 的 CPU 侧
// 是一段"数学框架说明"——累加器恒为 0、weight 每步 +0.1、从不采样任何体素，
// 即"声明支持锥体追踪，实际没有可追踪的体素数据"。本文件把原型补成完整模块：
//   * 真实 CPU 体素体积：反照率 / 法线 / 辐射度 / 占据度 + 多分辨率 mip chain；
//   * 真实保守体素化：EditableMesh 三角形 → 体素 AABB 相交 + 平面距离 +
//     重心坐标判定，写入面反照率与法线；
//   * 真实直接光照注入：逐占据体素 N·L + 天空/环境项生成辐射度；
//   * 真实 mip 生成 (2x2x2 箱式滤波)、按 lod 三线性采样、mip 间线性插值；
//   * 真实锥体追踪：锥半径 → lod，front-to-back alpha 合成，步长随锥径增长；
//   * 真实漫反射 GI 汇聚：法线半球余弦加权锥形方向 + 多次 ConeTrace。
//
// 口径：这是 CPU 侧可回归的降采样体素体积，不是 GPU 3D 纹理的回读副本；
// 与 RHI 的 Voxelize(RHICommandList, ...) 路径并存，不冒充 GPU 出图或帧时间基线。
// 没有体素化、没有注入光照时所有追踪结果严格为 0，不合成任何辐射度。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using YamaEngine.Modeling;

namespace YamaEngine.Rendering;

/// <summary>CPU 体素化的一条网格实例（真实几何 + 世界矩阵 + 反照率）。</summary>
public sealed class ProbeFieldCpuMeshInstance
{
    public EditableMesh Mesh = null!;
    public Matrix4x4 World = Matrix4x4.Identity;
    public Vector3 Albedo = new(0.8f, 0.8f, 0.8f);

    public ProbeFieldCpuMeshInstance() { }

    public ProbeFieldCpuMeshInstance(EditableMesh mesh, Matrix4x4? world = null, Vector3? albedo = null)
    {
        Mesh = mesh;
        World = world ?? Matrix4x4.Identity;
        Albedo = albedo ?? new Vector3(0.8f, 0.8f, 0.8f);
    }
}

/// <summary>CPU 体素 GI 的可观察诊断统计（不是性能测量）。</summary>
public sealed class ProbeFieldCpuVoxelStats
{
    public int Resolution { get; internal set; }
    public int MipLevels { get; internal set; }
    /// <summary>累计参与保守体素化的三角形数。</summary>
    public int VoxelizedTriangles { get; internal set; }
    /// <summary>成功写入的体素数。</summary>
    public int OccupiedVoxels { get; internal set; }
    /// <summary>累计 ConeTrace 调用次数。</summary>
    public int ConeTraces { get; internal set; }
    /// <summary>累计锥体步进采样次数。</summary>
    public int ConeSteps { get; internal set; }
    /// <summary>累计漫反射 GI 汇聚次数。</summary>
    public int Gathers { get; internal set; }
    /// <summary>最近一次锥体追踪的累积辐射度。</summary>
    public Vector3 LastConeRadiance { get; internal set; }
    /// <summary>最近一次锥体追踪的终止不透明度。</summary>
    public float LastConeAlpha { get; internal set; }
    /// <summary>是否已注入直接光照（辐射度来源）。</summary>
    public bool DirectLightingInjected { get; internal set; }

    public string Describe()
    {
        return "res=" + Resolution.ToString(CultureInfo.InvariantCulture) +
               " mips=" + MipLevels.ToString(CultureInfo.InvariantCulture) +
               " tris=" + VoxelizedTriangles.ToString(CultureInfo.InvariantCulture) +
               " occupied=" + OccupiedVoxels.ToString(CultureInfo.InvariantCulture) +
               " cones=" + ConeTraces.ToString(CultureInfo.InvariantCulture) +
               " steps=" + ConeSteps.ToString(CultureInfo.InvariantCulture) +
               " gathers=" + Gathers.ToString(CultureInfo.InvariantCulture) +
               " injected=" + (DirectLightingInjected ? "1" : "0") +
               " lastR=" + LastConeRadiance.Length().ToString("F4", CultureInfo.InvariantCulture) +
               " lastA=" + LastConeAlpha.ToString("F4", CultureInfo.InvariantCulture);
    }
}

/// <summary>一层 mip 的连续数组数据。</summary>
internal sealed class ProbeFieldCpuVoxelMip
{
    public int Res;
    public Vector3[] Radiance = Array.Empty<Vector3>();
    public float[] Occupancy = Array.Empty<float>();
}

/// <summary>
/// 完整深度的 CPU 体素 GI 体积：体素化 → 直接光照 → mip chain → 锥体追踪 → 漫反射 GI。
/// 纯 CPU 确定性，不持有 RHIDevice / RHICommandList。
/// </summary>
public sealed class ProbeFieldCpuVoxelVolume
{
    /// <summary>CPU 体积分辨率上限（避免按 GPU 的 128³ 分配数百 MB 托管数组）。</summary>
    public const int MaxCpuResolution = 48;

    /// <summary>锥体追踪的单条射线最大步进数，防止退化参数导致长循环。</summary>
    public const int MaxConeSteps = 256;

    private const float Eps = 1e-6f;

    private readonly Vector3[] _albedo;
    private readonly Vector3[] _normal;
    private readonly Vector3[] _radiance;
    private readonly float[] _occupancy;
    private readonly List<ProbeFieldCpuVoxelMip> _mips = new();
    private readonly ProbeFieldCpuVoxelStats _stats = new();

    /// <summary>每轴体素分辨率。</summary>
    public int Resolution { get; }

    /// <summary>世界半范围（体积为 [-Extent, Extent]³ 加 Origin 偏移）。</summary>
    public float Extent { get; }

    /// <summary>单个体素边长。</summary>
    public float VoxelSize => (Extent * 2f) / Resolution;

    /// <summary>体积原点（世界坐标偏移）。</summary>
    public Vector3 Origin { get; set; }

    /// <summary>诊断统计快照。</summary>
    public ProbeFieldCpuVoxelStats Stats => _stats;

    /// <summary>mip 层数（含 level 0）。</summary>
    public int MipLevels => _mips.Count;

    public ProbeFieldCpuVoxelVolume(int resolution, float extent)
    {
        Resolution = Math.Clamp(resolution, 1, MaxCpuResolution);
        Extent = Math.Max(extent, Eps);
        int n = Resolution * Resolution * Resolution;
        _albedo = new Vector3[n];
        _normal = new Vector3[n];
        _radiance = new Vector3[n];
        _occupancy = new float[n];
        _stats.Resolution = Resolution;
        _stats.MipLevels = 1;
        RebuildMipChain();
    }

    private static int Index(int x, int y, int z, int res)
        => (z * res + y) * res + x;

    /// <summary>体素中心的世界坐标。</summary>
    public Vector3 VoxelCenter(int x, int y, int z)
        => Origin + new Vector3(
            -Extent + (x + 0.5f) * VoxelSize,
            -Extent + (y + 0.5f) * VoxelSize,
            -Extent + (z + 0.5f) * VoxelSize);

    /// <summary>世界坐标 → 连续体素坐标（体素中心位于整数 +0.5 处）。</summary>
    private Vector3 ToVoxelSpace(Vector3 world)
        => (world - Origin + new Vector3(Extent)) / VoxelSize - new Vector3(0.5f);

    /// <summary>读取 level 0 的原始体素数据（只读诊断用）。</summary>
    public bool TryGetVoxel(int x, int y, int z, out Vector3 albedo, out Vector3 normal,
        out Vector3 radiance, out float occupancy)
    {
        albedo = normal = radiance = Vector3.Zero;
        occupancy = 0f;
        if (x < 0 || y < 0 || z < 0 || x >= Resolution || y >= Resolution || z >= Resolution)
            return false;
        int i = Index(x, y, z, Resolution);
        albedo = _albedo[i];
        normal = _normal[i];
        radiance = _radiance[i];
        occupancy = _occupancy[i];
        return true;
    }

    /// <summary>占据体素总数（level 0）。</summary>
    public int CountOccupied()
    {
        int n = 0;
        for (int i = 0; i < _occupancy.Length; i++) if (_occupancy[i] > 0.5f) n++;
        return n;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 保守体素化
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 把真实 CPU 几何保守体素化到 level 0：对每个三角形，枚举其 AABB 覆盖的体素，
    /// 用「点到三角形平面距离 ≤ 体素半对角」+「投影重心坐标在容差内」判定相交，
    /// 累加面反照率与法线并标记占据。重复写入取平均，不做任何合成体素。
    /// </summary>
    public void Voxelize(IReadOnlyList<ProbeFieldCpuMeshInstance>? meshes)
    {
        Array.Clear(_albedo);
        Array.Clear(_normal);
        Array.Clear(_radiance);
        Array.Clear(_occupancy);
        _stats.VoxelizedTriangles = 0;
        _stats.OccupiedVoxels = 0;
        _stats.DirectLightingInjected = false;

        if (meshes == null) { RebuildMipChain(); return; }
        float halfDiag = VoxelSize * MathF.Sqrt(3f) * 0.5f;
        // 保守扩展容差：允许三角形稍微超出体素中心投影范围（体素与面相交而非点包含）。
        float baryTolerance = 0.5f * VoxelSize / Math.Max(halfDiag, Eps);

        foreach (var inst in meshes)
        {
            if (inst?.Mesh == null) continue;
            var mesh = inst.Mesh;
            int vc = mesh.Vertices?.Count ?? 0;
            if (vc == 0 || mesh.Faces == null) continue;
            bool hasNormals = mesh.Normals != null && mesh.Normals.Count >= vc;
            bool invOk = Matrix4x4.Invert(inst.World, out var invWorld);

            foreach (var face in mesh.Faces)
            {
                if (!face.IsValidFor(vc)) continue;
                var a = Vector3.Transform(mesh.Vertices![face.A], inst.World);
                var b = Vector3.Transform(mesh.Vertices[face.B], inst.World);
                var c = Vector3.Transform(mesh.Vertices[face.C], inst.World);

                var u = b - a;
                var v = c - a;
                var faceNormal = Vector3.Cross(u, v);
                if (faceNormal.LengthSquared() < Eps) continue;
                var n = Vector3.Normalize(faceNormal);

                // 顶点法线平均（若有），否则用面法线；按逆转置等价形式变换。
                Vector3 vertexNormal = n;
                if (hasNormals && invOk)
                {
                    var ln = mesh.Normals![face.A] + mesh.Normals[face.B] + mesh.Normals[face.C];
                    if (ln.LengthSquared() > Eps)
                    {
                        var wn = Vector3.TransformNormal(Vector3.Normalize(ln), invWorld);
                        if (wn.LengthSquared() > Eps) vertexNormal = Vector3.Normalize(wn);
                    }
                }

                _stats.VoxelizedTriangles++;
                var lo = ToVoxelSpace(new Vector3(
                    MathF.Min(a.X, MathF.Min(b.X, c.X)),
                    MathF.Min(a.Y, MathF.Min(b.Y, c.Y)),
                    MathF.Min(a.Z, MathF.Min(b.Z, c.Z))));
                var hi = ToVoxelSpace(new Vector3(
                    MathF.Max(a.X, MathF.Max(b.X, c.X)),
                    MathF.Max(a.Y, MathF.Max(b.Y, c.Y)),
                    MathF.Max(a.Z, MathF.Max(b.Z, c.Z))));
                int x0 = Math.Clamp((int)MathF.Floor(lo.X), 0, Resolution - 1);
                int x1 = Math.Clamp((int)MathF.Ceiling(hi.X), 0, Resolution - 1);
                int y0 = Math.Clamp((int)MathF.Floor(lo.Y), 0, Resolution - 1);
                int y1 = Math.Clamp((int)MathF.Ceiling(hi.Y), 0, Resolution - 1);
                int z0 = Math.Clamp((int)MathF.Floor(lo.Z), 0, Resolution - 1);
                int z1 = Math.Clamp((int)MathF.Ceiling(hi.Z), 0, Resolution - 1);

                float uu = Vector3.Dot(u, u), uv = Vector3.Dot(u, v), vv = Vector3.Dot(v, v);
                float denom = uv * uv - uu * vv;
                if (MathF.Abs(denom) < Eps) continue;

                for (int z = z0; z <= z1; z++)
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = VoxelCenter(x, y, z);
                    var w = p - a;
                    float planeDist = Vector3.Dot(w, n);
                    if (MathF.Abs(planeDist) > halfDiag) continue;
                    var q = w - planeDist * n;
                    float wu = Vector3.Dot(q, u), wv = Vector3.Dot(q, v);
                    float s = (uv * wv - vv * wu) / denom;
                    float t = (uv * wu - uu * wv) / denom;
                    float b0 = 1f - s - t;
                    float tol = baryTolerance;
                    if (b0 < -tol || s < -tol || t < -tol) continue;

                    int i = Index(x, y, z, Resolution);
                    if (_occupancy[i] < 0.5f)
                    {
                        _albedo[i] = inst.Albedo;
                        _normal[i] = vertexNormal;
                        _occupancy[i] = 1f;
                    }
                    else
                    {
                        // 同一体素被多个面覆盖：取平均，保持能量与法线平滑。
                        _albedo[i] = (_albedo[i] + inst.Albedo) * 0.5f;
                        _normal[i] = Vector3.Normalize(_normal[i] + vertexNormal);
                    }
                }
            }
        }

        _stats.OccupiedVoxels = CountOccupied();
        RebuildMipChain();
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 直接光照注入（辐射度来源）
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 为每个占据体素生成直接光照辐射度：albedo * (N·L * lightColor + skyColor * skyUp
    /// + ambient)。没有占据体素时什么也不写入，不合成天空盒或虚拟光源。
    /// </summary>
    public void InjectDirectLighting(Vector3 lightDirection, Vector3 lightColor,
        Vector3 skyColor, float ambient = 0.15f)
    {
        var l = lightDirection.LengthSquared() > Eps ? Vector3.Normalize(-lightDirection) : Vector3.UnitY;
        for (int i = 0; i < _occupancy.Length; i++)
        {
            if (_occupancy[i] < 0.5f) { _radiance[i] = Vector3.Zero; continue; }
            float ndl = Math.Max(0f, Vector3.Dot(_normal[i], l));
            float skyUp = Math.Max(0f, _normal[i].Y) * 0.5f + 0.5f;
            _radiance[i] = _albedo[i] * (ndl * lightColor + skyColor * skyUp + new Vector3(ambient));
        }
        _stats.DirectLightingInjected = true;
        RebuildMipChain();
    }

    /// <summary>向指定世界位置的体素直接写入辐射度（供上层把真实光照结果注入体积）。</summary>
    public bool SetRadianceAt(Vector3 world, Vector3 radiance)
    {
        var p = ToVoxelSpace(world);
        int x = (int)MathF.Round(p.X), y = (int)MathF.Round(p.Y), z = (int)MathF.Round(p.Z);
        if (x < 0 || y < 0 || z < 0 || x >= Resolution || y >= Resolution || z >= Resolution)
            return false;
        int i = Index(x, y, z, Resolution);
        _occupancy[i] = 1f;
        if (_albedo[i].LengthSquared() < Eps) _albedo[i] = Vector3.One;
        _radiance[i] = radiance;
        _stats.DirectLightingInjected = true;
        RebuildMipChain();
        return true;
    }

    // ══════════════════════════════════════════════════════════════
    //  3. mip chain / 三线性采样
    // ══════════════════════════════════════════════════════════════

    private void RebuildMipChain()
    {
        _mips.Clear();
        _mips.Add(new ProbeFieldCpuVoxelMip
        {
            Res = Resolution,
            Radiance = (Vector3[])_radiance.Clone(),
            Occupancy = (float[])_occupancy.Clone(),
        });
        int res = Resolution;
        while (res > 1)
        {
            var parent = _mips[_mips.Count - 1];
            int child = Math.Max(1, res / 2);
            var mip = new ProbeFieldCpuVoxelMip
            {
                Res = child,
                Radiance = new Vector3[child * child * child],
                Occupancy = new float[child * child * child],
            };
            for (int z = 0; z < child; z++)
            for (int y = 0; y < child; y++)
            for (int x = 0; x < child; x++)
            {
                Vector3 sum = Vector3.Zero;
                float occ = 0f;
                for (int dz = 0; dz < 2; dz++)
                for (int dy = 0; dy < 2; dy++)
                for (int dx = 0; dx < 2; dx++)
                {
                    int px = Math.Min(x * 2 + dx, res - 1);
                    int py = Math.Min(y * 2 + dy, res - 1);
                    int pz = Math.Min(z * 2 + dz, res - 1);
                    int pi = Index(px, py, pz, res);
                    sum += parent.Radiance[pi];
                    occ += parent.Occupancy[pi];
                }
                int ci = Index(x, y, z, child);
                mip.Radiance[ci] = sum * 0.125f;
                mip.Occupancy[ci] = occ * 0.125f;
            }
            _mips.Add(mip);
            res = child;
        }
        _stats.MipLevels = _mips.Count;
    }

    /// <summary>按连续 lod 采样辐射度与占据度：mip 内三线性 + 相邻 mip 线性插值。</summary>
    public (Vector3 Radiance, float Occupancy) Sample(Vector3 world, float lod)
    {
        float l = Math.Clamp(lod, 0f, _mips.Count - 1f);
        int m0 = Math.Min((int)MathF.Floor(l), _mips.Count - 1);
        int m1 = Math.Min(m0 + 1, _mips.Count - 1);
        float frac = l - m0;
        var a = SampleMip(_mips[m0], world);
        if (m0 == m1 || frac <= 0f) return a;
        var b = SampleMip(_mips[m1], world);
        return (Vector3.Lerp(a.Radiance, b.Radiance, frac),
                MathF.Max(0f, MathF.Min(1f, a.Occupancy + (b.Occupancy - a.Occupancy) * frac)));
    }

    private (Vector3 Radiance, float Occupancy) SampleMip(ProbeFieldCpuVoxelMip mip, Vector3 world)
    {
        // 世界 → 该 mip 的连续体素坐标（mip 的体素边长 = VoxelSize * 2^level）。
        float scale = (float)mip.Res / Resolution;
        var p = ToVoxelSpace(world) * scale + new Vector3(0.5f) * (scale - 1f);
        float fx = Math.Clamp(p.X, 0f, mip.Res - 1f);
        float fy = Math.Clamp(p.Y, 0f, mip.Res - 1f);
        float fz = Math.Clamp(p.Z, 0f, mip.Res - 1f);
        int x0 = (int)MathF.Floor(fx), y0 = (int)MathF.Floor(fy), z0 = (int)MathF.Floor(fz);
        int x1 = Math.Min(x0 + 1, mip.Res - 1), y1 = Math.Min(y0 + 1, mip.Res - 1),
            z1 = Math.Min(z0 + 1, mip.Res - 1);
        float tx = fx - x0, ty = fy - y0, tz = fz - z0;
        Vector3 rad = Vector3.Zero;
        float occ = 0f;
        for (int dz = 0; dz < 2; dz++)
        for (int dy = 0; dy < 2; dy++)
        for (int dx = 0; dx < 2; dx++)
        {
            float w = (dx == 0 ? 1f - tx : tx) * (dy == 0 ? 1f - ty : ty) * (dz == 0 ? 1f - tz : tz);
            int i = Index(dx == 0 ? x0 : x1, dy == 0 ? y0 : y1, dz == 0 ? z0 : z1, mip.Res);
            rad += mip.Radiance[i] * w;
            occ += mip.Occupancy[i] * w;
        }
        return (rad, Math.Clamp(occ, 0f, 1f));
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 锥体追踪
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 锥体追踪：沿 direction 步进，锥半径 radius = dist * tanHalfAngle 决定 lod，
    /// 每一步从 mip chain 三线性采样 (radiance, occupancy)，按 front-to-back
    /// alpha 合成累积辐射度；步长随锥径增长，遇到不透明或超出 maxDist 停止。
    /// 未注入辐射度时返回零，不合成任何贡献。
    /// </summary>
    public Vector3 ConeTrace(Vector3 origin, Vector3 direction, float tanHalfAngle, float maxDist)
    {
        _stats.ConeTraces++;
        if (!_stats.DirectLightingInjected || direction.LengthSquared() < Eps || maxDist <= 0f)
        {
            _stats.LastConeRadiance = Vector3.Zero;
            _stats.LastConeAlpha = 0f;
            return Vector3.Zero;
        }
        var dir = Vector3.Normalize(direction);
        float tanA = Math.Max(tanHalfAngle, 1e-3f);
        float maxLod = Math.Max(0f, _mips.Count - 1f);
        Vector3 accum = Vector3.Zero;
        float alpha = 0f;
        float dist = VoxelSize * 0.5f;
        int steps = 0;
        while (dist < maxDist && alpha < 0.99f && steps < MaxConeSteps)
        {
            float radius = Math.Max(dist * tanA, VoxelSize * 0.5f);
            float lod = Math.Clamp(MathF.Log2(radius / VoxelSize), 0f, maxLod);
            var sample = Sample(origin + dir * dist, lod);
            float opacity = sample.Occupancy;
            accum += (1f - alpha) * sample.Radiance * opacity;
            alpha += (1f - alpha) * opacity;
            dist += Math.Max(radius, VoxelSize * 0.5f);
            steps++;
        }
        _stats.ConeSteps += steps;
        _stats.LastConeRadiance = accum;
        _stats.LastConeAlpha = alpha;
        return accum;
    }

    // ══════════════════════════════════════════════════════════════
    //  5. 漫反射 GI 汇聚
    // ══════════════════════════════════════════════════════════════

    /// <summary>法线半球的确定性余弦加权方向（黄金角螺旋，sampleCount 由调用方给）。</summary>
    public static Vector3[] BuildHemisphereDirections(Vector3 normal, int count)
    {
        var result = new Vector3[Math.Max(1, count)];
        var n = normal.LengthSquared() > Eps ? Vector3.Normalize(normal) : Vector3.UnitY;
        Vector3 tangent = MathF.Abs(n.Y) < 0.9f
            ? Vector3.Normalize(Vector3.Cross(Vector3.UnitY, n))
            : Vector3.Normalize(Vector3.Cross(Vector3.UnitX, n));
        Vector3 bitangent = Vector3.Cross(n, tangent);
        const float golden = 2.39996323f;
        for (int i = 0; i < result.Length; i++)
        {
            // 余弦加权：r = sqrt((i+0.5)/N)，theta = i*golden
            float r = MathF.Sqrt((i + 0.5f) / result.Length);
            float theta = i * golden;
            result[i] = Vector3.Normalize(
                n * MathF.Sqrt(Math.Max(0f, 1f - r * r)) +
                (tangent * MathF.Cos(theta) + bitangent * MathF.Sin(theta)) * r);
        }
        return result;
    }

    /// <summary>
    /// 漫反射 GI：从 surfacePos 沿法线偏移半个锥径，按余弦加权方向发射多个宽锥，
    /// 累加 ConeTrace 结果并按样本数归一，再乘以该处体素反照率。
    /// </summary>
    public Vector3 GatherDiffuseGI(Vector3 surfacePos, Vector3 normal, int sampleCount = 8,
        float maxDist = 0f, float tanHalfAngle = 0.577f)
    {
        _stats.Gathers++;
        if (!_stats.DirectLightingInjected || sampleCount <= 0) return Vector3.Zero;
        var n = normal.LengthSquared() > Eps ? Vector3.Normalize(normal) : Vector3.UnitY;
        float distance = maxDist > 0f ? maxDist : Extent * 2f;
        var origin = surfacePos + n * VoxelSize;
        var dirs = BuildHemisphereDirections(n, sampleCount);
        Vector3 sum = Vector3.Zero;
        foreach (var d in dirs) sum += ConeTrace(origin, d, tanHalfAngle, distance);
        var albedo = SampleAlbedo(surfacePos);
        return sum * (1f / dirs.Length) * albedo;
    }

    private Vector3 SampleAlbedo(Vector3 world)
    {
        var p = ToVoxelSpace(world);
        int x = Math.Clamp((int)MathF.Round(p.X), 0, Resolution - 1);
        int y = Math.Clamp((int)MathF.Round(p.Y), 0, Resolution - 1);
        int z = Math.Clamp((int)MathF.Round(p.Z), 0, Resolution - 1);
        var a = _albedo[Index(x, y, z, Resolution)];
        return a.LengthSquared() > Eps ? a : Vector3.One;
    }

    /// <summary>登记口径的可观察诊断文本（不是性能测量）。</summary>
    public string Describe() => _stats.Describe();
}
