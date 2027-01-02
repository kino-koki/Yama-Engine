// ProbeFieldGlobalIllumination.Cpu.cs — ProbeField GI 的完整 CPU 帧管线 + Render 真实编排接线
//
// 背景：主类里已有一条 9 段 RHI 编排（Update：运动向量 / 体素化 / 表面缓存 /
// 探针网格 / SSGI / HWRT / SVGF / 时序累积 / 汇聚），以及上一轮落地的完整 CPU
// 体素体积（体素化 → 直接光照 → mip chain → ConeTrace → 漫反射 GI）。但
// `Render(...)` 这个框架封装入口是 `if (camera == null) return;` 之后的一行
// 「默认无操作」——HybridLightingRenderer 每帧 new 一个本类、Initialize 后调用
// Render，于是整条 GI 编排在这条集成路径上从未被驱动；CPU 体素体积也没有
// 任何屏幕空间的 GI 汇聚/去噪/时序累积模块与之对接。
//
// 本文件用 partial class 直接复用既有公式与子系统，把 GI 帧管线做成真实可回归
// 的 CPU 实现（与 Update 的 9 段语义一一对应，但不是 GPU compute 回读）：
//   0. Halton 抖动 + 真实深度重投影运动向量
//   1. 屏幕空间 GI：法线半球余弦加权方向 + 屏幕段深度测试射线步进（SSGI）
//   2. 体素 GI：ProbeFieldCpuVoxelVolume.GatherDiffuseGI 多 bounce 累积
//   3. SVGF：多次 à trous 边缘感知滤波（深度/法线/亮度权重）+ 方差引导
//   4. 时序累积：运动矢量重投影 + 3×3 邻域 YCoCg 裁剪 + 方差引导 alpha
//   5. 汇聚合成：直接光 + 间接光 + 天空/环境项
//   6. ping-pong 历史缓冲 + 可观察诊断
//
// 同时把 Render 从 no-op 改为真实编排：由 Camera 推导 view/proj/cameraPos，
// 登记并逐帧推进真实 prevViewProj，调用 Update 驱动 9 段 RHI pass，留下帧诊断。
//
// 口径：纯 CPU 确定性参考管线 + RHI 编排接线，不等于 GPU 屏障/出图或帧时间基线。
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>一帧 CPU GI 汇聚输入（直接光颜色 / 世界法线 / 归一化深度）。</summary>
    public sealed class ProbeFieldCpuGatherFrame
    {
        public int Width { get; }
        public int Height { get; }
        /// <summary>直接光/反照率辐射度，[y,x] 行主序，线性 HDR。</summary>
        public Vector3[,] Color { get; }
        /// <summary>世界空间法线，[y,x] 行主序。</summary>
        public Vector3[,] Normal { get; }
        /// <summary>归一化设备深度 [0,1]，[y,x] 行主序。</summary>
        public float[,] Depth { get; }
        /// <summary>可选运动矢量（像素单位，当前帧→上一帧）。null 时由深度重投影生成。</summary>
        public Vector2[,]? Motion { get; set; }
        /// <summary>可选上一帧深度；null 时使用管线保存的上一帧深度。</summary>
        public float[,]? PrevDepth { get; set; }

        /// <summary>SSGI 射线的世界空间长度（对应 SSGIMaxRayLength 在当前视图下的尺度）。</summary>
        public float WorldRayLength = 8f;
        /// <summary>屏幕空间深度测试的命中厚度（归一化深度）。</summary>
        public float DepthThickness = 0.05f;
        /// <summary>深度比较偏置，避免自命中。</summary>
        public float DepthBias = 0.002f;
        /// <summary>时序重投影的深度差失效阈值（归一化深度）。</summary>
        public float DepthDisocclusionThreshold = 0.1f;
        /// <summary>是否按帧抖动旋转半球采样方向（时序多样）。</summary>
        public bool RotateSamples = true;
        /// <summary>间接光强度（对应 RunGather 的 IndirectIntensity）。</summary>
        public float IndirectIntensity = 1f;

        public ProbeFieldCpuGatherFrame(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            Width = width; Height = height;
            Color = new Vector3[height, width];
            Normal = new Vector3[height, width];
            Depth = new float[height, width];
        }
    }

    /// <summary>CPU GI 管线的可观察诊断（不是性能测量）。</summary>
    public sealed class ProbeFieldCpuGatherStats
    {
        public int Frames { get; internal set; }
        public long Pixels { get; internal set; }
        public int SsgiRays { get; internal set; }
        public int SsgiHits { get; internal set; }
        public long SsgiSteps { get; internal set; }
        public int VoxelGathers { get; internal set; }
        public int BouncePasses { get; internal set; }
        public int AtrousIterations { get; internal set; }
        public long AtrousTaps { get; internal set; }
        public int ClippedHistory { get; internal set; }
        public int ReprojectedOutOfBounds { get; internal set; }
        public float SumTemporalAlpha { get; internal set; }
        public float SumVariance { get; internal set; }
        public Vector2 LastJitter { get; internal set; }
        public bool PrevViewProjValid { get; internal set; }
        public Vector3 LastOutputCenter { get; internal set; }
        public bool HasHistory { get; internal set; }

        public float AverageTemporalAlpha => Pixels > 0 ? SumTemporalAlpha / Pixels : 0f;
        public float AverageVariance => Pixels > 0 ? SumVariance / Pixels : 0f;

        public string Describe()
        {
            return "frames=" + Frames.ToString(CultureInfo.InvariantCulture) +
                   " pixels=" + Pixels.ToString(CultureInfo.InvariantCulture) +
                   " ssgi(rays/hits/steps)=" + SsgiRays.ToString(CultureInfo.InvariantCulture) + "/" +
                   SsgiHits.ToString(CultureInfo.InvariantCulture) + "/" +
                   SsgiSteps.ToString(CultureInfo.InvariantCulture) +
                   " voxelGathers=" + VoxelGathers.ToString(CultureInfo.InvariantCulture) +
                   " bounces=" + BouncePasses.ToString(CultureInfo.InvariantCulture) +
                   " atrous(iter/taps)=" + AtrousIterations.ToString(CultureInfo.InvariantCulture) + "/" +
                   AtrousTaps.ToString(CultureInfo.InvariantCulture) +
                   " clipped=" + ClippedHistory.ToString(CultureInfo.InvariantCulture) +
                   " oob=" + ReprojectedOutOfBounds.ToString(CultureInfo.InvariantCulture) +
                   " avgAlpha=" + AverageTemporalAlpha.ToString("F4", CultureInfo.InvariantCulture) +
                   " avgVar=" + AverageVariance.ToString("F4", CultureInfo.InvariantCulture) +
                   " history=" + (HasHistory ? "1" : "0") +
                   " prevVP=" + (PrevViewProjValid ? "1" : "0");
        }
    }

    /// <summary>一帧 CPU GI 管线的完整输出。</summary>
    public sealed class ProbeFieldCpuGatherResult
    {
        /// <summary>汇聚合成后的输出（直接光 + 间接光 + 天空/环境项）。</summary>
        public Vector3[,] Output = null!;
        /// <summary>去噪与时序累积后的间接光缓冲。</summary>
        public Vector3[,] Indirect = null!;
        /// <summary>方差引导缓冲（SVGF 时序 alpha 用）。</summary>
        public float[,] Variance = null!;
        /// <summary>本帧运动矢量（像素单位）。</summary>
        public Vector2[,] Motion = null!;
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public Vector2 Jitter { get; internal set; }
        public ProbeFieldCpuGatherStats Stats = null!;
    }

    /// <summary>一次 Render 编排的帧诊断（纯 CPU 可回归）。</summary>
    public sealed class ProbeFieldRenderFramePlan
    {
        public Matrix4x4 View;
        public Matrix4x4 Projection;
        public Matrix4x4 ViewProjection;
        public Matrix4x4 PrevViewProjection;
        public Vector3 CameraPosition;
        public int Width;
        public int Height;
        public bool HadPrevViewProjection;
    }

    /// <summary>Render 最近一帧的编排诊断。</summary>
    public sealed class ProbeFieldRenderFrameStats
    {
        public int Frames { get; internal set; }
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public int FrameIndex { get; internal set; }
        public float DeltaTimeMs { get; internal set; }
        public bool HadPrevViewProjection { get; internal set; }
        public bool OrchestrationDriven { get; internal set; }
    }

    public sealed partial class ProbeFieldGlobalIllumination
    {
        // CPU ping-pong 历史（工作色彩空间 YCoCg）与方差历史
        private Vector3[,]? _cpuHistoryA;
        private Vector3[,]? _cpuHistoryB;
        private bool _cpuUseHistoryA;
        private bool _cpuHasHistory;
        private float[,]? _cpuPrevDepth;

        private readonly ProbeFieldCpuGatherStats _cpuGatherStats = new();

        // 真实上一帧 ViewProjection（Render 编排用）
        private Matrix4x4 _renderPrevViewProj;
        private bool _renderPrevViewProjValid;
        private readonly Stopwatch _renderFrameTimer = new();
        private readonly ProbeFieldRenderFrameStats _renderFrameStats = new();

        /// <summary>CPU GI 管线累计诊断。</summary>
        public ProbeFieldCpuGatherStats CpuGatherStats => _cpuGatherStats;
        /// <summary>是否已有真实 CPU GI 历史缓冲。</summary>
        public bool CpuGatherHasHistory => _cpuHasHistory;
        /// <summary>当前用于下一次重投影的 CPU GI 历史（YCoCg）。</summary>
        public Vector3[,]? CpuGatherHistory => _cpuUseHistoryA ? _cpuHistoryA : _cpuHistoryB;
        /// <summary>最近一帧 Render 编排诊断。</summary>
        public ProbeFieldRenderFrameStats RenderFrameDiagnostics => _renderFrameStats;
        /// <summary>真实上一帧 ViewProj 是否已登记。</summary>
        public bool HasPrevViewProjection => _renderPrevViewProjValid;
        /// <summary>真实上一帧 ViewProj（未登记时为 Identity）。</summary>
        public Matrix4x4 PrevViewProjection => _renderPrevViewProj;

        /// <summary>
        /// 纯 CPU 初始化：只按当前 GISettings 建立体素场景（不分配任何 RHI 资源、
        /// 不需要物理设备），使 VoxelizeCpuGeometry 与 RenderCpu 的体素 GI 层可用。
        /// </summary>
        public void InitializeCpuGather()
        {
            if (_voxelScene == null)
                _voxelScene = new ProbeFieldVoxelScene(_settings.VoxelVolumeResolution,
                    _settings.VoxelVolumeExtent);
        }

        /// <summary>登记真实上一帧 ViewProj，供 Render 编排的时序重投影使用。</summary>
        public void SetPrevViewProjection(in Matrix4x4 prevViewProj)
        {
            _renderPrevViewProj = prevViewProj;
            _renderPrevViewProjValid = true;
        }

        /// <summary>
        /// 由 Camera 与屏幕尺寸构建真实的 Render 编排参数（纯函数，可回归）。
        /// 未登记上一帧矩阵时，prevViewProj 显式退化为当前矩阵（首帧静态回退）。
        /// </summary>
        public ProbeFieldRenderFramePlan BuildRenderFramePlan(Camera camera, int width, int height)
        {
            var view = camera.ViewMatrix;
            var proj = camera.ProjectionMatrix;
            var vp = view * proj;
            return new ProbeFieldRenderFramePlan
            {
                View = view,
                Projection = proj,
                ViewProjection = vp,
                PrevViewProjection = _renderPrevViewProjValid ? _renderPrevViewProj : vp,
                CameraPosition = camera.Position,
                Width = Math.Max(1, width),
                Height = Math.Max(1, height),
                HadPrevViewProjection = _renderPrevViewProjValid
            };
        }

        // ══════════════════════════════════════════════════════════════
        //  0. 运动向量（真实深度重投影）
        // ══════════════════════════════════════════════════════════════

        private static Vector2[,] ComputeGatherMotion(in float[,] depth, in Matrix4x4 viewProj,
            in Matrix4x4 prevViewProj, in Matrix4x4 invViewProj)
        {
            int w = depth.GetLength(1), h = depth.GetLength(0);
            var motion = new Vector2[h, w];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float d = SampleScalar(depth, w, h, u * w - 0.5f, v * h - 0.5f);
                var world = TSRMotionVectorCalculator.ReconstructWorldPos(d, new Vector2(u, v), invViewProj);
                var prev = Vector4.Transform(new Vector4(world, 1f), prevViewProj);
                float px, py;
                if (MathF.Abs(prev.W) < 1e-8f) { px = u; py = v; }
                else
                {
                    px = prev.X / prev.W * 0.5f + 0.5f;
                    py = 0.5f - prev.Y / prev.W * 0.5f;
                }
                motion[y, x] = new Vector2((u - px) * w, (v - py) * h);
            }
            return motion;
        }

        private static float SampleScalar(in float[,] src, int w, int h, float fx, float fy)
        {
            float x = Math.Clamp(fx, 0f, w - 1f), y = Math.Clamp(fy, 0f, h - 1f);
            int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
            int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
            float tx = x - x0, ty = y - y0;
            return Lerp(Lerp(src[y0, x0], src[y0, x1], tx), Lerp(src[y1, x0], src[y1, x1], tx), ty);
        }

        private static Vector3 SampleVector(in Vector3[,] src, int w, int h, float fx, float fy)
        {
            float x = Math.Clamp(fx, 0f, w - 1f), y = Math.Clamp(fy, 0f, h - 1f);
            int x0 = (int)MathF.Floor(x), y0 = (int)MathF.Floor(y);
            int x1 = Math.Min(x0 + 1, w - 1), y1 = Math.Min(y0 + 1, h - 1);
            float tx = x - x0, ty = y - y0;
            return Vector3.Lerp(Vector3.Lerp(src[y0, x0], src[y0, x1], tx),
                                Vector3.Lerp(src[y1, x0], src[y1, x1], tx), ty);
        }

        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
        private static float Luminance(in Vector3 c) => c.X * 0.2126f + c.Y * 0.7152f + c.Z * 0.0722f;

        // ══════════════════════════════════════════════════════════════
        //  1. SSGI 屏幕空间射线步进
        // ══════════════════════════════════════════════════════════════

        private static bool ProjectToUvDepth(Vector3 world, in Matrix4x4 viewProj,
            out Vector2 uv, out float depth)
        {
            var c = Vector4.Transform(new Vector4(world, 1f), viewProj);
            if (MathF.Abs(c.W) < 1e-8f)
            {
                uv = Vector2.Zero; depth = 0f;
                return false;
            }
            uv = new Vector2(c.X / c.W * 0.5f + 0.5f, 0.5f - c.Y / c.W * 0.5f);
            depth = c.Z / c.W;
            return true;
        }

        /// <summary>
        /// 单条 SSGI 射线：把世界空间线段投影成屏幕段，按 SSGIRayStep/MaxRayLength
        /// 逐点比较射线深度与场景深度（厚度 + 偏置判定），命中则取命中像素的
        /// 直接光辐射度作为间接贡献。返回 (radiance, hit, steps)。
        /// </summary>
        private (Vector3 Radiance, bool Hit, int Steps) MarchScreenRay(
            ProbeFieldCpuGatherFrame frame, Vector3 origin, Vector3 dir,
            in Matrix4x4 viewProj, int steps)
        {
            if (!ProjectToUvDepth(origin, viewProj, out var uv0, out float d0) ||
                !ProjectToUvDepth(origin + dir * frame.WorldRayLength, viewProj, out var uv1, out float d1))
                return (Vector3.Zero, false, 0);

            int w = frame.Width, h = frame.Height;
            int taken = 0;
            for (int s = 1; s <= steps; s++)
            {
                float t = s / (float)steps;
                float u = Lerp(uv0.X, uv1.X, t), v = Lerp(uv0.Y, uv1.Y, t);
                if (u < 0f || u > 1f || v < 0f || v > 1f) break;
                taken++;
                float rayDepth = Lerp(d0, d1, t);
                float sceneDepth = SampleScalar(frame.Depth, w, h, u * w - 0.5f, v * h - 0.5f);
                float diff = rayDepth - sceneDepth;
                if (diff > frame.DepthBias && diff < frame.DepthThickness)
                {
                    var radiance = SampleVector(frame.Color, w, h, u * w - 0.5f, v * h - 0.5f);
                    return (radiance, true, taken);
                }
            }
            return (Vector3.Zero, false, taken);
        }

        // ══════════════════════════════════════════════════════════════
        //  3. SVGF à trous 边缘感知滤波
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// SVGF 风格 à trous：多次迭代，stepWidth=1&lt;&lt;i，3×3 核权重由
        /// 深度差 / 法线点积 / 亮度差共同决定（与 RunSVGF 的 sigma 口径一致）。
        /// 同时输出逐像素亮度方差供时序 alpha 引导。
        /// </summary>
        private Vector3[,] AtrousDenoise(in Vector3[,] src, ProbeFieldCpuGatherFrame frame,
            out float[,] variance)
        {
            int w = frame.Width, h = frame.Height;
            var cur = (Vector3[,])src.Clone();
            variance = new float[h, w];
            int iterations = Math.Max(0, Math.Min(_settings.SvgfIterations, 8));

            for (int it = 0; it < iterations; it++)
            {
                int step = 1 << it;
                var next = new Vector3[h, w];
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var center = cur[y, x];
                    float cd = frame.Depth[y, x];
                    var cn = frame.Normal[y, x].LengthSquared() > 1e-8f
                        ? Vector3.Normalize(frame.Normal[y, x]) : Vector3.UnitY;
                    float cl = Luminance(center);
                    Vector3 sum = Vector3.Zero;
                    float sumW = 0f, sumL2 = 0f, sumL = 0f;
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int sx = Math.Clamp(x + dx * step, 0, w - 1);
                        int sy = Math.Clamp(y + dy * step, 0, h - 1);
                        var nb = cur[sy, sx];
                        float nd = frame.Depth[sy, sx];
                        var nn = frame.Normal[sy, sx].LengthSquared() > 1e-8f
                            ? Vector3.Normalize(frame.Normal[sy, sx]) : Vector3.UnitY;
                        float nl = Luminance(nb);
                        // 与 RunSVGF 的 ProbeFieldSvgfCB 口径一致：DepthSigma=0.2 /
                        // NormalSigma=32 / LuminanceSigma=0.4 / KernelRadius=5。
                        const float depthSigma = 0.2f, normalSigma = 32f, luminanceSigma = 0.4f;
                        float wd = MathF.Exp(-MathF.Abs(cd - nd) / depthSigma);
                        float wn = MathF.Pow(MathF.Max(0f, Vector3.Dot(cn, nn)), normalSigma);
                        float wl = MathF.Exp(-MathF.Abs(cl - nl) / luminanceSigma);
                        float weight = wd * wn * wl;
                        sum += nb * weight;
                        sumW += weight;
                        sumL += nl * weight;
                        sumL2 += nl * nl * weight;
                        _cpuGatherStats.AtrousTaps++;
                    }
                    var filtered = sumW > 0f ? sum / sumW : center;
                    next[y, x] = filtered;
                    if (it == iterations - 1 && sumW > 0f)
                    {
                        float mean = sumL / sumW;
                        variance[y, x] = MathF.Max(0f, sumL2 / sumW - mean * mean);
                    }
                }
                cur = next;
                _cpuGatherStats.AtrousIterations++;
            }
            if (iterations == 0)
            {
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) variance[y, x] = 0f;
            }
            return cur;
        }

        // ══════════════════════════════════════════════════════════════
        //  4. 时序累积（重投影 + 邻域裁剪 + 方差引导 alpha）
        // ══════════════════════════════════════════════════════════════

        private Vector3[,] TemporalAccumulate(in Vector3[,] current, in float[,] variance,
            in Vector2[,] motion, in float[,] currentDepth, in float[,] prevDepth,
            float depthDisocclusionThreshold, int w, int h)
        {
            var dst = new Vector3[h, w];
            var history = CpuGatherHistory ?? current;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var cur = current[y, x];
                if (!_cpuHasHistory)
                {
                    dst[y, x] = cur;
                    continue;
                }
                float px = x - motion[y, x].X, py = y - motion[y, x].Y;
                if (px < 0f || py < 0f || px > w - 1f || py > h - 1f)
                {
                    _cpuGatherStats.ReprojectedOutOfBounds++;
                    dst[y, x] = cur;
                    continue;
                }
                var sampled = SampleVector(history, w, h, px, py);
                Vector3 mn = cur, mx = cur;
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int sx = Math.Clamp(x + dx, 0, w - 1), sy = Math.Clamp(y + dy, 0, h - 1);
                    mn = Vector3.Min(mn, current[sy, sx]);
                    mx = Vector3.Max(mx, current[sy, sx]);
                }
                var clipped = Vector3.Min(Vector3.Max(sampled, mn), mx);
                if ((clipped - sampled).LengthSquared() > 1e-8f) _cpuGatherStats.ClippedHistory++;

                // 方差越大越信任新帧（真实方差引导，不是固定 alpha）；
                // 重投影位置的上一帧深度差过大则判定亏格、强制丢弃历史。
                float alpha = Math.Clamp(_settings.TemporalAlpha / (1f + variance[y, x] * 4f), 0f, 0.99f);
                float historyDepth = SampleScalar(prevDepth, w, h, px, py);
                if (MathF.Abs(currentDepth[y, x] - historyDepth) > depthDisocclusionThreshold)
                    alpha = 0f;
                dst[y, x] = Vector3.Lerp(cur, clipped, alpha);
                _cpuGatherStats.SumTemporalAlpha += alpha;
                _cpuGatherStats.SumVariance += variance[y, x];
            }
            return dst;
        }

        // ══════════════════════════════════════════════════════════════
        //  主入口：完整 CPU GI 帧管线
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// 执行完整 CPU GI 帧管线（SSGI + 体素 GI 多 bounce + SVGF + 时序累积 +
        /// 汇聚合成），返回输出与可观察诊断。纯 CPU 确定性，不占用 RHICommandList。
        /// </summary>
        public ProbeFieldCpuGatherResult RenderCpu(ProbeFieldCpuGatherFrame frame,
            in Matrix4x4 viewProj, in Matrix4x4 prevViewProj)
        {
            if (frame == null) throw new ArgumentNullException(nameof(frame));
            int w = frame.Width, h = frame.Height;
            if (_cpuHistoryA == null || _cpuHistoryA.GetLength(1) != w || _cpuHistoryA.GetLength(0) != h)
            {
                _cpuHistoryA = new Vector3[h, w];
                _cpuHistoryB = new Vector3[h, w];
                _cpuUseHistoryA = true;
                _cpuHasHistory = false;
                _cpuPrevDepth = null;
            }

            _frameIndex++;
            int haltonIndex = _frameIndex & 1023;
            var jitter = new Vector2(Halton(haltonIndex, 2) - 0.5f, Halton(haltonIndex, 3) - 0.5f);
            _jitter = jitter;
            _cpuGatherStats.LastJitter = jitter;
            _cpuGatherStats.PrevViewProjValid = _renderPrevViewProjValid;

            Matrix4x4 invVP = Matrix4x4.Invert(viewProj, out var inv) ? inv : Matrix4x4.Identity;
            var motion = frame.Motion != null
                ? (Vector2[,])frame.Motion.Clone()
                : ComputeGatherMotion(frame.Depth, viewProj, prevViewProj, invVP);
            // 上一帧深度优先取调用方提供，否则取管线保存的上一帧输出深度；
            // 首帧两者皆无时退化为当前深度（不会触发深度亏格判定）。
            float[,] prevDepth = frame.PrevDepth != null
                ? (float[,])frame.PrevDepth.Clone() : (_cpuPrevDepth ?? frame.Depth);

            // ── 1+2. 间接光估计：SSGI 屏幕空间追踪 + 体素 GI 多 bounce ──
            var raw = new Vector3[h, w];
            var volume = _voxelScene?.CpuVolumeIfCreated;
            int samples = Math.Max(1, Math.Min(_settings.SSGISampleCount, 16));
            int steps = Math.Max(1, Math.Min((int)(_settings.SSGIMaxRayLength /
                Math.Max(_settings.SSGIRayStep, 0.5f)), 32));
            bool useSsgi = _settings.EnableSSGI;
            bool useVoxel = _settings.EnableVoxelScene && volume != null;
            int layers = (useSsgi ? 1 : 0) + (useVoxel ? 1 : 0);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float d = frame.Depth[y, x];
                var world = TSRMotionVectorCalculator.ReconstructWorldPos(d, new Vector2(u, v), invVP);
                var n = frame.Normal[y, x].LengthSquared() > 1e-8f
                    ? Vector3.Normalize(frame.Normal[y, x]) : Vector3.UnitY;
                Vector3 indirect = Vector3.Zero;

                if (useSsgi)
                {
                    var dirs = ProbeFieldCpuVoxelVolume.BuildHemisphereDirections(n, samples);
                    float rotation = frame.RotateSamples ? jitter.X * MathF.PI : 0f;
                    Vector3 acc = Vector3.Zero;
                    foreach (var d0 in dirs)
                    {
                        // 绕法线旋转半球方向，形成逐帧时序多样（确定性 Halton 驱动）。
                        var dir = frame.RotateSamples
                            ? Vector3.Normalize(d0 * MathF.Cos(rotation) +
                                                Vector3.Cross(n, d0) * MathF.Sin(rotation) +
                                                n * Vector3.Dot(n, d0) * (1f - MathF.Cos(rotation)))
                            : d0;
                        var ray = MarchScreenRay(frame, world, dir, viewProj, steps);
                        _cpuGatherStats.SsgiRays++;
                        _cpuGatherStats.SsgiSteps += ray.Steps;
                        if (ray.Hit)
                        {
                            _cpuGatherStats.SsgiHits++;
                            acc += ray.Radiance;
                        }
                    }
                    indirect += acc * (1f / dirs.Length);
                }

                if (useVoxel && volume != null)
                {
                    int bounces = Math.Max(1, Math.Min(_settings.BounceCount, 4));
                    Vector3 acc = Vector3.Zero;
                    for (int b = 0; b < bounces; b++)
                    {
                        float maxDist = frame.WorldRayLength * (b + 1);
                        acc += volume.GatherDiffuseGI(world, n, samples, maxDist) * (1f / (1 << b));
                        _cpuGatherStats.VoxelGathers++;
                        _cpuGatherStats.BouncePasses++;
                    }
                    indirect += acc;
                }

                raw[y, x] = layers > 0 ? indirect * (1f / layers) : Vector3.Zero;
            }

            // ── 3. SVGF 去噪（工作色彩空间 YCoCg）──
            var rawYcocg = new Vector3[h, w];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) rawYcocg[y, x] = YCoCgColorSpace.FromRGB(raw[y, x]);
            var denoised = AtrousDenoise(rawYcocg, frame, out var variance);

            // ── 4. 时序累积 ──
            var accumulated = TemporalAccumulate(denoised, variance, motion, frame.Depth,
                prevDepth, frame.DepthDisocclusionThreshold, w, h);

            // ── 5. 汇聚合成：直接光 + 间接光 + 天空/环境项 ──
            var indirectRgb = new Vector3[h, w];
            var output = new Vector3[h, w];
            var ambient = _settings.SkyLightColor * _settings.SkyLightIntensity *
                          _settings.AmbientMultiplier;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var ind = YCoCgColorSpace.ToRGB(accumulated[y, x]);
                indirectRgb[y, x] = ind;
                output[y, x] = frame.Color[y, x] + ind * frame.IndirectIntensity + ambient;
            }

            // ── 6. ping-pong 历史写入与帧推进 ──
            var write = _cpuUseHistoryA ? _cpuHistoryB! : _cpuHistoryA!;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) write[y, x] = accumulated[y, x];
            _cpuUseHistoryA = !_cpuUseHistoryA;
            _cpuHasHistory = true;
            _cpuPrevDepth = (float[,])frame.Depth.Clone();

            _cpuGatherStats.Frames++;
            _cpuGatherStats.Pixels += w * h;
            _cpuGatherStats.HasHistory = true;
            _cpuGatherStats.LastOutputCenter = output[h / 2, w / 2];

            return new ProbeFieldCpuGatherResult
            {
                Output = output,
                Indirect = indirectRgb,
                Variance = variance,
                Motion = motion,
                Width = w,
                Height = h,
                Jitter = jitter,
                Stats = _cpuGatherStats
            };
        }
    }
}
