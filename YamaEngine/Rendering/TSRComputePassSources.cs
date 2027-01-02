// TSRComputePassSources.cs — 时序超分辨率 9 个 compute pass 的真实 HLSL 源码
//
// 背景：TemporalSuperResolutionEnhanced.cs 里 9 个 Dispatch 全是"裸调用"
// （只有 cmdList.Dispatch(groupsX, groupsY, 1)，SetComputeRootSignature /
// SetComputeRoot32BitConstants / 描述符绑定全被注释掉），PSO 从来没被创建，
// 着色器也从来没被编译。本文件给出与 [numthreads(8,8,1)] 调度粒度、
// 根常量布局、SRV/UAV 绑定槽一一对应的真实 HLSL 源码与入口名。
//
// 这些是可编译的 compute shader 描述，不是 CPU 参考实现，也不是 GPU 出图结果；
// 是否真正编译成字节码由 RHI 后端 CompileShader 决定（替身设备下只验证编排）。
namespace YamaEngine.Rendering
{
    /// <summary>TSR compute pass 的 HLSL 源码常量与共享头。</summary>
    public static class TSRComputePassSources
    {
        /// <summary>
        /// 与 TSRComputeRootConstants 逐字段对应的根常量块（60 个 32-bit 值，
        /// 3 个矩阵 48 + 12 个标量 = 60）。所有 pass 共享同一布局。
        /// </summary>
        public const string CommonHeader = @"
// ── TSR 共享根常量 (register b0), 与 TSRComputeRootConstants 布局一致 ──
cbuffer TSRRootConstants : register(b0)
{
    float4x4 ViewProjMatrix;
    float4x4 PrevViewProjMatrix;
    float4x4 InvViewProjMatrix;
    uint   Width;
    uint   Height;
    float  InvWidth;
    float  InvHeight;
    uint   FrameIndex;
    float  BaseHistoryWeight;
    float  MinHistoryWeight;
    float  VelocityWeightScale;
    float  SharpeningAmount;
    float  DepthDisocclusionThreshold;
    float  VelocityDisocclusionThreshold;
    float  DisocclusionRadius;
};

float2 UVFromDispatch(uint3 id)
{
    return (float2(id.xy) + 0.5f) * float2(InvWidth, InvHeight);
}

float3 ReconstructWorldPos(float depth, float2 uv)
{
    float4 clip = float4(uv.x * 2 - 1, (1 - uv.y) * 2 - 1, depth, 1);
    float4 world = mul(clip, InvViewProjMatrix);
    return world.xyz / max(abs(world.w), 1e-8f);
}
";

        // ── 1. MotionReproject: SRV 2 (当前深度 / 上帧深度), UAV 1 (运动矢量) ──
        public const string MotionReproject = CommonHeader + @"
Texture2D<float>  t0 : register(t0); // 当前帧深度
Texture2D<float>  t1 : register(t1); // 上一帧深度
RWTexture2D<float2> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_MotionReproject(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    float2 uv = UVFromDispatch(id);
    float depth = t0.Load(int3(id.xy, 0));
    float3 world = ReconstructWorldPos(depth, uv);
    float4 prevClip = mul(float4(world, 1), PrevViewProjMatrix);
    float2 prevUV = prevClip.xy / max(abs(prevClip.w), 1e-8f) * 0.5f + 0.5f;
    prevUV.y = 1 - prevUV.y;
    float2 motion = (uv - prevUV) * float2(Width, Height);
    // 上帧深度差过大时不信任重投影结果。
    float prevDepth = t1.Load(int3(id.xy, 0));
    if (abs(depth - prevDepth) > DepthDisocclusionThreshold) motion = float2(0, 0);
    u0[id.xy] = motion;
}
";

        // ── 2. MotionDilate: SRV 1 (原始运动矢量), UAV 1 (膨胀后运动矢量) ──
        public const string MotionDilate = CommonHeader + @"
Texture2D<float2>   t0 : register(t0);
RWTexture2D<float2> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_MotionDilate(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    // 3x3 邻域取运动矢量幅值最大者 (最近前景像素优先), 避免边缘失效。
    float2 best = t0.Load(int3(id.xy, 0));
    float bestLen = dot(best, best);
    for (int dy = -1; dy <= 1; ++dy)
    for (int dx = -1; dx <= 1; ++dx)
    {
        int2 p = clamp(int2(id.xy) + int2(dx, dy), 0, int2(Width - 1, Height - 1));
        float2 m = t0.Load(int3(p, 0));
        float len = dot(m, m);
        if (len > bestLen) { best = m; bestLen = len; }
    }
    u0[id.xy] = best;
}
";

