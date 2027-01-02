// CpuLensFlareOcclusion.cs — 镜头眩光 HZB 遮挡查询的完整 CPU 算法模块
//
// 背景：LensFlareSystem.cs 的 LensFlareOcclusion 声明了「HZB 多级 mip 渐进式
// 遮挡检测」，但两个数据入口都是占位：SampleHzb 恒返回 1.0f，
// ComputeLightDepth 恒返回 0.5f。于是只要挂了 HzbTexture，QueryVisibility
// 永远走「ratio=0 → visibility=1 → break」这一条路，完全可见度恒为 1，
// 遮挡检测从来没真正发生过；Render 里 ComputeScreenPosition 算出的
// lightDepth 也没有被传进遮挡查询。本文件把原型补成完整模块：
//   * CpuHierarchicalZBuffer：真实 CPU 深度图 → 逐级 2×2 的 min/max 双金字塔，
//     NDC → UV → texel 精确映射、point-clamp 采样、边界处理；
//   * CpuLensFlareOccluder：真实渐进式查询，用 min/max 区间对光源深度做
//     「确定遮挡 / 确定可见 / 不确定」三态判定，粗 mip 快速 early-out，
//     部分遮挡时逐级提升精度，环形采样估计遮挡比例；
//   * CpuLensFlareOcclusionStats：可观察诊断（查询数 / 采样数 / early-out /
//     mip 使用直方图 / 最近一次可见度与遮挡比例）。
//
// 口径：这是 CPU 侧可回归的降采样 HZB，不是 GPU HZB 纹理回读；深度约定与
// ComputeScreenPosition 一致（透视除法后的 NDC z，越近越小，背景为 1）。
// 未灌入 CPU 深度或未登记真实光源深度时显式返回「完全可见」，不伪造遮挡，
// 也不用常量环境深度冒充一帧场景。GPU 计算着色器路径完整保留、互不冒充。
using System;
using System.Globalization;
using System.Numerics;

namespace YamaEngine.Rendering;

/// <summary>一层 HZB mip 的 min/max 双通道深度数据。</summary>
public sealed class CpuHzbMip
{
    public int Width { get; }
    public int Height { get; }
    /// <summary>2×2 区域的最小（最近）深度，行主序。</summary>
    public float[] Min { get; }
    /// <summary>2×2 区域的最大（最远）深度，行主序。</summary>
    public float[] Max { get; }

    public CpuHzbMip(int width, int height, float[] min, float[] max)
    {
        Width = width; Height = height; Min = min; Max = max;
    }

    /// <summary>该层像素数。</summary>
    public int PixelCount => Width * Height;
}

/// <summary>
/// 真实 CPU 层次化 Z 缓冲：level 0 是全分辨率深度，之后每级由 2×2 区域
/// 同时做 min 与 max 池化得到。min 金字塔用于证明「整块区域都在光源后面」，
/// max 金字塔用于证明「整块区域都在光源前面」，两者合起来才能在不逐像素
/// 采样下给出确定性的遮挡判定（而非保守地一律判遮挡）。
/// </summary>
public sealed class CpuHierarchicalZBuffer
{
    /// <summary>CPU HZB 的最大边长，避免按 GPU 分辨率分配超大托管数组。</summary>
    public const int MaxDimension = 512;

    private readonly CpuHzbMip[] _mips;

    /// <summary>level 0 宽度。</summary>
    public int Width => _mips[0].Width;
    /// <summary>level 0 高度。</summary>
    public int Height => _mips[0].Height;
    /// <summary>mip 层数（含 level 0）。</summary>
    public int MipCount => _mips.Length;
    /// <summary>背景深度（无几何），与 NDC z 约定一致。</summary>
    public const float FarDepth = 1f;

