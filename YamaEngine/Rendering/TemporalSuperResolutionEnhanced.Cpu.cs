// TemporalSuperResolutionEnhanced.Cpu.cs — TSR 增强的「完整深度」CPU 管线
//
// 背景：主文件里有一批真实的 CPU 参考实现（YCoCg / Bicubic / Lanczos / Sobel /
// 速度感知权重 / 自适应新帧权重 / 失效检测 / 双边重建 / Unsharp Mask），
// 但七段 Update 流程全是 `cmdList.Dispatch(...)` 占位：根签名与常量是注释，
// 没有任何一帧 CPU 颜色/深度/运动矢量/历史缓冲被真正处理；另外两处
// `// 简化` 把 prevViewProj 直接写成当前 ViewProj，运动矢量与常量缓冲因此
// 拿到的是「没有相机运动的上一帧」，时序重投影在数学上恒等于静态。
//
// 本文件用 partial class 直接复用主文件既有的公式与工具，把同一个模块
// 的七段流程做成真实可回归的 CPU 实现：
//   1. 真实深度重投影运动矢量 + 3×3 最近深度膨胀
//   2. 空间上采样（Bilinear / Bicubic / Lanczos / Adaptive 高频抖动多采样）
//   3. 历史重投影 + 3×3 邻域 YCoCg 裁剪（抑制 ghosting）
//   4. 时序累积（速度感知权重 + 亮度自适应新帧权重 + 速度/深度失效判定）
//   5. 亏格修复（双边空间重建）
//   6. 锐化通道
//   7. YCoCg→RGB 输出 + 双缓冲历史 ping-pong
//
// 口径：这是 CPU 侧确定性参考管线，不是 GPU compute 回读，也不等于真机
// 出图或帧时间基线；RHI 的 Dispatch 路径完整保留，两者并存、互不冒充。
using System;
using System.Globalization;
using System.Numerics;

namespace YamaEngine.Rendering;

/// <summary>一帧真实 CPU TSR 输入（RGB 线性色 / 归一化深度 / 可选运动矢量）。</summary>
public sealed class CpuTsrFrame
{
    /// <summary>输入宽度。</summary>
    public int Width { get; }
    /// <summary>输入高度。</summary>
    public int Height { get; }
    /// <summary>输入颜色，[y,x] 行主序，RGB 线性。</summary>
    public Vector3[,] Color { get; }
    /// <summary>输入深度，[y,x] 行主序，归一化 [0,1]。</summary>
    public float[,] Depth { get; }
    /// <summary>
    /// 可选运动矢量（输入分辨率，单位=输入像素，方向=当前帧→上一帧）。
    /// 为 null 时由管线从深度与 prevViewProj 真实重投影生成。
    /// </summary>
    public Vector2[,]? Motion { get; set; }
    /// <summary>
    /// 可选上一帧深度（输入分辨率）。为 null 时使用管线保存的上一帧输出深度；
    /// 首帧两者皆无，不做深度失效判定。
    /// </summary>
    public float[,]? PrevDepth { get; set; }

    public CpuTsrFrame(int width, int height, bool withMotion = false)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        Width = width; Height = height;
        Color = new Vector3[height, width];
        Depth = new float[height, width];
        if (withMotion) Motion = new Vector2[height, width];
    }
}

/// <summary>CPU TSR 管线的可观察诊断（不是性能测量）。</summary>
public sealed class CpuTsrStats
{
    public int Frames { get; internal set; }
    public long Pixels { get; internal set; }
    public int FilterBilinear { get; internal set; }
    public int FilterBicubic { get; internal set; }
    public int FilterLanczos { get; internal set; }
    public int HighFrequencyPixels { get; internal set; }
    public long AdaptiveExtraTaps { get; internal set; }
    public int ClippedHistoryPixels { get; internal set; }
    public int ReprojectedOutOfBounds { get; internal set; }
    public int VelocityDisocclusions { get; internal set; }
    public int DepthDisocclusions { get; internal set; }
    public int BilateralReconstructions { get; internal set; }
    public float SumHistoryWeight { get; internal set; }
    public float LastJitterX { get; internal set; }
    public float LastJitterY { get; internal set; }
    public bool PrevViewProjValid { get; internal set; }
    public Vector3 LastOutputCenter { get; internal set; }

    public float AverageHistoryWeight => Pixels > 0 ? SumHistoryWeight / Pixels : 0f;

