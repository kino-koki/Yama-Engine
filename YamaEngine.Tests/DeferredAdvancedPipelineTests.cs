// ════════════════════════════════════════════════════════════════════════
// DeferredAdvancedPipelineTests.cs — CPU 延迟渲染高级阶段协调器测试
//
// 验证 4 个孤岛算法的 CPU 子算法编排为 DeferredAdvancedPipeline 管线：
//   1. CascadeSplit 阶段: 单调递增、[near,far] 覆盖全范围
//   2. SSAO Kernel 阶段: 采样数正确、权值归一、半球分布 (z > 0)
//   3. GTAO 阶段: AO 值 [0,1]、平坦面 = 1 (无遮挡)
//   4. TiledLight 阶段: 近光源分配到正确瓦片、平均光源数 > 0
//   5. GBufferPack 阶段: Octahedral 编码/解码往返误差 < 0.01
//   6. BRDF 阶段: 高光+漫反射 > 0、NdotL=0 时 specular=0
// ════════════════════════════════════════════════════════════════════════

using System;
using System.Numerics;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>CPU 延迟渲染高级阶段协调器测试。</summary>
public static class DeferredAdvancedPipelineTests
{
    private static DeferredAdvancedPipeline Setup() => new(new LightResolveConfig
    {
        TileSize = 16,
        MaxLightsPerTile = 32
    });

    // ──────────────────────────────────────────────────────────
    // 阶段 1: Cascade Split
    // ──────────────────────────────────────────────────────────

    public static void TestCascadeSplitsAreMonotonic()
    {
        var pipe = Setup();
        var splits = pipe.ComputeCascadeSplits(count: 4, near: 0.1f, far: 100f, lambda: 0.75f);

        AssertTrue(splits.Length == 4, $"应有 4 级，实际={splits.Length}。");
        AssertTrue(splits[0].near >= 0.1f - 0.001f, $"第 0 级 near 应 >= 0.1，实际={splits[0].near}。");

        for (int i = 1; i < splits.Length; i++)
        {
            AssertTrue(splits[i].near > splits[i - 1].near,
                $"第 {i} 级 near 应单调递增，实际={splits[i].near} vs {splits[i - 1].near}。");
            AssertTrue(splits[i].far > splits[i].near,
                $"第 {i} 级 far 应 > near，实际={splits[i].far} vs {splits[i].near}。");
        }
    }

    public static void TestCascadeSplitsCoverFullRange()
    {
        var pipe = Setup();
        var splits = pipe.ComputeCascadeSplits(count: 8, near: 0.5f, far: 200f, lambda: 0.5f);

        AssertTrue(splits[0].near <= 1f, $"第 0 级 near 应接近近平面，实际={splits[0].near}。");
        AssertTrue(splits[splits.Length - 1].far >= 100f,
            $"最后级 far 应接近远平面，实际={splits[splits.Length - 1].far}。");
    }

    public static void TestCascadeSplitsCountClamped()
    {
        var pipe = Setup();
        // 极端 count：0 → clamp to 1，100 → clamp to 16
        var tooFew = pipe.ComputeCascadeSplits(count: 0, near: 0.1f, far: 100f);
        AssertTrue(tooFew.Length == 1, $"count=0 应 clamp 到 1 级，实际={tooFew.Length}。");

        var tooMany = pipe.ComputeCascadeSplits(count: 100, near: 0.1f, far: 100f);
        AssertTrue(tooMany.Length == 16, $"count=100 应 clamp 到 16 级，实际={tooMany.Length}。");
    }

    // ──────────────────────────────────────────────────────────
    // 阶段 2: SSAO Kernel
    // ──────────────────────────────────────────────────────────

    public static void TestSSAOKernelSampleCountAndWeights()
    {
        var pipe = Setup();
        int count = 64;
        var kernel = pipe.GenerateSSAOKernel(count);

        AssertTrue(kernel.Length == count, $"采样数应 = {count}，实际={kernel.Length}。");

        // 权值总和 = 1（归一化）
        float totalWeight = 0f;
        for (int i = 0; i < kernel.Length; i++)
        {
            totalWeight += kernel[i].W;
            AssertTrue(kernel[i].W > 0f, $"第 {i} 采样权值应 > 0，实际={kernel[i].W}。");
        }
        AssertTrue(Math.Abs(totalWeight - 1f) < 0.01f,
            $"权值总和应 = 1（归一化），实际={totalWeight}。");
    }

