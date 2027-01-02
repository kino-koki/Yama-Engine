// ProbeFieldCpuGatherTests.cs — ProbeField 完整 CPU GI 帧管线深度回归
// 覆盖: 帧计划与 Camera 矩阵 / 声明与守卫 / 空层时的精确合成（直接光+环境项）/
//       SSGI 屏幕深度测试射线步进 / à trous 迭代与 taps 精确计数 / 方差引导 /
//       时序累积收敛与 ping-pong / 邻域裁剪与深度亏格 / 体素 GI 层接线 /
//       质量预设影响真实阶段 / 运动矢量重投影 / 诊断文本 / 端到端闭环。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class ProbeFieldCpuGatherTests
{
    private const int W = 8;
    private const int H = 8;

    private static ProbeFieldGlobalIllumination MakeGi(ProbeFieldGISettings? settings = null)
        => new(null!, settings ?? new ProbeFieldGISettings());

    private static ProbeFieldCpuGatherFrame Flat(float c = 0.25f, float depth = 0.5f,
        int w = W, int h = H)
    {
        var f = new ProbeFieldCpuGatherFrame(w, h);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            f.Color[y, x] = new Vector3(c, c, c);
            f.Normal[y, x] = Vector3.UnitY;
            f.Depth[y, x] = depth;
        }
        return f;
    }

    private static Vector3 Center(Vector3[,] a) => a[a.GetLength(0) / 2, a.GetLength(1) / 2];
    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    private static ProbeFieldGISettings NoLayers()
        => new()
        {
            EnableSSGI = false,
            EnableVoxelScene = false,
            EnableHardwareRT = false,
            EnableProbeGrid = false,
            EnableSurfaceCache = false,
            SvgfIterations = 2
        };

    private static Vector3 Ambient(ProbeFieldGISettings s)
        => s.SkyLightColor * s.SkyLightIntensity * s.AmbientMultiplier;

    /// <summary>与 CPU 体积范围匹配的大水平面（真实 EditableMesh 几何）。</summary>
    private static EditableMesh MakeFloor(float half = 60f)
    {
        var mesh = new EditableMesh { Name = "GatherFloor" };
        mesh.Vertices.Add(new Vector3(-half, 0, -half));
        mesh.Vertices.Add(new Vector3(half, 0, half));
        mesh.Vertices.Add(new Vector3(half, 0, -half));
        mesh.Vertices.Add(new Vector3(-half, 0, half));
        for (int i = 0; i < 4; i++) mesh.Normals.Add(Vector3.UnitY);
        mesh.Faces.Add(new MeshFace(0, 1, 2));
        mesh.Faces.Add(new MeshFace(0, 3, 1));
        return mesh;
    }

    // ══════════════════════════════════════════════════════════════
    //  0. Render 帧计划 / 守卫
    // ══════════════════════════════════════════════════════════════

    /// <summary>Render 编排参数由 Camera 真实推导，prevViewProj 登记后生效。</summary>
    public static void TestRenderFramePlanFromCamera()
    {
        var gi = MakeGi();
        var cam = new Camera
        {
            Position = new Vector3(1f, 2f, 3f),
            Forward = new Vector3(0f, 0f, -1f),
            Up = Vector3.UnitY,
            FieldOfView = MathF.PI / 3f,
            Aspect = 1.5f,
            NearClip = 0.1f,
            FarClip = 100f
        };
        var p0 = gi.BuildRenderFramePlan(cam, W, H);
        AssertTrue(p0.View == cam.ViewMatrix, "view 应来自 Camera.ViewMatrix。");
        AssertTrue(p0.Projection == cam.ProjectionMatrix, "proj 应来自 Camera.ProjectionMatrix。");
        AssertTrue(p0.ViewProjection == cam.ViewMatrix * cam.ProjectionMatrix,
            "viewProj 应是真实的矩阵乘积。");
        AssertTrue(!p0.HadPrevViewProjection, "首帧不应有登记的上一帧矩阵。");
        AssertTrue(p0.PrevViewProjection == p0.ViewProjection,
            "无登记时 prevViewProj 显式退化为当前矩阵。");
        AssertTrue(p0.CameraPosition == cam.Position, "应登记真实相机位置。");
        AssertEqual(W, p0.Width, "宽应使用传入值。");
        AssertEqual(H, p0.Height, "高应使用传入值。");

        var prev = Matrix4x4.CreateTranslation(4f, 0f, 0f);
        gi.SetPrevViewProjection(prev);
        AssertTrue(gi.HasPrevViewProjection, "登记后应标记有效。");
        AssertTrue(gi.PrevViewProjection == prev, "应返回登记的矩阵。");
        var p1 = gi.BuildRenderFramePlan(cam, W, H);
        AssertTrue(p1.HadPrevViewProjection, "计划应反映已有上一帧矩阵。");
        AssertTrue(p1.PrevViewProjection == prev, "计划应使用真实上一帧矩阵。");
        AssertTrue(p1.PrevViewProjection != p1.ViewProjection, "运动相机下两者不得相等。");
        AssertEqual(1, gi.BuildRenderFramePlan(cam, 0, -4).Width, "极小/负尺寸应保底为 1。");
        AssertEqual(1, gi.BuildRenderFramePlan(cam, 0, -4).Height, "极小/负尺寸应保底为 1。");
    }

    /// <summary>初始诊断与非法输入守卫。</summary>
    public static void TestInitialDiagnosticsAndGuards()
    {
        var gi = MakeGi();
        AssertTrue(gi.RenderFrameDiagnostics != null, "应暴露 Render 帧诊断。");
        AssertTrue(!gi.RenderFrameDiagnostics.OrchestrationDriven, "未 Render 时不应标记已驱动编排。");
        AssertEqual(0, gi.CpuGatherStats.Frames, "初始帧数应为 0。");
        AssertTrue(!gi.CpuGatherHasHistory, "初始不应有 CPU GI 历史。");
        AssertTrue(gi.CpuGatherHistory == null, "初始历史缓冲应为 null。");
        AssertTrue(!gi.HasPrevViewProjection, "初始不应有上一帧矩阵。");

        bool badFrame = false, badRender = false;
        try { _ = new ProbeFieldCpuGatherFrame(0, 8); }
        catch (ArgumentOutOfRangeException) { badFrame = true; }
        try { gi.RenderCpu(null!, Matrix4x4.Identity, Matrix4x4.Identity); }
        catch (ArgumentNullException) { badRender = true; }
        AssertTrue(badFrame && badRender, "非法输入应显式抛异常。");
        var text = gi.CpuGatherStats.Describe();
        AssertTrue(text.Contains("frames=0") && text.Contains("ssgi(rays/hits/steps)"),
            "诊断文本应可解析。");
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 空层精确合成
    // ══════════════════════════════════════════════════════════════

    /// <summary>两个 GI 层都关闭时，输出精确等于直接光 + 天空环境项，不合成间接光。</summary>
    public static void TestNoLayersProducesExactDirectPlusAmbient()
    {
        var cfg = NoLayers();
        cfg.SkyLightColor = new Vector3(0.4f, 0.6f, 1.0f);
        cfg.SkyLightIntensity = 1f;
        cfg.AmbientMultiplier = 0.15f;
        var gi = MakeGi(cfg);
        var f = Flat(0.25f);
        var r = gi.RenderCpu(f, Matrix4x4.Identity, Matrix4x4.Identity);
        var ambient = Ambient(cfg);
        var expected = new Vector3(0.25f) + ambient;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            AssertTrue((r.Output[y, x] - expected).Length() < 1e-4f,
                "关闭所有 GI 层时输出应精确等于直接光 + 环境项。");
            AssertTrue(r.Indirect[y, x].Length() < 1e-5f, "不应合成任何间接光。");
        }
        AssertEqual(0, r.Stats.SsgiRays, "不应发射 SSGI 射线。");
        AssertEqual(0, r.Stats.VoxelGathers, "不应执行体素 GI 汇聚。");
        AssertEqual(cfg.SvgfIterations, r.Stats.AtrousIterations, "去噪仍应按配置执行。");
        AssertEqual(1, r.Stats.Frames, "应登记 1 帧。");
        AssertEqual((long)W * H, r.Stats.Pixels, "应登记真实像素数。");
        AssertTrue(gi.CpuGatherHasHistory, "首帧后应建立真实历史。");
        AssertTrue((r.Stats.LastJitter).LengthSquared() >= 0f, "抖动应为有限向量。");
    }

    /// <summary>环境项由 SkyLightColor × SkyLightIntensity × AmbientMultiplier 真实驱动。</summary>
    public static void TestAmbientTermFollowsSettings()
    {
        var a = NoLayers(); a.AmbientMultiplier = 0f;
        var b = NoLayers(); b.AmbientMultiplier = 0.5f;
        b.SkyLightColor = new Vector3(0.2f, 0.4f, 0.8f);
        var ra = MakeGi(a).RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
        var rb = MakeGi(b).RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
        var diff = Center(rb.Output) - Center(ra.Output);
        AssertTrue((diff - Ambient(b)).Length() < 1e-4f, "环境项差值应等于配置乘积。");
        AssertTrue(MathF.Abs(Center(ra.Output).X - 0.3f) < 1e-4f,
            "零环境乘数时输出应只剩直接光。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. SSGI 真实屏幕空间射线步进
    // ══════════════════════════════════════════════════════════════

    /// <summary>SSGI 用真实屏幕段深度测试命中，射线/命中/步数计数自洽。</summary>
    public static void TestSsgiScreenSpaceDepthRayMarch()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 4;
        cfg.SSGIRayStep = 2f;
        cfg.SSGIMaxRayLength = 64f;
        var gi = MakeGi(cfg);
        var f = Flat(0.6f);
        f.WorldRayLength = 0.2f;
        f.DepthThickness = 0.05f;
        f.DepthBias = 0.0001f;
        f.RotateSamples = false;
        var r = gi.RenderCpu(f, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertEqual(W * H * cfg.SSGISampleCount, r.Stats.SsgiRays,
            "每像素应发射 SSGISampleCount 条射线。");
        AssertTrue(r.Stats.SsgiHits > 0, "应存在真实的屏幕空间深度命中。");
        AssertTrue(r.Stats.SsgiHits < r.Stats.SsgiRays, "不应所有方向都命中（半球背向方向应 miss）。");
        AssertTrue(r.Stats.SsgiSteps >= r.Stats.SsgiRays, "每条射线至少走一步。");
        AssertTrue(r.Stats.SsgiSteps <= (long)r.Stats.SsgiRays * 32L,
            "步数应受 MaxRayLength/RayStep 上限约束。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r.Output[y, x]), "输出应为有限值。");
        AssertTrue(Center(r.Output).X > 0.6f - 1e-4f, "输出应不低于直接光。");
        AssertTrue(Center(r.Indirect).Length() >= 0f, "间接光缓冲应可用。");
    }

    /// <summary>间接光强度按 IndirectIntensity 线性缩放（同帧、关闭时序抖动）。</summary>
    public static void TestIndirectIntensityScalesLinearly()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 2;
        cfg.SvgfIterations = 2;
        var f1 = Flat(0.2f);
        f1.WorldRayLength = 0.2f; f1.DepthThickness = 0.05f;
        f1.DepthBias = 0.0001f; f1.RotateSamples = false; f1.IndirectIntensity = 1f;
        var f2 = Flat(0.2f);
        f2.WorldRayLength = 0.2f; f2.DepthThickness = 0.05f;
        f2.DepthBias = 0.0001f; f2.RotateSamples = false; f2.IndirectIntensity = 2f;
        var r1 = MakeGi(cfg).RenderCpu(f1, Matrix4x4.Identity, Matrix4x4.Identity);
        var r2 = MakeGi(cfg).RenderCpu(f2, Matrix4x4.Identity, Matrix4x4.Identity);
        var base1 = Center(r1.Output) - Ambient(cfg) - new Vector3(0.2f);
        var base2 = Center(r2.Output) - Ambient(cfg) - new Vector3(0.2f);
        AssertTrue(base1.Length() > 1e-5f, "应先产生真实间接光。");
        AssertTrue((base2 - base1 * 2f).Length() < 1e-4f,
            "IndirectIntensity 加倍应使间接贡献精确加倍。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. SVGF à trous 与方差
    // ══════════════════════════════════════════════════════════════

    /// <summary>à trous 迭代次数与 taps 精确等于 iterations × w×h×9，方差非负。</summary>
    public static void TestAtrousIterationsTapsAndVariance()
    {
        foreach (int iters in new[] { 0, 2, 4 })
        {
            var cfg = NoLayers();
            cfg.SvgfIterations = iters;
            var gi = MakeGi(cfg);
            var r = gi.RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
            AssertEqual(iters, r.Stats.AtrousIterations, "迭代次数应等于配置。");
            AssertEqual((long)iters * W * H * 9L, r.Stats.AtrousTaps,
                "每次迭代每像素应做 3×3 = 9 个 tap。");
            AssertEqual(H, r.Variance.GetLength(0), "方差缓冲高应一致。");
            AssertEqual(W, r.Variance.GetLength(1), "方差缓冲宽应一致。");
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                AssertTrue(r.Variance[y, x] >= 0f && float.IsFinite(r.Variance[y, x]),
                    "方差应为非负有限值。");
        }
    }

    /// <summary>质量预设真实改变 SSGI 采样数、去噪迭代与 bounce 层数。</summary>
    public static void TestQualityPresetsChangeRealStages()
    {
        foreach (var q in new[] { ProbeFieldQualityLevel.Low, ProbeFieldQualityLevel.Medium,
                                  ProbeFieldQualityLevel.High, ProbeFieldQualityLevel.Cinematic })
        {
            var cfg = NoLayers();
            cfg.EnableSSGI = true;
            cfg.ApplyQualityPreset(q);
            cfg.EnableVoxelScene = false;
            var gi = MakeGi(cfg);
            var f = Flat(0.4f);
            f.RotateSamples = false;
            f.WorldRayLength = 0.2f;
            var r = gi.RenderCpu(f, Matrix4x4.Identity, Matrix4x4.Identity);
            AssertEqual(W * H * cfg.SSGISampleCount, r.Stats.SsgiRays,
                q.ToString() + " 的 SSGI 射线数应由预设采样数决定。");
            AssertEqual(cfg.SvgfIterations, r.Stats.AtrousIterations,
                q.ToString() + " 的去噪迭代数应由预设决定。");
            AssertTrue(r.Stats.Describe().Contains("atrous(iter/taps)="), "诊断应含去噪统计。");
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 时序累积
    // ══════════════════════════════════════════════════════════════

    /// <summary>多帧恒定输入收敛、ping-pong 历史翻转、alpha 与诊断自洽。</summary>
    public static void TestTemporalConvergenceAndPingPong()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 2;
        cfg.SvgfIterations = 2;
        cfg.TemporalAlpha = 0.9f;
        var gi = MakeGi(cfg);
        Vector3[,]? hist1 = null, hist2 = null;
        for (int i = 0; i < 4; i++)
        {
            var f = Flat(0.35f);
            f.RotateSamples = false;
            f.WorldRayLength = 0.2f;
            var r = gi.RenderCpu(f, Matrix4x4.Identity, Matrix4x4.Identity);
            AssertTrue(Finite(Center(r.Output)), "输出应始终为有限值。");
            AssertTrue(r.Stats.ReprojectedOutOfBounds == 0, "零运动不应越界。");
            if (i == 0) hist1 = gi.CpuGatherHistory;
            if (i == 1) hist2 = gi.CpuGatherHistory;
        }
        AssertTrue(hist1 != null && hist2 != null && !ReferenceEquals(hist1, hist2),
            "双缓冲历史应在相邻帧翻转。");
        AssertEqual(4, gi.CpuGatherStats.Frames, "应累计 4 帧。");
        AssertEqual(4L * W * H, gi.CpuGatherStats.Pixels, "应累计真实像素数。");
        AssertTrue(gi.CpuGatherStats.AverageTemporalAlpha > 0f, "应真实参与时序混合。");
        AssertTrue(gi.CpuGatherStats.AverageTemporalAlpha <= 0.99f, "alpha 应有上限保护。");
        AssertTrue(gi.CpuGatherStats.Describe().Contains("history=1"), "诊断应含历史状态。");
    }

    /// <summary>邻域 YCoCg 裁剪抑制颜色突变 ghosting。</summary>
    public static void TestNeighborhoodClampSuppressesGhosting()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 2;
        cfg.SvgfIterations = 2;
        var gi = MakeGi(cfg);
        var f1 = Flat(0.2f); f1.RotateSamples = false; f1.WorldRayLength = 0.2f;
        gi.RenderCpu(f1, Matrix4x4.Identity, Matrix4x4.Identity);
        int before = gi.CpuGatherStats.ClippedHistory;
        var f2 = Flat(0.9f); f2.RotateSamples = false; f2.WorldRayLength = 0.2f;
        var r = gi.RenderCpu(f2, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertTrue(r.Stats.ClippedHistory > before, "颜色突变时历史应被邻域盒裁剪。");
        AssertTrue(Center(r.Output).X < 0.9f + Ambient(cfg).X + 1f,
            "裁剪后不应出现无界 ghost 能量。");
    }

    /// <summary>上一帧深度差超阈值触发亏格，时序 alpha 归零。</summary>
    public static void TestDepthDisocclusionDropsHistory()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 2;
        cfg.TemporalAlpha = 0.9f;
        var gi = MakeGi(cfg);
        var f1 = Flat(0.4f, depth: 0.2f); f1.RotateSamples = false; f1.WorldRayLength = 0.2f;
        gi.RenderCpu(f1, Matrix4x4.Identity, Matrix4x4.Identity);
        var f2 = Flat(0.4f, depth: 0.2f); f2.RotateSamples = false; f2.WorldRayLength = 0.2f;
        gi.RenderCpu(f2, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertTrue(gi.CpuGatherStats.SumTemporalAlpha > 0f, "前两帧应真实累积历史权重。");
        float alphaBefore = gi.CpuGatherStats.SumTemporalAlpha;
        var f3 = Flat(0.4f, depth: 0.8f);
        f3.RotateSamples = false; f3.WorldRayLength = 0.2f;
        f3.DepthDisocclusionThreshold = 0.1f;
        var r = gi.RenderCpu(f3, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertTrue(MathF.Abs(gi.CpuGatherStats.SumTemporalAlpha - alphaBefore) < 1e-6f,
            "深度亏格时本帧不应累加任何历史权重。");
        AssertTrue(Finite(Center(r.Output)), "亏格后输出仍应有限。");
    }

    // ══════════════════════════════════════════════════════════════
    //  5. 运动矢量与越界
    // ══════════════════════════════════════════════════════════════

    /// <summary>显式运动矢量被采用；越界重投影登记且回退当前帧。</summary>
    public static void TestMotionVectorsAndOutOfBounds()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = true;
        cfg.SSGISampleCount = 2;
        var gi = MakeGi(cfg);
        var f1 = Flat(0.3f); f1.RotateSamples = false;
        gi.RenderCpu(f1, Matrix4x4.Identity, Matrix4x4.Identity);

        var f2 = Flat(0.7f);
        f2.RotateSamples = false;
        f2.Motion = new Vector2[H, W];
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) f2.Motion[y, x] = new Vector2(1000f, 1000f);
        var r = gi.RenderCpu(f2, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertTrue(MathF.Abs(r.Motion[3, 3].X - 1000f) < 1e-4f, "应采用显式运动矢量。");
        AssertTrue(r.Stats.ReprojectedOutOfBounds > 0, "越界应被登记。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r.Output[y, x]), "越界后输出应无 NaN。");
    }

    /// <summary>无显式运动时由真实深度重投影生成运动矢量（平移 prevViewProj 解析值）。</summary>
    public static void TestMotionVectorsFromDepthReprojection()
    {
        var cfg = NoLayers();
        cfg.EnableSSGI = false;
        cfg.SvgfIterations = 1;
        var gi = MakeGi(cfg);
        var prev = Matrix4x4.CreateTranslation(0.1f, 0f, 0f);
        var r = gi.RenderCpu(Flat(0.3f), Matrix4x4.Identity, prev);
        // prevClip.X = world.X + 0.1 → prevUV.X = u + 0.05 → motion.X = -0.05*W
        AssertTrue(MathF.Abs(r.Motion[3, 3].X - (-0.05f * W)) < 1e-3f,
            "深度重投影应产生解析可推导的运动矢量。");
        AssertTrue(MathF.Abs(r.Motion[3, 3].Y) < 1e-4f, "无垂直运动时 Y 应为 0。");
        AssertEqual(H, r.Motion.GetLength(0), "运动矢量缓冲高应一致。");
        AssertEqual(W, r.Motion.GetLength(1), "运动矢量缓冲宽应一致。");
    }

    // ══════════════════════════════════════════════════════════════
    //  6. 体素 GI 层接线与端到端
    // ══════════════════════════════════════════════════════════════

    /// <summary>纯 CPU 体素层接线：未体素化不合成 GI，体素化后真实执行多 bounce 汇聚。</summary>
    public static void TestVoxelLayerIntegration()
    {
        var cfg = NoLayers();
        cfg.EnableVoxelScene = true;
        cfg.BounceCount = 3;
        cfg.VoxelVolumeResolution = 128;
        cfg.VoxelVolumeExtent = 100f;
        var gi = MakeGi(cfg);
        AssertTrue(gi.CpuVoxelVolume == null, "初始不应懒分配 CPU 体素体积。");

        gi.InitializeCpuGather();
        AssertTrue(gi.VoxelScene != null, "纯 CPU 初始化应建立体素场景。");
        AssertTrue(gi.CpuVoxelVolume == null, "仅建立场景不应触发体素体积懒分配。");
        var before = gi.RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
        AssertEqual(0, before.Stats.VoxelGathers, "未做 CPU 体素化时不应伪造体素 GI。");

        var meshes = new List<ProbeFieldCpuMeshInstance>
        { new(MakeFloor(), null, new Vector3(0.7f, 0.7f, 0.7f)) };
        var volume = gi.VoxelizeCpuGeometry(meshes, new Vector3(0f, -1f, 0f));
        AssertTrue(volume != null && gi.CpuVoxelVolume != null, "应返回真实 CPU 体素体积。");
        AssertTrue(volume!.Stats.DirectLightingInjected, "应注入真实直接光照。");
        AssertTrue(volume.CountOccupied() > 0, "大水平面应被体素化。");

        var after = MakeGi(cfg);
        after.InitializeCpuGather();
        var r = after.RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
        // 新实例没有体素体积，仍应严格不伪造。
        AssertEqual(0, r.Stats.VoxelGathers, "不同实例的体素数据不得共享或伪造。");

        var r2 = gi.RenderCpu(Flat(0.3f), Matrix4x4.Identity, Matrix4x4.Identity);
        AssertEqual(W * H * cfg.BounceCount, r2.Stats.VoxelGathers,
            "每像素应执行 BounceCount 次真实体素 GI 汇聚。");
        AssertEqual(r2.Stats.VoxelGathers, r2.Stats.BouncePasses, "bounce 计数应自洽。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r2.Output[y, x]), "体素 GI 输出应有限。");
    }

    /// <summary>端到端闭环：SSGI + 体素 + SVGF + 时序 + 汇聚，两帧结果稳定且诊断完整。</summary>
    public static void TestEndToEndTwoFrameClosure()
    {
        var cfg = new ProbeFieldGISettings
        {
            EnableSSGI = true, EnableVoxelScene = true, EnableHardwareRT = false,
            EnableProbeGrid = false, EnableSurfaceCache = false,
            SSGISampleCount = 2, SvgfIterations = 2, BounceCount = 2,
            TemporalAlpha = 0.9f, VoxelVolumeResolution = 128, VoxelVolumeExtent = 100f
        };
        var gi = MakeGi(cfg);
        gi.InitializeCpuGather();
        var meshes = new List<ProbeFieldCpuMeshInstance>
        { new(MakeFloor(), null, new Vector3(0.6f, 0.6f, 0.6f)) };
        gi.VoxelizeCpuGeometry(meshes, new Vector3(0f, -1f, 0f));
        var prev = Matrix4x4.CreateTranslation(0.02f, 0f, 0f);
        ProbeFieldCpuGatherResult? last = null;
        for (int i = 0; i < 2; i++)
        {
            var f = Flat(0.45f);
            f.RotateSamples = false;
            f.WorldRayLength = 0.2f;
            last = gi.RenderCpu(f, Matrix4x4.Identity, prev);
            AssertEqual(W, last.Width, "输出宽应一致。");
            AssertEqual(H, last.Height, "输出高应一致。");
            AssertTrue(last.Output.GetLength(0) == H && last.Output.GetLength(1) == W,
                "输出缓冲尺寸应一致。");
            AssertTrue(last.Indirect.GetLength(0) == H, "间接缓冲尺寸应一致。");
        }
        AssertTrue(last != null, "应产出两帧结果。");
        AssertTrue(last!.Stats.SsgiRays > 0 && last.Stats.VoxelGathers > 0 &&
                   last.Stats.AtrousIterations > 0 && last.Stats.Frames == 2,
            "各阶段都应真实执行。");
        AssertTrue(gi.CpuGatherHasHistory && gi.CpuGatherHistory != null, "应建立 ping-pong 历史。");
        var s = last.Stats.Describe();
        AssertTrue(s.Contains("frames=2") && s.Contains("voxelGathers=") && s.Contains("avgAlpha="),
            "诊断文本应完整可解析。");
        AssertTrue(Finite(last.Stats.LastOutputCenter), "诊断中心像素应为有限值。");
    }
}
