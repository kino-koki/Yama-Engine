// WorldDefaultPassBindingsTests.cs — 默认 Pass 执行器真实状态接线深度回归
// 覆盖: 绑定声明表自洽与精确规模 / 9 个声明逐项 / 根签名布局与管线 Initialize 一致 /
//       资源视图查询与缺失 / 单图形 Pass 精确命令序列与统计 / 图形清除与 OM 绑定 /
//       compute Dispatch 组数与统计 / PostProcess 5 个真实 PSO 且不伪造 DrawCall /
//       9 个执行器独立 / 空视图与无效句柄绝不伪造 / 管线 Execute 整帧 9 Pass 接线 /
//       多帧幂等 / SetPassExecutor 覆盖 / 诊断文本与未初始化守卫。
// 全部纯 CPU 确定性, 使用 RHI 替身设备与命令列表, 不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Rendering;
using YamaEngine.RHI;
// RHI 与 Rendering 各有一个 RenderPassStats，本回归统一用管线口径。
using RenderPassStats = YamaEngine.Rendering.RenderPassStats;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// 纯 CPU 命令列表替身：按调用顺序记录状态转换、清除、OM 绑定、根签名、
/// PSO、描述符表与 Dispatch。其余 RHI 抽象成员为空实现，不产生 GPU 行为。
/// </summary>
public sealed class PassBindingRecordingCommandList : RHICommandList
{
    public readonly List<string> Events = new();
    public override string Name { get; set; } = "PassBindingRecordingCommandList";

    public override void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore,
        RHIResourceState stateAfter, uint subresource = 0xFFFFFFFF)
        => Events.Add("Transition:" + ((int)stateAfter).ToString());
    public override void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor)
        => Events.Add("ClearRTV:" + rtvHandle.Native.ToString());
    public override void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth,
        bool clearStencil, float depth, byte stencil)
        => Events.Add("ClearDSV:" + dsvHandle.Native.ToString() + ":" +
                      (clearDepth ? "D" : "-") + (clearStencil ? "S" : "-"));
    public override void OMSetRenderTargets(RHIDescriptorHandle[] rtvHandles,
        RHIDescriptorHandle? dsvHandle)
        => Events.Add("OM:" + rtvHandles.Length.ToString() + ":" +
                      (dsvHandle.HasValue && dsvHandle.Value.IsValid
                        ? dsvHandle.Value.Native.ToString() : "0"));
    public override void SetGraphicsRootSignature(RHIRootSignature rootSig)
        => Events.Add("RootSigG:" + rootSig.Name);
    public override void SetComputeRootSignature(RHIRootSignature rootSig)
        => Events.Add("RootSigC:" + rootSig.Name);
    public override void SetPipelineState(RHIPipelineState pso)
        => Events.Add("PSO:" + pso.Name);
    public override void SetGraphicsRootDescriptorTable(uint rootParameterIndex,
        RHIDescriptorHandle handle)
        => Events.Add("TableG:" + rootParameterIndex.ToString() + ":" + handle.Native.ToString());
    public override void SetComputeRootDescriptorTable(uint rootParameterIndex,
        RHIDescriptorHandle handle)
        => Events.Add("TableC:" + rootParameterIndex.ToString() + ":" + handle.Native.ToString());
    public override void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)
        => Events.Add("Dispatch:" + groupCountX.ToString() + "," +
                      groupCountY.ToString() + "," + groupCountZ.ToString());
    public override void DrawInstanced(uint vertexCountPerInstance, uint instanceCount,
        uint startVertex, uint startInstance) => Events.Add("Draw");
    public override void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount,
        uint startIndex, int baseVertex, uint startInstance) => Events.Add("DrawIndexed");

    public int Count(string prefix)
    {
        int n = 0;
        foreach (var e in Events) if (e.StartsWith(prefix, StringComparison.Ordinal)) n++;
        return n;
    }

    public override void Reset(RHIPipelineState? initialState = null) { }
    public override void Close() { }
    public override void UAVBarrier(RHIResource? resource) { }
    public override void CopyBufferRegion(RHIBuffer dst, ulong dstOffset, RHIBuffer src,
        ulong srcOffset, ulong numBytes) { }
    public override void CopyResource(RHIResource dst, RHIResource src) { }
    public override void CopyTextureRegion(RHITexture dst, uint dstSubresource, uint dstX,
        uint dstY, uint dstZ, RHIBuffer src, ulong srcOffset, uint srcRowPitch,
        uint srcSlicePitch, uint srcWidth, uint srcHeight) { }
    public override void RSSetViewport(float x, float y, float width, float height,
        float minDepth, float maxDepth) { }
    public override void RSSetViewports(RHIViewport[] viewports) { }
    public override void RSSetScissorRect(int left, int top, int right, int bottom) { }
    public override void RSSetScissorRects(RHIRect[] rects) { }
    public override void SetGraphicsRootConstantBufferView(uint rootParameterIndex,
        RHIBuffer buffer) { }
    public override void SetComputeRootConstantBufferView(uint rootParameterIndex,
        RHIBuffer buffer) { }
    public override void SetGraphicsRootShaderResourceView(uint rootParameterIndex,
        RHIBuffer buffer) { }
    public override void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex,
        RHIBuffer buffer) { }
    public override void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex,
        uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct { }
    public override void SetComputeRoot32BitConstants<T>(uint rootParameterIndex,
        uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct { }
    public override void IASetPrimitiveTopology(RHIPrimitiveTopology topology) { }
    public override void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset,
        uint stride, uint sizeInBytes) { }
    public override void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes,
        RHIFormat format) { }
    public override void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset) { }
    public override void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ) { }
    public override void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset) { }
    public override void OMSetStencilRef(uint refValue) { }
    public override void OMSetBlendFactor(in Vector4 blendFactor) { }
    public override void Dispose() { }
}

