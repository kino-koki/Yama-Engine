// CpuLensFlareOcclusionTests.cs — CPU HZB 镜头眩光遮挡完整模块深度回归
// 覆盖: min/max 双金字塔构建与自洽 / 深度钳制 / NDC→UV→texel 映射 /
//       确定性 early-out / 部分遮挡真实比例 / 渐进式 mip 细化 / 光源深度影响 /
//       环形采样数与半径 / EdgeFalloff 平滑 / 配置同步 / 诊断统计 /
//       以及 LensFlareOcclusion 与 Render 的真实深度接线端到端。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Numerics;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class CpuLensFlareOcclusionTests
{
    private const int W = 16;
    private const int H = 16;

    private static float[] Uniform(float d, int w = W, int h = H)
    {
        var a = new float[w * h];
        for (int i = 0; i < a.Length; i++) a[i] = d;
        return a;
    }

    /// <summary>左半屏近几何 (0.2)，右半屏背景 (1.0)。</summary>
    private static float[] HalfOccluder()
    {
        var a = new float[W * H];
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
            a[y * W + x] = x < W / 2 ? 0.2f : 1.0f;
        return a;
    }

    private static CpuLensFlareOccluder MakeOccluder(float[] depth, int w = W, int h = H)
        => new(new CpuHierarchicalZBuffer(depth, w, h));

    // ══════════════════════════════════════════════════════════════
    //  1. HZB 构建
    // ══════════════════════════════════════════════════════════════

    /// <summary>16² 应生成 5 级 mip，min/max 池化精确，金字塔自洽。</summary>
    public static void TestCpuHzbPyramidConstruction()
    {
        var hzb = new CpuHierarchicalZBuffer(HalfOccluder(), W, H);
        AssertEqual(W, hzb.Width, "level 0 宽度应一致。");
        AssertEqual(H, hzb.Height, "level 0 高度应一致。");
        AssertEqual(5, hzb.MipCount, "16² 应有 5 级 mip。");
        AssertTrue(hzb.ValidatePyramid(), "min/max 金字塔应自洽。");
        AssertTrue(hzb.GetMip(-1) == null && hzb.GetMip(5) == null, "越界 mip 应返回 null。");

        int[] sizes = { 16, 8, 4, 2, 1 };
        for (int l = 0; l < 5; l++)
        {
            var mip = hzb.GetMip(l)!;
            AssertEqual(sizes[l], mip.Width, "mip 宽度应逐级减半。");
            AssertEqual(sizes[l], mip.Height, "mip 高度应逐级减半。");
            AssertEqual(sizes[l] * sizes[l], mip.PixelCount, "mip 像素数应一致。");
        }
        // 顶层 1×1 的 min/max 应覆盖整幅图的极值。
        var top = hzb.GetMip(4)!;
        AssertTrue(MathF.Abs(top.Min[0] - 0.2f) < 1e-6f, "顶层 min 应为全图最小深度。");
        AssertTrue(MathF.Abs(top.Max[0] - 1.0f) < 1e-6f, "顶层 max 应为全图最大深度。");
    }

    /// <summary>奇数尺寸边界与非法输入的显式处理。</summary>
    public static void TestCpuHzbOddDimensionsAndGuards()
    {
        var hzb = new CpuHierarchicalZBuffer(Uniform(0.3f, 5, 3), 5, 3);
        AssertEqual(4, hzb.MipCount, "5×3 应有 4 级 mip。");
        int[] w = { 5, 3, 2, 1 }, h = { 3, 2, 1, 1 };
        for (int l = 0; l < 4; l++)
        {
            AssertEqual(w[l], hzb.GetMip(l)!.Width, "奇数尺寸 mip 宽度应按 ceil(w/2) 收缩。");
            AssertEqual(h[l], hzb.GetMip(l)!.Height, "奇数尺寸 mip 高度应按 ceil(h/2) 收缩。");
        }
        AssertTrue(hzb.ValidatePyramid(), "奇数尺寸金字塔应自洽。");

        bool badLen = false;
        try { _ = new CpuHierarchicalZBuffer(new float[3], 5, 3); }
        catch (ArgumentException) { badLen = true; }
        AssertTrue(badLen, "深度数组过短应显式抛异常。");

        bool badSize = false;
        try { _ = new CpuHierarchicalZBuffer(Uniform(1f, 600, 1), 600, 1); }
        catch (ArgumentOutOfRangeException) { badSize = true; }
        AssertTrue(badSize, "超过 CPU HZB 边长上限应显式抛异常。");
    }

    /// <summary>NaN / Inf / 越界深度被钳到 [0,1]，不污染金字塔。</summary>
    public static void TestCpuHzbClampsInvalidDepth()
    {
        var d = Uniform(0.5f, 4, 4);
        d[0] = float.NaN; d[1] = float.PositiveInfinity;
        d[2] = -3f; d[3] = 7f;
        var hzb = new CpuHierarchicalZBuffer(d, 4, 4);
        var mip = hzb.GetMip(0)!;
        AssertTrue(MathF.Abs(mip.Min[0] - 1f) < 1e-6f, "NaN 应回退到远平面。");
        AssertTrue(MathF.Abs(mip.Min[1] - 1f) < 1e-6f, "+Inf 应回退到远平面。");
        AssertEqual(0f, mip.Min[2], "负值应钳到 0。");
        AssertEqual(1f, mip.Min[3], "大于 1 应钳到 1。");
        AssertTrue(hzb.ValidatePyramid(), "钳制后金字塔仍应自洽。");
    }

    /// <summary>NDC→UV→texel 精确映射与 point-clamp 采样。</summary>
    public static void TestCpuHzbNdcMappingAndSample()
    {
        var hzb = new CpuHierarchicalZBuffer(HalfOccluder(), W, H);
        var uv = CpuHierarchicalZBuffer.NdcToUV(new Vector2(0f, 0f));
        AssertTrue(MathF.Abs(uv.X - 0.5f) < 1e-6f && MathF.Abs(uv.Y - 0.5f) < 1e-6f,
            "NDC 中心应映射到 UV 中心。");
        var uv2 = CpuHierarchicalZBuffer.NdcToUV(new Vector2(-1f, 1f));
        AssertTrue(uv2.X < 1e-6f && uv2.Y < 1e-6f, "NDC 左上应映射到 UV 左上。");
        AssertTrue(CpuHierarchicalZBuffer.NdcToUV(new Vector2(9f, -9f)).X <= 1f,
            "屏幕外 NDC 应被 clamp。");

        // 左半屏遮挡 (0.2，x<8)，右半屏背景 (1.0)；Y 翻转不影响左右。
        var left = hzb.SampleMinMax(new Vector2(-0.5f, 0f), 0);
        var right = hzb.SampleMinMax(new Vector2(0.5f, 0f), 0);
        AssertTrue(MathF.Abs(left.Min - 0.2f) < 1e-6f && MathF.Abs(left.Max - 0.2f) < 1e-6f,
            "左侧应采样到近几何深度。");
        AssertTrue(MathF.Abs(right.Min - 1f) < 1e-6f, "右侧应采样到背景深度。");
        var top = hzb.SampleMinMax(Vector2.Zero, 4);
        AssertTrue(MathF.Abs(top.Min - 0.2f) < 1e-6f && MathF.Abs(top.Max - 1f) < 1e-6f,
            "顶层 mip 应给出全图 min/max 区间。");
        var clamped = hzb.SampleMinMax(new Vector2(50f, 50f), 99);
        AssertTrue(clamped.Min >= 0f && clamped.Max <= 1f, "越界 mip/位置应安全钳制。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 渐进式遮挡查询
    // ══════════════════════════════════════════════════════════════

    /// <summary>空场景：全部样本确定可见，粗 mip 一次 early-out。</summary>
    public static void TestCpuOcclusionFullyVisibleEarlyOut()
    {
        var occ = MakeOccluder(Uniform(1f));
        var r = occ.Query(Vector2.Zero, 0.5f);
        AssertEqual(1f, r.Visibility, "空场景应完全可见。");
        AssertTrue(r.EarlyOut, "全部确定应 early-out。");
        AssertEqual(4, r.MipUsed, "应在最粗 mip (4) 收敛。");
        AssertEqual(8, r.Samples, "最粗 mip 只应采样 8 次。");
        AssertEqual(8, r.VisibleSamples, "8 个样本都应确定可见。");
        AssertEqual(0, r.OccludedSamples, "不应有确定遮挡样本。");
        AssertEqual(0, r.UncertainSamples, "不应有不确定样本。");
        AssertTrue(MathF.Abs(r.OccludedRatio) < 1e-6f, "遮挡比例应为 0。");
        AssertEqual(1, occ.Stats.Queries, "应登记一次查询。");
        AssertEqual(1, occ.Stats.EarlyOuts, "应登记一次 early-out。");
        AssertTrue(occ.Stats.MipHistogram[4] == 1, "mip 直方图应记录收敛层。");
    }

    /// <summary>全屏近几何：确定性完全遮挡，且细 mip 才 early-out（粗 mip 不误判）。</summary>
    public static void TestCpuOcclusionFullyOccluded()
    {
        var occ = MakeOccluder(Uniform(0.2f));
        var r = occ.Query(Vector2.Zero, 0.8f);
        AssertEqual(0f, r.Visibility, "全屏近几何应完全遮挡。");
        AssertTrue(r.EarlyOut, "应确定性 early-out。");
        AssertEqual(2, r.MipUsed, "完全遮挡应细化到 mip 2 才早退。");
        AssertEqual(24, r.Samples, "三个 mip 层各 8 次采样。");
        AssertEqual(8, r.OccludedSamples, "8 个样本都应确定遮挡。");
        AssertTrue(MathF.Abs(r.OccludedRatio - 1f) < 1e-6f, "遮挡比例应为 1。");

        // 光源比几何更近时，同一场景应立刻变为完全可见。
        var near = occ.Query(Vector2.Zero, 0.1f);
        AssertEqual(1f, near.Visibility, "光源在几何前方应完全可见。");
        AssertEqual(4, near.MipUsed, "应在最粗 mip 收敛。");
        AssertEqual(2, occ.Stats.Queries, "应累计两次查询。");
    }

    /// <summary>半屏遮挡：中心位置保留真实部分可见度 0.625，并细化到 mip 0。</summary>
    public static void TestCpuOcclusionPartialOcclusionKeepsRealRatio()
    {
        var occ = MakeOccluder(HalfOccluder());
        var r = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(r.Visibility - 0.625f) < 1e-5f,
            "部分遮挡应保留真实比例 (1-0.375=0.625)，不再被旧口径钳成 1。");
        AssertTrue(MathF.Abs(r.OccludedRatio - 0.375f) < 1e-5f, "遮挡比例应为 3/8。");
        AssertTrue(!r.EarlyOut, "部分遮挡不应 early-out。");
        AssertEqual(0, r.MipUsed, "应逐级细化到 level 0。");
        AssertEqual(40, r.Samples, "5 个 mip 各 8 次采样。");
        AssertEqual(3, r.OccludedSamples, "3 个样本落在近几何半屏。");
        AssertEqual(5, r.VisibleSamples, "5 个样本落在背景半屏。");
        AssertEqual(0, r.UncertainSamples, "level 0 的 min=max 不应再有不确定样本。");

        // 遮挡侧 / 可见侧的位置差异。
        AssertEqual(0f, occ.QueryVisibility(new Vector2(-0.5f, 0f), 0.8f),
            "遮挡侧应完全不可见。");
        AssertEqual(1f, occ.QueryVisibility(new Vector2(0.5f, 0f), 0.8f),
            "可见侧应完全可见。");
    }

    /// <summary>真实光源深度决定遮挡判定，不再使用常量 0.5。</summary>
    public static void TestCpuOcclusionLightDepthDrivesResult()
    {
        var occ = MakeOccluder(HalfOccluder());
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero, 0.1f), "光源极近时无遮挡。");
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero, 0.2f), "光源与几何同深时无自遮挡(bias)。");
        float partial = occ.QueryVisibility(Vector2.Zero, 0.3f);
        AssertTrue(MathF.Abs(partial - 0.625f) < 1e-5f, "光源退到几何之后应出现部分遮挡。");
        AssertTrue(MathF.Abs(occ.QueryVisibility(Vector2.Zero, 0.9f) - partial) < 1e-5f,
            "继续推远不改变半屏遮挡比例。");
    }

    /// <summary>环形采样数与半径真实影响遮挡比例估计。</summary>
    public static void TestCpuOcclusionSamplingParameters()
    {
        var occ = MakeOccluder(HalfOccluder());
        occ.Config.SampleCount = 4;
        var r4 = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(r4.Visibility - 0.75f) < 1e-5f, "4 次采样应给出 0.75。");
        AssertEqual(20, r4.Samples, "4 样本 × 5 mip。");

        occ.Config.SampleCount = 16;
        var r16 = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(r16.Visibility - 0.5625f) < 1e-5f, "16 次采样应给出 0.5625。");
        AssertEqual(80, r16.Samples, "16 样本 × 5 mip。");

        occ.Config.SampleCount = 8;
        occ.Config.SampleRadius = 0.8f;
        var wide = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(wide.Visibility - 0.5f) < 1e-5f,
            "大半径跨过遮挡边界应改变估计比例。");
        AssertEqual(4, wide.OccludedSamples, "大半径应命中 4 个近几何样本。");
        AssertTrue(occ.Stats.Samples >= 20 + 80 + 40, "统计应累计真实采样数。");
    }

    /// <summary>EdgeFalloff 只在几近全遮挡时平滑落地，不吞掉部分遮挡的真实比例。</summary>
    public static void TestCpuOcclusionEdgeFalloffSmoothing()
    {
        // 前 12/16 列近几何 + 大半径 16 环形样本：ratio=0.9375，
        // 即 v=0.0625 落在 EdgeFalloff=0.15 的平滑区间内，且不是完全遮挡。
        var d = Uniform(1f);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
            if (x < 12) d[y * W + x] = 0.2f;
        var occ = new CpuLensFlareOccluder(new CpuHierarchicalZBuffer(d, W, H),
            new CpuLensFlareOcclusionConfig { SampleCount = 16, SampleRadius = 0.5f });
        var r = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(r.OccludedRatio - 0.9375f) < 1e-5f, "遮挡比例应为 15/16。");
        AssertTrue(!r.EarlyOut, "应细化到 mip 0 而非 early-out。");
        AssertEqual(0, r.MipUsed, "应收敛于 level 0。");
        AssertTrue(MathF.Abs(r.Visibility - 0.02351f) < 0.002f,
            "接近全遮挡时可见度应被平滑压低到约 0.0235。");
        AssertTrue(r.Visibility < 1f - r.OccludedRatio,
            "平滑应把可见度压到真实比例之下。");
        AssertTrue(r.Visibility > 0f, "但仍应保留非零渐变，不硬切到 0。");

        occ.Config.EdgeFalloff = 0.5f;
        var wider = occ.Query(Vector2.Zero, 0.8f);
        AssertTrue(wider.Visibility < r.Visibility,
            "更宽的平滑区间应进一步压低接近全遮挡的可见度。");
    }

    /// <summary>诊断统计随查询真实累计，Describe 可解析。</summary>
    public static void TestCpuOcclusionDiagnostics()
    {
        var occ = MakeOccluder(HalfOccluder());
        AssertEqual(0, occ.Stats.Queries, "初始查询数应为 0。");
        occ.QueryVisibility(Vector2.Zero, 0.8f);
        occ.QueryVisibility(new Vector2(0.5f, 0f), 0.8f);
        AssertEqual(2, occ.Stats.Queries, "应累计两次查询。");
        AssertTrue(occ.Stats.Samples > 0, "应累计采样数。");
        AssertEqual(5, occ.Stats.MipLevels, "应登记 HZB 层数。");
        AssertEqual(W, occ.Stats.Width, "应登记宽度。");
        AssertEqual(H, occ.Stats.Height, "应登记高度。");
        AssertTrue(MathF.Abs(occ.Stats.LastVisibility - 1f) < 1e-6f,
            "最后一次查询的可见度应被记录。");
        var text = occ.Describe();
        AssertTrue(text.Contains("queries=2") && text.Contains("samples=") &&
                   text.Contains("lastVis="), "诊断文本应可解析。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. LensFlareOcclusion / Render 接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>无 CPU 深度数据时不伪造遮挡，返回完全可见。</summary>
    public static void TestLensFlareOcclusionNoDataIsExplicitNoOp()
    {
        var occ = new LensFlareOcclusion();
        AssertTrue(occ.CpuOccluder == null, "初始不应有 CPU 查询器。");
        AssertTrue(occ.CpuStats == null, "初始不应有诊断统计。");
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero, 0.5f), "无 CPU HZB 应返回完全可见。");
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero), "单参重载同样不伪造。");
        AssertTrue(occ.Describe().Contains("none"), "诊断应显示未登记。");
        occ.SetLightDepth(0.8f);
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero), "仅登记光源深度也不应伪造遮挡。");
    }

    /// <summary>SetCpuDepth 接线端到端：遮挡真实生效，且随光源深度变化。</summary>
    public static void TestLensFlareOcclusionSetCpuDepthEndToEnd()
    {
        var occ = new LensFlareOcclusion();
        var occluder = occ.SetCpuDepth(HalfOccluder(), W, H);
        AssertTrue(occ.CpuOccluder != null && occ.CpuStats != null, "应登记 CPU 查询器与统计。");
        AssertEqual(5, occluder.Hzb.MipCount, "应构建真实 mip chain。");
        AssertTrue(occluder.Hzb.ValidatePyramid(), "金字塔应自洽。");

        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero, 0.1f), "光源在几何前应完全可见。");
        float partial = occ.QueryVisibility(Vector2.Zero, 0.8f);
        AssertTrue(MathF.Abs(partial - 0.625f) < 1e-5f, "应给出真实部分遮挡可见度。");
        AssertEqual(0f, occ.QueryVisibility(new Vector2(-0.5f, 0f), 0.8f),
            "遮挡侧应完全不可见。");
        AssertTrue(occ.Describe().Contains("queries="), "诊断文本应含查询数。");
        AssertTrue(occ.CpuStats!.Queries == 3, "统计应累计 3 次查询。");
    }

    /// <summary>既有属性调参真实同步到 CPU 查询器配置。</summary>
    public static void TestLensFlareOcclusionConfigSync()
    {
        var occ = new LensFlareOcclusion();
        occ.SetCpuDepth(HalfOccluder(), W, H);
        occ.SampleCount = 4;
        occ.CoarseMipStart = 2;
        occ.SampleRadius = 0.05f;
        occ.EdgeFalloff = 0.3f;
        occ.QueryVisibility(Vector2.Zero, 0.8f);
        var c = occ.CpuOccluder!.Config;
        AssertEqual(4, c.SampleCount, "采样数应同步。");
        AssertEqual(2, c.CoarseMipStart, "起始 mip 应同步。");
        AssertTrue(MathF.Abs(c.SampleRadius - 0.05f) < 1e-6f, "采样半径应同步。");
        AssertTrue(MathF.Abs(c.EdgeFalloff - 0.3f) < 1e-6f, "渐变宽度应同步。");
        AssertTrue(occ.CpuStats!.MipHistogram[0] >= 1, "从 mip 2 起步应收敛到细层。");
    }

    /// <summary>SetLightDepth 单参兼容入口使用登记的真实深度。</summary>
    public static void TestLensFlareOcclusionSetLightDepthCompat()
    {
        var occ = new LensFlareOcclusion();
        occ.SetCpuDepth(Uniform(0.2f), W, H);
        occ.SetLightDepth(0.1f);
        AssertEqual(1f, occ.QueryVisibility(Vector2.Zero), "登记近光源深度应完全可见。");
        occ.SetLightDepth(0.8f);
        AssertEqual(0f, occ.QueryVisibility(Vector2.Zero), "改登记远光源深度应完全遮挡。");
        AssertEqual(2, occ.CpuStats!.Queries, "两次单参查询都应登记。");
    }

    /// <summary>ComputeScreenPosition 产出的真实 NDC 深度可直接喂给遮挡查询。</summary>
    public static void TestComputeScreenPositionFeedsRealDepth()
    {
        var renderer = new LensFlareRenderer(null!);
        bool ok = renderer.ComputeScreenPosition(new Vector3(0f, 0f, 0.6f),
            Matrix4x4.Identity, out var screen, out float depth, out bool onScreen);
        AssertTrue(ok, "w>0 时应返回 true。");
        AssertTrue(screen == Vector2.Zero, "单位 viewProj 下屏幕位置应为原点。");
        AssertTrue(MathF.Abs(depth - 0.6f) < 1e-6f, "NDC 深度应真实来自透视除法。");
        AssertTrue(onScreen, "中心点应在屏幕内。");

        var behind = Matrix4x4.Identity;
        behind.M44 = 0f; behind.M34 = -1f; // clip.W = -z
        bool behindOk = renderer.ComputeScreenPosition(new Vector3(0f, 0f, 1f),
            behind, out _, out _, out _);
        AssertTrue(!behindOk, "w<=0 的光源应被判为相机后方。");

        // 真实深度接线：同一遮挡器对不同投影深度给出不同结果。
        var occ = new LensFlareOcclusion();
        occ.SetCpuDepth(Uniform(0.4f), W, H);
        AssertEqual(1f, occ.QueryVisibility(screen, 0.2f), "比几何近应可见。");
        AssertEqual(0f, occ.QueryVisibility(screen, 0.8f), "比几何远应被遮挡。");

        // 渲染器便捷入口与 Occlusion 属性指向同一个真实查询器。
        var occluder = renderer.SetCpuOcclusionDepth(Uniform(0.4f), W, H);
        AssertTrue(ReferenceEquals(occluder, renderer.Occlusion.CpuOccluder),
            "便捷入口应登记到 Render 使用的同一个遮挡器。");
        AssertEqual(0f, renderer.Occlusion.QueryVisibility(screen, 0.8f),
            "Render 路径的遮挡检测应真实生效。");
    }
}