    public string Describe()
    {
        return "frames=" + Frames.ToString(CultureInfo.InvariantCulture) +
               " pixels=" + Pixels.ToString(CultureInfo.InvariantCulture) +
               " filter(bi/bc/lz)=" + FilterBilinear.ToString(CultureInfo.InvariantCulture) + "/" +
               FilterBicubic.ToString(CultureInfo.InvariantCulture) + "/" +
               FilterLanczos.ToString(CultureInfo.InvariantCulture) +
               " highFreq=" + HighFrequencyPixels.ToString(CultureInfo.InvariantCulture) +
               " extraTaps=" + AdaptiveExtraTaps.ToString(CultureInfo.InvariantCulture) +
               " clipped=" + ClippedHistoryPixels.ToString(CultureInfo.InvariantCulture) +
               " oob=" + ReprojectedOutOfBounds.ToString(CultureInfo.InvariantCulture) +
               " velDis=" + VelocityDisocclusions.ToString(CultureInfo.InvariantCulture) +
               " depthDis=" + DepthDisocclusions.ToString(CultureInfo.InvariantCulture) +
               " bilateral=" + BilateralReconstructions.ToString(CultureInfo.InvariantCulture) +
               " avgHistory=" + AverageHistoryWeight.ToString("F4", CultureInfo.InvariantCulture) +
               " prevVP=" + (PrevViewProjValid ? "1" : "0");
    }
}

/// <summary>一帧 CPU TSR 的完整输出。</summary>
public sealed class CpuTsrResult
{
    /// <summary>输出分辨率的 RGB 结果（YCoCg→RGB 已还原）。</summary>
    public Vector3[,] Output = null!;
    /// <summary>输出宽度。</summary>
    public int Width { get; internal set; }
    /// <summary>输出高度。</summary>
    public int Height { get; internal set; }
    /// <summary>本帧使用的抖动。</summary>
    public Vector2 Jitter { get; internal set; }
    /// <summary>累计到本帧的诊断统计。</summary>
    public CpuTsrStats Stats = null!;
}

public sealed partial class TemporalSuperResolutionEnhanced
{
    // CPU 双缓冲历史（输出分辨率，工作色彩空间 = YCoCg 或 RGB）
    private Vector3[,]? _cpuHistoryA;
    private Vector3[,]? _cpuHistoryB;
    private bool _cpuUseHistoryA;
    private bool _cpuHasHistory;
    private bool _cpuInitialized;
    private float[,]? _cpuPrevDepth;

    // 真实上一帧视图投影矩阵（替换两处 `// 简化` 占位）
    private Matrix4x4 _prevViewProj;
    private bool _prevViewProjValid;

    private readonly CpuTsrStats _cpuStats = new();

    /// <summary>CPU 管线累计诊断统计。</summary>
    public CpuTsrStats CpuStats => _cpuStats;
    /// <summary>是否已有真实 CPU 历史缓冲。</summary>
    public bool CpuHasHistory => _cpuHasHistory;
    /// <summary>当前用于下一次重投影的 CPU 历史（工作色彩空间）。</summary>
    public Vector3[,]? CpuHistory => _cpuUseHistoryA ? _cpuHistoryA : _cpuHistoryB;
    /// <summary>真实上一帧 ViewProj 是否已登记。</summary>
    public bool HasPrevViewProjection => _prevViewProjValid;
    /// <summary>真实上一帧 ViewProj（未登记时为 Identity）。</summary>
    public Matrix4x4 PrevViewProjection => _prevViewProj;

    /// <summary>登记真实上一帧视图投影矩阵（也可由 CPU/GPU 帧更新自动推进）。</summary>
    public void SetPrevViewProjection(in Matrix4x4 prevViewProj)
    {
        _prevViewProj = prevViewProj;
        _prevViewProjValid = true;
    }

