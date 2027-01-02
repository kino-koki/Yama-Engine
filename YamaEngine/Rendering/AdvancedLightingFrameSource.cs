// AdvancedLightingFrameSource.cs — 高级光照链的逐帧数据源与主循环驱动层
//
// 背景：AdvancedLightingBridge 已把 ReSTIR → SVGF 收敛成可观测的 CPU 接线点，
// 但 SceneRendererReal.RenderScene 主循环内对它的调用为 0 行。本文件补上这个
// 接缝，让主循环在有真实帧数据时逐帧驱动桥接层，同时保持两点诚实：
//   * 引擎不伪造 G-Buffer / 光源快照：数据必须由外部 IAdvancedLightingFrameSource 提供；
//   * 未提供 source 时驱动层是显式 no-op，不会用合成数组冒充一帧渲染结果。
//
// 口径：L3 达成指「主循环内存在真实调用点且驱动层可被纯 CPU 回归」；
// 生产实现为 SceneCpuGBufferFrameSource（同目录）：由主循环 2a 喂入真实场景/相机，
// 软件光栅化出 CPU G-Buffer 后逐帧驱动桥接层，不读 GPU 缓冲、不伪造像素。
// 默认未登记数据源时仍是显式 no-op。CPU 光栅化不等于真机 G-Buffer 回读；
// L4 的 GPU command-list 集成与出图/帧时间仍需 Windows + Vulkan 真机，
// 见 docs/PIPELINE_WIRING.md。

using System;

namespace YamaEngine.Rendering;

/// <summary>
/// 高级光照一帧数据的来源。由真机侧 G-Buffer / 光照列表快照实现，
/// 返回 null 表示本帧无可用数据（驱动层跳过，不伪造）。
/// </summary>
public interface IAdvancedLightingFrameSource
{
    AdvancedLightingFrameInput? GetFrame(int width, int height);
}

/// <summary>
/// 主循环驱动层：把「桥接层 + 可选帧数据源 + 视口尺寸」收敛到一个可测试的调用。
/// 不持有 RHICommandList / RHIDevice，因此可在纯 CPU 的 xUnit 套件中完整回归。
/// </summary>
public sealed class AdvancedLightingFrameDriver
{
    private readonly AdvancedLightingBridge _bridge;
    private IAdvancedLightingFrameSource? _source;

    /// <summary>最近一帧的执行结果；未执行时为 null。</summary>
    public AdvancedLightingResult? LastResult { get; private set; }

    public AdvancedLightingFrameDriver(AdvancedLightingBridge bridge)
    {
        _bridge = bridge ?? throw new ArgumentNullException(nameof(bridge));
    }

    /// <summary>登记/移除帧数据源；传 null 即关闭逐帧驱动。</summary>
    public void SetSource(IAdvancedLightingFrameSource? source) => _source = source;

    /// <summary>由 RenderScene 每帧调用；未启用、无数据源或尺寸非法时返回 null。</summary>
    public AdvancedLightingResult? Drive(int width, int height)
    {
        var source = _source;
        if (!_bridge.Enabled || source == null || width <= 0 || height <= 0)
        {
            LastResult = null;
            return null;
        }
        LastResult = _bridge.Execute(source.GetFrame(width, height));
        return LastResult;
    }
}
