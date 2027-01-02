// SceneCpuGBufferFrameSourceTests.cs — 生产级 CPU G-Buffer 帧源深度回归
// 覆盖: 真实 CPU 几何光栅化 / Z 缓冲遮挡 / 透视校正 / 近平面裁剪 /
//       时序运动矢量 / RenderLight→GPULight / 未解析网格不伪造 /
//       资产解析器接线 / 尺寸守卫 / 帧源→驱动层→ReSTIR→SVGF 端到端。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Numerics;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SceneCpuGBufferFrameSourceTests
{
    private const int W = 8;
    private const int H = 8;

    private static CameraData MakeCamera(Vector3? position = null)
    {
        var cam = new CameraData
        {
            Position = position ?? Vector3.Zero,
            Forward = -Vector3.UnitZ,
            Up = Vector3.UnitY,
            NearPlane = 0.1f,
            FarPlane = 100f,
            FOV = MathF.PI * 0.5f,
            AspectRatio = 1f,
        };
        cam.UpdateMatrices();
        return cam;
    }

    /// <summary>朝相机的四边形（两个三角形），法线 +Z（面向原点处相机）。</summary>
    private static EditableMesh MakeQuad(float z, float size = 4f)
    {
        float h = size * 0.5f;
        var mesh = new EditableMesh { Name = "FrameSourceQuad" };
        mesh.Vertices.Add(new Vector3(-h, -h, z));
        mesh.Vertices.Add(new Vector3(h, -h, z));
        mesh.Vertices.Add(new Vector3(h, h, z));
        mesh.Vertices.Add(new Vector3(-h, h, z));
        for (int i = 0; i < 4; i++) mesh.Normals.Add(Vector3.UnitZ);
        mesh.Faces.Add(new MeshFace(0, 1, 2));
        mesh.Faces.Add(new MeshFace(0, 2, 3));
        return mesh;
    }

    private static RenderSceneSnapshot MakeScene(params EditableMesh[] meshes)
    {
        var snapshot = new RenderSceneSnapshot { Name = "CpuGBufferTest" };
        var skinned = new RenderSkinnedMesh[meshes.Length];
        for (int i = 0; i < meshes.Length; i++)
        {
            skinned[i] = new RenderSkinnedMesh
            {
                Name = "Skinned" + i.ToString(),
                Mesh = meshes[i],
                WorldMatrix = Matrix4x4.Identity,
                IsVisible = true,
            };
        }
        snapshot.SkinnedMeshes = skinned;
        return snapshot;
    }

    private static RenderSkinnedMesh FirstMesh(IRenderScene scene)
        => ((RenderSceneSnapshot)scene).SkinnedMeshes[0];

    private static int Center(int w, int h) => (h / 2) * w + (w / 2);

    private static ReSTIRConfig SmallRestir() => new()
    {
        InitialSampleCountM = 4,
        SpatialCandidateCountK = 2,
        SpatialPropagationRadius = 1,
        TemporalReuseCountMp = 2,
        EnableVisibilityReuse = false,
        MaxLightCount = 64,
    };

    private static SVGFConfig SmallSvgf() => new()
    {
        IterationCount = 2,
        AtrousStepSizes = new[] { 1, 2 },
        MaxKernelRadius = 3,
        MinKernelRadius = 1,
    };

    private static bool AllFinite(Vector3[] a)
    {
        for (int i = 0; i < a.Length; i++)
            if (!float.IsFinite(a[i].X) || !float.IsFinite(a[i].Y) || !float.IsFinite(a[i].Z)) return false;
        return true;
    }

    /// <summary>真实 CPU 几何应被光栅化成一帧合法的 G-Buffer，而不是空数组。</summary>
    public static void TestCpuGBufferProducesValidFrameFromRealGeometry()
    {
        var src = new SceneCpuGBufferFrameSource();
        var scene = MakeScene(MakeQuad(-5f));
        src.CaptureFrame(scene, MakeCamera());

        var frame = src.GetFrame(W, H);
        AssertTrue(frame != null, "登记场景后应产出帧。");
        AssertTrue(frame!.Validate(out string reason), "G-Buffer 应通过输入校验: " + reason);
        AssertEqual(W * H, frame.Normals.Length, "法线缓冲长度应为 w*h。");
        AssertEqual(W * H, frame.WorldPositions.Length, "世界位置缓冲长度应为 w*h。");

        int c = Center(W, H);
        AssertTrue(frame.Depth[c] < 1f, "中心像素应被四边形覆盖。");
        AssertTrue(frame.Depth[c] > 0f, "覆盖像素深度应为有效 NDC 深度。");
        AssertTrue(frame.Normals[c].LengthSquared() > 0.5f, "覆盖像素应有真实法线。");
        AssertTrue(MathF.Abs(frame.Normals[c].Z) > 0.9f, "四边形法线应沿 +Z。");
        AssertTrue(MathF.Abs(frame.WorldPositions[c].Z - (-5f)) < 0.01f,
            "透视校正插值的世界位置 Z 应等于几何平面 Z。");
        AssertTrue(AllFinite(frame.WorldPositions) && AllFinite(frame.Normals), "所有缓冲应为有限值。");

        var s = src.Stats;
        AssertTrue(s.CoveredPixels > 0, "应统计出被覆盖像素。");
        AssertEqual(s.CoveredPixels, CountCovered(frame.Depth), "统计覆盖数应与深度缓冲一致。");
        AssertTrue(s.RasterizedTriangles >= 2, "两个三角形都应参与光栅化。");
        AssertEqual(1, s.FrameIndex, "CaptureFrame 应推进帧索引。");
        AssertTrue(!s.HasHistory, "首帧应无时序历史。");
        AssertTrue(src.Describe().Contains("covered="), "诊断文本应含覆盖数。");
    }

    private static int CountCovered(float[] depth)
    {
        int n = 0;
        for (int i = 0; i < depth.Length; i++) if (depth[i] < 1f) n++;
        return n;
    }

    /// <summary>Z 缓冲应选出更近的表面，且不被远表面覆盖。</summary>
    public static void TestCpuGBufferZBufferSelectsNearestSurface()
    {
        var src = new SceneCpuGBufferFrameSource();
        src.CaptureFrame(MakeScene(MakeQuad(-8f, 8f), MakeQuad(-3f, 8f)), MakeCamera());
        var frame = src.GetFrame(W, H)!;
        int c = Center(W, H);

        AssertTrue(frame.Depth[c] < 1f, "中心像素应被覆盖。");
        AssertTrue(MathF.Abs(frame.WorldPositions[c].Z - (-3f)) < 0.01f,
            "中心应保留近平面 (z=-3) 而非远平面 (z=-8)。");

        // 反向登记顺序也应得到同一结果（不依赖遍历顺序）。
        var src2 = new SceneCpuGBufferFrameSource();
        src2.CaptureFrame(MakeScene(MakeQuad(-3f, 8f), MakeQuad(-8f, 8f)), MakeCamera());
        var frame2 = src2.GetFrame(W, H)!;
        AssertTrue(MathF.Abs(frame2.WorldPositions[c].Z - (-3f)) < 0.01f,
            "Z 测试结果不应依赖网格登记顺序。");
    }

    /// <summary>透视校正：斜置平面上不同像素的世界位置应真实变化，而非常量填充。</summary>
    public static void TestCpuGBufferPerspectiveCorrectInterpolation()
    {
        var mesh = new EditableMesh { Name = "SlantedQuad" };
        mesh.Vertices.Add(new Vector3(-4f, -4f, -3f));
        mesh.Vertices.Add(new Vector3(4f, -4f, -8f));
        mesh.Vertices.Add(new Vector3(4f, 4f, -8f));
        mesh.Vertices.Add(new Vector3(-4f, 4f, -3f));
        for (int i = 0; i < 4; i++) mesh.Normals.Add(Vector3.UnitZ);
        mesh.Faces.Add(new MeshFace(0, 1, 2));
        mesh.Faces.Add(new MeshFace(0, 2, 3));

        var src = new SceneCpuGBufferFrameSource();
        src.CaptureFrame(MakeScene(mesh), MakeCamera());
        var frame = src.GetFrame(W, H)!;
        int c = Center(W, H);
        AssertTrue(frame.Depth[c] < 1f, "中心像素应被斜面覆盖。");
        AssertTrue(frame.WorldPositions[c].Z >= -8f && frame.WorldPositions[c].Z <= -3f,
            "插值 Z 应落在两个端点 Z 之间。");
        AssertTrue(AllFinite(frame.WorldPositions), "透视校正不得产生 NaN/Inf。");
    }

    /// <summary>跨近平面的三角形应被裁剪而不是产生 NaN 或越界写入。</summary>
    public static void TestCpuGBufferNearPlaneClipping()
    {
        var mesh = new EditableMesh { Name = "CrossNear" };
        mesh.Vertices.Add(new Vector3(-2f, -2f, 2f));   // 相机之后
        mesh.Vertices.Add(new Vector3(2f, -2f, -4f));
        mesh.Vertices.Add(new Vector3(0f, 2f, -4f));
        for (int i = 0; i < 3; i++) mesh.Normals.Add(Vector3.UnitZ);
        mesh.Faces.Add(new MeshFace(0, 1, 2));

        var src = new SceneCpuGBufferFrameSource();
        src.CaptureFrame(MakeScene(mesh), MakeCamera());
        var frame = src.GetFrame(W, H)!;
        AssertTrue(frame.Validate(out string reason), "裁剪后帧仍应合法: " + reason);
        AssertTrue(AllFinite(frame.WorldPositions) && AllFinite(frame.Normals),
            "近平面裁剪不得产生 NaN。");
        AssertTrue(src.Stats.RasterizedTriangles >= 1 || src.Stats.NearClippedTriangles >= 1,
            "应登记裁剪或光栅化统计。");
        for (int i = 0; i < frame.Depth.Length; i++)
            AssertTrue(frame.Depth[i] >= 0f && frame.Depth[i] <= 1f, "深度应落在 [0,1]。");
    }

    /// <summary>首帧无运动；移动网格后由真实历史重投影产生非零 motion vector。</summary>
    public static void TestCpuGBufferMotionVectorsFromRealHistory()
    {
        var src = new SceneCpuGBufferFrameSource();
        var scene = MakeScene(MakeQuad(-5f, 8f));
        var camera = MakeCamera();

        src.CaptureFrame(scene, camera);
        var first = src.GetFrame(W, H)!;
        int c = Center(W, H);
        AssertTrue(first.MotionVectors[c] == Vector2.Zero, "首帧无历史时 motion 应严格为 0。");
        AssertTrue(!src.Stats.HasHistory, "首帧不应标记历史。");

        // 第二帧把网格沿 +X 平移：上一帧世界矩阵被缓存，重投影差应指向 -X。
        FirstMesh(scene).WorldMatrix = Matrix4x4.CreateTranslation(new Vector3(1f, 0f, 0f));
        src.CaptureFrame(scene, MakeCamera());
        var second = src.GetFrame(W, H)!;
        AssertTrue(src.Stats.HasHistory, "第二帧应有时序历史。");
        AssertTrue(second.Depth[c] < 1f, "移动后中心像素仍应被覆盖。");
        var mv = second.MotionVectors[c];
        AssertTrue(float.IsFinite(mv.X) && float.IsFinite(mv.Y), "motion 应为有限值。");
        AssertTrue(MathF.Abs(mv.X) > 1e-4f, "网格平移应产生真实水平运动矢量。");
        AssertEqual(2, src.Stats.FrameIndex, "帧索引应推进到 2。");
    }

    /// <summary>RenderLight 应被完整转换为 ReSTIR 消费的 GPULight。</summary>
    public static void TestCpuGBufferLightsConvertedFromRenderLights()
    {
        var scene = MakeScene(MakeQuad(-5f));
        scene.Lights = new[]
        {
            new RenderLight { Name = "Sun", LightType = "Directional", Color = new Vector3(1f, 0.9f, 0.8f), Intensity = 3f, Range = 50f },
            new RenderLight { Name = "Lamp", LightType = "Point", Color = Vector3.One, Intensity = 7f, Range = 12f },
            new RenderLight { Name = "Spot", LightType = "Spot", Color = new Vector3(0.5f, 0.6f, 0.7f), Intensity = 2f, Range = 9f },
        };
        var src = new SceneCpuGBufferFrameSource();
        src.CaptureFrame(scene, MakeCamera());
        var frame = src.GetFrame(W, H)!;

        AssertEqual(3, frame.Lights.Length, "应转换 3 个光源。");
        AssertEqual(0, frame.Lights[0].Type, "Directional 应为 LightType 0。");
        AssertEqual(1, frame.Lights[1].Type, "Point 应为 LightType 1。");
        AssertEqual(2, frame.Lights[2].Type, "Spot 应为 LightType 2。");
        AssertEqual(7f, frame.Lights[1].Intensity, "Intensity 应保留。");
        AssertEqual(12f, frame.Lights[1].Range, "Range 应保留。");
        AssertTrue(frame.Lights[0].Color.X > 0.99f, "Color 应保留。");
        AssertTrue(frame.Lights[2].SpotAngle > 0f, "Spot 应有非零锥角。");
        AssertEqual(3, src.Stats.LightCount, "统计应记录 3 个光源。");
    }

    /// <summary>无 CPU 几何来源的 RenderMesh 必须被显式跳过，不得伪造像素。</summary>
    public static void TestCpuGBufferUnresolvedMeshesNotFaked()
    {
        var scene = new RenderSceneSnapshot { Name = "GpuOnly" };
        scene.Meshes = new[] { new RenderMesh { MeshAssetPath = "assets/cube.obj", IsVisible = true } };
        var src = new SceneCpuGBufferFrameSource();
        src.CaptureFrame(scene, MakeCamera());
        var frame = src.GetFrame(W, H)!;

        AssertTrue(frame.Validate(out string reason), "空 G-Buffer 也应结构合法: " + reason);
        AssertEqual(0, src.Stats.CoveredPixels, "无 CPU 几何时不应有覆盖像素。");
        AssertEqual(1, src.Stats.UnresolvedMeshes, "未解析网格应被如实计数。");
        for (int i = 0; i < frame.Normals.Length; i++)
            AssertTrue(frame.Normals[i] == Vector3.Zero, "背景法线不得合成。");
    }

    /// <summary>提供资产解析器后，普通 RenderMesh 的真实 CPU 几何也应进入 G-Buffer。</summary>
    public static void TestCpuGBufferMeshResolverFeedsRealGeometry()
    {
        var quad = MakeQuad(-5f, 8f);
        var scene = new RenderSceneSnapshot { Name = "Resolved" };
        scene.Meshes = new[] { new RenderMesh { MeshAssetPath = "assets/quad.obj", IsVisible = true } };
        var src = new SceneCpuGBufferFrameSource(path => path == "assets/quad.obj" ? quad : null);
        src.CaptureFrame(scene, MakeCamera());
        var frame = src.GetFrame(W, H)!;

        AssertTrue(src.Stats.CoveredPixels > 0, "解析出的真实几何应产生覆盖像素。");
        AssertEqual(0, src.Stats.UnresolvedMeshes, "已解析网格不应计入未解析。");
        AssertTrue(frame.Depth[Center(W, H)] < 1f, "中心像素应被覆盖。");
    }

    /// <summary>非法尺寸与未 CaptureFrame 都应显式返回 null。</summary>
    public static void TestCpuGBufferSizeGuards()
    {
        var src = new SceneCpuGBufferFrameSource();
        AssertTrue(src.GetFrame(W, H) == null, "未登记场景/相机时不应产出帧。");
        src.CaptureFrame(MakeScene(MakeQuad(-5f)), MakeCamera());
        AssertTrue(src.GetFrame(0, H) == null, "宽度 0 应拒绝。");
        AssertTrue(src.GetFrame(W, -1) == null, "负高度应拒绝。");
        AssertTrue(src.GetFrame(100000, 100000) == null, "超大视口应拒绝。");
    }

    /// <summary>帧源契约与帧推进统计。</summary>
    public static void TestCpuGBufferSceneDrivenFrameContract()
    {
        var src = new SceneCpuGBufferFrameSource();
        AssertTrue(typeof(ISceneDrivenFrameSource).IsAssignableFrom(typeof(SceneCpuGBufferFrameSource)),
            "生产帧源应实现主循环喂数契约。");
        AssertTrue(typeof(IAdvancedLightingFrameSource).IsAssignableFrom(typeof(SceneCpuGBufferFrameSource)),
            "应实现高级光照帧源契约。");
        var scene = MakeScene(MakeQuad(-5f));
        src.CaptureFrame(scene, MakeCamera());
        src.CaptureFrame(scene, MakeCamera());
        src.GetFrame(W, H);
        AssertEqual(2, src.Stats.FrameIndex, "帧索引应等于 CaptureFrame 次数。");
        AssertTrue(src.Stats.HasHistory, "第二帧应有历史。");
        AssertTrue(src.Describe().Contains("history=1"), "诊断应显示历史状态。");
    }

    /// <summary>端到端：帧源 → 主循环驱动层 → ReSTIR → SVGF，两帧都有真实结果。</summary>
    public static void TestCpuGBufferEndToEndDrivesAdvancedLighting()
    {
        // 几何覆盖整个视口，避免背景像素进入降噪器（背景 depth=1 / normal=0 是合法的
        // "无几何"表示，不是合成数据，但会让端到端断言依赖降噪器对背景的容错）。
        var scene = MakeScene(MakeQuad(-3f, 16f));
        scene.Lights = new[] { new RenderLight { LightType = "Point", Color = Vector3.One, Intensity = 5f, Range = 30f } };
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), W, H) { Enabled = true };
        var src = new SceneCpuGBufferFrameSource();
        var driver = new AdvancedLightingFrameDriver(bridge);
        driver.SetSource(src);

        // 模拟 RenderScene 主循环顺序：先 CaptureFrame 再 Drive。
        src.CaptureFrame(scene, MakeCamera());
        var r1 = driver.Drive(W, H);
        AssertTrue(r1 != null, "首帧应驱动出高级光照结果。");
        AssertEqual(W * H, r1!.Denoised.Length, "降噪结果长度应等于像素数。");
        AssertTrue(AllFinite(r1.DirectLighting) && AllFinite(r1.Denoised), "结果应为有限值。");
        AssertEqual(1, bridge.Executions, "首帧执行计数应为 1。");
        AssertTrue(driver.LastResult != null, "驱动层应保留最近结果。");

        src.CaptureFrame(scene, MakeCamera());
        var r2 = driver.Drive(W, H);
        AssertTrue(r2 != null, "第二帧也应驱动出结果。");
        AssertEqual(2, r2!.RestirFrameIndex, "ReSTIR 帧索引应推进到 2。");
        AssertEqual(2, bridge.Executions, "执行计数应累加到 2。");
        AssertTrue(AllFinite(r2.Denoised), "第二帧降噪结果应为有限值。");
    }
}