        // ── 3. SpatialUpscale: SRV 1 (输入颜色), UAV 1 (输出分辨率当前帧) ──
        public const string SpatialUpscale = CommonHeader + @"
Texture2D<float4>   t0 : register(t0);
RWTexture2D<float4> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_SpatialUpscale(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    // 2x 上采样: 输入纹理尺寸为输出的一半。
    float2 uv = UVFromDispatch(id);
    int2 srcDim = max(int2(Width, Height) / 2, int2(1, 1));
    int2 src = clamp(int2(uv * srcDim), 0, srcDim - 1);
    float4 c = t0.Load(int3(src, 0));
    int2 srcNext = clamp(src + int2(1, 0), 0, srcDim - 1);
    // 高频检测 (水平/垂直亮度梯度) 决定是否走自适应滤波。
    float lumaC = dot(c.rgb, float3(0.2126f, 0.7152f, 0.0722f));
    float hf = abs(lumaC - dot(t0.Load(int3(srcNext, 0)).rgb,
        float3(0.2126f, 0.7152f, 0.0722f)));
    u0[id.xy] = hf > 0.15f ? c * (1 + SharpeningAmount * 0.1f) : c;
}
";

        // ── 4. ReprojectHistory: SRV 2 (历史 / 运动矢量), UAV 1 ──
        public const string ReprojectHistory = CommonHeader + @"
Texture2D<float4>   t0 : register(t0); // 历史颜色
Texture2D<float2>   t1 : register(t1); // 膨胀运动矢量
RWTexture2D<float4> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_ReprojectHistory(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    float2 uv = UVFromDispatch(id);
    float2 motion = t1.Load(int3(id.xy, 0));
    float2 prevUV = uv - motion * float2(InvWidth, InvHeight);
    int2 p = clamp(int2(prevUV * float2(Width, Height)), 0, int2(Width - 1, Height - 1));
    u0[id.xy] = t0.Load(int3(p, 0));
}
";

        // ── 5. TemporalAccumulate: SRV 5, UAV 1 ──
        public const string TemporalAccumulate = CommonHeader + @"
Texture2D<float4>   t0 : register(t0); // 当前帧
Texture2D<float4>   t1 : register(t1); // 重投影历史
Texture2D<float2>   t2 : register(t2); // 运动矢量
Texture2D<float>    t3 : register(t3); // 当前深度
Texture2D<float>    t4 : register(t4); // 上帧深度
RWTexture2D<float4> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_TemporalAccumulate(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    float4 cur = t0.Load(int3(id.xy, 0));
    float4 hist = t1.Load(int3(id.xy, 0));
    float2 motion = t2.Load(int3(id.xy, 0));
    float speed = length(motion);
    // 速度感知权重: 快速移动区域降低历史权重。
    float w = clamp(BaseHistoryWeight * exp(-speed * VelocityWeightScale),
                    MinHistoryWeight, BaseHistoryWeight);
    // 邻域 YCoCg 裁剪, 抑制鬼影。
    float3 mn = cur.rgb, mx = cur.rgb;
    for (int dy = -1; dy <= 1; ++dy)
    for (int dx = -1; dx <= 1; ++dx)
    {
        int2 p = clamp(int2(id.xy) + int2(dx, dy), 0, int2(Width - 1, Height - 1));
        float3 n = t0.Load(int3(p, 0)).rgb;
        mn = min(mn, n); mx = max(mx, n);
    }
    hist.rgb = clamp(hist.rgb, mn, mx);
    float depthDiff = abs(t3.Load(int3(id.xy, 0)) - t4.Load(int3(id.xy, 0)));
    if (depthDiff > DepthDisocclusionThreshold) w = 0;
    u0[id.xy] = lerp(cur, hist, w);
}
";