    /// <summary>纯 CPU 初始化（不需要 RHIDevice，也不分配任何 RHI 资源）。</summary>
    public void InitializeCpu(int inputWidth, int inputHeight, int outputWidth, int outputHeight)
    {
        _inputWidth = inputWidth; _inputHeight = inputHeight;
        _outputWidth = outputWidth; _outputHeight = outputHeight;
        _cpuHistoryA = new Vector3[outputHeight, outputWidth];
        _cpuHistoryB = new Vector3[outputHeight, outputWidth];
        _cpuUseHistoryA = true;
        _cpuHasHistory = false;
        _cpuPrevDepth = null;
        _cpuInitialized = true;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 真实深度重投影运动矢量
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 从当前帧深度与真实 prevViewProj 生成输出分辨率的运动矢量（像素单位，
    /// 方向 当前帧→上一帧）：深度反投影到世界 → prevViewProj 投影 → UV 差 × 分辨率。
    /// 复用 TSRMotionVectorCalculator.ReconstructWorldPos，不新造公式。
    /// 可选 3×3 最近深度膨胀，把前景运动矢量扩散到边缘邻居。
    /// </summary>
    public Vector2[,] ComputeCpuMotionVectors(in float[,] depth, in Matrix4x4 viewProj,
        in Matrix4x4 prevViewProj, in Matrix4x4 invViewProj, bool dilate = true)
    {
        int w = _outputWidth, h = _outputHeight;
        int dw = depth.GetLength(1), dh = depth.GetLength(0);
        var motion = new Vector2[h, w];
        var nearest = new float[h, w];

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
            // 采样输入分辨率深度（中心对齐的双线性）。
            float d = SampleDepth(depth, dw, dh, u * dw - 0.5f, v * dh - 0.5f);
            var world = TSRMotionVectorCalculator.ReconstructWorldPos(d, new Vector2(u, v), invViewProj);
            var prevClip = Vector4.Transform(new Vector4(world, 1f), prevViewProj);
            float px, py;
            if (MathF.Abs(prevClip.W) < 1e-8f) { px = u; py = v; }
            else
            {
                px = prevClip.X / prevClip.W * 0.5f + 0.5f;
                py = 0.5f - prevClip.Y / prevClip.W * 0.5f;
            }
            motion[y, x] = new Vector2((u - px) * w, (v - py) * h);
            nearest[y, x] = d;
        }

        if (!dilate) return motion;
        // 3×3 膨胀：取邻域内最近（深度最小）像素的运动矢量，与 GPU Pass 2 口径一致。
        var dilated = new Vector2[h, w];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float best = nearest[y, x];
            var bestM = motion[y, x];
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int sx = Math.Clamp(x + dx, 0, w - 1), sy = Math.Clamp(y + dy, 0, h - 1);
                if (nearest[sy, sx] < best) { best = nearest[sy, sx]; bestM = motion[sy, sx]; }
            }
            dilated[y, x] = bestM;
        }
        return dilated;
    }

    private static float SampleDepth(in float[,] src, int w, int h, float fx, float fy)
    {
        float x = Math.Clamp(fx, 0f, w - 1f), y = Math.Clamp(fy, 0f, h - 1f);
        int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
        int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
        float tx = x - x0, ty = y - y0;
        return MathHelperLerp(MathHelperLerp(src[y0, x0], src[y0, x1], tx),
                              MathHelperLerp(src[y1, x0], src[y1, x1], tx), ty);
    }

    private static Vector3 SampleColor(in Vector3[,] src, int w, int h, float fx, float fy)
    {
        float x = Math.Clamp(fx, 0f, w - 1f), y = Math.Clamp(fy, 0f, h - 1f);
        int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
        int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
        float tx = x - x0, ty = y - y0;
        return Vector3.Lerp(Vector3.Lerp(src[y0, x0], src[y0, x1], tx),
                            Vector3.Lerp(src[y1, x0], src[y1, x1], tx), ty);
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 空间上采样
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 真实空间上采样：输出像素中心 → 输入中心对齐坐标，按配置选
    /// Bilinear / Bicubic / Lanczos / Adaptive（Sobel 高频判定 + 抖动额外多采样）。
    /// 完成后若 UseYCoCg 则整体转到工作色彩空间。
    /// </summary>
    private Vector3[,] CpuSpatialUpscale(in Vector3[,] src, int sw, int sh)
    {
        int w = _outputWidth, h = _outputHeight;
        var dst = new Vector3[h, w];
        bool ycocg = _config.UseYCoCg;
        var filter = _config.UpsampleFilter;

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float u = (x + 0.5f) * sw / w - 0.5f;
            float v = (y + 0.5f) * sh / h - 0.5f;
            Vector3 rgb;
            switch (filter)
            {
                case TSRUpsampleFilter.Bicubic:
                    rgb = TSRUpsampleFilters.SampleBicubic(src, u, v, sw, sh,
                        _config.BicubicB, _config.BicubicC);
                    _cpuStats.FilterBicubic++;
                    break;
                case TSRUpsampleFilter.Lanczos:
                    rgb = TSRUpsampleFilters.SampleLanczos(src, u, v, sw, sh, _config.LanczosWindow);
                    _cpuStats.FilterLanczos++;
                    break;
                case TSRUpsampleFilter.Adaptive:
                {
                    int sx = Math.Clamp((int)MathF.Round(u), 0, sw - 1);
                    int sy = Math.Clamp((int)MathF.Round(v), 0, sh - 1);
                    float hf = TSRUpsampleFilters.DetectHighFrequency(src, sx, sy, sw, sh);
                    if (hf > _config.HighFrequencyThreshold)
                    {
                        _cpuStats.HighFrequencyPixels++;
                        // 高频区域：Lanczos 主采样 + AdaptiveExtraSamples 个 Halton 抖动
                        // 子像素偏移的额外 Lanczos 采样，取平均以抑制振铃/锯齿。
                        int taps = Math.Max(0, _config.AdaptiveExtraSamples);
                        Vector3 acc = TSRUpsampleFilters.SampleLanczos(src, u, v, sw, sh, _config.LanczosWindow);
                        for (int k = 1; k <= taps; k++)
                        {
                            float ox = (HaltonSequence(k + _frameIndex + 1, 2) - 0.5f);
                            float oy = (HaltonSequence(k + _frameIndex + 1, 3) - 0.5f);
                            acc += TSRUpsampleFilters.SampleLanczos(src, u + ox, v + oy, sw, sh,
                                _config.LanczosWindow);
                        }
                        rgb = acc * (1f / (taps + 1));
                        _cpuStats.AdaptiveExtraTaps += taps;
                        _cpuStats.FilterLanczos++;
                    }
                    else
                    {
                        rgb = SampleColor(src, sw, sh, u, v);
                        _cpuStats.FilterBilinear++;
                    }
                    break;
                }
                default:
                    rgb = SampleColor(src, sw, sh, u, v);
                    _cpuStats.FilterBilinear++;
                    break;
            }
            dst[y, x] = ycocg ? YCoCgColorSpace.FromRGB(rgb) : rgb;
        }
        return dst;
    }

    /// <summary>把输入分辨率深度上采样到输出分辨率（失效判定用真实深度）。</summary>
    private float[,] CpuUpscaleDepth(in float[,] depth, int sw, int sh)
    {
        int w = _outputWidth, h = _outputHeight;
        var dst = new float[h, w];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
            dst[y, x] = SampleDepth(depth, sw, sh,
                (x + 0.5f) * sw / w - 0.5f, (y + 0.5f) * sh / h - 0.5f);
        return dst;
    }

    /// <summary>把输入分辨率运动矢量按分辨率比例缩放到输出分辨率。</summary>
    private Vector2[,] CpuScaleMotion(in Vector2[,] motion, int sw, int sh)
    {
        int w = _outputWidth, h = _outputHeight;
        var dst = new Vector2[h, w];
        float fx = w / (float)sw, fy = h / (float)sh;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float u = (x + 0.5f) * sw / w - 0.5f;
            float v = (y + 0.5f) * sh / h - 0.5f;
            // 双线性取邻居运动矢量（分量各自插值），再按分辨率比例换算到输出像素单位。
            float px = Math.Clamp(u, 0f, sw - 1f), py = Math.Clamp(v, 0f, sh - 1f);
            int x0 = (int)MathF.Floor(px), y0 = (int)MathF.Floor(py);
            int x1 = Math.Min(x0 + 1, sw - 1), y1 = Math.Min(y0 + 1, sh - 1);
            float tx = px - x0, ty = py - y0;
            var m = Vector2.Lerp(Vector2.Lerp(motion[y0, x0], motion[y0, x1], tx),
                                 Vector2.Lerp(motion[y1, x0], motion[y1, x1], tx), ty);
            dst[y, x] = new Vector2(m.X * fx, m.Y * fy);
        }
        return dst;
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 历史重投影 + 邻域裁剪
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 用运动矢量把 CPU 历史重投影到当前帧，再用当前帧 3×3 邻域的
    /// YCoCg/RGB min-max 盒裁剪历史（抑制 ghosting）。越界位置标记失效。
    /// </summary>
    private Vector3[,] CpuReprojectHistory(in Vector3[,] current,
        in Vector2[,] motion, out bool[,] valid)
    {
        int w = _outputWidth, h = _outputHeight;
        var history = CpuHistory!;
        var dst = new Vector3[h, w];
        valid = new bool[h, w];

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float px = x - motion[y, x].X, py = y - motion[y, x].Y;
            if (px < 0f || py < 0f || px > w - 1f || py > h - 1f)
            {
                valid[y, x] = false;
                _cpuStats.ReprojectedOutOfBounds++;
                continue;
            }
            valid[y, x] = true;
            var sampled = SampleColor(history, w, h, px, py);

            Vector3 mn = current[y, x], mx = current[y, x];
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int sx = Math.Clamp(x + dx, 0, w - 1), sy = Math.Clamp(y + dy, 0, h - 1);
                mn = Vector3.Min(mn, current[sy, sx]);
                mx = Vector3.Max(mx, current[sy, sx]);
            }
            var clipped = Vector3.Min(Vector3.Max(sampled, mn), mx);
            if ((clipped - sampled).LengthSquared() > 1e-8f) _cpuStats.ClippedHistoryPixels++;
            dst[y, x] = clipped;
        }
        return dst;
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 时序累积
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 速度感知历史权重 × 亮度自适应新帧权重，并对速度/深度失效区域
    /// 强制使用当前帧。复用主文件既有的 5 个 CPU 参考公式，不另造权重公式。
    /// </summary>
    private Vector3[,] CpuTemporalAccumulate(in Vector3[,] current, in Vector3[,] reprojected,
        in bool[,] valid, in Vector2[,] motion, in float[,] outDepth,
        in float[,] prevDepthOut, out bool[,] disoccluded)
    {
        int w = _outputWidth, h = _outputHeight;
        var dst = new Vector3[h, w];
        disoccluded = new bool[h, w];
        bool ycocg = _config.UseYCoCg;

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float hw = 0f;
            if (_cpuHasHistory && valid[y, x])
            {
                var vel = motion[y, x];
                float baseW = ComputeVelocityAwareWeight(vel, _config.BaseHistoryWeight,
                    _config.MinHistoryWeight);
                float lumDiff = ycocg
                    ? MathF.Abs(current[y, x].X - reprojected[y, x].X)
                    : MathF.Abs(Luminance(current[y, x]) - Luminance(reprojected[y, x]));
                float newW = ComputeAdaptiveNewFrameWeight(lumDiff);
                hw = Math.Clamp(baseW * (1f - newW), 0f, 1f);

                if (IsVelocityInvalid(vel)) { hw = 0f; _cpuStats.VelocityDisocclusions++; disoccluded[y, x] = true; }
                float px = x - vel.X, py = y - vel.Y;
                float hDepth = SampleDepth(prevDepthOut, w, h, px, py);
                if (IsDepthInvalid(outDepth[y, x], hDepth))
                { hw = 0f; _cpuStats.DepthDisocclusions++; disoccluded[y, x] = true; }
            }
            else if (!valid[y, x]) disoccluded[y, x] = true;

            dst[y, x] = Vector3.Lerp(current[y, x], reprojected[y, x], hw);
            _cpuStats.SumHistoryWeight += hw;
        }
        return dst;
    }

    private static float Luminance(in Vector3 c) => c.X * 0.2126f + c.Y * 0.7152f + c.Z * 0.0722f;

    // ══════════════════════════════════════════════════════════════
    //  5~7. 亏格修复 / 锐化 / 输出 + 主入口
    // ══════════════════════════════════════════════════════════════

    /// <summary>执行 CPU 侧完整七段 TSR 帧更新，返回输出分辨率 RGB 结果。</summary>
    public CpuTsrResult UpdateCpu(CpuTsrFrame input, in Matrix4x4 viewProj,
        in Matrix4x4 prevViewProj, uint frameIndex)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        if (!_cpuInitialized)
            InitializeCpu(input.Width, input.Height, input.Width, input.Height);

        _frameIndex = (int)frameIndex;
        _prevJitter = _jitter;
        _jitter = GenerateJitter(_frameIndex);
        _cpuStats.LastJitterX = _jitter.X;
        _cpuStats.LastJitterY = _jitter.Y;
        _cpuStats.PrevViewProjValid = _prevViewProjValid;

        Matrix4x4 invVP = Matrix4x4.Invert(viewProj, out var inv) ? inv : Matrix4x4.Identity;

        // 1. 真实运动矢量（输入提供了就用，否则深度重投影）
        Vector2[,] motion = input.Motion != null
            ? CpuScaleMotion(input.Motion!, input.Width, input.Height)
            : ComputeCpuMotionVectors(input.Depth, viewProj, prevViewProj, invVP);

        // 2. 空间上采样 + 深度上采样；上一帧深度优先取调用方提供，
        //    否则取管线保存的上一帧输出深度（首帧无历史时退化为当前深度，但不会触发判定）。
        var current = CpuSpatialUpscale(input.Color, input.Width, input.Height);
        var outDepth = CpuUpscaleDepth(input.Depth, input.Width, input.Height);
        float[,] prevDepthOut = input.PrevDepth != null
            ? CpuUpscaleDepth(input.PrevDepth!, input.Width, input.Height)
            : (_cpuPrevDepth ?? outDepth);

        // 3. 历史重投影 + 邻域裁剪
        //    首帧无历史：用当前帧初始化历史，避免对空缓冲做无意义重投影。
        Vector3[,] reprojected;
        bool[,] valid;
        if (_cpuHasHistory)
            reprojected = CpuReprojectHistory(current, motion, out valid);
        else
        {
            reprojected = (Vector3[,])current.Clone();
            valid = new bool[_outputHeight, _outputWidth];
        }

        // 4. 时序累积
        var accumulated = CpuTemporalAccumulate(current, reprojected, valid, motion,
            outDepth, prevDepthOut, out var disoccluded);

        // 5. 亏格修复（双边空间重建）
        if (_config.EnableDisocclusionFix)
        {
            float sigmaColor = Math.Max(_config.HighFrequencyThreshold, 1e-4f);
            float sigmaDepth = Math.Max(_config.DepthDisocclusionThreshold, 1e-4f);
            int radius = Math.Max(1, _config.DisocclusionFilterRadius);
            for (int y = 0; y < _outputHeight; y++)
            for (int x = 0; x < _outputWidth; x++)
            {
                if (!disoccluded[y, x]) continue;
                accumulated[y, x] = BilateralReconstruct(accumulated, outDepth, x, y,
                    _outputWidth, _outputHeight, radius, sigmaColor, sigmaDepth);
                _cpuStats.BilateralReconstructions++;
            }
        }

        // 6. 锐化通道
        var sharpened = new Vector3[_outputHeight, _outputWidth];
        for (int y = 0; y < _outputHeight; y++)
        for (int x = 0; x < _outputWidth; x++)
            sharpened[y, x] = ApplySharpening(accumulated, x, y, _outputWidth, _outputHeight,
                _config.SharpeningAmount, _config.SharpeningRadius);

        // 7. YCoCg→RGB 输出
        var output = new Vector3[_outputHeight, _outputWidth];
        bool ycocg = _config.UseYCoCg;
        for (int y = 0; y < _outputHeight; y++)
        for (int x = 0; x < _outputWidth; x++)
            output[y, x] = ycocg ? YCoCgColorSpace.ToRGB(sharpened[y, x]) : sharpened[y, x];

        // 历史 ping-pong：写入「另一个」缓冲，然后翻转，与 RHI 双缓冲口径一致。
        var writeHistory = _cpuUseHistoryA ? _cpuHistoryB! : _cpuHistoryA!;
        for (int y = 0; y < _outputHeight; y++)
        for (int x = 0; x < _outputWidth; x++)
            writeHistory[y, x] = accumulated[y, x];
        _cpuUseHistoryA = !_cpuUseHistoryA;
        _cpuHasHistory = true;
        _cpuPrevDepth = outDepth;

        // 推进真实上一帧矩阵（消除 RHI 路径的两处 `// 简化`）
        _prevViewProj = viewProj;
        _prevViewProjValid = true;

        _cpuStats.Frames++;
        _cpuStats.Pixels += _outputWidth * _outputHeight;
        _cpuStats.LastOutputCenter = output[_outputHeight / 2, _outputWidth / 2];

        return new CpuTsrResult
        {
            Output = output,
            Width = _outputWidth,
            Height = _outputHeight,
            Jitter = _jitter,
            Stats = _cpuStats,
        };
    }
}