    /// <summary>从真实全分辨率深度数组构建 HZB；不复制输入语义之外的任何数据。</summary>
    public CpuHierarchicalZBuffer(float[] depth, int width, int height)
    {
        if (depth == null) throw new ArgumentNullException(nameof(depth));
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (width > MaxDimension || height > MaxDimension)
            throw new ArgumentOutOfRangeException(nameof(width), "CPU HZB 边长超过上限。");
        if (depth.Length < width * height)
            throw new ArgumentException("深度数组长度小于 width*height。", nameof(depth));

        var levels = new System.Collections.Generic.List<CpuHzbMip>();
        var min0 = new float[width * height];
        var max0 = new float[width * height];
        for (int i = 0; i < min0.Length; i++)
        {
            float d = depth[i];
            // NaN / Inf 与越界值显式钳到 [0,1]，不让坏数据污染金字塔。
            if (!float.IsFinite(d)) d = FarDepth;
            d = Math.Clamp(d, 0f, 1f);
            min0[i] = d; max0[i] = d;
        }
        int w = width, h = height;
        levels.Add(new CpuHzbMip(w, h, min0, max0));

        while (w > 1 || h > 1)
        {
            int cw = Math.Max(1, (w + 1) / 2), ch = Math.Max(1, (h + 1) / 2);
            var cmin = new float[cw * ch];
            var cmax = new float[cw * ch];
            var parent = levels[levels.Count - 1];
            for (int y = 0; y < ch; y++)
            for (int x = 0; x < cw; x++)
            {
                float mn = FarDepth, mx = 0f;
                for (int dy = 0; dy < 2; dy++)
                for (int dx = 0; dx < 2; dx++)
                {
                    int px = x * 2 + dx, py = y * 2 + dy;
                    if (px >= parent.Width || py >= parent.Height) continue;
                    int pi = py * parent.Width + px;
                    mn = Math.Min(mn, parent.Min[pi]);
                    mx = Math.Max(mx, parent.Max[pi]);
                }
                int ci = y * cw + x;
                cmin[ci] = mn;
                cmax[ci] = mx;
            }
            levels.Add(new CpuHzbMip(cw, ch, cmin, cmax));
            w = cw; h = ch;
        }
        _mips = levels.ToArray();
    }

    /// <summary>读取指定 mip 层（越界返回 null，不静默钳制）。</summary>
    public CpuHzbMip? GetMip(int level)
        => level >= 0 && level < _mips.Length ? _mips[level] : null;

    /// <summary>NDC [-1,1] → UV [0,1]，Y 向下翻转，与行主序深度图一致。</summary>
    public static Vector2 NdcToUV(Vector2 ndc)
        => new(Math.Clamp(ndc.X * 0.5f + 0.5f, 0f, 1f),
               Math.Clamp(0.5f - ndc.Y * 0.5f, 0f, 1f));

    /// <summary>
    /// point-clamp 采样指定 mip 的 (min,max) 区间。HZB 的 min/max 是保守界，
    /// 用双线性插值会破坏这个界，因此这里刻意用 point 采样（与 HZB 常规实现一致）。
    /// </summary>
    public (float Min, float Max) SampleMinMax(Vector2 ndc, int level)
    {
        var mip = _mips[Math.Clamp(level, 0, _mips.Length - 1)];
        var uv = NdcToUV(ndc);
        int x = Math.Clamp((int)MathF.Floor(uv.X * mip.Width), 0, mip.Width - 1);
        int y = Math.Clamp((int)MathF.Floor(uv.Y * mip.Height), 0, mip.Height - 1);
        int i = y * mip.Width + x;
        return (mip.Min[i], mip.Max[i]);
    }

    /// <summary>金字塔自洽性校验：上一层的 min/max 必须包住下一层对应区域。</summary>
    public bool ValidatePyramid()
    {
        for (int l = 1; l < _mips.Length; l++)
        {
            var child = _mips[l];
            var parent = _mips[l - 1];
            for (int y = 0; y < child.Height; y++)
            for (int x = 0; x < child.Width; x++)
            {
                int ci = y * child.Width + x;
                float mn = FarDepth, mx = 0f;
                for (int dy = 0; dy < 2; dy++)
                for (int dx = 0; dx < 2; dx++)
                {
                    int px = x * 2 + dx, py = y * 2 + dy;
                    if (px >= parent.Width || py >= parent.Height) continue;
                    int pi = py * parent.Width + px;
                    mn = Math.Min(mn, parent.Min[pi]);
                    mx = Math.Max(mx, parent.Max[pi]);
                }
                if (MathF.Abs(child.Min[ci] - mn) > 1e-6f ||
                    MathF.Abs(child.Max[ci] - mx) > 1e-6f) return false;
            }
        }
        return true;
    }
}