public static class WorldDefaultPassBindingsTests
{
    // ── 构造与管线 Initialize 等价的 7 个资源字典（纯 CPU 替身）──
    private static WorldPassResourceView BuildView(out LayoutRecordingDevice dev,
        bool invalidSrvUav = false)
    {
        dev = new LayoutRecordingDevice();
        var psos = new Dictionary<string, RHIPipelineState>(StringComparer.Ordinal);
        foreach (var s in WorldPipelineResourceLayout.Psos)
            psos[s.Name] = s.IsCompute
                ? dev.CreateComputePipelineState(new RHIComputePipelineDesc { Name = s.Name }, s.Name)
                : dev.CreateGraphicsPipelineState(new RHIGraphicsPipelineDesc { Name = s.Name }, s.Name);
        var roots = new Dictionary<string, RHIRootSignature>(StringComparer.Ordinal)
        {
            [WorldPassBindingTable.RootSignatureName] = dev.CreateRootSignature(
                WorldPassBindingTable.BuildRootSignatureDesc(), WorldPassBindingTable.RootSignatureName)
        };
        var tex = new Dictionary<string, RHITexture>(StringComparer.Ordinal);
        var rtv = new Dictionary<string, RHIDescriptorHandle>(StringComparer.Ordinal);
        var dsv = new Dictionary<string, RHIDescriptorHandle>(StringComparer.Ordinal);
        var srv = new Dictionary<string, RHIDescriptorHandle>(StringComparer.Ordinal);
        var uav = new Dictionary<string, RHIDescriptorHandle>(StringComparer.Ordinal);
        ulong next = 1;
        RHIDescriptorHandle Next(RHIDescriptorType t) => new(next++, t);
        foreach (var t in WorldPipelineResourceLayout.Textures)
        {
            tex[t.Name] = dev.CreateTexture(t.ToDesc(800, 600), t.Name);
            srv[t.Name] = invalidSrvUav ? default : Next(RHIDescriptorType.ShaderResource);
            if (t.Usage == WorldPipelineTextureUsage.DepthStencil)
                dsv[t.Name] = Next(RHIDescriptorType.AccelerationStructure);
            else
            {
                rtv[t.Name] = Next(RHIDescriptorType.ConstantBufferView);
                if (t.AllowUav)
                    uav[t.Name] = invalidSrvUav ? default : Next(RHIDescriptorType.UnorderedAccess);
            }
        }
        return new WorldPassResourceView(psos, roots, tex, rtv, dsv, srv, uav);
    }

    private static WorldRenderContext Ctx(int w = 800, int h = 600) => new()
    {
        RenderWidth = w, RenderHeight = h, ScreenWidth = w, ScreenHeight = h,
        ResolutionScale = 1f
    };

