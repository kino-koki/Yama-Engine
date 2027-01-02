// TSRComputePassPipelineTests.cs — TSR compute pass 链接线深度回归
// 覆盖: 声明表自洽与根签名布局 / 根常量结构与 Create / ResolveGroups /
//       绑定缓存 Register/Ensure/Build/invalid 后端 / 编排器 Initialize 真实编译与 PSO /
//       Execute 精确命令序列与组数 / 全部守卫拒绝与诊断计数 / 逐 pass 计数 /
//       TemporalSuperResolutionEnhanced 整帧 Update 的 9 pass 真实接线 /
//       多帧幂等 / 关闭亏格修复 / 后端 SRV/UAV 未实现时如实拒绝 /
//       未初始化与 Dispose 守卫 / 诊断文本 / CPU 参考实现不受影响。
// 全部纯 CPU 确定性, 使用 RHI 替身设备与命令列表, 不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// 纯 CPU 命令列表替身：按调用顺序记录根签名、PSO、根常量、描述符表、
/// Dispatch 与资源屏障。其余 RHI 抽象成员为空实现，不产生 GPU 行为。
/// </summary>
public sealed class TSRRecordingCommandList : RHICommandList
{
    public readonly List<string> Events = new();
    public override string Name { get; set; } = "TSRRecordingCommandList";

    public override void SetComputeRootSignature(RHIRootSignature rootSig)
        => Events.Add("RootSig:" + rootSig.Name);
    public override void SetPipelineState(RHIPipelineState pso)
        => Events.Add("PSO:" + pso.Name);
    public override void SetComputeRoot32BitConstants<T>(uint rootParameterIndex,
        uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct
        => Events.Add("Constants:" + rootParameterIndex.ToString() + ":" +
                      num32BitValues.ToString() + ":" + destOffsetIn32BitValues.ToString());
    public override void SetComputeRootDescriptorTable(uint rootParameterIndex,
        RHIDescriptorHandle handle)
        => Events.Add("Table:" + rootParameterIndex.ToString() + ":" +
                      handle.Native.ToString() + ":" + handle.Type.ToString());
    public override void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)
        => Events.Add("Dispatch:" + groupCountX.ToString() + "," +
                      groupCountY.ToString() + "," + groupCountZ.ToString());
    public override void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore,
        RHIResourceState stateAfter, uint subresource = 0xFFFFFFFF)
        => Events.Add("Barrier");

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
    public override void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor) { }
    public override void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth,
        bool clearStencil, float depth, byte stencil) { }
    public override void OMSetRenderTargets(RHIDescriptorHandle[] rtvHandles,
        RHIDescriptorHandle? dsvHandle) { }
    public override void RSSetViewport(float x, float y, float width, float height,
        float minDepth, float maxDepth) { }
    public override void RSSetViewports(RHIViewport[] viewports) { }
    public override void RSSetScissorRect(int left, int top, int right, int bottom) { }
    public override void RSSetScissorRects(RHIRect[] rects) { }
    public override void SetGraphicsRootSignature(RHIRootSignature rootSig) { }
    public override void SetGraphicsRootDescriptorTable(uint rootParameterIndex,
        RHIDescriptorHandle handle) { }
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
    public override void IASetPrimitiveTopology(RHIPrimitiveTopology topology) { }
    public override void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset,
        uint stride, uint sizeInBytes) { }
    public override void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes,
        RHIFormat format) { }
    public override void DrawInstanced(uint vertexCountPerInstance, uint instanceCount,
        uint startVertex, uint startInstance) { }
    public override void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount,
        uint startIndex, int baseVertex, uint startInstance) { }
    public override void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset) { }
    public override void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ) { }
    public override void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset) { }
    public override void OMSetStencilRef(uint refValue) { }
    public override void OMSetBlendFactor(in Vector4 blendFactor) { }
    public override void Dispose() { }
}

public static class TSRComputePassPipelineTests
{
    private static RHIDescriptorHandle H(ulong n, RHIDescriptorType t = RHIDescriptorType.ShaderResource)
        => new(n, t);

    private static TSRComputeBindings Bindings(int srv, int uav, ulong baseNative = 100)
    {
        var b = new TSRComputeBindings
        {
            Srv = new RHIDescriptorHandle[srv],
            Uav = new RHIDescriptorHandle[uav]
        };
        for (int i = 0; i < srv; i++) b.Srv[i] = H(baseNative + (ulong)i);
        for (int j = 0; j < uav; j++) b.Uav[j] = H(baseNative + 50UL + (ulong)j,
            RHIDescriptorType.UnorderedAccess);
        return b;
    }