/// <summary>CPU 遮挡查询的可观察配置（与 LensFlareOcclusion 的既有参数口径一致）。</summary>
public sealed class CpuLensFlareOcclusionConfig
{
    /// <summary>起始粗 mip（从粗到细）。超过 HZB 层数时会被钳制。</summary>
    public int CoarseMipStart = 6;
    /// <summary>环形采样数。</summary>
    public int SampleCount = 8;
    /// <summary>环形采样半径（NDC 空间）。</summary>
    public float SampleRadius = 0.01f;
    /// <summary>接近全遮挡时的可见度平滑宽度（避免突变，不改变部分遮挡的真实比例）。</summary>
    public float EdgeFalloff = 0.15f;
    /// <summary>深度比较偏置，避免同深度自遮挡。</summary>
    public float DepthBias = 1e-4f;
}

/// <summary>一次遮挡查询的完整结果（不只是标量可见度）。</summary>
public struct CpuOcclusionResult
{
    /// <summary>可见度 [0,1]。</summary>
    public float Visibility;
    /// <summary>估计遮挡比例 [0,1]。</summary>
    public float OccludedRatio;
    /// <summary>判定收敛时使用的 mip 层。</summary>
    public int MipUsed;
    /// <summary>本查询的采样次数。</summary>
    public int Samples;
    /// <summary>是否由 min/max 区间给出确定性 early-out。</summary>
    public bool EarlyOut;
    /// <summary>确定遮挡 / 确定可见 / 不确定的样本数（最后一次判定层）。</summary>
    public int OccludedSamples;
    public int VisibleSamples;
    public int UncertainSamples;
}

/// <summary>CPU HZB 遮挡查询的可观察诊断（不是性能测量）。</summary>
public sealed class CpuLensFlareOcclusionStats
{
    public int Queries { get; internal set; }
    public long Samples { get; internal set; }
    public int EarlyOuts { get; internal set; }
    public int MipLevels { get; internal set; }
    public int Width { get; internal set; }
    public int Height { get; internal set; }
    /// <summary>各 mip 作为收敛层的次数（最多 32 层）。</summary>
    public int[] MipHistogram { get; } = new int[32];
    public float LastVisibility { get; internal set; }
    public float LastOccludedRatio { get; internal set; }
    public int LastMipUsed { get; internal set; }

    public string Describe()
    {
        return "queries=" + Queries.ToString(CultureInfo.InvariantCulture) +
               " samples=" + Samples.ToString(CultureInfo.InvariantCulture) +
               " earlyOuts=" + EarlyOuts.ToString(CultureInfo.InvariantCulture) +
               " mips=" + MipLevels.ToString(CultureInfo.InvariantCulture) +
               " size=" + Width.ToString(CultureInfo.InvariantCulture) + "x" +
               Height.ToString(CultureInfo.InvariantCulture) +
               " lastVis=" + LastVisibility.ToString("F4", CultureInfo.InvariantCulture) +
               " lastOccl=" + LastOccludedRatio.ToString("F4", CultureInfo.InvariantCulture) +
               " lastMip=" + LastMipUsed.ToString(CultureInfo.InvariantCulture);
    }
}

/// <summary>
/// 完整 CPU 渐进式 HZB 遮挡查询器。对每个环形采样点取 (min,max) 深度区间，
/// 与真实光源深度比较：
///   max &lt; lightDepth - bias  → 整块区域都比光源近，确定遮挡；
///   min ≥ lightDepth - bias   → 整块区域都不比光源近，确定可见；
///   否则                      → 区间跨越光源深度，不确定，需更细 mip。
/// 从粗 mip 起，若全部样本确定即可提前退出；部分遮挡时逐级细化到 level 0，
/// 最后用「确定遮挡 + 一半不确定」估计遮挡比例并做边缘渐变。
/// </summary>
public sealed class CpuLensFlareOccluder
{
    private readonly CpuHierarchicalZBuffer _hzb;
    private readonly CpuLensFlareOcclusionConfig _config;
    private readonly CpuLensFlareOcclusionStats _stats = new();

    /// <summary>所依赖的真实 CPU HZB。</summary>
    public CpuHierarchicalZBuffer Hzb => _hzb;
    /// <summary>配置（可就地调整）。</summary>
    public CpuLensFlareOcclusionConfig Config => _config;
    /// <summary>诊断统计。</summary>
    public CpuLensFlareOcclusionStats Stats => _stats;