    private static RenderPassStats Run(WorldDefaultPassExecutor exec, RenderPass pass,
        PassBindingRecordingCommandList cmd, RenderPassConfig? cfg = null,
        WorldRenderContext? ctx = null)
    {
        var stats = new RenderPassStats { PassName = pass.ToString() };
        exec.Create(pass)(cmd, ctx ?? Ctx(), cfg ?? RenderPassConfig.CreateDefault(pass), ref stats);
        return stats;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 声明表 / 根签名 / 资源视图
    // ══════════════════════════════════════════════════════════════

    /// <summary>声明表自洽与精确规模。</summary>
    public static void TestBindingTableValidateAndCount()
    {
        AssertTrue(WorldPassBindingTable.Validate(out string err), "声明表应自洽: " + err);
        AssertEqual("", err, "自洽时错误信息应为空。");
        var c = WorldPassBindingTable.Count();
        AssertEqual(9, c.Passes, "应声明 9 个默认 Pass。");
        AssertEqual(7, c.Graphics, "应有 7 个图形 Pass。");
        AssertEqual(2, c.Compute, "应有 2 个 compute Pass。");
        AssertEqual(13, c.PsoBindings, "合计 13 次 PSO 绑定。");
        AssertEqual(8, c.RtvBindings, "合计 8 个 RTV。");
        AssertEqual(14, c.SrvBindings, "合计 14 个 SRV。");
        AssertEqual(2, c.UavBindings, "合计 2 个 UAV。");
        AssertEqual(5, c.DsvBindings, "合计 5 个 DSV。");
        AssertEqual(7, WorldPassBindingTable.RootParameterCount, "根签名应有 7 个参数。");
        AssertEqual(6u, (uint)WorldPassBindingTable.UavTableBaseIndex, "UAV 表索引应为 6。");
        AssertEqual(5, WorldPassBindingTable.MaxSrvCount, "SRV 表上限应为 5。");

        var seen = new HashSet<RenderPass>();
        foreach (var p in WorldPassBindingTable.Passes)
        {
            AssertTrue(seen.Add(p.Pass), "Pass 不应重复。");
            AssertTrue(WorldPassBindingTable.Find(p.Pass) == p, "按 Pass 应查回同一声明。");
            AssertTrue(p.Describe().Contains(p.Name), "Describe 应含名称。");
            AssertEqual((100u, 75u, 1u), p.ResolveGroups(800, 600), p.Name + " 组数应为 100x75。");
            AssertEqual((1u, 1u, 1u), p.ResolveGroups(0, 0), p.Name + " 非法尺寸应保底 1x1。");
        }
        AssertTrue(WorldPassBindingTable.Find(RenderPass.PresentPass) == null,
            "声明表之外的 Pass 应返回 null。");
    }

    /// <summary>9 个声明逐项精确，且每个引用都指向真实资源/PSO。</summary>
    public static void TestBindingTableDeclarationsExact()
    {
        var gb = WorldPassBindingTable.Find(RenderPass.GeometryBuffer)!;
        AssertEqual("GeometryBuffer", gb.Name, "GBuffer 名称应一致。");
        AssertEqual(WorldPassExecutionKind.Graphics, gb.Kind, "GBuffer 应为图形 Pass。");
        AssertEqual(1, gb.PsoNames.Length, "GBuffer 应有 1 个 PSO。");
        AssertEqual("GeometryBuffer", gb.PsoNames[0], "GBuffer PSO 应指向同名 PSO。");
        AssertEqual(4, gb.RtvNames.Length, "GBuffer 应绑定 4 个 MRT。");
        AssertEqual("DepthBuffer", gb.DsvName!, "GBuffer DSV 应为 DepthBuffer。");

        var ssao = WorldPassBindingTable.Find(RenderPass.SSAO)!;
        AssertEqual(WorldPassExecutionKind.Compute, ssao.Kind, "SSAO 应为 compute。");
        AssertEqual(2, ssao.SrvNames.Length, "SSAO 应有 Depth + Normal 两个输入。");
        AssertEqual("SSAO_Output", ssao.UavName!, "SSAO 输出应为 SSAO_Output。");
        AssertEqual(0, ssao.RtvNames.Length, "compute Pass 不应有 RTV。");
        AssertTrue(ssao.DsvName == null, "compute Pass 不应有 DSV。");

        var lr = WorldPassBindingTable.Find(RenderPass.LightResolve)!;
        AssertEqual(5, lr.SrvNames.Length, "延迟光照应有 5 个输入，正好用满 SRV 表。");
        AssertEqual("Lighting_Output", lr.UavName!, "延迟光照输出应为 Lighting_Output。");

        var pp = WorldPassBindingTable.Find(RenderPass.PostProcess)!;
        AssertEqual(5, pp.PsoNames.Length, "后处理应有 5 个真实 PSO，而非硬编码注释。");
        foreach (var name in pp.PsoNames)
            AssertTrue(WorldPipelineResourceLayout.FindPso(name) != null,
                name + " 应是真实存在的 PSO。");
        AssertEqual(4, pp.SrvNames.Length, "后处理应有 4 个输入纹理。");

        foreach (var p in WorldPassBindingTable.Passes)
        {
            foreach (var pso in p.PsoNames)
                AssertEqual(p.IsCompute,
                    WorldPipelineResourceLayout.FindPso(pso)!.IsCompute,
                    p.Name + " 的 " + pso + " 口径应一致。");
            foreach (var n in p.RtvNames)
                AssertEqual(WorldPipelineTextureUsage.Color,
                    WorldPipelineResourceLayout.FindTexture(n)!.Usage,
                    p.Name + " 的 RTV " + n + " 应为颜色纹理。");
            if (p.DsvName != null)
                AssertEqual(WorldPipelineTextureUsage.DepthStencil,
                    WorldPipelineResourceLayout.FindTexture(p.DsvName)!.Usage,
                    p.Name + " 的 DSV 应为深度纹理。");
            if (p.UavName != null)
                AssertTrue(WorldPipelineResourceLayout.FindTexture(p.UavName)!.AllowUav,
                    p.Name + " 的 UAV 纹理应允许 UAV。");
        }
    }

    /// <summary>根签名 7 参数布局与管线 Initialize 的真实创建一致。</summary>
    public static void TestRootSignatureLayoutAndPipelineWiring()
    {
        var d = WorldPassBindingTable.BuildRootSignatureDesc();
        AssertEqual(7, d.Parameters.Length, "应有 7 个根参数。");
        AssertEqual(RHIRootParameterType.Constants, d.Parameters[0].ParameterType,
            "参数 0 应为根常量。");
        AssertEqual(1, d.Parameters[0].Constants!.Value.Num32BitValues, "根常量应为 1 个 32-bit 值。");
        for (int i = 0; i < 5; i++)
        {
            var p = d.Parameters[1 + i];
            AssertEqual(RHIRootParameterType.DescriptorTable, p.ParameterType, "SRV 应为描述符表。");
            AssertEqual(RHIDescriptorRangeType.SRV, p.DescriptorTable!.Value.Ranges[0].RangeType,
                "range 类型应为 SRV。");
            AssertEqual((uint)i, p.DescriptorTable.Value.Ranges[0].BaseShaderRegister,
                "SRV 寄存器应为 t" + i + "。");
        }
        AssertEqual(RHIDescriptorRangeType.UAV, d.Parameters[6].DescriptorTable!.Value.Ranges[0].RangeType,
            "参数 6 应为 UAV 表。");
        AssertEqual(2, d.StaticSamplers.Length, "应保留 2 个静态采样器。");
        AssertTrue(d.AllowInputAssembler, "图形根签名应允许输入装配。");

        var dev = new LayoutRecordingDevice();
        var pipeline = new WorldRenderPipeline(dev);
        pipeline.Initialize(dev, null, 800, 600);
        AssertEqual(1, dev.RootSignatures.Count, "管线应真实创建 1 个根签名。");
        AssertEqual(7, dev.RootSignatures[0].Parameters.Length, "管线根签名应与声明表同为 7 参数。");
        AssertEqual(2, dev.RootSignatures[0].StaticSamplers.Length, "静态采样器应一致。");
        AssertTrue(dev.RootSignatures[0].AllowInputAssembler, "IA 标志应一致。");
    }

    /// <summary>资源视图查询与缺失，且与管线字典同实例。</summary>
    public static void TestResourceViewLookupsAndMissing()
    {
        var view = BuildView(out _);
        AssertEqual(9, view.PsoCount, "应有 9 个 PSO。");
        AssertEqual(1, view.RootSignatureCount, "应有 1 个根签名。");
        AssertEqual(14, view.TextureCount, "应有 14 个纹理。");
        AssertEqual(12, view.RtvCount, "应有 12 个 RTV。");
        AssertEqual(2, view.DsvCount, "应有 2 个 DSV。");
        AssertEqual(14, view.SrvCount, "应有 14 个 SRV。");
        AssertEqual(12, view.UavCount, "应有 12 个 UAV。");
        AssertTrue(view.TryGetPso("GeometryBuffer", out var pso) && pso.Name == "GeometryBuffer",
            "应能按名取回 PSO。");
        AssertTrue(view.TryGetRootSignature(WorldPassBindingTable.RootSignatureName, out _),
            "应能按名取回根签名。");
        AssertTrue(view.TryGetTexture("SceneColor_HDR", out var t) && t.Name == "SceneColor_HDR",
            "应能按名取回纹理。");
        AssertTrue(view.TryGetRtv("SceneColor_HDR", out var h) && h.IsValid, "RTV 应有效。");
        AssertTrue(view.TryGetDsv("DepthBuffer", out var dh) && dh.IsValid, "DSV 应有效。");
        AssertTrue(view.TryGetSrv("Lighting_Output", out var sh) && sh.IsValid, "SRV 应有效。");
        AssertTrue(view.TryGetUav("Lighting_Output", out var uh) && uh.IsValid, "UAV 应有效。");

        var empty = WorldPassResourceView.Empty;
        AssertEqual(0, empty.TextureCount, "空视图不应有纹理。");
        AssertTrue(!empty.TryGetPso("X", out _) && !empty.TryGetRootSignature("X", out _) &&
                   !empty.TryGetTexture("X", out _) && !empty.TryGetRtv("X", out _) &&
                   !empty.TryGetDsv("X", out _) && !empty.TryGetSrv("X", out _) &&
                   !empty.TryGetUav("X", out _), "空视图所有查询应显式返回 false。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 单 Pass 精确接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>GeometryBuffer 的精确命令序列（5 状态转换 → 4 清除 → DSV 清除 → OM → 根签名 → PSO）。</summary>
    public static void TestGraphicsPassCommandSequence()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.GeometryBuffer, cmd);

        AssertEqual(13, cmd.Events.Count, "GBuffer 应提交 13 条命令事件。");
        for (int i = 0; i < 4; i++)
            AssertEqual("Transition:4", cmd.Events[i], "前 4 条应为 RTV 纹理转 RenderTarget。");
        AssertEqual("Transition:16", cmd.Events[4], "第 5 条应为深度纹理转 DepthWrite。");
        for (int i = 5; i < 9; i++)
            AssertTrue(cmd.Events[i].StartsWith("ClearRTV:", StringComparison.Ordinal),
                "应清除 4 个 MRT。");
        AssertTrue(cmd.Events[9].StartsWith("ClearDSV:", StringComparison.Ordinal) &&
                   cmd.Events[9].EndsWith(":DS", StringComparison.Ordinal), "应清除深度与模板。");
        AssertTrue(cmd.Events[10].StartsWith("OM:4:", StringComparison.Ordinal),
            "OM 应绑定 4 个 RTV 与 DSV。");
        AssertEqual("RootSigG:WorldPipelineRoot", cmd.Events[11], "应绑定图形根签名。");
        AssertEqual("PSO:GeometryBuffer", cmd.Events[12], "应绑定真实 GBuffer PSO。");
        AssertEqual(0, cmd.Count("Draw"), "不得伪造绘制调用。");
        AssertEqual(0, stats.DrawCallCount, "不得伪造 DrawCall 统计。");
        AssertEqual(0L, stats.TriangleCount, "不得伪造三角形统计。");
        AssertEqual(0f, stats.GPUTimeMs, "不得伪造 GPU 时间。");
        AssertEqual(2, stats.StateChangeCount, "根签名 + PSO 应为 2 次状态切换。");
        AssertEqual(0, stats.TextureBindCount, "GBuffer 不绑任何着色器资源。");

        var d = exec.Diagnostics;
        AssertEqual(1, d.Executions, "应登记 1 次执行。");
        AssertEqual(1, d.GetExecutionCount(RenderPass.GeometryBuffer), "逐 Pass 计数应一致。");
        AssertEqual(5, d.Transitions, "应登记 5 次状态转换。");
        AssertEqual(4, d.ClearRtv, "应登记 4 次 RTV 清除。");
        AssertEqual(1, d.ClearDsv, "应登记 1 次 DSV 清除。");
        AssertEqual(1, d.OmBindings, "应登记 1 次 OM 绑定。");
        AssertEqual(1, d.RootSignatureBindings, "应登记 1 次根签名绑定。");
        AssertEqual(1, d.PsoBindings, "应登记 1 次 PSO 绑定。");
        AssertEqual(0, d.Dispatches, "图形 Pass 不应 Dispatch。");
    }

    /// <summary>清除标志、OM 空 RTV 与状态切换统计的精确口径。</summary>
    public static void TestGraphicsClearsAndStats()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var cfg = RenderPassConfig.CreateDefault(RenderPass.ZPrepass);
        var stats = Run(exec, RenderPass.ZPrepass, cmd, cfg);
        AssertEqual(1, cmd.Count("Transition:16"), "ZPrepass 应只转换深度纹理。");
        AssertEqual(0, cmd.Count("ClearRTV:"), "纯深度 Pass 不应清颜色。");
        AssertEqual(1, cmd.Count("ClearDSV:"), "应清除深度。");
        AssertEqual(1, cmd.Count("OM:0:"), "OM 应绑定 0 个 RTV + DSV。");
        AssertEqual(2, stats.StateChangeCount, "应为根签名 + PSO 两次切换。");

        // 关闭清除标志后不应产生任何清除命令。
        cmd = new PassBindingRecordingCommandList();
        cfg.ClearFlags = RenderPassClearFlags.None;
        Run(exec, RenderPass.ZPrepass, cmd, cfg);
        AssertEqual(0, cmd.Count("Clear"), "ClearFlags.None 不应产生清除命令。");
        AssertEqual(1, cmd.Count("OM:0:"), "OM 绑定仍应发生。");

        var d = exec.Diagnostics;
        AssertEqual(2, d.Executions, "应登记 2 次执行。");
        AssertEqual(2, d.GraphicsPasses, "两次都应为图形 Pass。");
        AssertEqual(1, d.ClearDsv, "只有第一次应清除 DSV。");
        AssertEqual(2, d.OmBindings, "两次都应 OM 绑定。");
    }

