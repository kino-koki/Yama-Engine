// CpuProbeBakingTests.cs — CPU 探针烘焙 / 辐照度体积完整模块深度回归
// 覆盖: cubemap 方向↔面/UV 互逆 / 立体角积分 / 双线性采样 / 6 面视图矩阵 /
//       真实射线-三角形场景渲染 / 立体角加权 SH 投影 / GIProbe 写入与时间累积 /
//       辐照度体积三线性插值与余弦卷积 / ProbeBaker 优先级调度 / 反射探针混合 /
//       以及「场景 → cubemap → SH → 探针网格 → 体积 → 采样」端到端闭环。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class CpuProbeBakingTests
{
    private const int Res = 8;
    private const float FourPi = 12.5663706f;

    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    /// <summary>水平四边形（y=0，法线 +Y），用于真实射线求交场景。</summary>
    private static EditableMesh MakeFloor(float half = 3f)
    {
        var m = new EditableMesh { Name = "CpuBakeFloor" };
        m.Vertices.Add(new Vector3(-half, 0f, -half));
        m.Vertices.Add(new Vector3(half, 0f, half));
        m.Vertices.Add(new Vector3(half, 0f, -half));
        m.Vertices.Add(new Vector3(-half, 0f, half));
        for (int i = 0; i < 4; i++) m.Normals.Add(Vector3.UnitY);
        m.Faces.Add(new MeshFace(0, 1, 2));
        m.Faces.Add(new MeshFace(0, 3, 1));
        return m;
    }

    private static CpuProbeBakeScene MakeScene(Vector3? sky = null, Vector3? light = null)
    {
        var scene = new CpuProbeBakeScene
        {
            LightDirection = -Vector3.UnitY,
            LightColor = light ?? Vector3.Zero,
            SkyColor = sky ?? Vector3.Zero,
            Ambient = 0f,
        };
        scene.SetMeshes(new List<CpuProbeBakeMesh> { new(MakeFloor(), null, new Vector3(0.8f, 0.6f, 0.4f)) });
        return scene;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. Cubemap 基础
    // ══════════════════════════════════════════════════════════════

    /// <summary>方向 → (face,u,v) → 方向 应严格互逆，覆盖 6 个主轴与随机斜向。</summary>
    public static void TestCpuCubemapDirectionRoundTrip()
    {
        Vector3[] dirs =
        {
            Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ,
            Vector3.Normalize(new Vector3(1f, 0.3f, 0.7f)),
            Vector3.Normalize(new Vector3(-0.4f, 1f, 0.2f)),
            Vector3.Normalize(new Vector3(0.5f, -0.8f, -1f)),
            Vector3.Normalize(new Vector3(-1f, -0.2f, 0.6f)),
        };
        foreach (var d in dirs)
        {
            var (face, u, v) = CpuCubemap.FaceAndUV(d);
            AssertTrue(face >= 0 && face <= 5, "面索引应在 [0,5]。");
            AssertTrue(MathF.Abs(u) <= 1.0001f && MathF.Abs(v) <= 1.0001f,
                "面内坐标应落在 [-1,1]。");
            var back = CpuCubemap.Direction(face, u, v);
            AssertTrue((back - Vector3.Normalize(d)).Length() < 1e-5f,
                "方向 → 面/UV → 方向 应互逆: " + d.ToString());
        }
        // 逐 texel 方向也应能反投影回同一面与坐标。
        for (int face = 0; face < 6; face++)
        {
            var d = CpuCubemap.TexelDirection(face, 3, 5, Res);
            var (f2, _, _) = CpuCubemap.FaceAndUV(d);
            AssertEqual(face, f2, "texel 方向应反投影回原面。");
        }
        var zero = CpuCubemap.FaceAndUV(Vector3.Zero);
        AssertTrue(zero.Face >= 0 && zero.Face <= 5, "零方向应有确定性回退。");
    }

    /// <summary>全 6 面立体角微元求和收敛到 4π，且随分辨率提升更精确。</summary>
    public static void TestCpuCubemapSolidAngleIntegratesTo4Pi()
    {
        float sum8 = 0f, sum16 = 0f;
        for (int f = 0; f < 6; f++)
        {
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++) sum8 += CpuCubemap.SolidAngle(f, x, y, 8);
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++) sum16 += CpuCubemap.SolidAngle(f, x, y, 16);
        }
        AssertTrue(MathF.Abs(sum8 - FourPi) < 0.15f, "8³ 面采样 Σdω 应接近 4π，实际 " + sum8.ToString("F5"));
        AssertTrue(MathF.Abs(sum16 - FourPi) < 0.05f, "16² 面采样 Σdω 应更接近 4π，实际 " + sum16.ToString("F5"));
        AssertTrue(MathF.Abs(sum16 - FourPi) <= MathF.Abs(sum8 - FourPi), "提高分辨率不得变差。");
    }

    /// <summary>Cubemap 像素读写、Clear/Sum 与双线性采样。</summary>
    public static void TestCpuCubemapTexelsAndBilinearSample()
    {
        var cube = new CpuCubemap(Res);
        AssertEqual(6 * Res * Res, (int)(6L * cube.Resolution * cube.Resolution), "6 面像素容量应一致。");
        AssertTrue(cube.Sum() == Vector3.Zero, "初始像素应全零。");
        AssertTrue(!cube.SetTexel(0, -1, 0, Vector3.One), "越界写入应拒绝。");
        AssertTrue(!cube.GetTexel(0, Res, 0, out _), "越界读取应拒绝。");

        cube.Clear(new Vector3(0.5f, 0.25f, 0.75f));
        AssertTrue(MathF.Abs(cube.Sum().X - 0.5f * 6 * Res * Res) < 1e-3f, "Sum 应等于常量乘像素数。");
        AssertTrue(MathF.Abs(cube.Sample(Vector3.UnitX).X - 0.5f) < 1e-4f,
            "常量 cubemap 任意方向采样应还原常量。");

        cube.Clear(Vector3.Zero);
        // face 4 (+Z) 的 (3,4) 写入 2，邻 texel 为 0；中点采样应为 1。
        AssertTrue(cube.SetTexel(4, 3, 4, new Vector3(2f, 0f, 0f)), "应能写入合法 texel。");
        var d0 = CpuCubemap.TexelDirection(4, 3, 4, Res);
        AssertTrue(MathF.Abs(cube.Sample(d0).X - 2f) < 0.02f, "texel 中心采样应还原写入值。");
        var d1 = CpuCubemap.TexelDirection(4, 4, 4, Res);
        var mid = cube.Sample(Vector3.Normalize((d0 + d1) * 0.5f));
        AssertTrue(mid.X > 0f && mid.X < 2f, "相邻 texel 间应为双线性插值。");
        AssertTrue(Finite(mid), "采样值应为有限值。");
    }

    /// <summary>6 面视图矩阵真实有效且把对应前向映射到 -Z（行向量约定）。</summary>
    public static void TestCpuCubemapBuildViewMatrices()
    {
        var center = new Vector3(2f, 3f, -4f);
        var mats = CpuCubemap.BuildViewMatrices(center);
        AssertEqual(6, mats.Length, "应生成 6 个视图矩阵。");
        Vector3[] forwards =
        {
            Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ
        };
        for (int f = 0; f < 6; f++)
        {
            AssertTrue(CpuCubemap.IsValidViewMatrix(mats[f]), "视图矩阵不得是全零占位。");
            AssertTrue(!CpuCubemap.IsValidViewMatrix(default), "default 矩阵应被识别为占位。");
            var transformed = Vector3.TransformNormal(forwards[f], mats[f]);
            AssertTrue((transformed + Vector3.UnitZ).Length() < 1e-4f,
                "面 " + f.ToString() + " 的前向应被 LookAt 映射到 -Z。");
            var eye = Vector3.Transform(center, mats[f]);
            AssertTrue(eye.Length() < 1e-4f, "眼点应被映射到视图空间原点。");
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 真实场景渲染与 SH 投影
    // ══════════════════════════════════════════════════════════════

    /// <summary>默认无光照/天空时，真实几何的场景渲染严格为 0（不合成环境色）。</summary>
    public static void TestCpuBakeSceneNoFakedRadiance()
    {
        var scene = MakeScene();
        AssertEqual(2, scene.TriangleCount, "四边形应展开为 2 个世界空间三角形。");
        var cube = scene.Render(new Vector3(0f, 2f, 0f), Res);
        AssertTrue(cube.Sum() == Vector3.Zero, "无光源/天空时所有 texel 应严格为 0。");
        AssertTrue(scene.Stats.RayHits > 0, "射线仍应真实命中地面三角形。");
        AssertEqual(1, scene.Stats.RenderedCubemaps, "应登记一次 cubemap 渲染。");
        AssertEqual(6L * Res * Res, scene.Stats.RenderedTexels, "应登记真实 texel 数。");
        AssertTrue(scene.Stats.Describe().Contains("hits="), "诊断文本应含命中数。");
    }

    /// <summary>天空与直接光开启后，命中/未命中方向都有真实且可区分的辐射度。</summary>
    public static void TestCpuBakeSceneRendersRealGeometryAndSky()
    {
        var scene = MakeScene(new Vector3(0.2f, 0.4f, 0.6f), new Vector3(1f, 1f, 1f));
        var cube = scene.Render(new Vector3(0f, 2f, 0f), Res);
        AssertTrue(cube.Sum().Length() > 0f, "有光照时应产生真实辐射度。");
        AssertTrue(scene.Stats.RayHits > 0, "应有射线命中地面。");

        // -Y 方向命中地面（+Y 法线，光源来自 +Y），应显著亮于 +Y 天空方向。
        var down = cube.Sample(-Vector3.UnitY);
        var up = cube.Sample(Vector3.UnitY);
        AssertTrue(down.Length() > up.Length(), "地面直接光应强于天空背景。");
        AssertTrue(Finite(down) && Finite(up), "辐射度应为有限值。");

        // 只给天空不给直接光：地面应只剩天空项，且明显变暗。
        var skyOnly = MakeScene(new Vector3(0.2f, 0.4f, 0.6f));
        var cube2 = skyOnly.Render(new Vector3(0f, 2f, 0f), Res);
        AssertTrue(cube2.Sample(-Vector3.UnitY).Length() < down.Length(),
            "去掉直接光后地面辐射度应下降。");
        AssertTrue(MathF.Abs(cube2.Sample(Vector3.UnitY).Z - up.Z) < 0.05f,
            "天空方向应与直接光无关。");
    }

    /// <summary>常量 cubemap 的 SH 投影只有 SH0 非零，且等于解析积分值。</summary>
    public static void TestCpuProbeSHProjectionAnalyticConstant()
    {
        var cube = new CpuCubemap(16);
        var L = new Vector3(0.4f, 0.6f, 0.8f);
        cube.Clear(L);
        var sh = CpuProbeBaking.ProjectCubemapToSH(cube, SHOrder.Order3);
        AssertEqual(27, sh.Length, "SH 系数数组应为 27 float。");
        float y00 = SphericalHarmonics.EvaluateSH9(Vector3.UnitY)[0];
        AssertTrue(MathF.Abs(sh[0] - L.X * y00 * FourPi) < 0.02f,
            "SH0.R 应等于 ∫ L Y00 dω = L*0.282095*4π。");
        AssertTrue(MathF.Abs(sh[1] - L.Y * y00 * FourPi) < 0.02f, "SH0.G 应为解析值。");
        AssertTrue(MathF.Abs(sh[2] - L.Z * y00 * FourPi) < 0.02f, "SH0.B 应为解析值。");
        for (int i = 3; i < 27; i++)
            AssertTrue(MathF.Abs(sh[i]) < 0.02f, "常量环境的 l≥1 系数应近零，索引 " + i.ToString());

        var sh4 = CpuProbeBaking.ProjectCubemapToSH(cube, SHOrder.Order2);
        AssertTrue(MathF.Abs(sh4[0] - sh[0]) < 1e-4f, "SH4 的 SH0 应一致。");
        for (int i = 12; i < 27; i++) AssertEqual(0f, sh4[i], "SH4 不应写高阶系数。");
    }

    /// <summary>方向性 cubemap 的 SH 投影产生真实方向性系数，且辐照度随法线变化。</summary>
    public static void TestCpuProbeSHProjectionDirectional()
    {
        var cube = new CpuCubemap(16);
        cube.Clear(Vector3.Zero);
        // 只把 +Y 面涂成强辐射度，制造方向性环境。
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
            cube.SetTexel((int)CpuCubeFace.PositiveY, x, y, new Vector3(3f, 2f, 1f));
        var sh = CpuProbeBaking.ProjectCubemapToSH(cube, SHOrder.Order3);
        AssertTrue(MathF.Abs(sh[0]) > 0.01f, "应有 DC 项。");
        AssertTrue(MathF.Abs(sh[4]) > 0.01f, "方向性环境应产生非零的一阶 SH 系数。");
        // 用仓库既有余弦卷积口径重建：+Y 法线应比 -Y 法线亮。
        var up = SphericalHarmonics.EvaluateIrradiance(sh, Vector3.UnitY, SHOrder.Order3);
        var down = SphericalHarmonics.EvaluateIrradiance(sh, -Vector3.UnitY, SHOrder.Order3);
        AssertTrue(up.Length() > down.Length(), "方向性 SH 应让上半球更亮。");
        AssertTrue(Finite(up) && Finite(down), "重建结果应为有限值。");
    }

    /// <summary>BakeProbe 把真实烘焙结果写入 GIProbe，blend 可做时间累积。</summary>
    public static void TestCpuProbeBakeWritesProbeSH()
    {
        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4));
        var scene = MakeScene(new Vector3(0.2f, 0.3f, 0.4f), new Vector3(1f, 1f, 1f));
        var sh = CpuProbeBaking.BakeProbe(grid, 0, scene, Res, SHOrder.Order3);
        AssertEqual(27, sh.Length, "应返回 27 个 SH 系数。");
        AssertTrue(scene.Stats.Projections == 1 && scene.Stats.BakedProbes == 1,
            "应登记一次投影与一次探针烘焙。");

        Span<float> stored = stackalloc float[27];
        ref var probe = ref grid.GetProbe(0);
        probe.CopySHTo(stored);
        for (int i = 0; i < 27; i++)
            AssertTrue(MathF.Abs(stored[i] - sh[i]) < 1e-5f, "GIProbe 应保存完整 SH 系数。");
        AssertTrue(probe.QueryIrradiance(Vector3.UnitY, SHOrder.Order3).Length() > 1e-4f,
            "烘焙后探针应能重建非零辐照度。");
        AssertTrue(probe.AccumulatedSamples > 0, "应推进累积采样数。");

        // blend = 0.5 的时间累积：结果应落在旧值与新值之间。
        var sh2 = CpuProbeBaking.ProjectCubemapToSH(
            MakeScene(new Vector3(0.9f)).Render(probe.Position, Res), SHOrder.Order3);
        CpuProbeBaking.WriteProbeSH(ref probe, sh2, SHOrder.Order3, 0.5f);
        probe.CopySHTo(stored);
        AssertTrue(MathF.Abs(stored[0] - 0.5f * (sh[0] + sh2[0])) < 1e-4f,
            "blend 应做真实线性时间累积。");
    }

    /// <summary>BakeGrid 烘焙所有活跃探针，剔除的探针不被写入。</summary>
    public static void TestCpuProbeBakeGridRespectsActiveProbes()
    {
        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4));
        grid.CullEmbeddedProbes(p => grid.GetProbe(0).Position == p); // 仅剔除 0 号
        var scene = MakeScene(new Vector3(0.3f), new Vector3(1f));
        int baked = CpuProbeBaking.BakeGrid(grid, scene, Res, SHOrder.Order3);
        AssertEqual(grid.ProbeCount - 1, baked, "应只烘焙活跃探针。");
        AssertEqual(baked, scene.Stats.BakedProbes, "统计应与烘焙数一致。");
        Span<float> sh0 = stackalloc float[27];
        grid.GetProbe(0).CopySHTo(sh0);
        AssertTrue(MathF.Abs(sh0[0]) < 1e-6f, "被剔除探针不应被写入。");
        AssertTrue(grid.GetProbe(1).QueryIrradiance(Vector3.UnitY, SHOrder.Order3).Length() > 1e-4f,
            "活跃探针应有辐照度。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 辐照度体积
    // ══════════════════════════════════════════════════════════════

    /// <summary>CPU 辐照度体积的写入/读取/三线性插值与余弦卷积。</summary>
    public static void TestCpuIrradianceVolumeTrilinear()
    {
        var vol = new CpuIrradianceVolume(new Vector3i(4, 4, 4), new Vector3(4, 4, 4));
        AssertEqual(0, vol.WrittenVoxels, "初始体积应为空。");
        AssertTrue(vol.SampleIrradiance(Vector3.Zero, Vector3.UnitY) == Vector3.Zero,
            "空体积采样应严格为 0。");
        AssertTrue(!vol.SetVoxelSH(-1, 0, 0, new float[27]), "越界写入应拒绝。");
        AssertTrue(!vol.GetVoxelSH(0, 4, 0, new float[27]), "越界读取应拒绝。");

        var sh = new float[27];
        sh[0] = 2f; sh[1] = 3f; sh[2] = 4f; // 仅 DC 项
        AssertTrue(vol.SetVoxelSH(1, 2, 2, sh), "应写入合法体素。");
        AssertTrue(vol.SetVoxelSH(2, 2, 2, sh), "应写入相邻体素。");
        Span<float> read = stackalloc float[27];
        AssertTrue(vol.GetVoxelSH(1, 2, 2, read), "应读回合法体素。");
        AssertEqual(2f, read[0], "读回系数应一致。");
        AssertTrue(vol.Samples > 0, "应登记采样次数。");

        Span<float> sampled = stackalloc float[27];
        vol.SampleSH(Vector3.Zero, sampled);
        AssertTrue(sampled[0] > 0f && sampled[0] < 2f,
            "中心位置应在相邻体素间三线性插值。");
        AssertTrue(vol.SampleIrradiance(Vector3.Zero, Vector3.UnitY).Length() > 0f,
            "体积应能重建辐照度。");
        var direct = SphericalHarmonics.EvaluateIrradiance(sampled, Vector3.UnitY, SHOrder.Order3);
        AssertTrue((vol.SampleIrradiance(Vector3.Zero, Vector3.UnitY) - direct).Length() < 1e-5f,
            "体积采样应与直接余弦卷积一致。");
    }

    /// <summary>BuildFromProbeGrid 要求分辨率一致，不静默重采样。</summary>
    public static void TestCpuIrradianceVolumeBuildFromGrid()
    {
        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4), SHOrder.Order3);
        var scene = MakeScene(new Vector3(0.2f, 0.3f, 0.4f), Vector3.One);
        CpuProbeBaking.BakeGrid(grid, scene, Res, SHOrder.Order3);

        var good = new CpuIrradianceVolume(new Vector3i(2, 2, 2), new Vector3(4, 4, 4));
        AssertTrue(good.BuildFromProbeGrid(grid), "同分辨率应成功灌入。");
        AssertEqual(grid.ProbeCount, good.WrittenVoxels, "应写入全部探针体素。");
        AssertTrue(good.SampleIrradiance(Vector3.Zero, Vector3.UnitY).Length() > 1e-4f,
            "灌入后体积应能重建真实辐照度。");

        var bad = new CpuIrradianceVolume(new Vector3i(3, 3, 3), new Vector3(4, 4, 4));
        AssertTrue(!bad.BuildFromProbeGrid(grid), "分辨率不一致应显式拒绝。");
        AssertEqual(0, bad.WrittenVoxels, "拒绝时不得写入任何体素。");
    }

    /// <summary>
    /// 接线端到端：IrradianceVolume 不再返回常量 0.3，灌入真实 SH 后
    /// 「场景 → cubemap → SH → 探针网格 → 体积 → 采样」闭环成立。
    /// </summary>
    public static void TestIrradianceVolumeIntegrationEndToEnd()
    {
        var volume = new IrradianceVolume(null!, new Vector3i(2, 2, 2), new Vector3(4, 4, 4));
        AssertTrue(volume.CpuVolumeIfCreated == null, "初始不应懒分配 CPU 体积。");
        AssertTrue(volume.SampleIrradiance(Vector3.Zero, Vector3.UnitY) == Vector3.Zero,
            "未灌入 SH 时应严格为 0，不再是常量 0.3。");
        AssertTrue(volume.CpuVolumeIfCreated != null, "采样后 CPU 体积应已创建。");

        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4));
        CpuProbeBaking.BakeGrid(grid, MakeScene(new Vector3(0.2f, 0.3f, 0.4f), Vector3.One),
            Res, SHOrder.Order3);
        AssertTrue(volume.BuildCpuVolumeFromGrid(grid), "应把真实烘焙 SH 灌入体积。");
        var up = volume.SampleIrradiance(Vector3.Zero, Vector3.UnitY);
        AssertTrue(Finite(up) && up.Length() > 1e-4f, "闭环采样应得到真实非零辐照度。");
        AssertTrue(MathF.Abs(volume.Extent.X - grid.Extent.X) < 1e-6f,
            "灌入后世界映射应与网格一致。");
        AssertTrue(volume.CpuVolume.WrittenVoxels == grid.ProbeCount,
            "CPU 体积体素数应等于探针数。");
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 调度与反射混合接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>ProbeBaker 的优先级队列与 CPU 烘焙路径（不再按索引倒序）。</summary>
    public static void TestProbeBakerCpuPriorityScheduling()
    {
        var baker = new ProbeBaker(null!) { ProbesPerFrame = 1, CubemapResolution = Res };
        var scene = baker.SetCpuBakeScene(MakeScene(new Vector3(0.2f, 0.3f, 0.4f), Vector3.One));
        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4));

        baker.EnqueueBake(0, 0.1f);
        baker.EnqueueBake(5, 0.9f);
        baker.EnqueueBake(3, 0.5f);
        baker.EnqueueBake(5, 0.2f); // 重复入队不得降低既有优先级
        int baked = baker.BakeCpu(grid, SHOrder.Order3);

        AssertEqual(1, baked, "每帧预算 1 应只烘焙 1 个探针。");
        AssertTrue(baker.LastCpuCubemap != null, "应保留真实 CPU cubemap。");
        Span<float> sh5 = stackalloc float[27];
        grid.GetProbe(5).CopySHTo(sh5);
        AssertTrue(MathF.Abs(sh5[0]) > 1e-5f, "最高优先级探针 (5) 应最先被烘焙。");
        Span<float> sh0 = stackalloc float[27];
        grid.GetProbe(0).CopySHTo(sh0);
        AssertTrue(MathF.Abs(sh0[0]) < 1e-6f, "低优先级探针本帧不应被写入。");
        AssertEqual(1, scene.Stats.BakedProbes, "统计应登记 1 次烘焙。");
        AssertEqual(1, baker.BakeCpu(grid, SHOrder.Order3), "第二帧应烘焙次高优先级探针。");
        AssertEqual(1, baker.BakeCpu(grid, SHOrder.Order3), "第三帧应烘焙最后一个探针。");
        AssertEqual(0, baker.BakeCpu(grid, SHOrder.Order3), "队列耗尽后应显式为 0。");
    }

    /// <summary>反射探针混合消费真实 CPU cubemap，无 CPU 数据时不合成常量颜色。</summary>
    public static void TestReflectionProbeCpuSamplingAndBlend()
    {
        var probe = new ReflectionProbe(null!);
        var blend = new ProbeBlending();
        var contributions = new List<(ReflectionProbe, float)> { (probe, 1f) };
        AssertTrue(blend.BlendReflections(contributions, Vector3.UnitX, Vector3.Zero) == Vector3.Zero,
            "无 CPU cubemap 时应严格为 0，不再返回 (0.3,0.3,0.4)。");

        var cube = new CpuCubemap(Res);
        cube.Clear(new Vector3(0.2f, 0.4f, 0.6f));
        probe.SetCpuCubemap(cube);
        AssertEqual(0f, probe.BlendWeight, "写入新 cubemap 应重置混合权重。");
        var sample = blend.BlendReflections(contributions, Vector3.UnitX, Vector3.Zero);
        AssertTrue(MathF.Abs(sample.X - 0.2f) < 1e-4f && MathF.Abs(sample.Z - 0.6f) < 1e-4f,
            "混合应消费真实 cubemap 像素。");
        AssertTrue(probe.SampleCpuReflection(Vector3.UnitY).Z > 0f, "CPU 反射采样应有效。");

        var bright = new CpuCubemap(Res);
        bright.Clear(Vector3.One);
        probe.SetCpuCubemap(bright);
        AssertTrue(probe.PreviousCpuCubemap != null, "应保留上一张 CPU cubemap。");
        probe.AdvanceBlend(0.125f);
        var mid = probe.SampleCpuReflection(Vector3.UnitX);
        AssertTrue(mid.X > 0.2f && mid.X < 1f, "混合权重应产生真实的中间值。");
        AssertTrue(blend.BlendReflections(contributions, Vector3.UnitX, Vector3.Zero).Length() > 0f,
            "混合结果应为有限非零值。");
    }

    /// <summary>MarkDirtyRegion 按距离给优先级，与真实调度连成一条链。</summary>
    public static void TestMarkDirtyRegionPrioritizesNearProbes()
    {
        var baker = new ProbeBaker(null!) { ProbesPerFrame = 1, CubemapResolution = Res };
        baker.SetCpuBakeScene(MakeScene(new Vector3(0.2f, 0.3f, 0.4f), Vector3.One));
        var grid = new ProbeGrid(new Vector3(2, 2, 2), new Vector3(4, 4, 4));
        var near = grid.GetProbe(0).Position;
        baker.MarkDirtyRegion(grid, near, 12f);
        AssertTrue(grid.GetProbe(0).BakePriority > 0f, "中心探针应获得非零优先级。");
        AssertEqual(1, baker.BakeCpu(grid, SHOrder.Order3), "预算 1 应烘焙 1 个探针。");
        Span<float> sh = stackalloc float[27];
        grid.GetProbe(0).CopySHTo(sh);
        AssertTrue(MathF.Abs(sh[0]) > 1e-5f, "距离最近的探针应最先被烘焙。");
    }
}
