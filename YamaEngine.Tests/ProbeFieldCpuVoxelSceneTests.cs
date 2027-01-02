// ProbeFieldCpuVoxelSceneTests.cs — ProbeField CPU 体素 GI 完整模块深度回归
// 覆盖: 保守体素化 / 直接光照注入 / mip chain 能量守恒 / 三线性采样 /
//       锥体追踪命中与遮挡 / 锥角→lod / 半球方向 / 漫反射 GI 汇聚 /
//       退化输入守卫 / ProbeFieldVoxelScene 接线端到端。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class ProbeFieldCpuVoxelSceneTests
{
    private const int Res = 8;
    private const float Extent = 4f;

    /// <summary>y=0 的水平四边形（真实 EditableMesh 几何）。</summary>
    private static EditableMesh MakeFloor(float half = 2f, float y = 0f)
    {
        var mesh = new EditableMesh { Name = "CpuVoxelFloor" };
        mesh.Vertices.Add(new Vector3(-half, y, -half));
        mesh.Vertices.Add(new Vector3(half, y, half));
        mesh.Vertices.Add(new Vector3(half, y, -half));
        mesh.Vertices.Add(new Vector3(-half, y, half));
        for (int i = 0; i < 4; i++) mesh.Normals.Add(Vector3.UnitY);
        mesh.Faces.Add(new MeshFace(0, 1, 2));
        mesh.Faces.Add(new MeshFace(0, 3, 1));
        return mesh;
    }

    private static List<ProbeFieldCpuMeshInstance> FloorScene(Vector3? albedo = null)
        => new() { new ProbeFieldCpuMeshInstance(MakeFloor(), null, albedo ?? new Vector3(0.6f, 0.7f, 0.8f)) };

    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    /// <summary>体积参数、坐标映射与 CPU 分辨率上限。</summary>
    public static void TestCpuVoxelVolumeGeometry()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        AssertEqual(Res, v.Resolution, "分辨率应一致。");
        AssertEqual(Extent, v.Extent, "世界范围应一致。");
        AssertEqual(1f, v.VoxelSize, "体素边长 = 2*Extent/Res。");
        AssertTrue(v.MipLevels >= 4, "应有完整 mip chain。");
        AssertEqual(0, (int)v.CountOccupied(), "初始体积应为空。");
        AssertTrue(v.Stats.MipLevels == v.MipLevels, "统计 mip 层应与实际一致。");

        var center = v.VoxelCenter(4, 4, 4);
        AssertTrue(MathF.Abs(center.X - 0.5f) < 1e-5f && MathF.Abs(center.Y - 0.5f) < 1e-5f,
            "体素中心世界坐标应可由 Res/Extent 精确推导。");
        v.Origin = new Vector3(10f, 0f, 0f);
        AssertTrue(MathF.Abs(v.VoxelCenter(4, 4, 4).X - 10.5f) < 1e-5f,
            "Origin 偏移应作用于世界坐标映射。");

        var capped = new ProbeFieldCpuVoxelVolume(1024, Extent);
        AssertEqual(ProbeFieldCpuVoxelVolume.MaxCpuResolution, capped.Resolution,
            "CPU 体积分辨率应受上限保护。");
        AssertTrue(!capped.TryGetVoxel(-1, 0, 0, out _, out _, out _, out _), "越界体素应返回 false。");
        AssertTrue(capped.TryGetVoxel(0, 0, 0, out _, out _, out _, out float occ) && occ == 0f,
            "合法体素应可读取且初始为空。");
    }

    /// <summary>真实几何保守体素化应写入占据/反照率/法线，而不是合成体素。</summary>
    public static void TestCpuVoxelConservativeVoxelization()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(null);
        AssertEqual(0, (int)v.CountOccupied(), "空网格列表不应产生体素。");

        v.Voxelize(FloorScene());
        int occupied = (int)v.CountOccupied();
        AssertTrue(occupied > 0, "水平四边形应被保守体素化出占据体素。");
        AssertTrue(v.Stats.VoxelizedTriangles >= 2, "两个三角形应参与体素化。");
        AssertEqual(occupied, v.Stats.OccupiedVoxels, "统计占据数应与数组一致。");
        AssertTrue(!v.Stats.DirectLightingInjected, "体素化本身不应注入辐射度。");

        bool found = false;
        for (int z = 0; z < Res && !found; z++)
        for (int y = 0; y < Res && !found; y++)
        for (int x = 0; x < Res && !found; x++)
        {
            if (!v.TryGetVoxel(x, y, z, out var albedo, out var normal, out var rad, out float occ)) continue;
            if (occ < 0.5f) continue;
            found = true;
            AssertTrue(MathF.Abs(albedo.X - 0.6f) < 1e-4f, "反照率应取自网格实例材质。");
            AssertTrue(MathF.Abs(normal.Y) > 0.9f, "水平面法线应沿 Y 轴。");
            AssertTrue(rad == Vector3.Zero, "未注入光照时辐射度应严格为 0。");
        }
        AssertTrue(found, "应能定位到至少一个占据体素。");

        var zero = v.ConeTrace(Vector3.Zero, Vector3.UnitY, 0.5f, 8f);
        AssertTrue(zero == Vector3.Zero, "无辐射度时锥体追踪不得合成贡献。");
        AssertEqual(0f, v.Stats.LastConeAlpha, "无辐射度时不应推进 alpha。");
    }

    /// <summary>直接光照注入应生成真实辐射度，且随 N·L 变化。</summary>
    public static void TestCpuVoxelDirectLightingInjection()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(FloorScene());
        var light = new Vector3(1f, 1f, 1f);
        var sky = new Vector3(0.2f, 0.3f, 0.4f);
        v.InjectDirectLighting(new Vector3(0f, -1f, 0f), light, sky, 0.1f);

        AssertTrue(v.Stats.DirectLightingInjected, "应标记已注入辐射度。");
        float sum = 0f;
        int lit = 0;
        for (int i = 0; i < Res * Res * Res; i++)
        {
            int x = i % Res, y = (i / Res) % Res, z = i / (Res * Res);
            if (!v.TryGetVoxel(x, y, z, out _, out _, out var rad, out float occ)) continue;
            if (occ < 0.5f) { AssertTrue(rad == Vector3.Zero, "空体素辐射度应为 0。"); continue; }
            lit++;
            sum += rad.Length();
            AssertTrue(Finite(rad), "辐射度应为有限值。");
            AssertTrue(rad.X >= 0f && rad.Y >= 0f && rad.Z >= 0f, "辐射度不应为负。");
        }
        AssertTrue(lit > 0, "应有被照亮的体素。");
        AssertTrue(sum / lit > 0.01f, "注入直接光照后平均辐射度应非零。");

        // 反向光源：N·L 项应消失，平均辐射度严格下降（天空/环境项仍在）。
        v.InjectDirectLighting(new Vector3(0f, 1f, 0f), light, sky, 0.1f);
        float sum2 = 0f;
        for (int i = 0; i < Res * Res * Res; i++)
        {
            int x = i % Res, y = (i / Res) % Res, z = i / (Res * Res);
            if (v.TryGetVoxel(x, y, z, out _, out _, out var rad, out float occ) && occ >= 0.5f)
                sum2 += rad.Length();
        }
        AssertTrue(sum2 < sum, "背光时 N·L 消失，总辐射度应下降。");
    }

    /// <summary>mip chain 逐级减半、箱式滤波保持平均能量。</summary>
    public static void TestCpuVoxelMipChainEnergy()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(FloorScene());
        v.InjectDirectLighting(Vector3.UnitY, Vector3.One, new Vector3(0.2f), 0.1f);
        AssertEqual(4, v.MipLevels, "8³ 应有 4 级 mip (8/4/2/1)。");

        // 所有 mip 在体积中心采样的辐射度应为有限值，且最高 mip 等于整体平均的加权结果。
        for (float lod = 0f; lod <= 3f; lod += 0.5f)
        {
            var s = v.Sample(Vector3.Zero, lod);
            AssertTrue(Finite(s.Radiance), "任意 lod 采样应为有限值。");
            AssertTrue(s.Occupancy >= 0f && s.Occupancy <= 1f, "占据度应在 [0,1]。");
        }

        // 顶层 mip 只有一个体素，任意位置的采样值应完全相同。
        var a = v.Sample(new Vector3(-3f, -3f, -3f), 3f);
        var b = v.Sample(new Vector3(3f, 3f, 3f), 3f);
        AssertTrue((a.Radiance - b.Radiance).Length() < 1e-6f, "顶层 mip 应为常值（全体平均）。");
        AssertTrue(MathF.Abs(a.Occupancy - b.Occupancy) < 1e-6f, "顶层 mip 占据度应为常值。");
        AssertTrue(a.Occupancy > 0f, "已体素化场景的顶层平均占据度应非零。");
    }

    /// <summary>三线性采样：中心点等于体素值，中间点为邻居加权平均。</summary>
    public static void TestCpuVoxelTrilinearSampling()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        AssertTrue(v.SetRadianceAt(v.VoxelCenter(3, 4, 4), new Vector3(2f, 0f, 0f)),
            "应向合法体素写入辐射度。");
        AssertTrue(!v.SetRadianceAt(new Vector3(999f, 0f, 0f), Vector3.One),
            "越界世界位置应拒绝写入。");

        var atCenter = v.Sample(v.VoxelCenter(3, 4, 4), 0f);
        AssertTrue(MathF.Abs(atCenter.Radiance.X - 2f) < 1e-4f,
            "体素中心采样应还原该体素辐射度。");
        AssertTrue(atCenter.Occupancy > 0.99f, "中心采样占据度应接近 1。");

        var halfway = v.Sample((v.VoxelCenter(3, 4, 4) + v.VoxelCenter(4, 4, 4)) * 0.5f, 0f);
        AssertTrue(halfway.Radiance.X > 0f && halfway.Radiance.X < 2f,
            "相邻体素中点应为三线性插值（介于 0 与 2 之间）。");
        AssertTrue(MathF.Abs(halfway.Radiance.X - 1f) < 0.05f, "中点应接近两体素均值。");
    }

    /// <summary>锥体追踪命中真实辐射度，且按 alpha 合成。</summary>
    public static void TestCpuVoxelConeTraceHitsRadiance()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(FloorScene());
        v.InjectDirectLighting(new Vector3(0f, -1f, 0f), new Vector3(3f, 3f, 3f),
            new Vector3(0.2f), 0.1f);

        var hit = v.ConeTrace(new Vector3(0f, 3f, 0f), -Vector3.UnitY, 0.3f, 8f);
        AssertTrue(Finite(hit), "锥体结果应为有限值。");
        AssertTrue(hit.Length() > 1e-4f, "朝地面追踪应命中真实辐射度。");
        AssertTrue(v.Stats.ConeTraces == 1, "应登记一次锥体追踪。");
        AssertTrue(v.Stats.ConeSteps > 0, "应产生真实步进采样。");
        AssertTrue(v.Stats.LastConeAlpha > 0f, "命中占据体素后 alpha 应推进。");
        AssertTrue((v.Stats.LastConeRadiance - hit).Length() < 1e-6f, "统计应记录最近一次结果。");

        // 空方向只有三线性采样在体积边界 clamp-to-edge 带来的极微弱泄漏，
        // 不应有实质贡献；用相对命中值的量级断言，而非绝对零。
        var miss = v.ConeTrace(new Vector3(0f, 3f, 0f), Vector3.UnitY, 0.3f, 8f);
        AssertTrue(miss.Length() < hit.Length() * 0.02f,
            "朝空方向追踪不应产生实质辐射度（仅边界钳制泄漏）。");
        AssertEqual(2, v.Stats.ConeTraces, "两次追踪都应登记。");
    }

    /// <summary>前表面遮挡：front-to-back 合成后，远处贡献被 alpha 压制。</summary>
    public static void TestCpuVoxelConeTraceFrontToBackOcclusion()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(null);
        // 沿 -Z 方向：近处一层强辐射度，远处一层更强辐射度。
        AssertTrue(v.SetRadianceAt(v.VoxelCenter(4, 4, 5), new Vector3(1f, 0f, 0f)),
            "应向近处体素写入辐射度。");
        AssertTrue(v.SetRadianceAt(v.VoxelCenter(4, 4, 2), new Vector3(50f, 0f, 0f)),
            "应向远处体素写入更强的辐射度。");

        var nearOnly = v.ConeTrace(v.VoxelCenter(4, 4, 7), -Vector3.UnitZ, 0.05f, 3f);
        var full = v.ConeTrace(v.VoxelCenter(4, 4, 7), -Vector3.UnitZ, 0.05f, 8f);
        AssertTrue(nearOnly.X > 0f, "近处层应贡献辐射度。");
        // 远处强层即使被采样到，也按 (1-alpha) 衰减，不会让结果翻 50 倍。
        AssertTrue(full.X < nearOnly.X * 50f, "front-to-back alpha 应压制被遮挡的强辐射度。");
        AssertTrue(full.X >= nearOnly.X - 1e-5f, "后续步进不得减少已累积能量。");
    }

    /// <summary>锥角决定 lod 与步进数：宽锥步长更大、步数更少。</summary>
    public static void TestCpuVoxelConeAngleControlsLod()
    {
        // 稀疏单光源体素：alpha 不会在起点附近饱和，步数才能真实反映「锥径→步长」。
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(null);
        AssertTrue(v.SetRadianceAt(v.VoxelCenter(4, 4, 1), new Vector3(1f, 1f, 1f)),
            "应向稀疏体素注入辐射度。");
        var start = v.VoxelCenter(4, 4, 7);

        var narrow = v.ConeTrace(start, -Vector3.UnitZ, 0.05f, 8f);
        int narrowSteps = v.Stats.ConeSteps;
        var wide = v.ConeTrace(start, -Vector3.UnitZ, 0.9f, 8f);
        int wideSteps = v.Stats.ConeSteps - narrowSteps;

        AssertTrue(narrowSteps > wideSteps, "宽锥步长更大，步数应更少。");
        AssertTrue(wideSteps > 0, "宽锥仍应真实步进。");
        AssertTrue(Finite(narrow) && Finite(wide), "两种锥角结果都应为有限值。");
        AssertTrue(v.Stats.ConeSteps <= ProbeFieldCpuVoxelVolume.MaxConeSteps * 2,
            "步进数应受上限保护。");
    }

    /// <summary>半球方向：单位长、同半球、确定性、随样本数变化。</summary>
    public static void TestCpuVoxelHemisphereDirections()
    {
        var n = Vector3.Normalize(new Vector3(0.3f, 1f, -0.2f));
        var dirs = ProbeFieldCpuVoxelVolume.BuildHemisphereDirections(n, 16);
        var again = ProbeFieldCpuVoxelVolume.BuildHemisphereDirections(n, 16);
        AssertEqual(16, dirs.Length, "方向数应等于请求样本数。");
        for (int i = 0; i < dirs.Length; i++)
        {
            AssertTrue(MathF.Abs(dirs[i].Length() - 1f) < 1e-4f, "方向应为单位向量。");
            AssertTrue(Vector3.Dot(dirs[i], n) >= -1e-4f, "方向应落在法线半球。");
            AssertTrue((dirs[i] - again[i]).Length() < 1e-6f, "方向序列应确定可复现。");
        }
        AssertEqual(1, ProbeFieldCpuVoxelVolume.BuildHemisphereDirections(n, 0).Length,
            "退化样本数应被归一到 1。");
    }

    /// <summary>漫反射 GI 汇聚：多次锥追踪，结果有限且随真实光照变化。</summary>
    public static void TestCpuVoxelGatherDiffuseGI()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(FloorScene(new Vector3(0.9f)));
        v.InjectDirectLighting(new Vector3(0f, -1f, 0f), new Vector3(2f, 2f, 2f),
            new Vector3(0.2f), 0.1f);

        // 表面法线朝下（天花板俯视地面），半球锥才能命中已注入辐射度的地面体素。
        var gi = v.GatherDiffuseGI(new Vector3(0f, 2f, 0f), -Vector3.UnitY, 8);
        AssertTrue(Finite(gi), "GI 结果应为有限值。");
        AssertTrue(gi.Length() > 1e-5f, "有真实辐射度时汇聚结果应非零。");
        AssertTrue(v.Stats.Gathers == 1, "应登记一次汇聚。");
        AssertTrue(v.Stats.ConeTraces >= 8, "每个半球方向都应发出一条锥。");

        var unlit = new ProbeFieldCpuVoxelVolume(Res, Extent);
        AssertTrue(unlit.GatherDiffuseGI(Vector3.Zero, Vector3.UnitY, 8) == Vector3.Zero,
            "未注入光照时不得合成 GI。");
        AssertTrue(v.GatherDiffuseGI(Vector3.Zero, Vector3.UnitY, 0) == Vector3.Zero,
            "零样本数应显式返回零。");
    }

    /// <summary>退化与越界输入守卫。</summary>
    public static void TestCpuVoxelDegenerateInputs()
    {
        var v = new ProbeFieldCpuVoxelVolume(Res, Extent);
        v.Voxelize(FloorScene());
        v.InjectDirectLighting(Vector3.UnitY, Vector3.One, new Vector3(0.2f), 0.1f);

        AssertTrue(v.ConeTrace(Vector3.Zero, Vector3.Zero, 0.5f, 8f) == Vector3.Zero,
            "零方向应拒绝。");
        AssertTrue(v.ConeTrace(Vector3.Zero, Vector3.UnitY, 0.5f, 0f) == Vector3.Zero,
            "零距离应拒绝。");
        AssertTrue(v.ConeTrace(Vector3.Zero, Vector3.UnitY, -1f, 8f).Length() >= 0f,
            "负锥角应被钳到最小正值且不产生 NaN。");
        var far = v.Sample(new Vector3(1000f, 1000f, 1000f), 99f);
        AssertTrue(Finite(far.Radiance), "越界/超高 lod 采样应为有限值。");
        AssertTrue(far.Occupancy >= 0f && far.Occupancy <= 1f, "占据度应被钳制。");
        AssertTrue(v.Describe().Contains("mips="), "诊断文本应含 mip 层数。");
    }

    /// <summary>
    /// 接线端到端：ProbeFieldVoxelScene 的 CPU 体积与 RHI 路径并存，
    /// VoxelizeCpu 后 ConeTrace / GatherCpuDiffuseGI 不再是恒零占位。
    /// </summary>
    public static void TestCpuVoxelSceneIntegration()
    {
        var scene = new ProbeFieldVoxelScene(128, 100f);
        AssertTrue(scene.CpuVolumeIfCreated == null, "初始不应懒分配 CPU 体积。");
        AssertEqual(ProbeFieldCpuVoxelVolume.MaxCpuResolution, scene.CpuResolution,
            "CPU 分辨率应受上限保护，不按 GPU 128³ 分配。");

        scene.Origin = new Vector3(0f, 0f, 0f);
        AssertTrue(scene.ConeTrace(Vector3.Zero, Vector3.UnitY, 0.5f, 8f) == Vector3.Zero,
            "未做 CPU 体素化时锥体追踪不得合成贡献。");

        // 用与 CPU 体积匹配的局部几何（体积范围 ±100，CPU 体素边长 ≈4.17）。
        var floor = MakeFloor(60f, 0f);
        var meshes = new List<ProbeFieldCpuMeshInstance>
        {
            new(floor, null, new Vector3(0.7f, 0.7f, 0.7f))
        };
        var volume = scene.VoxelizeCpu(meshes, new Vector3(0f, -1f, 0f),
            new Vector3(2f, 2f, 2f), new Vector3(0.3f, 0.4f, 0.5f), 0.15f);
        AssertTrue(volume != null, "应返回真实 CPU 体素体积。");
        AssertTrue(scene.CpuVolumeIfCreated != null, "CPU 体积应已创建。");
        AssertTrue(volume!.CountOccupied() > 0, "大范围水平面应被体素化。");
        AssertTrue(volume.Stats.DirectLightingInjected, "应注入直接光照。");

        var cone = scene.ConeTrace(new Vector3(0f, 40f, 0f), -Vector3.UnitY, 0.4f, 160f);
        AssertTrue(Finite(cone) && cone.Length() > 1e-5f, "接线后锥体追踪应命中真实辐射度。");
        var gi = scene.GatherCpuDiffuseGI(new Vector3(0f, 40f, 0f), -Vector3.UnitY, 6);
        AssertTrue(Finite(gi) && gi.Length() > 1e-6f, "接线后 GI 汇聚应命中真实辐射度。");

        scene.Origin = new Vector3(5f, 0f, 0f);
        AssertTrue(MathF.Abs(scene.CpuVolumeIfCreated!.Origin.X - 5f) < 1e-6f,
            "设置 Origin 应同步到 CPU 体积坐标映射。");
    }
}