    /// <summary>compute Pass 的真实 Dispatch、组数、描述符表索引与统计。</summary>
    public static void TestComputePassDispatchAndStats()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.SSAO, cmd);

        AssertEqual(9, cmd.Events.Count, "SSAO 应提交 9 条命令事件。");
        AssertEqual("Transition:64", cmd.Events[0], "第 1 条应为 SRV 纹理转 NonPixelShaderResource。");
        AssertEqual("Transition:64", cmd.Events[1], "第 2 条应为另一个 SRV 转换。");
        AssertEqual("Transition:8", cmd.Events[2], "第 3 条应为 UAV 纹理转 UnorderedAccess。");
        AssertEqual("RootSigC:WorldPipelineRoot", cmd.Events[3], "应绑定 compute 根签名。");
        AssertEqual("PSO:SSAO", cmd.Events[4], "应绑定真实 SSAO compute PSO。");
        AssertTrue(cmd.Events[5].StartsWith("TableC:1:", StringComparison.Ordinal),
            "第 1 个 SRV 表索引应为 1。");
        AssertTrue(cmd.Events[6].StartsWith("TableC:2:", StringComparison.Ordinal),
            "第 2 个 SRV 表索引应为 2。");
        AssertTrue(cmd.Events[7].StartsWith("TableC:6:", StringComparison.Ordinal),
            "UAV 表索引应为 6。");
        AssertEqual("Dispatch:100,75,1", cmd.Events[8], "800x600 应为 100x75 组。");
        AssertEqual(0, cmd.Count("OM:"), "compute Pass 不应做 OM 绑定。");
        AssertEqual(0, cmd.Count("Clear"), "compute Pass 不应清屏。");

        AssertEqual(1, stats.DispatchCount, "应登记 1 次 Dispatch。");
        AssertEqual(7500L, stats.TotalThreadGroups, "100*75 应为 7500 线程组。");
        AssertEqual(5, stats.StateChangeCount, "根签名 + PSO + 3 表 = 5 次切换。");
        AssertEqual(3, stats.TextureBindCount, "2 SRV + 1 UAV = 3 个纹理绑定。");
        AssertEqual(0, stats.DrawCallCount, "compute Pass 不应伪造 DrawCall。");

        var d = exec.Diagnostics;
        AssertEqual(1, d.ComputePasses, "应登记 1 个 compute Pass。");
        AssertEqual(1, d.Dispatches, "应登记 1 次 Dispatch。");
        AssertEqual(7500L, d.ThreadGroups, "诊断线程组应一致。");
        AssertEqual(2, d.SrvTableBindings, "应登记 2 个 SRV 表。");
        AssertEqual(1, d.UavTableBindings, "应登记 1 个 UAV 表。");
    }

    /// <summary>LightResolve 用满 5 个 SRV 表，组数随 ctx 分辨率变化。</summary>
    public static void TestComputePassMaxSrvAndGroupScaling()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.LightResolve, cmd, null, Ctx(1600, 1200));

        AssertEqual(6, cmd.Count("TableC:"), "5 SRV + 1 UAV 应有 6 个 compute 描述符表绑定。");
        AssertEqual("Dispatch:200,150,1", cmd.Events[cmd.Events.Count - 1],
            "1600x1200 应为 200x150 组。");
        AssertEqual(30000L, stats.TotalThreadGroups, "200*150 应为 30000 线程组。");
        AssertEqual(8, stats.StateChangeCount, "根签名 + PSO + 6 表 = 8 次切换。");
        AssertEqual(6, stats.TextureBindCount, "5 SRV + 1 UAV = 6 个纹理绑定。");
        AssertTrue(cmd.Events[8].StartsWith("TableC:1:", StringComparison.Ordinal) &&
                   cmd.Events[12].StartsWith("TableC:5:", StringComparison.Ordinal) &&
                   cmd.Events[13].StartsWith("TableC:6:", StringComparison.Ordinal),
            "表索引应覆盖 1..5 与 6。");
    }

    /// <summary>PostProcess 真实绑定 5 个 PSO，消除硬编码的假 DrawCallCount。</summary>
    public static void TestPostProcessFivePsosNoFakeDraw()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.PostProcess, cmd);

        string[] expected = { "ToneMapping", "FXAA", "TAAResolve", "Bloom", "MotionBlur" };
        int idx = 0;
        foreach (var e in cmd.Events)
        {
            if (!e.StartsWith("PSO:", StringComparison.Ordinal)) continue;
            AssertEqual("PSO:" + expected[idx], e, "第 " + idx + " 个 PSO 应来自声明表。");
            idx++;
        }
        AssertEqual(5, idx, "应真实绑定 5 个后处理 PSO。");
        AssertEqual(4, cmd.Count("TableG:"), "应绑定 4 个 SRV 描述符表。");
        AssertEqual(0, cmd.Count("Draw"), "不得伪造绘制。");
        AssertEqual(0, stats.DrawCallCount, "不得再硬编码 DrawCallCount = 5。");
        AssertEqual(10, stats.StateChangeCount, "根签名 + 5 PSO + 4 表 = 10 次切换。");
        AssertEqual(4, stats.TextureBindCount, "应登记 4 个纹理绑定。");
        AssertEqual(1, exec.Diagnostics.GetExecutionCount(RenderPass.PostProcess),
            "应登记 1 次后处理执行。");
    }

    /// <summary>9 个执行器独立创建、各自只执行自己的 Pass。</summary>
    public static void TestAllNineExecutorsIndependent()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        foreach (var slot in WorldPassBindingTable.Passes)
            Run(exec, slot.Pass, cmd);
        var d = exec.Diagnostics;
        AssertEqual(9, d.Executions, "应登记 9 次执行。");
        AssertEqual(7, d.GraphicsPasses, "应登记 7 个图形 Pass。");
        AssertEqual(2, d.ComputePasses, "应登记 2 个 compute Pass。");
        foreach (var slot in WorldPassBindingTable.Passes)
            AssertEqual(1, d.GetExecutionCount(slot.Pass), slot.Name + " 应各执行 1 次。");
        AssertEqual(13, d.PsoBindings, "合计 13 次 PSO 绑定。");
        AssertEqual(14, d.SrvTableBindings, "合计 14 个 SRV 表。");
        AssertEqual(2, d.UavTableBindings, "合计 2 个 UAV 表。");
        AssertEqual(2, d.Dispatches, "合计 2 个 Dispatch。");
        AssertEqual(15000L, d.ThreadGroups, "两个 800x600 compute Pass 共 15000 线程组。");
        AssertEqual(38, d.StateChanges, "9 根签名 + 13 PSO + 16 表 = 38 次切换。");
        AssertEqual(16, d.TextureBinds, "14 SRV + 2 UAV = 16 个纹理绑定。");
        AssertEqual(7, d.ClearRtv, "应清除 7 个 RTV。");
        AssertEqual(3, d.ClearDsv, "应清除 3 个 DSV。");
        AssertEqual(7, d.OmBindings, "应做 7 次 OM 绑定。");
        AssertEqual(0, d.UnknownPasses, "不应有未知 Pass。");
        AssertTrue(d.Describe().Contains("exec=9") && d.Describe().Contains("pso=13"),
            "诊断文本应含执行数与 PSO 数。");
    }

    /// <summary>声明表之外的 Pass 显式拒绝，不产生命令。</summary>
    public static void TestUnknownPassRejected()
    {
        var view = BuildView(out _);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        Run(exec, RenderPass.PresentPass, cmd);
        AssertEqual(0, cmd.Events.Count, "未知 Pass 不应产生命令。");
        AssertEqual(0, exec.Diagnostics.Executions, "未知 Pass 不应登记执行。");
        AssertEqual(1, exec.Diagnostics.UnknownPasses, "应登记 1 次未知 Pass。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 守卫：不伪造资源 / 句柄
    // ══════════════════════════════════════════════════════════════

    /// <summary>空资源视图下如实登记全部缺失，不提交任何绑定命令。</summary>
    public static void TestEmptyViewNeverFakesResources()
    {
        var exec = new WorldDefaultPassExecutor(WorldPassResourceView.Empty);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.LightResolve, cmd);

        AssertEqual(0, cmd.Count("RootSig"), "无根签名不应伪造绑定。");
        AssertEqual(0, cmd.Count("PSO:"), "无 PSO 不应伪造绑定。");
        AssertEqual(0, cmd.Count("Table"), "无描述符不应伪造表绑定。");
        AssertEqual(1, cmd.Count("Dispatch:"), "compute 编排仍提交真实 Dispatch 命令。");
        AssertEqual(0, stats.StateChangeCount, "状态切换应为 0。");
        AssertEqual(0, stats.TextureBindCount, "纹理绑定应为 0。");
        var d = exec.Diagnostics;
        AssertEqual(1, d.MissingRootSignature, "应登记根签名缺失。");
        AssertEqual(1, d.MissingPso, "应登记 PSO 缺失。");
        AssertEqual(6, d.MissingTexture, "5 SRV + 1 UAV 纹理缺失应登记。");
        AssertEqual(6, d.MissingHandle, "5 SRV + 1 UAV 句柄缺失应登记。");
        AssertEqual(0, d.SrvTableBindings, "不应登记任何成功表绑定。");
    }

    /// <summary>SRV/UAV 句柄无效时跳过表绑定，但其余状态接线继续。</summary>
    public static void TestInvalidHandlesNeverFaked()
    {
        var view = BuildView(out _, invalidSrvUav: true);
        var exec = new WorldDefaultPassExecutor(view);
        var cmd = new PassBindingRecordingCommandList();
        var stats = Run(exec, RenderPass.SSAO, cmd);

        AssertEqual(0, cmd.Count("Table"), "无效句柄不应产生表绑定。");
        AssertEqual(1, cmd.Count("RootSigC:"), "根签名仍应绑定。");
        AssertEqual(1, cmd.Count("PSO:"), "PSO 仍应绑定。");
        AssertEqual(1, cmd.Count("Dispatch:"), "Dispatch 仍应提交。");
        AssertEqual(0, stats.TextureBindCount, "不应登记纹理绑定。");
        AssertEqual(2, stats.StateChangeCount, "根签名 + PSO = 2 次切换。");
        var d = exec.Diagnostics;
        AssertEqual(3, d.InvalidHandle, "2 SRV + 1 UAV 应全部登记 invalid。");
        AssertEqual(0, d.SrvTableBindings, "不应登记 SRV 表绑定。");
        AssertEqual(0, d.MissingHandle, "句柄存在但无效，不应算作缺失。");
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 主系统集成
    // ══════════════════════════════════════════════════════════════

    /// <summary>管线 Execute 整帧真实接线 9 Pass，统计与诊断精确。</summary>
    public static void TestPipelineExecuteWiresAllPasses()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        var cmd = new PassBindingRecordingCommandList();
        p.Initialize(dev, null, 800, 600);
        AssertTrue(p.PassBindingDiagnostics != null, "Initialize 后应有接线诊断。");
        AssertTrue(p.GetDiagnosticsString().Contains("Pass Bindings: passBindings"),
            "诊断字符串应含接线行。");

        p.Execute(cmd, Ctx());
        var d = p.PassBindingDiagnostics!;
        AssertEqual(9, d.Executions, "整帧应执行 9 个接线 Pass。");
        AssertEqual(2, d.Dispatches, "应有 2 个 compute Dispatch。");
        AssertEqual(15000L, d.ThreadGroups, "应登记 15000 线程组。");
        AssertEqual(13, d.PsoBindings, "应绑定 13 次 PSO。");
        AssertEqual(16, d.SrvTableBindings + d.UavTableBindings, "应绑定 16 个描述符表。");
        AssertEqual(7, d.OmBindings, "应做 7 次 OM 绑定。");
        AssertEqual(38, d.StateChanges, "统计状态切换应为 38。");
        AssertEqual(16, d.TextureBinds, "统计纹理绑定应为 16。");
        AssertEqual(0, d.MissingPso + d.MissingRootSignature + d.MissingTexture +
                       d.MissingHandle + d.InvalidHandle, "不应有任何缺失或无效资源。");

        // 命令列表真实收到绑定与 Dispatch。
        AssertEqual(9, cmd.Count("RootSig"), "应有 9 次根签名绑定。");
        AssertEqual(13, cmd.Count("PSO:"), "应有 13 次 PSO 绑定。");
        AssertEqual(16, cmd.Count("Table"), "应有 16 次描述符表绑定。");
        AssertEqual(2, cmd.Count("Dispatch:"), "应有 2 次 Dispatch。");
        AssertEqual(0, cmd.Count("Draw"), "不得伪造绘制。");
        AssertTrue(cmd.Count("Transition:") > 0, "应保留真实资源状态转换。");

        // GetPassStats 拿到真实接线统计（而非全 0）。
        var gb = p.GetPassStats(RenderPass.GeometryBuffer);
        AssertEqual(2, gb.StateChangeCount, "GBuffer 应有 2 次状态切换。");
        var ssao = p.GetPassStats(RenderPass.SSAO);
        AssertEqual(1, ssao.DispatchCount, "SSAO 应有 1 次 Dispatch。");
        AssertEqual(7500L, ssao.TotalThreadGroups, "SSAO 应有 7500 线程组。");
        var pp = p.GetPassStats(RenderPass.PostProcess);
        AssertEqual(10, pp.StateChangeCount, "PostProcess 应有 10 次状态切换。");
        AssertEqual(0, pp.DrawCallCount, "PostProcess 不应再有假 DrawCall 数。");
        AssertTrue(p.GpuTimerDiagnostics != null, "GPU Timer 编排仍应工作。");
    }

    /// <summary>多帧 Execute 幂等：诊断累加但资源不重复创建，统计稳定。</summary>
    public static void TestPipelineExecuteMultipleFrames()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        var cmd = new PassBindingRecordingCommandList();
        p.Initialize(dev, null, 800, 600);
        int texAfterInit = dev.CreatedTextures.Count;
        int descAfterInit = dev.Descriptors.Count;
        p.Execute(cmd, Ctx());
        p.Execute(cmd, Ctx());
        p.Execute(cmd, Ctx());
        var d = p.PassBindingDiagnostics!;
        AssertEqual(27, d.Executions, "3 帧应执行 27 个接线 Pass。");
        AssertEqual(6, d.Dispatches, "3 帧应有 6 个 Dispatch。");
        AssertEqual(45000L, d.ThreadGroups, "3 帧共 45000 线程组。");
        AssertEqual(39, d.PsoBindings, "3 帧共 39 次 PSO 绑定。");
        AssertEqual(texAfterInit, dev.CreatedTextures.Count, "不应重复创建纹理。");
        AssertEqual(descAfterInit, dev.Descriptors.Count, "不应重复创建描述符。");
        AssertEqual(27, cmd.Count("RootSig"), "命令列表应有 27 次根签名绑定。");
        AssertEqual(1, p.GetPassStats(RenderPass.SSAO).DispatchCount,
            "每帧 SSAO 统计应为 1 次 Dispatch（不累计）。");
    }

    /// <summary>SetPassExecutor 覆盖默认接线后，诊断不再记该 Pass。</summary>
    public static void TestCustomExecutorOverride()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        var cmd = new PassBindingRecordingCommandList();
        p.Initialize(dev, null, 800, 600);
        int customCalls = 0;
        p.SetPassExecutor(RenderPass.SSAO, (RHICommandList c, WorldRenderContext ctx,
            RenderPassConfig cfg, ref RenderPassStats stats) =>
        {
            customCalls++;
            stats.DrawCallCount = 42; // 由真实绘制方填写
        });
        p.Execute(cmd, Ctx());
        AssertEqual(1, customCalls, "自定义执行器应被调用。");
        AssertEqual(42, p.GetPassStats(RenderPass.SSAO).DrawCallCount,
            "自定义统计应生效。");
        AssertEqual(0, p.PassBindingDiagnostics!.GetExecutionCount(RenderPass.SSAO),
            "被覆盖的 Pass 不应再登记默认接线。");
        AssertEqual(8, p.PassBindingDiagnostics!.Executions, "其余 8 个 Pass 仍应接线。");
        AssertEqual(1, p.PassBindingDiagnostics!.Dispatches, "只剩 LightResolve 的 Dispatch。");
    }

    /// <summary>未初始化守卫、诊断文本字段与 Dispose 后状态。</summary>
    public static void TestUninitializedAndDisposeGuards()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        AssertTrue(p.PassBindingDiagnostics == null, "未 Initialize 时诊断应为 null。");
        AssertTrue(p.GetDiagnosticsString().Contains("Pass Bindings: uninitialized"),
            "诊断字符串应如实标记 uninitialized。");
        bool notInit = false;
        try { p.Execute(new PassBindingRecordingCommandList(), Ctx()); }
        catch (InvalidOperationException) { notInit = true; }
        AssertTrue(notInit, "未 Initialize 调用 Execute 应抛异常。");

        p.Initialize(dev, null, 800, 600);
        var text = p.PassBindingDiagnostics!.Describe();
        foreach (var key in new[] { "passBindings", "exec=0", "pso=0", "rootsig=0",
                                   "dispatch=0", "missing(pso/root/tex/handle)=0/0/0/0" })
            AssertTrue(text.Contains(key, StringComparison.Ordinal), "诊断应含字段: " + key);
        p.Dispose();
        AssertTrue(p.PassBindingDiagnostics != null, "Dispose 后诊断对象仍可读取。");
        AssertTrue(p.GetDiagnosticsString().Contains("Initialized: False"),
            "Dispose 后诊断字符串仍可用。");
        AssertEqual(9, WorldPassBindingTable.Passes.Length, "声明表不受生命周期影响。");
    }
}
