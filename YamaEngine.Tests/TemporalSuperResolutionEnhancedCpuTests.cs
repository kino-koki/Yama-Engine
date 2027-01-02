// TemporalSuperResolutionEnhancedCpuTests.cs — TSR 完整 CPU 管线深度回归
// 覆盖: 常量缓冲真实 prevViewProj / 抖动序列 / 深度重投影运动矢量与膨胀 /
//       四种空间上采样与自适应高频多采样 / 首帧无历史 / 邻域裁剪抑制 ghosting /
//       时序累积收敛 / 速度与深度亏格 / 双边重建与锐化 / ping-pong 历史 /
//       质量预设生效 / 诊断统计 / 退化输入守卫。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Numerics;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class TemporalSuperResolutionEnhancedCpuTests
{
    private const int W = 8;
    private const int H = 8;

    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);

    /// <summary>构造纯 CPU 的 TSR 实例（不触碰 RHI 设备）。</summary>
    private static TemporalSuperResolutionEnhanced Make(TSREnhancedConfig? cfg = null)
    {
        var t = new TemporalSuperResolutionEnhanced(null!, cfg ?? new TSREnhancedConfig());
        t.InitializeCpu(W, H, W, H);
        return t;
    }

    private static CpuTsrFrame Constant(float c, float depth = 0.5f, int w = W, int h = H)
    {
        var f = new CpuTsrFrame(w, h);
        var col = new Vector3(c, c, c);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++) { f.Color[y, x] = col; f.Depth[y, x] = depth; }
        return f;
    }

    private static Vector3 Center(Vector3[,] a) => a[a.GetLength(0) / 2, a.GetLength(1) / 2];

    // ══════════════════════════════════════════════════════════════
    //  0. 既有真实公式 / 常量 / 抖动
    // ══════════════════════════════════════════════════════════════

    /// <summary>YCoCg 往返与真实 prevViewProj 常量构建（不再是「简化」占位）。</summary>
    public static void TestCpuTsrYCoCgAndRealPrevViewProjConstants()
    {
        var rgb = new Vector3(0.8f, 0.3f, 0.5f);
        var back = YCoCgColorSpace.ToRGB(YCoCgColorSpace.FromRGB(rgb));
        AssertTrue((back - rgb).Length() < 1e-5f, "YCoCg 往返应还原 RGB。");

        var t = Make();
        AssertTrue(!t.HasPrevViewProjection, "初始不应有真实上一帧矩阵。");
        var camera = new CameraData();
        var c0 = t.BuildConstants(camera);
        AssertTrue(c0.PrevViewProjMatrix == c0.ViewProjMatrix,
            "首帧无登记时 PrevViewProj 退化为当前矩阵（显式回退，不再是无条件简化）。");

        var prev = Matrix4x4.CreateTranslation(1.5f, -2f, 0.5f);
        t.SetPrevViewProjection(prev);
        AssertTrue(t.HasPrevViewProjection, "登记后应标记有效。");
        var c1 = t.BuildConstants(camera);
        AssertTrue(c1.PrevViewProjMatrix == prev, "常量缓冲应使用真实登记的上一帧矩阵。");
        AssertTrue(c1.PrevViewProjMatrix != c1.ViewProjMatrix,
            "运动相机下 PrevViewProj 不得等于当前 ViewProj。");
        AssertTrue(MathF.Abs(c1.InvOutputResolution.X - 1f / W) < 1e-6f,
            "逆输出分辨率应来自真实尺寸。");
        AssertEqual(1, c1.UseYCoCg, "YCoCg 开关应进常量。");
    }

    /// <summary>Halton 抖动序列确定、有界、按相位周期重复。</summary>
    public static void TestCpuTsrJitterSequence()
    {
        var cfg = new TSREnhancedConfig { JitterPhaseCount = 8 };
        var t = Make(cfg);
        var seen = new Vector2[8];
        for (int i = 0; i < 8; i++)
        {
            seen[i] = t.GenerateJitter(i);
            AssertTrue(MathF.Abs(seen[i].X) <= 0.5f && MathF.Abs(seen[i].Y) <= 0.5f,
                "抖动应落在 [-0.5,0.5]。");
            AssertTrue((seen[i] - t.GenerateJitter(i)).Length() < 1e-7f, "抖动应确定可复现。");
        }
        AssertTrue((seen[0] - t.GenerateJitter(8)).Length() < 1e-7f, "应按相位周期重复。");
        int distinct = 0;
        for (int i = 1; i < 8; i++) if ((seen[i] - seen[0]).Length() > 1e-6f) distinct++;
        AssertTrue(distinct >= 6, "至少 6 个相位应互不相同。");
    }

    /// <summary>既有 CPU 参考公式：速度感知权重、自适应新帧权重、失效检测。</summary>
    public static void TestCpuTsrExistingCpuFormulas()
    {
        var t = Make();
        float slow = t.ComputeVelocityAwareWeight(new Vector2(0f), 0.9f, 0.4f);
        float fast = t.ComputeVelocityAwareWeight(new Vector2(100f, 0f), 0.9f, 0.4f);
        AssertTrue(MathF.Abs(slow - 0.9f) < 1e-6f, "零速度应保留基础历史权重。");
        AssertTrue(fast >= 0.4f - 1e-6f && fast < slow, "高速应降低但不低于最小权重。");
        AssertTrue(MathF.Abs(t.ComputeAdaptiveNewFrameWeight(0f) - t.Config.MinNewFrameWeight) < 1e-6f,
            "零亮度差应给最小新帧权重。");
        AssertTrue(MathF.Abs(t.ComputeAdaptiveNewFrameWeight(1f) - t.Config.MaxNewFrameWeight) < 1e-6f,
            "大亮度差应给最大新帧权重。");
        AssertTrue(t.IsVelocityInvalid(new Vector2(100f, 0f)), "超阈值速度应判失效。");
        AssertTrue(!t.IsVelocityInvalid(Vector2.Zero), "零速度不应判失效。");
        AssertTrue(t.IsDepthInvalid(0.2f, 0.8f), "深度差超阈值应判失效。");
        AssertTrue(!t.IsDepthInvalid(0.5f, 0.5f), "同深度不应判失效。");
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 运动矢量
    // ══════════════════════════════════════════════════════════════

    /// <summary>真实深度重投影：平移型 prevViewProj 产生常量非零运动矢量。</summary>
    public static void TestCpuTsrMotionVectorsFromDepthReprojection()
    {
        var t = Make();
        var f = Constant(0.5f);
        var vp = Matrix4x4.Identity;
        var m0 = t.ComputeCpuMotionVectors(f.Depth, vp, vp, vp, dilate: false);
        AssertTrue(m0[3, 3].Length() < 1e-5f, "prev==cur 时运动矢量应为 0。");

        var prev = Matrix4x4.CreateTranslation(0.1f, 0f, 0f);
        var m1 = t.ComputeCpuMotionVectors(f.Depth, vp, prev, vp, dilate: false);
        // prevClip.X = world.X + 0.1 → prevUV.X = u + 0.05 → motion.X = -0.05*W
        AssertTrue(MathF.Abs(m1[3, 3].X - (-0.05f * W)) < 1e-4f,
            "平移 0.1 NDC 应产生 -0.05*W 的水平运动矢量。");
        AssertTrue(MathF.Abs(m1[3, 3].Y) < 1e-5f, "无垂直运动时 Y 分量应为 0。");
        AssertTrue(MathF.Abs(m1[7, 0].X - m1[0, 7].X) < 1e-5f, "平移应产生空间常量运动。");
    }

    /// <summary>3×3 最近深度膨胀把前景运动矢量扩散到邻居。</summary>
    public static void TestCpuTsrMotionVectorDilation()
    {
        var t = Make();
        var f = Constant(0.5f, depth: 0.9f);
        // 让 W 依赖 Z：prevClip.W = depth + 1，运动矢量随深度变化。
        var prev = Matrix4x4.Identity; prev.M34 = 1f;
        f.Depth[4, 4] = 0.1f; // 单个最近前景像素
        var raw = t.ComputeCpuMotionVectors(f.Depth, Matrix4x4.Identity, prev,
            Matrix4x4.Identity, dilate: false);
        var dilated = t.ComputeCpuMotionVectors(f.Depth, Matrix4x4.Identity, prev,
            Matrix4x4.Identity, dilate: true);
        AssertTrue(MathF.Abs(raw[4, 4].X - raw[0, 0].X) > 1e-4f,
            "深度依赖投影下前景与背景运动应不同。");
        AssertTrue(MathF.Abs(dilated[3, 3].X - raw[4, 4].X) < 1e-5f,
            "3×3 膨胀应把最近前景运动扩散到对角邻居。");
        AssertTrue(MathF.Abs(dilated[7, 7].X - raw[7, 7].X) < 1e-5f,
            "远离前景的区域不应被改变。");
        AssertTrue(float.IsFinite(dilated[4, 4].X), "膨胀结果应为有限值。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 空间上采样
    // ══════════════════════════════════════════════════════════════

    /// <summary>四种滤波器对常量图都应严格保常量，且真实登记所用滤波器。</summary>
    public static void TestCpuTsrSpatialUpscalePreservesConstant()
    {
        foreach (var filter in new[] { TSRUpsampleFilter.Bilinear, TSRUpsampleFilter.Bicubic,
                                       TSRUpsampleFilter.Lanczos, TSRUpsampleFilter.Adaptive })
        {
            var cfg = new TSREnhancedConfig
            { UseYCoCg = false, UpsampleFilter = filter, SharpeningAmount = 0f,
              EnableDisocclusionFix = false };
            var t = Make(cfg);
            var r = t.UpdateCpu(Constant(0.4f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
            AssertEqual(W, r.Width, "输出宽度应一致。");
            AssertEqual(H, r.Height, "输出高度应一致。");
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                AssertTrue(MathF.Abs(r.Output[y, x].X - 0.4f) < 1e-4f,
                    "常量图经 " + filter.ToString() + " 上采样应保常量。");
            AssertTrue(r.Stats.FilterBilinear + r.Stats.FilterBicubic + r.Stats.FilterLanczos ==
                       W * H, "应逐像素登记实际使用的滤波器。");
        }
    }

    /// <summary>线性渐变经 Bilinear/Bicubic/Lanczos 后仍保持单调。</summary>
    public static void TestCpuTsrSpatialUpscaleLinearRamp()
    {
        foreach (var filter in new[] { TSRUpsampleFilter.Bilinear, TSRUpsampleFilter.Bicubic,
                                       TSRUpsampleFilter.Lanczos })
        {
            var cfg = new TSREnhancedConfig
            { UseYCoCg = false, UpsampleFilter = filter, SharpeningAmount = 0f,
              EnableDisocclusionFix = false };
            var t = Make(cfg);
            var f = new CpuTsrFrame(W, H);
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            { f.Color[y, x] = new Vector3(x / (float)(W - 1)); f.Depth[y, x] = 0.5f; }
            var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 0);
            for (int x = 1; x < W; x++)
                AssertTrue(r.Output[3, x].X >= r.Output[3, x - 1].X - 1e-4f,
                    filter.ToString() + " 应保线性渐变单调。");
            AssertTrue(r.Output[3, W - 1].X > r.Output[3, 0].X, "渐变两端应有差异。");
        }
    }

    /// <summary>Adaptive 在高频棋盘触发额外 Lanczos 采样，平图不触发。</summary>
    public static void TestCpuTsrAdaptiveHighFrequencyTaps()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, UpsampleFilter = TSRUpsampleFilter.Adaptive,
          SharpeningAmount = 0f, EnableDisocclusionFix = false,
          AdaptiveExtraSamples = 4, HighFrequencyThreshold = 0.15f };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.5f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        AssertEqual(0, t.CpuStats.HighFrequencyPixels, "平图不应触发高频判定。");
        AssertEqual(0L, t.CpuStats.AdaptiveExtraTaps, "平图不应有额外采样。");

        var f = new CpuTsrFrame(W, H);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        { f.Color[y, x] = new Vector3((x + y) % 2 == 0 ? 1f : 0f); f.Depth[y, x] = 0.5f; }
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.HighFrequencyPixels > 0, "棋盘应触发高频判定。");
        AssertTrue(r.Stats.AdaptiveExtraTaps >= r.Stats.HighFrequencyPixels * 4L,
            "每个高频像素应产生 4 次额外抖动采样。");
        AssertTrue(r.Stats.FilterLanczos > 0, "高频区域应使用 Lanczos。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r.Output[y, x]), "结果应为有限值。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 时序累积
    // ══════════════════════════════════════════════════════════════

    /// <summary>首帧无历史：输出严格等于当前上采样帧（1:1 分辨率）。</summary>
    public static void TestCpuTsrFirstFrameIsCurrentOnly()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, UpsampleFilter = TSRUpsampleFilter.Bilinear,
          SharpeningAmount = 0f, EnableDisocclusionFix = false };
        var t = Make(cfg);
        AssertTrue(!t.CpuHasHistory, "初始不应有 CPU 历史。");
        var f = new CpuTsrFrame(W, H);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        { f.Color[y, x] = new Vector3(0.1f + x * 0.02f, 0.3f, 0.6f - y * 0.01f); f.Depth[y, x] = 0.5f; }
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 0);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
            AssertTrue((r.Output[y, x] - f.Color[y, x]).Length() < 1e-4f,
                "首帧输出应等于当前帧（无历史可混合）。");
        AssertTrue(t.CpuHasHistory, "首帧后应建立真实 CPU 历史。");
        AssertTrue(t.CpuHistory != null, "历史缓冲应非空。");
        AssertEqual(1, r.Stats.Frames, "应登记 1 帧。");
        AssertEqual((long)W * H, r.Stats.Pixels, "应登记真实像素数。");
    }

    /// <summary>邻域裁剪把过期历史压到当前 3×3 盒内，抑制 ghosting。</summary>
    public static void TestCpuTsrNeighborhoodClampSuppressesGhosting()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, SharpeningAmount = 0f, EnableDisocclusionFix = false,
          BaseHistoryWeight = 0.9f, MinNewFrameWeight = 0.05f, MaxNewFrameWeight = 0.2f };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.2f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var before = t.CpuStats.ClippedHistoryPixels;
        var r = t.UpdateCpu(Constant(0.8f), Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.ClippedHistoryPixels > before,
            "颜色突变时历史应被邻域盒裁剪。");
        AssertTrue(MathF.Abs(Center(r.Output).X - 0.8f) < 1e-4f,
            "平坦区域 ghosting 应被完全裁剪，输出等于当前帧。");
        AssertTrue(r.Stats.SumHistoryWeight > 0f, "仍应真实参与时序权重计算。");
    }

    /// <summary>多帧恒定输入收敛、ping-pong 历史翻转、抖动逐帧变化。</summary>
    public static void TestCpuTsrMultiFrameConvergenceAndPingPong()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = true, SharpeningAmount = 0f, EnableDisocclusionFix = false,
          JitterPhaseCount = 8 };
        var t = Make(cfg);
        Vector3[,]? hist1 = null, hist2 = null;
        Vector2 j0 = Vector2.Zero, j1 = Vector2.Zero;
        for (uint i = 0; i < 5; i++)
        {
            var r = t.UpdateCpu(Constant(0.55f), Matrix4x4.Identity, Matrix4x4.Identity, i);
            AssertTrue(MathF.Abs(Center(r.Output).X - 0.55f) < 1e-3f,
                "恒定输入多帧后输出应保持恒定。");
            AssertTrue(Finite(Center(r.Output)), "输出应为有限值。");
            if (i == 0) { hist1 = t.CpuHistory; j0 = r.Jitter; }
            if (i == 1) { hist2 = t.CpuHistory; j1 = r.Jitter; }
        }
        AssertTrue(hist1 != null && hist2 != null && !ReferenceEquals(hist1, hist2),
            "双缓冲历史应在相邻帧翻转。");
        AssertTrue((j0 - j1).Length() > 1e-6f, "抖动应逐帧变化。");
        AssertEqual(5, t.CpuStats.Frames, "应累计 5 帧。");
        AssertEqual(5L * W * H, t.CpuStats.Pixels, "应累计真实像素数。");
        AssertTrue(t.HasPrevViewProjection, "帧更新后应登记真实上一帧矩阵。");
        AssertTrue(t.CpuStats.Describe().Contains("frames=5"), "诊断文本应含帧数。");
    }

    /// <summary>速度超阈值触发亏格，历史权重归零且输出等于当前帧。</summary>
    public static void TestCpuTsrVelocityDisocclusion()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, SharpeningAmount = 0f, EnableDisocclusionFix = false,
          VelocityDisocclusionThreshold = 2f };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.3f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var f = Constant(0.6f);
        f.Motion = new Vector2[H, W];
        // 3 像素 > 阈值 2，但仍留在屏幕内（避免被越界重投影分支先拦截）。
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) f.Motion![y, x] = new Vector2(3f, 0f);
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.VelocityDisocclusions > 0,
            "超阈值速度应触发真实速度亏格。");
        AssertTrue(MathF.Abs(Center(r.Output).X - 0.6f) < 1e-4f,
            "速度亏格处输出应等于当前帧。");
    }

    /// <summary>上一帧深度与当前深度差超阈值触发深度亏格。</summary>
    public static void TestCpuTsrDepthDisocclusion()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, SharpeningAmount = 0f, EnableDisocclusionFix = false,
          DepthDisocclusionThreshold = 0.1f };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.4f, depth: 0.9f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var f = Constant(0.4f, depth: 0.2f);
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.DepthDisocclusions > 0, "深度突变应触发深度亏格。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r.Output[y, x]), "结果应无 NaN。");
    }

    /// <summary>亏格修复走真实双边重建；锐化开关真实改变边缘输出。</summary>
    public static void TestCpuTsrBilateralReconstructionAndSharpening()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, SharpeningAmount = 0f, EnableDisocclusionFix = true,
          VelocityDisocclusionThreshold = 2f, DisocclusionFilterRadius = 2 };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.3f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var f = new CpuTsrFrame(W, H, withMotion: true);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            f.Color[y, x] = new Vector3(x < W / 2 ? 0.2f : 0.8f);
            f.Depth[y, x] = x < W / 2 ? 0.3f : 0.7f;
            f.Motion![y, x] = new Vector2(10f, 0f); // 全屏亏格
        }
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.BilateralReconstructions > 0, "亏格像素应走真实双边重建。");
        AssertTrue(Finite(Center(r.Output)), "重建结果应为有限值。");

        var sharpCfg = new TSREnhancedConfig
        { UseYCoCg = false, UpsampleFilter = TSRUpsampleFilter.Bilinear,
          SharpeningAmount = 0.8f, SharpeningRadius = 1f,
          EnableDisocclusionFix = false };
        var flatCfg = new TSREnhancedConfig
        { UseYCoCg = false, UpsampleFilter = TSRUpsampleFilter.Bilinear,
          SharpeningAmount = 0f, SharpeningRadius = 1f,
          EnableDisocclusionFix = false };
        var s = Make(sharpCfg);
        var s0 = Make(flatCfg);
        var g = new CpuTsrFrame(W, H);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        { g.Color[y, x] = new Vector3(x == W / 2 ? 1f : 0f); g.Depth[y, x] = 0.5f; }
        var sr = s.UpdateCpu(g, Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var fr = s0.UpdateCpu(g, Matrix4x4.Identity, Matrix4x4.Identity, 0);
        AssertTrue(sr.Output[3, W / 2].X > fr.Output[3, W / 2].X + 1e-4f,
            "Unsharp Mask 应抬高边缘峰值。");
        AssertTrue(sr.Output[3, W / 2 + 1].X < fr.Output[3, W / 2 + 1].X,
            "边缘侧应出现负 ringing（真实锐化行为）。");
    }

    /// <summary>质量预设真实改变上采样滤波器与抖动相位数。</summary>
    public static void TestCpuTsrQualityPresetsAffectPipeline()
    {
        foreach (var q in new[] { TSREnhancedQuality.Performance, TSREnhancedQuality.Balanced,
                                  TSREnhancedQuality.Quality, TSREnhancedQuality.Cinematic })
        {
            var cfg = new TSREnhancedConfig { SharpeningAmount = 0f, EnableDisocclusionFix = false };
            cfg.ApplyQualityPreset(q);
            var t = Make(cfg);
            var r = t.UpdateCpu(Constant(0.5f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
            long total = r.Stats.FilterBilinear + r.Stats.FilterBicubic + r.Stats.FilterLanczos;
            AssertEqual((long)W * H, total, "预设下仍应逐像素登记滤波器。");
            if (q == TSREnhancedQuality.Performance)
                AssertEqual((long)W * H, r.Stats.FilterBilinear, "Performance 应全用 Bilinear。");
            if (q == TSREnhancedQuality.Balanced)
                AssertEqual((long)W * H, r.Stats.FilterBicubic, "Balanced 应全用 Bicubic。");
            if (q == TSREnhancedQuality.Cinematic)
                AssertEqual((long)W * H, r.Stats.FilterLanczos, "Cinematic 应全用 Lanczos。");
            AssertTrue((t.GenerateJitter(0) - t.GenerateJitter(cfg.JitterPhaseCount)).Length() < 1e-7f,
                "抖动周期应等于预设相位数。");
        }
    }

    /// <summary>越界重投影、1×1 退化帧与显式守卫。</summary>
    public static void TestCpuTsrDegenerateGuards()
    {
        var cfg = new TSREnhancedConfig
        { UseYCoCg = false, SharpeningAmount = 0f, EnableDisocclusionFix = true };
        var t = Make(cfg);
        t.UpdateCpu(Constant(0.3f), Matrix4x4.Identity, Matrix4x4.Identity, 0);
        var f = Constant(0.7f);
        f.Motion = new Vector2[H, W];
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) f.Motion![y, x] = new Vector2(100f, 100f);
        var r = t.UpdateCpu(f, Matrix4x4.Identity, Matrix4x4.Identity, 1);
        AssertTrue(r.Stats.ReprojectedOutOfBounds > 0, "越界重投影应登记。");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) AssertTrue(Finite(r.Output[y, x]), "越界后结果应无 NaN。");

        var tiny = Make(cfg);
        var f1 = Constant(0.25f, 0.5f, 1, 1);
        var r1 = tiny.UpdateCpu(f1, Matrix4x4.Identity, Matrix4x4.Identity, 0);
        AssertTrue(MathF.Abs(r1.Output[0, 0].X - 0.25f) < 1e-4f, "1×1 帧应正常工作。");

        bool threw = false;
        try { _ = new CpuTsrFrame(0, 4); } catch (ArgumentOutOfRangeException) { threw = true; }
        AssertTrue(threw, "非法尺寸应显式抛异常。");
        AssertTrue(t.CpuStats.AverageHistoryWeight >= 0f, "平均历史权重应非负。");
    }
}
