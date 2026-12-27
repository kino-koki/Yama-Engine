// AdvancedLightingBridge.cs — 高级光照管线的显式接线层（CPU 算法层）
//
// 背景：ReSTIRPipeline / SVGFPipeline 已有完整的 CPU 算法实现（数组进、数组出），
// 但此前 SceneRendererReal 对它们的调用为 0 行，PathTracer 也需要 RHICommandList
// 才能 Render。本文件把三者收敛到一个可观测、可回归、可显式启用的接线点：
//   * ReSTIR 直接光照 → SVGF 降噪，顺序真实执行，结果逐像素可核对；
//   * PathTracer 作为显式挂点登记（不自动调用，GPU command-list 级集成需真机）；
//   * SceneRendererReal.EnableAdvancedLighting / ExecuteAdvancedLighting 暴露入口。
//
// 口径声明：这是 **CPU 算法层的接线入口**，不是 GPU 主管线的端到端集成；
// 画质、帧率与真实 G-Buffer 回读成本仍需真机验证，本仓库尚无公开性能数据。
using System;
using System.Globalization;
using System.Numerics;

namespace YamaEngine.Rendering;

/// <summary>高级光照接线的一帧输入（CPU 侧 G-Buffer / 光源快照）。</summary>
public sealed class AdvancedLightingFrameInput
{
    public int Width;
    public int Height;
    public GPULight[] Lights = Array.Empty<GPULight>();
    public Vector3[] Normals = Array.Empty<Vector3>();
    public Vector3[] WorldPositions = Array.Empty<Vector3>();
    public float[] Depth = Array.Empty<float>();
    public Vector2[] MotionVectors = Array.Empty<Vector2>();
    /// <summary>可选：路径追踪等产生的噪声颜色；为空时用 ReSTIR 直接光照作为降噪输入。</summary>
    public Vector3[] NoisyColor = Array.Empty<Vector3>();

    /// <summary>逐项核对尺寸与数组长度，避免把越界风险带进算法层。</summary>
    public bool Validate(out string reason)
    {
        reason = "";
        if (Width <= 0 || Height <= 0) { reason = "尺寸必须为正"; return false; }
        long count = (long)Width * Height;
        if (count > 16_777_216) { reason = "像素数超过登记上限"; return false; }
        int n = (int)count;
        if (Normals.Length != n) { reason = "Normals 长度不等于 Width*Height"; return false; }
        if (WorldPositions.Length != n) { reason = "WorldPositions 长度不等于 Width*Height"; return false; }
        if (Depth.Length != n) { reason = "Depth 长度不等于 Width*Height"; return false; }
        if (MotionVectors.Length != n) { reason = "MotionVectors 长度不等于 Width*Height"; return false; }
        if (NoisyColor.Length != 0 && NoisyColor.Length != n) { reason = "NoisyColor 长度不匹配"; return false; }
        if (Lights.Length > 4096) { reason = "光源数超过登记上限"; return false; }
        return true;
    }
}

/// <summary>一帧高级光照的可观测结果。</summary>
public sealed class AdvancedLightingResult
{
    public int Width;
    public int Height;
    public int PixelCount;
    public Vector3[] DirectLighting = Array.Empty<Vector3>();
    public Vector3[] Denoised = Array.Empty<Vector3>();
    public int RestirFrameIndex;
    public int ExecutionIndex;

    /// <summary>把结果汇成可解析文本，便于与登记预算/接线台账核对。</summary>
    public string Describe()
    {
        return "width=" + Width.ToString(CultureInfo.InvariantCulture) +
               " height=" + Height.ToString(CultureInfo.InvariantCulture) +
               " pixels=" + PixelCount.ToString(CultureInfo.InvariantCulture) +
               " restirFrame=" + RestirFrameIndex.ToString(CultureInfo.InvariantCulture) +
               " execution=" + ExecutionIndex.ToString(CultureInfo.InvariantCulture) +
               " direct=" + DirectLighting.Length.ToString(CultureInfo.InvariantCulture) +
               " denoised=" + Denoised.Length.ToString(CultureInfo.InvariantCulture);
    }
}

/// <summary>把 ReSTIR 与 SVGF 串成一条显式、可回归的高级光照链。</summary>
public sealed class AdvancedLightingBridge
{
    private readonly ReSTIRPipeline _restir;
    private readonly SVGFPipeline _svgf;
    private int _width;
    private int _height;
    private int _executions;

    /// <summary>总开关：默认关闭，只有显式启用才会执行算法链。</summary>
    public bool Enabled { get; set; }

    /// <summary>累计成功执行次数（禁用或输入无效时不增长）。</summary>
    public int Executions => _executions;

    /// <summary>ReSTIR 当前帧索引，用于验证时序复用确实推进。</summary>
    public int RestirFrameIndex => _restir.FrameIndex;

    /// <summary>PathTracer 显式挂点（接口契约，可纯 CPU 回归）；Render 需要 RHICommandList，本接线层不自动调用。</summary>
    public IPathTracerRenderHook? PathTracerHook { get; set; }

    public AdvancedLightingBridge(ReSTIRConfig restirConfig, SVGFConfig svgfConfig, int width, int height)
    {
        _restir = new ReSTIRPipeline(restirConfig ?? new ReSTIRConfig());
        _svgf = new SVGFPipeline(svgfConfig ?? new SVGFConfig());
        _width = Math.Max(0, width);
        _height = Math.Max(0, height);
        if (_width > 0 && _height > 0) _restir.Resize(_width, _height);
    }

    /// <summary>执行一帧：ReSTIR 直接光照 → SVGF 降噪。返回 null 表示未执行。</summary>
    public AdvancedLightingResult? Execute(AdvancedLightingFrameInput input)
    {
        if (!Enabled || input == null) return null;
        if (!input.Validate(out string reason)) return null;
        if (input.Width != _width || input.Height != _height)
        {
            _width = input.Width;
            _height = input.Height;
            _restir.Resize(_width, _height);
            _svgf.Reset();
        }

        int n = _width * _height;
        var direct = new Vector3[n];
        _restir.Execute(input.Lights, input.Lights.Length,
            input.Normals, input.WorldPositions, input.Depth, input.MotionVectors, direct);

        Vector3[] noisy = input.NoisyColor.Length == 0 ? direct : input.NoisyColor;
        Vector3[] denoised = _svgf.Denoise(noisy, input.Depth, input.Normals,
            input.MotionVectors, _width, _height);

        _executions++;
        return new AdvancedLightingResult
        {
            Width = _width,
            Height = _height,
            PixelCount = n,
            DirectLighting = direct,
            Denoised = denoised,
            RestirFrameIndex = _restir.FrameIndex,
            ExecutionIndex = _executions,
        };
    }

    /// <summary>场景切换时重置降噪器历史；不重置 ReSTIR 帧索引与执行计数。</summary>
    public void Reset() => _svgf.Reset();

    /// <summary>登记口径的接线诊断文本（不是性能测量）。</summary>
    public string Diagnostics()
    {
        return "enabled=" + (Enabled ? "1" : "0") +
               " executions=" + _executions.ToString(CultureInfo.InvariantCulture) +
               " restirFrame=" + _restir.FrameIndex.ToString(CultureInfo.InvariantCulture) +
               " size=" + _width.ToString(CultureInfo.InvariantCulture) + "x" +
               _height.ToString(CultureInfo.InvariantCulture) +
               " pathTracer=" + (PathTracerHook != null ? "1" : "0");
    }
}