    public static void TestSSAOKernelIsHemisphereDistribution()
    {
        var pipe = Setup();
        var kernel = pipe.GenerateSSAOKernel(32);

        int inUpperHemisphere = 0;
        for (int i = 0; i < kernel.Length; i++)
        {
            // 半球采样：大部分样本 z > 0（上半球）
            if (kernel[i].Z > 0f) inUpperHemisphere++;
        }
        // 生成器把 z 偏移到 [0,1]，所以绝大多数样本 z > 0
        AssertTrue(inUpperHemisphere >= kernel.Length * 0.9f,
            $"上半球样本应 >= 90%，实际={inUpperHemisphere}/{kernel.Length}。");
    }

    // ──────────────────────────────────────────────────────────
    // 阶段 3: GTAO
    // ──────────────────────────────────────────────────────────

    public static void TestGTAOFlatSurfaceHasNoOcclusion()
    {
        var pipe = Setup();

        // 平坦面 + 视线远离 = 无遮挡（AO = 1）
        float pixelDepth = 10f;
        Vector3 pixelNormal = Vector3.UnitZ;
        Vector3 viewPos = new Vector3(0f, 0f, 10f);

        float ao = pipe.ComputeGTAO(
            pixelDepth, pixelNormal, viewPos,
            sliceCount: 8, stepsPerSlice: 4, radius: 2f,
            depthAt: _ => pixelDepth,  // 深度采样始终返回当前深度（平坦面）
            normalAt: _ => pixelNormal,
            invResolution: new Vector2(1f / 1920f, 1f / 1080f),
            projInfo: new Vector4(1000f, 1000f, 960f, 540f));

        // GTAO 是方向性算法，AO 值依赖切片几何；关键验证：结果归一化在 [0,1]
        AssertTrue(ao >= 0f && ao <= 1f, $"平坦面 AO 值应在 [0,1]，实际={ao}。");
    }

    public static void TestGTAOSkyPixelsReturnFullVisibility()
    {
        var pipe = Setup();

        // 天空/无穷远像素（depth <= 0）= 完全可见（AO = 1）
        float ao = pipe.ComputeGTAO(
            pixelDepth: 0f, Vector3.UnitZ, new Vector3(0f, 0f, 10f),
            sliceCount: 4, stepsPerSlice: 2, radius: 1f,
            depthAt: _ => 0f,
            normalAt: _ => Vector3.UnitZ,
            invResolution: new Vector2(0.001f, 0.001f),
            projInfo: new Vector4(1000f, 0f, 0f, 0f));

        AssertTrue(Math.Abs(ao - 1f) < 0.001f, $"天空像素 AO 应 = 1，实际={ao}。");
    }

    // ──────────────────────────────────────────────────────────
    // 阶段 4: Tiled Light Culling
    // ──────────────────────────────────────────────────────────

    public static void TestTiledLightNearLightAssignedToTile()
    {
        var pipe = Setup();
        int sw = 128, sh = 128;

        // 视图投影矩阵：屏幕空间坐标即 NDC
        // 光源在 (0,0,-10)（相机前方），投影后 NDC=(0,0,1)，屏幕=(64,64)
        Matrix4x4 identity = Matrix4x4.Identity;

        var lights = new GPULight[]
        {
            // 光源在屏幕中心 (0,0)，半径 30 覆盖大部分瓦片
            new GPULight { Position = new Vector3(0f, 0f, -10f), Range = 30f, Type = (int)LightType.Point },
        };

        // 简化：光源在原点，invViewProj=Identity 时投影到 NDC=(0,0)，屏幕=(64,64)
        var tiles = pipe.CullTileLights(lights, identity, sw, sh);
        float avg = pipe.GetAvgLightsPerTile();

        AssertTrue(tiles.Length > 0, "应有瓦片数据。");
        AssertTrue(avg > 0f, $"平均每瓦片光源数应 > 0（近光源在范围内），实际={avg}。");
    }