    private static TSRComputePassPipeline Init(LayoutRecordingDevice dev,
        out TSRRecordingCommandList cmd)
    {
        cmd = new TSRRecordingCommandList();
        var p = new TSRComputePassPipeline(dev);
        p.Initialize();
        return p;
    }

    private static CameraData Camera() => new() { ViewProjectionMatrix = Matrix4x4.Identity };

    private static RHITexture Tex(LayoutRecordingDevice dev, string name)
        => dev.CreateTexture(new RHITextureDesc
        {
            Dimension = RHIResourceDimension.Texture2D,
            Format = RHIFormat.R16G16B16A16_Float,
            Width = 16, Height = 16,
            DepthOrArraySize = 1, MipLevels = 1, SampleCount = 1,
            Flags = RHITextureFlags.ShaderResource | RHITextureFlags.UnorderedAccess,
            Name = name
        }, name);

    // ══════════════════════════════════════════════════════════════
    //  1. 声明表 / 根常量 / 调度粒度
    // ══════════════════════════════════════════════════════════════

    /// <summary>声明表自洽、9 pass 规模、入口/源码/numthreads/寄存器绑定一致。</summary>
    public static void TestPassTableValidate()
    {
        AssertTrue(TSRComputePassTable.Validate(out string err), "声明表应自洽: " + err);
        AssertEqual("", err, "自洽时错误信息应为空。");
        AssertEqual(9, TSRComputePassTable.Passes.Length, "应声明 9 个 compute pass。");
        AssertEqual(9, (int)TSRComputePassId.Count, "枚举 Count 应为 9。");
        int totalSrv = 0, totalUav = 0;
        var entries = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in TSRComputePassTable.Passes)
        {
            AssertTrue(entries.Add(p.EntryPoint), "入口名不应重复。");
            AssertTrue(p.ShaderSource.Contains(p.EntryPoint, StringComparison.Ordinal),
                p.Name + " 入口应存在于源码。");
            AssertTrue(p.ShaderSource.Contains("[numthreads(8, 8, 1)]", StringComparison.Ordinal),
                p.Name + " 应有 8x8 调度粒度。");
            AssertTrue(p.ShaderSource.Contains("cbuffer TSRRootConstants", StringComparison.Ordinal),
                p.Name + " 应含共享根常量块。");
            AssertEqual(1, p.UavCount, p.Name + " 应只有 1 个 UAV。");
            totalSrv += p.SrvCount; totalUav += p.UavCount;
        }
        AssertEqual(20, totalSrv, "9 pass 合计应有 20 个 SRV 槽。");
        AssertEqual(9, totalUav, "9 pass 合计应有 9 个 UAV 槽。");
        AssertEqual(5, TSRComputePassTable.MaxSrvCount, "根签名最大 SRV 槽应为 5。");
        AssertEqual(7, TSRComputePassTable.RootParameterCount, "根签名应有 7 个参数。");
        AssertEqual(6, TSRComputePassTable.UavTableBaseIndex, "UAV 表起始索引应为 6。");