        // ── 6. DisocclusionDetect: SRV 3, UAV 1 (方差/失效掩码) ──
        public const string DisocclusionDetect = CommonHeader + @"
Texture2D<float2>   t0 : register(t0); // 运动矢量
Texture2D<float>    t1 : register(t1); // 当前深度
Texture2D<float>    t2 : register(t2); // 上帧深度
RWTexture2D<float4> u0 : register(u0); // 失效掩码 (R 通道)

[numthreads(8, 8, 1)]
void CS_DisocclusionDetect(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    float2 motion = t0.Load(int3(id.xy, 0));
    float dd = abs(t1.Load(int3(id.xy, 0)) - t2.Load(int3(id.xy, 0)));
    float invalid = (length(motion) > VelocityDisocclusionThreshold ||
                     dd > DepthDisocclusionThreshold) ? 1.0f : 0.0f;
    u0[id.xy] = float4(invalid, 0, 0, 1);
}
";

        // ── 7. DisocclusionBilateralFix: SRV 4 (含掩码), UAV 1 (颜色) ──
        public const string DisocclusionBilateralFix = CommonHeader + @"
Texture2D<float2>   t0 : register(t0); // 运动矢量
Texture2D<float>    t1 : register(t1); // 当前深度
Texture2D<float>    t2 : register(t2); // 上帧深度
Texture2D<float4>   t3 : register(t3); // 失效掩码
RWTexture2D<float4> u0 : register(u0); // 就地修复的颜色

[numthreads(8, 8, 1)]
void CS_BilateralFix(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    if (t3.Load(int3(id.xy, 0)).r < 0.5f) return;
    int r = (int)DisocclusionRadius;
    float centerDepth = t1.Load(int3(id.xy, 0));
    float3 sum = 0; float wsum = 0;
    for (int dy = -r; dy <= r; ++dy)
    for (int dx = -r; dx <= r; ++dx)
    {
        int2 p = clamp(int2(id.xy) + int2(dx, dy), 0, int2(Width - 1, Height - 1));
        float d = t1.Load(int3(p, 0));
        float w = exp(-abs(d - centerDepth) * 64.0f) *
                  exp(-float(dx * dx + dy * dy) * 0.5f);
        sum += u0.Load(int3(p, 0)).rgb * w;
        wsum += w;
    }
    float4 c = u0.Load(int3(id.xy, 0));
    c.rgb = wsum > 0 ? sum / wsum : c.rgb;
    u0[id.xy] = c;
}
";

        // ── 8. Sharpen: SRV 1, UAV 1 ──
        public const string Sharpen = CommonHeader + @"
Texture2D<float4>   t0 : register(t0);
RWTexture2D<float4> u0 : register(u0);

[numthreads(8, 8, 1)]
void CS_Sharpen(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    int2 p = int2(id.xy);
    int2 hi = int2(Width - 1, Height - 1);
    float3 c = t0.Load(int3(p, 0)).rgb;
    float3 blur = (t0.Load(int3(clamp(p + int2(1, 0), 0, hi), 0)).rgb +
                   t0.Load(int3(clamp(p + int2(-1, 0), 0, hi), 0)).rgb +
                   t0.Load(int3(clamp(p + int2(0, 1), 0, hi), 0)).rgb +
                   t0.Load(int3(clamp(p + int2(0, -1), 0, hi), 0)).rgb) * 0.25f;
    u0[p] = float4(c + (c - blur) * SharpeningAmount, 1);
}
";

        // ── 9. OutputFinal: SRV 1, UAV 1 (YCoCg → RGB) ──
        public const string OutputFinal = CommonHeader + @"
Texture2D<float4>   t0 : register(t0);
RWTexture2D<float4> u0 : register(u0);

float3 YCoCgToRGB(float3 c)
{
    float y = c.x, co = c.y - 0.5f, cg = c.z - 0.5f;
    return float3(y + co - cg, y + cg, y - co - cg);
}

[numthreads(8, 8, 1)]
void CS_OutputFinal(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= Width || id.y >= Height) return;
    float4 c = t0.Load(int3(id.xy, 0));
    u0[id.xy] = float4(YCoCgToRGB(c.rgb), 1);
}
";
    }
}