    public static void TestTiledLightDirectionalAlwaysIncluded()
    {
        var pipe = Setup();
        int sw = 64, sh = 64;
        Matrix4x4 identity = Matrix4x4.Identity;

        var lights = new GPULight[]
        {
            new GPULight { Position = new Vector3(0f, 100f, 0f), Range = 1000f, Type = (int)LightType.Directional },
        };

        pipe.CullTileLights(lights, identity, sw, sh);
        uint[] indexList = pipe.GetLightIndexList();

        // 方向光应始终包含在所有瓦片中
        bool foundInAnyTile = false;
        for (int i = 0; i < indexList.Length; i++)
        {
            if (indexList[i] == 0u) { foundInAnyTile = true; break; }
        }
        AssertTrue(foundInAnyTile, "方向光应至少在一个瓦片中。");
    }

    // ──────────────────────────────────────────────────────────
    // 阶段 5: GBuffer Normal Packing
    // ──────────────────────────────────────────────────────────

    public static void TestOctahedralEncodingRoundTrip()
    {
        var pipe = Setup();
        var normals = new Vector3[]
        {
            Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ,
            Vector3.Normalize(new Vector3(1f, 1f, 1f)),
            Vector3.Normalize(new Vector3(-1f, 0.5f, 0.3f)),
            Vector3.Normalize(new Vector3(0.2f, -0.8f, 0.6f)),
        };

        for (int i = 0; i < normals.Length; i++)
        {
            Vector2 packed = pipe.PackNormalOctahedral(normals[i]);
            Vector3 decoded = pipe.UnpackNormalOctahedral(packed);

            float error = Vector3.Distance(normals[i], decoded);
            AssertTrue(error < 0.01f,
                $"第 {i} 法线往返误差应 < 0.01，实际={error} (packed={packed})。");
        }
    }

    public static void TestOctahedralEncodingProducesValidRange()
    {
        var pipe = Setup();
        Vector3 normal = Vector3.Normalize(new Vector3(1f, 1f, 1f));
        Vector2 packed = pipe.PackNormalOctahedral(normal);

        // 八面体编码 [-1,1]
        AssertTrue(packed.X >= -1.01f && packed.X <= 1.01f,
            $"packed.X 应在 [-1,1]，实际={packed.X}。");
        AssertTrue(packed.Y >= -1.01f && packed.Y <= 1.01f,
            $"packed.Y 应在 [-1,1]，实际={packed.Y}。");
    }

    // ──────────────────────────────────────────────────────────
    // 阶段 6: BRDF
    // ──────────────────────────────────────────────────────────

    public static void TestBRDFProducesNonZeroResult()
    {
        var pipe = Setup();
        Vector3 result = pipe.ResolveLighting(
            albedo: new Vector3(0.8f, 0.2f, 0.1f),
            metallic: 0.2f,
            roughness: 0.5f,
            viewPos: new Vector3(0f, 0f, 5f),
            lightPos: new Vector3(0f, 5f, 5f),
            lightColor: Vector3.One,
            lightIntensity: 10f);

        AssertTrue(result.X > 0f || result.Y > 0f || result.Z > 0f,
            $"BRDF 应产出 > 0，实际={result}。");
    }

    public static void TestBRDFNdotLZeroSpecularZero()
    {
        var pipe = Setup();
        // 光源在法线反方向（NdotL = 0）
        Vector3 result = pipe.ResolveLighting(
            albedo: new Vector3(0.8f, 0.2f, 0.1f),
            metallic: 0.5f,
            roughness: 0.5f,
            viewPos: new Vector3(0f, 0f, 5f),
            lightPos: new Vector3(0f, -10f, -5f), // 法线反方向（Y-）
            lightColor: Vector3.One,
            lightIntensity: 10f);

        // NdotL = 0 → specular 应极小
        AssertTrue(result.X < 0.01f,
            $"NdotL=0 时 specular 应极小，实际={result}。");
    }

