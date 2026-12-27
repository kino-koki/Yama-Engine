// IPathTracerRenderHook.cs — PathTracer 主循环挂点的可测试契约
//
// 背景：AdvancedLightingBridge.PathTracerHook 此前是具体的 `PathTracer?`，
// 而 PathTracer 必须持 RHIDevice 构造，导致「挂点是否会被主循环调用」这条路径
// 无法在纯 CPU 套件中回归，也没有办法在不碰 GPU 的前提下接进 RenderScene。
// 本文件把挂点解耦成接口，并抽出与 RHI 无关的门控策略：
//   * PathTracer 保持原有 GPU 实现，仅追加接口实现，不改变任何渲染行为；
//   * SceneRendererReal 通过 policy 判断是否在主循环内调用 hook.Render(cmd, ...)；
//   * 测试可用 FakePathTracerHook 完整覆盖启用/禁用分支，不创建 RHIDevice。
//
// 口径：接口与 policy 只是**接线契约**，不声称 GPU 出图已被验证。
// 默认 PathTracerHook 为 null，主循环对应分支是显式 no-op；真机出图与帧时间
// 基线仍由 docs/GPU_VALIDATION.md 负责（L4）。

using System.Numerics;
using YamaEngine.RHI;

namespace YamaEngine.Rendering;

/// <summary>
/// 可由 RenderScene 主循环逐帧调用的 PathTracer 挂点契约。
/// 参数与主循环的真实数据一一对应（命令列表 / 相机矩阵 / 视口尺寸 / dt），
/// 实现方不得要求额外的合成输入。
/// </summary>
public interface IPathTracerRenderHook
{
    void Render(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj,
        Vector3 cameraPos, int width, int height, float deltaTime);
}

/// <summary>
/// 主循环挂点门控策略：不持有 RHICommandList / RHIDevice，可在纯 CPU 测试中回归。
/// 未启用高级光照、未登记 hook 或视口尺寸非法时一律不调用。
/// </summary>
public static class PathTracerHookPolicy
{
    public static bool ShouldRender(AdvancedLightingBridge? bridge,
        IPathTracerRenderHook? hook, int width, int height)
        => bridge is not null && bridge.Enabled && hook is not null && width > 0 && height > 0;
}