        AssertTrue(TSRComputePassTable.Find(TSRComputePassId.TemporalAccumulate) != null,
            "应能按 Id 查到 pass。");
        AssertTrue(TSRComputePassTable.Find((TSRComputePassId)99) == null, "越界 Id 应返回 null。");
        AssertTrue(TSRComputePassTable.FindByName("TSR_Sharpen") != null, "应能按名查到 pass。");
        AssertTrue(TSRComputePassTable.FindByName("不存在") == null, "未知名应返回 null。");
    }

    /// <summary>根签名 desc 的参数类型与常量布局严格对应声明表。</summary>
    public static void TestRootSignatureDescLayout()
    {
        var d = TSRComputePassTable.BuildRootSignatureDesc();
        AssertEqual(7, d.Parameters.Length, "应有 7 个根参数。");
        var c = d.Parameters[0];
        AssertEqual(RHIRootParameterType.Constants, c.ParameterType, "参数 0 应为根常量。");
        AssertTrue(c.Constants.HasValue, "参数 0 应有 Constants 值。");
        AssertEqual(60, c.Constants.Value.Num32BitValues, "根常量应为 60 个 32-bit 值。");
        AssertEqual(0u, c.Constants.Value.ShaderRegister, "常量寄存器应为 b0。");
        for (int i = 0; i < 5; i++)
        {
            var p = d.Parameters[1 + i];
            AssertEqual(RHIRootParameterType.DescriptorTable, p.ParameterType, "SRV 参数应为描述符表。");
            AssertTrue(p.DescriptorTable.HasValue, "SRV 参数应有表值。");
            AssertEqual(1, p.DescriptorTable.Value.Ranges.Length, "每个表应有 1 个 range。");
            AssertEqual(RHIDescriptorRangeType.SRV, p.DescriptorTable.Value.Ranges[0].RangeType,
                "range 类型应为 SRV。");
            AssertEqual((uint)i, p.DescriptorTable.Value.Ranges[0].BaseShaderRegister,
                "SRV 寄存器应为 t" + i + "。");
        }
        var u = d.Parameters[6];
        AssertEqual(RHIRootParameterType.DescriptorTable, u.ParameterType, "参数 6 应为描述符表。");
        AssertEqual(RHIDescriptorRangeType.UAV, u.DescriptorTable.Value.Ranges[0].RangeType,
            "参数 6 应为 UAV range。");
        AssertEqual(2, d.StaticSamplers.Length, "应有 2 个静态采样器。");
        AssertTrue(!d.AllowInputAssembler, "compute 根签名不应启用输入装配。");
    }

    /// <summary>根常量结构大小与 Create 填充逐字段正确。</summary>
    public static void TestRootConstantsLayoutAndCreate()
    {
        AssertEqual(240, Marshal.SizeOf<TSRComputeRootConstants>(), "结构应为 240 字节。");
        AssertEqual(60, TSRComputeRootConstants.Num32BitValues, "应声明 60 个 32-bit 值。");
        var cfg = new TSREnhancedConfig { BaseHistoryWeight = 0.92f, MinHistoryWeight = 0.4f,
            VelocityWeightScale = 0.02f, SharpeningAmount = 0.3f,
            DepthDisocclusionThreshold = 0.1f, VelocityDisocclusionThreshold = 32f };
        var vp = Matrix4x4.CreateTranslation(1, 2, 3);
        var prev = Matrix4x4.CreateRotationX(0.5f);
        var inv = Matrix4x4.CreateScale(2);
        var c = TSRComputeRootConstants.Create(1600, 1200, 7, vp, prev, inv, cfg, 2);
        AssertEqual(vp, c.ViewProjMatrix, "ViewProj 应一致。");
        AssertEqual(prev, c.PrevViewProjMatrix, "PrevViewProj 应一致。");
        AssertEqual(inv, c.InvViewProjMatrix, "InvViewProj 应一致。");
        AssertEqual(1600, c.Width, "Width 应一致。");
        AssertEqual(1200, c.Height, "Height 应一致。");
        AssertTrue(MathF.Abs(c.InvWidth - 1f / 1600) < 1e-7f, "InvWidth 应为倒数。");
        AssertTrue(MathF.Abs(c.InvHeight - 1f / 1200) < 1e-7f, "InvHeight 应为倒数。");
        AssertEqual(7, c.FrameIndex, "FrameIndex 应一致。");
        AssertTrue(MathF.Abs(c.BaseHistoryWeight - 0.92f) < 1e-6f, "历史权重应来自配置。");
        AssertTrue(MathF.Abs(c.SharpeningAmount - 0.3f) < 1e-6f, "锐化量应来自配置。");
        AssertTrue(MathF.Abs(c.DisocclusionRadius - 2f) < 1e-6f, "半径应来自参数。");
        var c0 = TSRComputeRootConstants.Create(0, 0, 0, vp, prev, inv, cfg, 0);
        AssertEqual(0f, c0.InvWidth, "零尺寸时倒数应为 0，不产生无穷值。");
    }

    /// <summary>ResolveGroups 按 8 向上取整且最小 1。</summary>
    public static void TestResolveGroups()
    {
        var p = TSRComputePassTable.Passes[0];
        AssertEqual((100u, 75u, 1u), p.ResolveGroups(800, 600), "800x600 应为 100x75。");
        AssertEqual((101u, 75u, 1u), p.ResolveGroups(801, 600), "801 应向上取整到 101 组。");
        AssertEqual((1u, 1u, 1u), p.ResolveGroups(1, 1), "最小分辨率应为 1x1。");
        AssertEqual((1u, 1u, 1u), p.ResolveGroups(0, -4), "非法尺寸应保底 1x1。");
        AssertEqual((200u, 150u, 1u), p.ResolveGroups(1600, 1200), "输出分辨率应为 200x150。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 绑定缓存
    // ══════════════════════════════════════════════════════════════

    /// <summary>Register/EnsureRegistered/TryGet/Build 与唯一句柄。</summary>
    public static void TestBindingCacheRegisterAndBuild()
    {
        var dev = new LayoutRecordingDevice();
        var cache = new TSRComputeBindingCache();
        var a = Tex(dev, "A"); var b = Tex(dev, "B"); var c = Tex(dev, "C");
        AssertTrue(cache.Register(dev, a), "首次注册应成功。");
        AssertTrue(cache.EnsureRegistered(dev, b), "EnsureRegistered 应注册新纹理。");
        AssertTrue(cache.EnsureRegistered(dev, b), "再次 EnsureRegistered 应幂等成功。");
        AssertEqual(2, cache.Count, "缓存应有 2 个纹理。");
        AssertEqual(0, cache.DuplicateRegistrations, "EnsureRegistered 不应产生重复登记。");
        AssertEqual(0, cache.InvalidCount, "替身后端句柄应全部有效。");
        AssertEqual(2, cache.SrvValidCount, "应有 2 个有效 SRV。");
        AssertEqual(2, cache.UavValidCount, "应有 2 个有效 UAV。");

        AssertTrue(cache.TryGet(a, out var srv, out var uav), "应能取出句柄。");
        AssertTrue(srv.IsValid && uav.IsValid, "取出的句柄应有效。");
        AssertTrue(!cache.TryGet(c, out var srv2, out var uav2), "未注册纹理应取不到。");
        AssertTrue(srv2.IsInvalid && uav2.IsInvalid, "缺失时应返回 default 而非伪造句柄。");
        AssertEqual(1, cache.MissingLookups, "应登记 1 次缺失查询。");

        var binding = cache.Build(new[] { a, b }, c);
        AssertEqual(2, binding.SrvCount, "Build 的 SRV 数应一致。");
        AssertEqual(1, binding.UavCount, "Build 的 UAV 数应一致。");
        AssertTrue(binding.Srv[0].IsValid && binding.Srv[1].IsValid, "已注册项应有效。");
        AssertTrue(binding.Uav[0].IsInvalid, "未注册 UAV 应为 default。");
        AssertTrue(cache.Describe().Contains("count=2") && cache.Describe().Contains("missing=2"),
            "诊断文本应含缓存规模与缺失数。");
        AssertTrue(!cache.Register(dev, a), "重复 Register 应被拒绝。");
        AssertEqual(1, cache.DuplicateRegistrations, "应登记 1 次重复注册。");
    }

    /// <summary>后端未实现纹理 SRV/UAV 重载时如实登记 invalid。</summary>
    public static void TestBindingCacheInvalidBackend()
    {
        var dev = new LayoutRecordingDevice { SimulateInvalidSrvUav = true };
        var cache = new TSRComputeBindingCache();
        var a = Tex(dev, "A");
        cache.Register(dev, a);
        AssertEqual(1, cache.Count, "仍应登记纹理。");
        AssertEqual(0, cache.SrvValidCount, "不应有有效 SRV。");
        AssertEqual(0, cache.UavValidCount, "不应有有效 UAV。");
        AssertEqual(2, cache.InvalidCount, "SRV+UAV 应为 2 个 invalid。");
        var b = cache.Build(new[] { a }, a);
        AssertTrue(b.Srv[0].IsInvalid && b.Uav[0].IsInvalid, "不应伪造句柄。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 编排器 Initialize / Execute
    // ══════════════════════════════════════════════════════════════

    /// <summary>Initialize 真实编译 9 个 shader、建 1 根签名与 9 个 compute PSO。</summary>
    public static void TestPipelineInitialize()
    {
        var dev = new LayoutRecordingDevice();
        var cmd = new TSRRecordingCommandList();
        var p = new TSRComputePassPipeline(dev);
        AssertTrue(!p.IsInitialized, "初始应为未初始化。");
        AssertTrue(p.Initialize(), "Initialize 应成功。");
        AssertTrue(p.IsInitialized, "初始化后应为已初始化。");
        AssertTrue(!p.Initialize(), "重复 Initialize 应被拒绝。");
        AssertEqual(9, p.PsoCount, "应有 9 个 PSO。");
        AssertEqual(1, dev.RootSignatures.Count, "设备应收到 1 次根签名创建。");
        AssertEqual(9, dev.Compiled.Count, "设备应收到 9 次着色器编译。");
        AssertEqual(9, dev.ComputePsos.Count, "设备应收到 9 次 compute PSO 创建。");
        AssertEqual(0, dev.GraphicsPsos.Count, "不应创建图形 PSO。");
        foreach (var (entry, stage, name, len) in dev.Compiled)
        {
            AssertEqual(RHIShaderStage.Compute, stage, entry + " 应为 Compute stage。");
            AssertTrue(len > 0, entry + " 源码不应为空。");
            AssertTrue(name.StartsWith("TSR_", StringComparison.Ordinal), "编译名应来自 pass 名。");
        }
        foreach (var (name, desc) in dev.ComputePsos)
        {
            AssertTrue(desc.CS.HasValue && desc.CS.Value.IsValid, name + " 的 CS 字节码应有效。");
            AssertTrue(desc.RootSignature != null, name + " 应绑定根签名。");
            AssertEqual(name, desc.Name, "desc 名应与调用名一致。");
        }
        var d = p.Diagnostics;
        AssertEqual(9, d.ShadersCompiled, "诊断编译数应一致。");
        AssertEqual(9, d.PsosCreated, "诊断 PSO 数应一致。");
        AssertEqual(1, d.RootSignaturesCreated, "诊断根签名数应一致。");
        AssertEqual(0, d.ShaderCompilationFailures, "替身后端不应有编译失败。");
        AssertEqual(0, d.Dispatches, "Initialize 不应提交 Dispatch。");
        AssertEqual(0, cmd.Events.Count, "Initialize 不应产生命令。");
    }

    /// <summary>Execute 命令序列与描述符表索引精确，组数按分辨率计算。</summary>
    public static void TestExecuteCommandSequence()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev, out var cmd);
        var c = TSRComputeRootConstants.Create(800, 600, 0, Matrix4x4.Identity,
            Matrix4x4.Identity, Matrix4x4.Identity, new TSREnhancedConfig(), 2);
        AssertTrue(p.Execute(cmd, TSRComputePassId.TemporalAccumulate, 800, 600,
            in c, Bindings(5, 1)), "合法 Execute 应成功。");

        // TemporalAccumulate: 5 SRV + 1 UAV, 7 根参数中 0=常量, 1..5=SRV 表, 6=UAV 表
        AssertEqual(10, cmd.Events.Count, "应提交 10 条命令事件。");
        AssertTrue(cmd.Events[0].StartsWith("RootSig:", StringComparison.Ordinal), "第一条应为根签名。");
        AssertEqual("PSO:TSR_TemporalAccumulate", cmd.Events[1], "第二条应为对应 PSO。");
        AssertEqual("Constants:0:60:0", cmd.Events[2], "第三条应为 60 个根常量写入 b0。");
        for (int i = 0; i < 5; i++)
        {
            AssertTrue(cmd.Events[3 + i].StartsWith("Table:" + (1 + i) + ":", StringComparison.Ordinal),
                "第 " + (3 + i) + " 条应绑定 SRV 表 t" + i + "。");
        }
        AssertTrue(cmd.Events[8].StartsWith("Table:6:", StringComparison.Ordinal),
            "第 9 条应绑定 UAV 表 u0。");
        AssertEqual("Dispatch:100,75,1", cmd.Events[9], "最后一条应为精确组数的 Dispatch。");

        var d = p.Diagnostics;
        AssertEqual(1, d.Dispatches, "应登记 1 次 Dispatch。");
        AssertEqual(1, d.RootSignatureBindings, "应登记 1 次根签名绑定。");
        AssertEqual(1, d.PsoBindings, "应登记 1 次 PSO 绑定。");
        AssertEqual(1, d.RootConstantsWrites, "应登记 1 次根常量写入。");
        AssertEqual(5, d.SrvBindings, "应登记 5 个 SRV 绑定。");
        AssertEqual(1, d.UavBindings, "应登记 1 个 UAV 绑定。");
        AssertEqual(1, d.GetDispatchCount(TSRComputePassId.TemporalAccumulate), "逐 pass 计数应一致。");
        AssertEqual(0, d.GetDispatchCount(TSRComputePassId.Sharpen), "未执行的 pass 应为 0。");
    }

    /// <summary>每个 pass 的组数与绑定数按其声明精确执行。</summary>
    public static void TestExecuteAllPasses()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev, out var cmd);
        var c = TSRComputeRootConstants.Create(1600, 1200, 3, Matrix4x4.Identity,
            Matrix4x4.Identity, Matrix4x4.Identity, new TSREnhancedConfig(), 2);
        int expectedSrv = 0;
        for (int i = 0; i < 9; i++)
        {
            var id = (TSRComputePassId)i;
            var slot = TSRComputePassTable.Find(id)!;
            AssertTrue(p.Execute(cmd, id, 1600, 1200, in c, Bindings(slot.SrvCount, slot.UavCount)),
                slot.Name + " 应能执行。");
            expectedSrv += slot.SrvCount;
            AssertEqual(1, p.Diagnostics.GetDispatchCount(id), slot.Name + " 应登记 1 次。");
        }
        AssertEqual(9, p.Diagnostics.Dispatches, "应共 9 次 Dispatch。");
        AssertEqual(expectedSrv, p.Diagnostics.SrvBindings, "SRV 绑定总数应为 22。");
        AssertEqual(9, p.Diagnostics.UavBindings, "UAV 绑定总数应为 9。");
        AssertEqual(9, cmd.Count("Dispatch:200,150,1"), "9 个 Dispatch 组数应均为 200x150。");
        AssertEqual(65, cmd.Events.Count, "每 pass 4 条固定事件 + 20 个 SRV 表 + 9 个 UAV 表 = 65 条。");
        AssertTrue(p.Diagnostics.Describe().Contains("perPass=[1,1,1,1,1,1,1,1,1]"),
            "诊断文本应含逐 pass 计数。");
    }

    /// <summary>全部守卫拒绝路径不提交任何命令且诊断计数精确。</summary>
    public static void TestExecuteGuards()
    {
        var dev = new LayoutRecordingDevice();
        var cmd = new TSRRecordingCommandList();
        var c = TSRComputeRootConstants.Create(800, 600, 0, Matrix4x4.Identity,
            Matrix4x4.Identity, Matrix4x4.Identity, new TSREnhancedConfig(), 2);
        var bare = new TSRComputePassPipeline(dev);
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.Sharpen, 800, 600, in c, Bindings(1, 1)),
            "未初始化应被拒绝。");
        AssertEqual(1, bare.Diagnostics.GuardRejections, "应登记帧守卫违规。");
        AssertEqual(0, cmd.Events.Count, "拒绝不应产生命令。");

        bare.Initialize();
        AssertTrue(!bare.Execute(cmd, (TSRComputePassId)99, 800, 600, in c, Bindings(1, 1)),
            "未知 pass 应被拒绝。");
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.Sharpen, 0, 600, in c, Bindings(1, 1)),
            "零宽应被拒绝。");
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.Sharpen, 800, -1, in c, Bindings(1, 1)),
            "负高应被拒绝。");
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.TemporalAccumulate, 800, 600, in c, null),
            "bindings 为 null 应被拒绝。");
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.TemporalAccumulate, 800, 600, in c, Bindings(4, 1)),
            "SRV 数量不足应被拒绝。");
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.TemporalAccumulate, 800, 600, in c, Bindings(5, 0)),
            "UAV 数量不足应被拒绝。");
        var bad = Bindings(5, 1); bad.Srv[3] = default;
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.TemporalAccumulate, 800, 600, in c, bad),
            "无效 SRV 句柄应被拒绝。");
        var bad2 = Bindings(1, 1); bad2.Uav[0] = default;
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.Sharpen, 800, 600, in c, bad2),
            "无效 UAV 句柄应被拒绝。");
        AssertEqual(0, cmd.Events.Count, "所有守卫拒绝都不应产生命令。");
        var d = bare.Diagnostics;
        AssertEqual(1, d.UnknownPasses, "应登记 1 次未知 pass。");
        AssertEqual(3, d.GuardRejections, "应登记 3 次帧/尺寸守卫违规（含未初始化）。");
        AssertEqual(3, d.MissingBindings, "应登记 3 次绑定缺失（null/SRV 不足/UAV 不足）。");
        AssertEqual(2, d.InvalidBindings, "应登记 2 次无效句柄。");
        AssertEqual(0, d.Dispatches, "不应有 Dispatch。");
        AssertTrue(d.Describe().Contains("dispatch=0"), "诊断文本应如实为 0。");

        bare.Dispose();
        AssertTrue(!bare.Execute(cmd, TSRComputePassId.Sharpen, 800, 600, in c, Bindings(1, 1)),
            "Dispose 后应被拒绝。");
        AssertEqual(0, bare.PsoCount, "Dispose 应清空 PSO。");
        AssertTrue(bare.RootSignature == null, "Dispose 应释放根签名引用。");
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 主系统集成
    // ══════════════════════════════════════════════════════════════

    /// <summary>整帧 Update 真实接线 9 个 pass，绑定缓存与组数精确。</summary>
    public static void TestUpdateWiresAllNinePasses()
    {
        var dev = new LayoutRecordingDevice();
        var cfg = new TSREnhancedConfig();
        var tsr = new TemporalSuperResolutionEnhanced(dev, cfg);
        var cmd = new TSRRecordingCommandList();
        var input = Tex(dev, "InputColor");
        var depth = Tex(dev, "InputDepth");
        var prevDepth = Tex(dev, "PrevDepth");
        var output = Tex(dev, "OutputColor");

        tsr.Initialize(800, 600, 1600, 1200);
        AssertTrue(tsr.ComputePassPipeline.IsInitialized, "Initialize 应真实初始化编排器。");
        AssertEqual(9, tsr.ComputePassPipeline.PsoCount, "应有 9 个 PSO。");
        AssertEqual(8, tsr.BindingCache.Count, "内部 8 张纹理应注册。");

        tsr.Update(cmd, input, depth, prevDepth, output, Camera(), 0);
        var d = tsr.ComputePassPipeline.Diagnostics;
        AssertEqual(9, d.Dispatches, "一帧应提交 9 个 compute Dispatch。");
        for (int i = 0; i < 9; i++)
            AssertEqual(1, d.GetDispatchCount((TSRComputePassId)i), "pass " + i + " 应各执行 1 次。");
        AssertEqual(9, cmd.Count("Dispatch:"), "命令列表应有 9 个 Dispatch。");
        AssertEqual(2, cmd.Count("Dispatch:100,75,1"), "运动矢量两 pass 应为输入分辨率 100x75。");
        AssertEqual(7, cmd.Count("Dispatch:200,150,1"), "其余 7 pass 应为输出分辨率 200x150。");
        AssertEqual(9, cmd.Count("RootSig:"), "应有 9 次根签名绑定。");
        AssertEqual(9, cmd.Count("PSO:TSR_"), "应有 9 次 PSO 绑定。");
        AssertEqual(9, cmd.Count("Constants:0:60:0"), "应有 9 次 60 常量写入。");
        AssertEqual(29, cmd.Count("Table:"), "描述符表绑定总数应为 20 SRV + 9 UAV = 29。");
        AssertTrue(cmd.Count("Barrier") > 0, "应保留真实资源状态转换。");

        AssertEqual(12, tsr.BindingCache.Count, "8 内部 + 4 外部纹理应全部注册。");
        AssertEqual(12, tsr.BindingCache.SrvValidCount, "12 个 SRV 应有效。");
        AssertEqual(12, tsr.BindingCache.UavValidCount, "12 个 UAV 应有效。");
        AssertEqual(0, tsr.BindingCache.InvalidCount, "不应有无效句柄。");
        AssertEqual(0, tsr.BindingCache.DuplicateRegistrations, "不应有重复注册。");
        AssertEqual(0, tsr.BindingCache.MissingLookups, "不应有缺失查询。");
        AssertEqual(20, d.SrvBindings, "诊断 SRV 绑定应为 20。");
        AssertEqual(9, d.UavBindings, "诊断 UAV 绑定应为 9。");
        AssertTrue(d.Describe().Contains("compiled=9") && d.Describe().Contains("pso=9"),
            "诊断文本应含编译与 PSO 数。");
    }

    /// <summary>多帧 Update 幂等注册且不重复创建描述符。</summary>
    public static void TestUpdateMultipleFramesIdempotent()
    {
        var dev = new LayoutRecordingDevice();
        var tsr = new TemporalSuperResolutionEnhanced(dev, new TSREnhancedConfig());
        var cmd = new TSRRecordingCommandList();
        var a = Tex(dev, "A"); var b = Tex(dev, "B"); var c = Tex(dev, "C"); var e = Tex(dev, "E");
        tsr.Initialize(800, 600, 1600, 1200);
        int descriptorsAfterInit = dev.Descriptors.Count;
        tsr.Update(cmd, a, b, c, e, Camera(), 0);
        int descriptorsAfterFrame1 = dev.Descriptors.Count;
        tsr.Update(cmd, a, b, c, e, Camera(), 1);
        tsr.Update(cmd, a, b, c, e, Camera(), 2);
        AssertEqual(27, tsr.ComputePassPipeline.Diagnostics.Dispatches, "3 帧应有 27 个 Dispatch。");
        AssertEqual(27, cmd.Count("Dispatch:"), "命令列表应有 27 个 Dispatch。");
        AssertEqual(12, tsr.BindingCache.Count, "缓存规模不应随帧数增长。");
        AssertEqual(descriptorsAfterFrame1, dev.Descriptors.Count,
            "后续帧不应再创建任何描述符。");
        AssertEqual(8, dev.Descriptors.Count - descriptorsAfterInit,
            "仅首帧为 4 个外部纹理创建 8 个句柄。");
        AssertEqual(24, dev.Descriptors.Count, "12 张纹理 × 2 句柄共 24 个描述符。");
        AssertEqual(0, tsr.BindingCache.DuplicateRegistrations, "EnsureRegistered 应幂等。");
        AssertEqual(0, tsr.BindingCache.MissingLookups, "不应有缺失查询。");
        for (int i = 0; i < 9; i++)
            AssertEqual(3, tsr.ComputePassPipeline.Diagnostics.GetDispatchCount((TSRComputePassId)i),
                "每个 pass 应各执行 3 次。");
    }

    /// <summary>关闭亏格修复时跳过两 pass，其余 7 pass 仍完整接线。</summary>
    public static void TestUpdateWithoutDisocclusionFix()
    {
        var dev = new LayoutRecordingDevice();
        var cfg = new TSREnhancedConfig { EnableDisocclusionFix = false };
        var tsr = new TemporalSuperResolutionEnhanced(dev, cfg);
        var cmd = new TSRRecordingCommandList();
        var a = Tex(dev, "A"); var b = Tex(dev, "B"); var c = Tex(dev, "C"); var e = Tex(dev, "E");
        tsr.Initialize(800, 600, 1600, 1200);
        tsr.Update(cmd, a, b, c, e, Camera(), 0);
        var d = tsr.ComputePassPipeline.Diagnostics;
        AssertEqual(7, d.Dispatches, "关闭亏格修复应只有 7 个 Dispatch。");
        AssertEqual(0, d.GetDispatchCount(TSRComputePassId.DisocclusionDetect), "检测 pass 不应执行。");
        AssertEqual(0, d.GetDispatchCount(TSRComputePassId.DisocclusionBilateralFix), "修复 pass 不应执行。");
        AssertEqual(1, d.GetDispatchCount(TSRComputePassId.Sharpen), "锐化 pass 仍应执行。");
        AssertEqual(7, cmd.Count("Dispatch:"), "命令列表应有 7 个 Dispatch。");
        AssertTrue(d.Describe().Contains("perPass=[1,1,1,1,1,0,0,1,1]"),
            "诊断文本逐 pass 计数应精确。");
    }

    /// <summary>后端未实现纹理 SRV/UAV 时整帧如实拒绝，不提交任何 Dispatch。</summary>
    public static void TestUpdateWithInvalidHandleBackend()
    {
        var dev = new LayoutRecordingDevice { SimulateInvalidSrvUav = true };
        var tsr = new TemporalSuperResolutionEnhanced(dev, new TSREnhancedConfig());
        var cmd = new TSRRecordingCommandList();
        var a = Tex(dev, "A"); var b = Tex(dev, "B"); var c = Tex(dev, "C"); var e = Tex(dev, "E");
        tsr.Initialize(800, 600, 1600, 1200);
        tsr.Update(cmd, a, b, c, e, Camera(), 0);
        var d = tsr.ComputePassPipeline.Diagnostics;
        AssertEqual(0, d.Dispatches, "无效句柄后端不应提交任何 Dispatch。");
        AssertEqual(0, cmd.Count("Dispatch:"), "命令列表不应有 Dispatch。");
        AssertEqual(9, d.InvalidBindings, "9 个 pass 应全部登记无效绑定。");
        AssertEqual(0, d.SrvBindings, "不应登记任何成功绑定。");
        AssertEqual(24, tsr.BindingCache.InvalidCount, "12 纹理 × 2 句柄应全部 invalid。");
        AssertEqual(0, cmd.Count("RootSig:"), "守卫拒绝不应产生任何绑定命令。");
    }

    /// <summary>未初始化守卫、Dispose 与 CPU 参考实现不受影响。</summary>
    public static void TestUninitializedAndDisposeGuards()
    {
        var dev = new LayoutRecordingDevice();
        var tsr = new TemporalSuperResolutionEnhanced(dev, new TSREnhancedConfig());
        var cmd = new TSRRecordingCommandList();
        var a = Tex(dev, "A"); var b = Tex(dev, "B"); var c = Tex(dev, "C"); var e = Tex(dev, "E");
        AssertTrue(!tsr.ComputePassPipeline.IsInitialized, "构造后编排器应未初始化。");
        tsr.Update(cmd, a, b, c, e, Camera(), 0);
        AssertEqual(0, tsr.ComputePassPipeline.Diagnostics.Dispatches, "未 Initialize 不应 Dispatch。");
        AssertEqual(0, cmd.Events.Count, "未 Initialize 不应产生命令。");

        tsr.Initialize(800, 600, 1600, 1200);
        tsr.Dispose();
        AssertEqual(0, tsr.ComputePassPipeline.PsoCount, "Dispose 应清空 PSO。");
        AssertTrue(!tsr.ComputePassPipeline.IsInitialized, "Dispose 后应为未初始化。");

        // CPU 侧参考实现仍可用（与 GPU 接线是两套口径）。
        var world = TSRMotionVectorCalculator.ReconstructWorldPos(0.5f,
            new Vector2(0.5f, 0.5f), Matrix4x4.Identity);
        AssertEqual(new Vector3(0, 0, 0.5f), world, "ReconstructWorldPos 应不受接线影响。");
        AssertEqual(9, TSRComputePassTable.Passes.Length, "声明表不受生命周期影响。");
    }
}