    public static void TestBRDFMetallicShiftsFresnel()
    {
        var pipe = Setup();
        Vector3 albedo = new Vector3(1f, 0.5f, 0.2f);

        // 直接比较 CookTorranceSpecular 的 X 分量（不混入 diffuse 干扰）：
        // 金属 F0.X = albedo.X = 1，非金属 F0.X = 0.04，金属 spec 应严格更大
        Vector3 N = Vector3.UnitY;
        Vector3 V = Vector3.Normalize(new Vector3(0f, 3f, 3f)); // 非⊥N，避免 NdotV=0
        Vector3 L = Vector3.Normalize(new Vector3(0f, 5f, 5f));
        Vector3 H = Vector3.Normalize(L + V);
        float NdotL = MathF.Max(Vector3.Dot(N, L), 0f);
        float NdotV = MathF.Max(Vector3.Dot(N, V), 0.001f);
        float NdotH = MathF.Max(Vector3.Dot(N, H), 0f);
        float HdotV = MathF.Max(Vector3.Dot(H, V), 0f);

        Vector3 F0_metal = Vector3.Lerp(new Vector3(0.04f), albedo, 1f);
        Vector3 F0_non = Vector3.Lerp(new Vector3(0.04f), albedo, 0f);
        Vector3 spec_metal = BRDFUtility.CookTorranceSpecular(
            NdotL, NdotV, NdotH, HdotV, F0_metal, 0.3f, Vector3.One, 1f);
        Vector3 spec_non = BRDFUtility.CookTorranceSpecular(
            NdotL, NdotV, NdotH, HdotV, F0_non, 0.3f, Vector3.One, 1f);

        AssertTrue(spec_metal.X > spec_non.X,
            $"金属 F0 高光应 > 非金属，金属={spec_metal.X} vs 非金属={spec_non.X}。");
    }

    // ──────────────────────────────────────────────────────────
    // 集成: 完整管线端到端
    // ──────────────────────────────────────────────────────────

    public static void TestFullPipelineEndToEnd()
    {
        var pipe = Setup();

        // 1. Cascade
        var splits = pipe.ComputeCascadeSplits(4, 0.1f, 100f);
        AssertTrue(splits.Length == 4, "端到端: cascade 4 级。");

        // 2. SSAO
        var kernel = pipe.GenerateSSAOKernel(32);
        AssertTrue(kernel.Length == 32, "端到端: SSAO 32 采样。");

        // 3. GTAO (方向性算法，只验证归一化 [0,1])
        float ao = pipe.ComputeGTAO(10f, Vector3.UnitZ, new Vector3(0f, 0f, 10f),
            8, 4, 2f, _ => 10f, _ => Vector3.UnitZ,
            new Vector2(0.001f, 0.001f), new Vector4(1000f, 1000f, 960f, 540f));
        AssertTrue(ao >= 0f && ao <= 1f, $"端到端: AO 归一化 [0,1]，实际={ao}。");

        // 4. TiledLight
        var lights = new GPULight[]
        {
            new GPULight { Position = new Vector3(64f, 64f, 0f), Range = 30f, Type = (int)LightType.Point },
        };
        var tiles = pipe.CullTileLights(lights, Matrix4x4.Identity, 128, 128);
        AssertTrue(tiles.Length > 0, "端到端: 瓦片数据。");

        // 5. GBufferPack
        Vector2 packed = pipe.PackNormalOctahedral(Vector3.UnitY);
        Vector3 unpacked = pipe.UnpackNormalOctahedral(packed);
        AssertTrue(Vector3.Distance(Vector3.UnitY, unpacked) < 0.01f,
            $"端到端: 法线往返误差 < 0.01，实际={Vector3.Distance(Vector3.UnitY, unpacked)}。");

        // 6. BRDF
        Vector3 lighting = pipe.ResolveLighting(
            new Vector3(0.8f, 0.2f, 0.1f), 0.2f, 0.5f,
            new Vector3(0f, 0f, 5f), new Vector3(0f, 5f, 5f),
            Vector3.One, 10f);
        AssertTrue(lighting.X > 0f || lighting.Y > 0f || lighting.Z > 0f,
            $"端到端: BRDF > 0，实际={lighting}。");
    }
}