    public CpuLensFlareOccluder(CpuHierarchicalZBuffer hzb, CpuLensFlareOcclusionConfig? config = null)
    {
        _hzb = hzb ?? throw new ArgumentNullException(nameof(hzb));
        _config = config ?? new CpuLensFlareOcclusionConfig();
        _stats.MipLevels = hzb.MipCount;
        _stats.Width = hzb.Width;
        _stats.Height = hzb.Height;
    }

    /// <summary>执行真实渐进式查询；lightDepth 必须由调用方从投影结果给出。</summary>
    public CpuOcclusionResult Query(Vector2 screenPos, float lightDepth)
    {
        _stats.Queries++;
        int count = Math.Clamp(_config.SampleCount, 1, 64);
        int start = Math.Clamp(_config.CoarseMipStart, 0, _hzb.MipCount - 1);
        float falloff = Math.Max(_config.EdgeFalloff, 1e-4f);
        float bias = Math.Max(_config.DepthBias, 0f);

        var result = new CpuOcclusionResult { Visibility = 1f, MipUsed = start };
        // 预计算环形偏移，避免每层重复三角函数。
        var offsets = new Vector2[count];
        for (int s = 0; s < count; s++)
        {
            float angle = (s / (float)count) * MathF.PI * 2f;
            offsets[s] = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * _config.SampleRadius;
        }

        float visibility = 1f;
        bool earlyOut = false;
        for (int mip = start; mip >= 0; mip--)
        {
            int occluded = 0, visible = 0, uncertain = 0;
            for (int s = 0; s < count; s++)
            {
                var (mn, mx) = _hzb.SampleMinMax(screenPos + offsets[s], mip);
                if (mx < lightDepth - bias) occluded++;
                else if (mn >= lightDepth - bias) visible++;
                else uncertain++;
            }
            _stats.Samples += count;
            result.Samples += count;
            result.MipUsed = mip;
            result.OccludedSamples = occluded;
            result.VisibleSamples = visible;
            result.UncertainSamples = uncertain;

            float ratio = (occluded + uncertain * 0.5f) / count;
            result.OccludedRatio = ratio;
            visibility = 1f - ratio;

            bool allDetermined = uncertain == 0;
            // 完全可见可安全早退；完全遮挡只在细 mip 或最后一层才早退
            // （粗 mip 的 min/max 区间较宽，早退会把边缘误判为全遮挡）。
            if (allDetermined && occluded == 0) { earlyOut = true; visibility = 1f; break; }
            if (allDetermined && visible == 0 && (mip == 0 || mip <= 2))
            { earlyOut = true; visibility = 0f; break; }
        }

        // 边缘渐变：旧占位的 `visibility / EdgeFalloff` 会把任何 >0.15 的部分可见度
        // 一律钳成 1，使「部分遮挡渐变衰减」形同虚设。这里保留 v = 1-ratio 的真实
        // 比例，仅在 v 接近 0（几近全遮挡）时用 smoothstep 平滑落地，避免可见度突变。
        float v = Math.Clamp(visibility, 0f, 1f);
        float t = Math.Clamp(v / falloff, 0f, 1f);
        float smooth = t * t * (3f - 2f * t);
        visibility = Math.Clamp(v * smooth, 0f, 1f);
        result.Visibility = visibility;
        result.EarlyOut = earlyOut;
        if (earlyOut) _stats.EarlyOuts++;
        if (result.MipUsed >= 0 && result.MipUsed < _stats.MipHistogram.Length)
            _stats.MipHistogram[result.MipUsed]++;
        _stats.LastVisibility = visibility;
        _stats.LastOccludedRatio = result.OccludedRatio;
        _stats.LastMipUsed = result.MipUsed;
        return result;
    }

    /// <summary>便捷标量入口（与 LensFlareOcclusion.QueryVisibility 语义一致）。</summary>
    public float QueryVisibility(Vector2 screenPos, float lightDepth)
        => Query(screenPos, lightDepth).Visibility;

    /// <summary>登记口径的可观察诊断文本（不是性能测量）。</summary>
    public string Describe() => _stats.Describe();
}
