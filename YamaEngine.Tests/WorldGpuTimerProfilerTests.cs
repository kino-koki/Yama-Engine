// WorldGpuTimerProfilerTests.cs — GPU 时间戳查询编排完整回归
// 覆盖: 查询堆容量/守卫/写入-resolve-读取/频率缺失不伪造时间/逆序拒绝/重写失效/
//       ResetFrame/Dispose / 编排器构造守卫与帧状态机 / 真实 query 与调试事件提交到
//       命令列表 / 守卫拒绝计数 / 未闭合 Pass / 后端无数据不伪造时间 / 注入确定性
//       ticks 后的精确毫秒换算 / RecordFrame 便捷入口 / 管线诊断接线。
// 全部纯 CPU 确定性, 不创建 RHIDevice、不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// 纯 CPU 命令列表替身：记录 WriteTimestamp / 调试事件调用，可选模拟后端
/// 把确定性 ticks 回填到查询堆。其余 RHI 抽象成员为空实现，不产生 GPU 行为。
/// </summary>
public class RecordingCommandList : RHICommandList
{
    public readonly List<uint> TimestampQueries = new();
    public readonly List<string> DebugEvents = new();
    /// <summary>记录编译期屏障在 Execute 时的真实下发（纯 CPU 替身，不产生 GPU 行为）。</summary>
    public readonly List<(RHIResource Resource, RHIResourceState Before, RHIResourceState After, uint Sub)> Transitions = new();
    public readonly List<RHIResource?> UavBarriers = new();
    public int DebugEventEnds;
    public bool SimulateBackend;
    public ulong NextTick = 1000;
    public const ulong TickStep = 1_000_000; // 配合 freq=1e9 时为 1ms

    public override string Name { get; set; } = "RecordingCommandList";

    public override void WriteTimestamp(RHITimestampQueryHeap heap, uint queryIndex)
    {
        TimestampQueries.Add(queryIndex);
        if (SimulateBackend)
        {
            heap.WriteTimestamp((int)queryIndex, NextTick);
            NextTick += TickStep;
        }
    }

    public override void BeginDebugEvent(string name, uint p0 = 0, uint p1 = 0, uint p2 = 0, uint p3 = 0)
        => DebugEvents.Add(name);
    public override void EndDebugEvent() => DebugEventEnds++;

    public override void Reset(RHIPipelineState? initialState = null) { }
    public override void Close() { }
    public override void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore,
        RHIResourceState stateAfter, uint subresource = 0xFFFFFFFF)
        => Transitions.Add((resource, stateBefore, stateAfter, subresource));
    public override void UAVBarrier(RHIResource? resource) => UavBarriers.Add(resource);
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
    public override void SetPipelineState(RHIPipelineState pso) { }
    public override void SetGraphicsRootSignature(RHIRootSignature rootSig) { }
    public override void SetComputeRootSignature(RHIRootSignature rootSig) { }
    public override void SetGraphicsRootDescriptorTable(uint rootParameterIndex,
        RHIDescriptorHandle handle) { }
    public override void SetComputeRootDescriptorTable(uint rootParameterIndex,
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
    public override void SetComputeRoot32BitConstants<T>(uint rootParameterIndex,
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

public static class WorldGpuTimerProfilerTests
{
    private const ulong Freq = 1_000_000_000UL; // 1 GHz → 1 tick = 1 ns
    private const int PassCount = 4;

    private static RHITimestampQueryHeap Heap(ulong freq = Freq, int capacity = 16)
        => new(capacity, freq);

    // ══════════════════════════════════════════════════════════════
    //  1. RHITimestampQueryHeap
    // ══════════════════════════════════════════════════════════════

    /// <summary>容量/频率/初始状态/越界写入守卫与诊断文本。</summary>
    public static void TestQueryHeapCapacityAndGuards()
    {
        var h = Heap(Freq, 8);
        AssertEqual(8, h.Capacity, "容量应一致。");
        AssertEqual(Freq, h.TimestampFrequency, "频率应一致。");
        AssertEqual(0, h.WrittenCount, "初始不应有写入槽位。");
        AssertEqual(0, h.ResolvedCount, "初始不应有 resolve 槽位。");
        AssertEqual(0, h.ResolveCount, "初始 resolve 次数应为 0。");
        AssertTrue(!h.IsWritten(0) && !h.IsResolved(0), "初始槽位不应可读。");
        AssertTrue(!h.WriteTimestamp(-1, 5), "负索引写入应被拒绝。");
        AssertTrue(!h.WriteTimestamp(8, 5), "越界写入应被拒绝。");
        AssertEqual(0, (int)h.TotalWrites, "被拒绝的写入不应计数。");
        var text = h.Describe();
        AssertTrue(text.Contains("cap=8") && text.Contains("freq=1000000000") &&
                   text.Contains("written=0"), "诊断文本应含容量/频率/写入数。");
    }

    /// <summary>写入 → resolve → 读取的完整语义与精确毫秒换算。</summary>
    public static void TestQueryHeapWriteResolveRead()
    {
        var h = Heap();
        AssertTrue(h.WriteTimestamp(0, 1_000UL), "写入 begin 应成功。");
        AssertTrue(h.WriteTimestamp(1, 2_000_000UL), "写入 end 应成功。");
        AssertEqual(2, h.WrittenCount, "应登记 2 个写入槽位。");
        AssertTrue(h.IsWritten(0) && h.IsWritten(1), "写入标记应生效。");
        AssertTrue(!h.TryGetTimestamp(0, out _), "resolve 前不应读出时间戳。");
        AssertTrue(!h.TryGetElapsedMilliseconds(0, 1, out _), "resolve 前不应读出耗时。");
        AssertEqual(2, h.Resolve(), "首次 resolve 应返回 2 个新槽位。");
        AssertEqual(2, h.ResolvedCount, "应登记 2 个可读槽位。");
        AssertEqual(1, h.ResolveCount, "应登记 1 次 resolve。");
        AssertTrue(h.IsResolved(0) && h.IsResolved(1), "resolve 标记应生效。");
        AssertTrue(h.TryGetTimestamp(0, out ulong t0) && t0 == 1_000UL, "应读出精确 begin ticks。");
        AssertTrue(h.TryGetElapsedMilliseconds(0, 1, out double ms),
            "两端可读时应返回 true。");
        // (2_000_000 - 1_000) * 1000 / 1e9 = 1.999 ms
        AssertTrue(Math.Abs(ms - 1.999) < 1e-9, "毫秒换算应精确。");
        AssertEqual(0, h.Resolve(), "无待 resolve 数据时不应伪造结果。");
    }

    /// <summary>频率未注入时，即使 resolve 也绝不返回耗时。</summary>
    public static void TestQueryHeapFrequencyZeroNeverFakesTime()
    {
        var h = Heap(0);
        h.WriteTimestamp(0, 100);
        h.WriteTimestamp(1, 200);
        AssertEqual(2, h.Resolve(), "槽位仍可 resolve。");
        AssertTrue(h.TryGetTimestamp(0, out _), "原始 ticks 仍可读。");
        AssertTrue(!h.TryGetElapsedMilliseconds(0, 1, out double ms) && ms == 0,
            "频率未知时不得换算或伪造毫秒。");
    }

    /// <summary>end 早于 begin、缺任一端、越界时一律拒绝。</summary>
    public static void TestQueryHeapElapsedGuards()
    {
        var h = Heap();
        h.WriteTimestamp(0, 9_000_000UL);
        h.WriteTimestamp(1, 1_000_000UL);
        h.Resolve();
        AssertTrue(!h.TryGetElapsedMilliseconds(0, 1, out _), "end<begin 应被拒绝。");
        AssertTrue(!h.TryGetElapsedMilliseconds(0, 2, out _), "未写入/未 resolve 的端应被拒绝。");
        AssertTrue(!h.TryGetElapsedMilliseconds(-1, 1, out _), "负索引应被拒绝。");
        AssertTrue(!h.TryGetElapsedMilliseconds(0, 99, out _), "越界索引应被拒绝。");
    }

    /// <summary>槽位重写后旧 resolve 结果立即失效。</summary>
    public static void TestQueryHeapRewriteInvalidatesResolve()
    {
        var h = Heap();
        h.WriteTimestamp(0, 10);
        h.WriteTimestamp(1, 20);
        AssertEqual(2, h.Resolve(), "首次应 resolve 2 个。");
        AssertEqual(2, h.ResolvedCount, "两槽位应可读。");
        AssertTrue(h.WriteTimestamp(0, 30), "重写应成功。");
        AssertTrue(!h.IsResolved(0), "重写后该槽位应回到未 resolve。");
        AssertEqual(1, h.ResolvedCount, "可读槽位数应减少。");
        AssertEqual(2, h.WrittenCount, "已写入数不应重复增加。");
        AssertEqual(1, h.Resolve(), "应只重新 resolve 1 个槽位。");
        AssertTrue(h.TryGetTimestamp(0, out ulong t) && t == 30, "应读到新 ticks。");
        AssertEqual(3, (int)h.TotalWrites, "累计写入应为 3（两次首写 + 一次重写）。");
    }

    /// <summary>ResetFrame 清空本帧槽位但保留累计统计。</summary>
    public static void TestQueryHeapResetFrame()
    {
        var h = Heap();
        h.WriteTimestamp(0, 10);
        h.WriteTimestamp(1, 20);
        h.Resolve();
        h.ResetFrame();
        AssertEqual(0, h.WrittenCount, "本帧写入数应清空。");
        AssertEqual(0, h.ResolvedCount, "本帧可读数应清空。");
        AssertTrue(!h.IsWritten(0) && !h.IsResolved(0), "槽位状态应清空。");
        AssertTrue(!h.TryGetTimestamp(0, out _), "清空后不应读出 ticks。");
        AssertEqual(2L, h.TotalWrites, "累计写入应保留。");
        AssertEqual(1, h.ResolveCount, "累计 resolve 次数应保留。");
        AssertTrue(h.WriteTimestamp(0, 40), "清空后应可继续写入。");
        AssertEqual(1, h.WrittenCount, "新帧写入数应为 1。");
        h.Dispose();
        h.Dispose();
        AssertEqual(0, h.WrittenCount, "Dispose 应可重复调用且清空槽位。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. WorldGpuTimerProfiler：构造与状态机
    // ══════════════════════════════════════════════════════════════

    /// <summary>构造守卫、初始状态与诊断初值。</summary>
    public static void TestProfilerConstructionAndGuards()
    {
        bool nullHeap = false, badCount = false;
        try { _ = new WorldGpuTimerProfiler(null!, PassCount); }
        catch (ArgumentNullException) { nullHeap = true; }
        try { _ = new WorldGpuTimerProfiler(Heap(), 0); }
        catch (ArgumentOutOfRangeException) { badCount = true; }
        AssertTrue(nullHeap && badCount, "非法构造应显式抛异常。");

        var names = new[] { "Z", "G", "L", "UI" };
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount, names);
        AssertEqual(WorldGpuTimerFrameState.Idle, p.State, "初始应为 Idle。");
        AssertEqual(PassCount, p.PassCount, "Pass 数应一致。");
        AssertEqual(PassCount * 2, p.Heap.Capacity, "查询堆容量应为 Pass×2。");
        AssertTrue(p.Diagnostics.TimestampFrequencyKnown, "频率已知应登记。");
        AssertEqual(0, p.Diagnostics.FramesRecorded, "初始帧数应为 0。");
        AssertTrue(p.Diagnostics.Describe().Contains("gpuTimer(frames=0"), "诊断文本应可解析。");

        // 名字数组短于 passCount 时应自动补齐，不抛异常。
        var p2 = new WorldGpuTimerProfiler(Heap(Freq, 8), 4, new[] { "Only" });
        AssertEqual(4, p2.PassCount, "短名字数组不应破坏构造。");
    }

    /// <summary>帧状态机严格推进，非法转移被拒绝并计数。</summary>
    public static void TestProfilerFrameStateMachine()
    {
        var cmd = new RecordingCommandList();
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        AssertTrue(!p.EndFrame(cmd), "Idle 状态不应能关帧。");
        AssertEqual(0, p.Resolve(), "Idle 状态不应能 resolve。");
        AssertTrue(p.BeginFrame(), "Idle 应能开帧。");
        AssertEqual(WorldGpuTimerFrameState.FrameOpen, p.State, "开帧后应为 FrameOpen。");
        AssertTrue(!p.BeginFrame(), "FrameOpen 状态不应重复开帧。");
        AssertEqual(0, p.Resolve(), "FrameOpen 状态不应能 resolve。");
        // Idle 关帧 / Idle resolve / 重复开帧 / FrameOpen resolve 共 4 次违规。
        AssertEqual(4, p.Diagnostics.FrameGuardViolations, "帧状态守卫违规应被精确登记。");

        for (int i = 0; i < PassCount; i++)
        {
            AssertTrue(p.BeginPass(cmd, i), "应能 begin pass " + i + "。");
            AssertTrue(p.EndPass(cmd, i), "应能 end pass " + i + "。");
        }
        AssertTrue(p.EndFrame(cmd), "应能关帧。");
        AssertEqual(WorldGpuTimerFrameState.FrameRecorded, p.State, "关帧后应为 FrameRecorded。");
        AssertTrue(!p.BeginPass(cmd, 0), "FrameRecorded 不应再录 pass。");
        AssertEqual(0, p.Resolve(), "后端无数据时 resolve 返回 0。");
        AssertEqual(WorldGpuTimerFrameState.Resolved, p.State, "resolve 后应为 Resolved。");
        AssertEqual(1, p.Diagnostics.FramesRecorded, "应登记 1 帧。");
        AssertTrue(p.BeginFrame(), "Resolved 应能开新帧。");
        AssertEqual(2, p.Diagnostics.FramesRecorded, "应登记第 2 帧。");
        AssertTrue(p.Diagnostics.Describe().Contains("queries=8"), "诊断应含 query 提交数。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 真实 query 与调试事件提交
    // ══════════════════════════════════════════════════════════════

    /// <summary>每 Pass 一对精确 slot 的 query 与成对调试事件被真实提交到命令列表。</summary>
    public static void TestProfilerSubmitsRealQueriesToCommandList()
    {
        var cmd = new RecordingCommandList();
        var names = new[] { "Z", "G", "L", "UI" };
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount, names);
        p.BeginFrame();
        for (int i = 0; i < PassCount; i++)
        {
            p.BeginPass(cmd, i);
            p.EndPass(cmd, i);
        }
        AssertEqual(PassCount * 2, cmd.TimestampQueries.Count, "应提交 Pass×2 个 query。");
        for (int i = 0; i < PassCount; i++)
        {
            AssertEqual((uint)(i * 2), cmd.TimestampQueries[i * 2], "begin slot 应为 2i。");
            AssertEqual((uint)(i * 2 + 1), cmd.TimestampQueries[i * 2 + 1], "end slot 应为 2i+1。");
        }
        AssertEqual(PassCount, cmd.DebugEvents.Count, "应打开 PassCount 个调试事件。");
        AssertEqual(PassCount, cmd.DebugEventEnds, "应关闭同样数量的调试事件。");
        for (int i = 0; i < PassCount; i++)
            AssertEqual(names[i], cmd.DebugEvents[i], "调试事件名应来自 Pass 配置。");
        AssertEqual(PassCount * 2, p.Diagnostics.QueriesSubmitted, "诊断 query 数应一致。");
        AssertEqual(PassCount, p.Diagnostics.PassesBegun, "诊断 begin 数应一致。");
        AssertEqual(PassCount, p.Diagnostics.PassesEnded, "诊断 end 数应一致。");
    }

    /// <summary>守卫拒绝时不提交任何 query，诊断计数精确。</summary>
    public static void TestProfilerGuardRejections()
    {
        var cmd = new RecordingCommandList();
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        AssertTrue(!p.BeginPass(cmd, 0), "Idle 不应录 pass。");
        p.BeginFrame();
        AssertTrue(!p.BeginPass(cmd, -1), "负索引应被拒绝。");
        AssertTrue(!p.BeginPass(cmd, PassCount), "越界索引应被拒绝。");
        AssertTrue(!p.EndPass(cmd, 0), "未 begin 不应能 end。");
        AssertTrue(p.BeginPass(cmd, 0), "合法 begin 应成功。");
        AssertTrue(!p.BeginPass(cmd, 0), "重复 begin 应被拒绝。");
        AssertTrue(p.EndPass(cmd, 0), "合法 end 应成功。");
        AssertTrue(!p.EndPass(cmd, 0), "重复 end 应被拒绝。");
        // 8 次调用中只有合法的一对 begin/end 提交 query，守卫拒绝的一律不提交。
        AssertEqual(2, cmd.TimestampQueries.Count, "只有合法的一对应提交 query。");
        AssertEqual(2, p.Diagnostics.InvalidPassIndex, "应登记 2 次非法索引。");
        AssertEqual(1, p.Diagnostics.UnexpectedBegin, "应登记 1 次重复 begin。");
        AssertEqual(2, p.Diagnostics.UnexpectedEnd, "应登记 2 次非法 end。");
        AssertEqual(1, p.Diagnostics.FrameGuardViolations, "Idle 录 pass 应登记帧守卫违规。");
    }

    /// <summary>EndFrame 补齐未闭合 Pass 的调试事件并登记违规。</summary>
    public static void TestProfilerUnclosedPassAtEndFrame()
    {
        var cmd = new RecordingCommandList();
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        p.BeginFrame();
        p.BeginPass(cmd, 1);
        AssertEqual(1, cmd.DebugEvents.Count, "应打开 1 个调试事件。");
        AssertEqual(0, cmd.DebugEventEnds, "此时不应有闭合事件。");
        AssertTrue(p.EndFrame(cmd), "仍应能关帧。");
        AssertEqual(1, cmd.DebugEventEnds, "关帧应补齐闭合事件。");
        AssertEqual(1, p.Diagnostics.UnclosedPasses, "应登记 1 个未闭合 Pass。");
        AssertEqual(WorldGpuTimerFrameState.FrameRecorded, p.State, "应推进到 FrameRecorded。");
    }

    /// <summary>后端未回填 ticks 时 resolve 返回 0 且耗时不可读（默认 virtual no-op）。</summary>
    public static void TestProfilerNoBackendDataNeverFakesGpuTime()
    {
        var cmd = new RecordingCommandList { SimulateBackend = false };
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        p.RecordFrame(cmd, _ => { });
        AssertEqual(WorldGpuTimerFrameState.Resolved, p.State, "RecordFrame 后应为 Resolved。");
        AssertEqual(PassCount * 2, cmd.TimestampQueries.Count, "query 仍应被提交。");
        AssertEqual(0, p.Heap.WrittenCount, "默认 WriteTimestamp 不应伪造 ticks。");
        AssertEqual(0, p.Heap.ResolvedCount, "无数据不应产生可读槽位。");
        AssertEqual(0, p.Diagnostics.ResolvedSlots, "诊断不应登记可读槽位。");
        for (int i = 0; i < PassCount; i++)
            AssertTrue(!p.TryGetPassGpuTimeMs(i, out double ms) && ms == 0,
                "无后端数据时不得返回任何 GPU 耗时。");
        AssertEqual(0, p.Diagnostics.AvailablePassResults, "不应登记可用结果。");
    }

    /// <summary>后端回填确定性 ticks 后，resolve 出的毫秒换算精确可读。</summary>
    public static void TestProfilerElapsedWithInjectedTimestamps()
    {
        var cmd = new RecordingCommandList { SimulateBackend = true };
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        p.RecordFrame(cmd, _ => { });
        AssertEqual(PassCount * 2, p.Heap.WrittenCount, "后端应回填 Pass×2 个 ticks。");
        AssertEqual(PassCount * 2, p.Diagnostics.ResolvedSlots, "应登记可读槽位数。");
        AssertEqual(1, p.Diagnostics.FramesResolved, "应登记 1 次有效 resolve。");
        for (int i = 0; i < PassCount; i++)
        {
            AssertTrue(p.TryGetPassGpuTimeMs(i, out double ms), "pass " + i + " 应可读耗时。");
            // begin tick = 1000 + 2i*1e6, end = begin + 1e6 → 1ms
            AssertTrue(Math.Abs(ms - 1.0) < 1e-9, "每 Pass 应精确为 1ms（TickStep/freq）。");
        }
        AssertEqual(PassCount, p.Diagnostics.AvailablePassResults, "应登记 PassCount 个可用结果。");
        AssertTrue(!p.TryGetPassGpuTimeMs(-1, out _), "负索引应被拒绝。");
        AssertTrue(!p.TryGetPassGpuTimeMs(PassCount, out _), "越界索引应被拒绝。");
        AssertTrue(p.Diagnostics.Describe().Contains("results=4"), "诊断应含可用结果数。");
    }

    /// <summary>RecordFrame 便捷入口按递增索引调用 body 并完成整帧编排。</summary>
    public static void TestProfilerRecordFrameHelper()
    {
        var cmd = new RecordingCommandList();
        var p = new WorldGpuTimerProfiler(Heap(Freq, PassCount * 2), PassCount);
        var seen = new List<int>();
        p.RecordFrame(cmd, seen.Add);
        AssertEqual(PassCount, seen.Count, "body 应被调用 PassCount 次。");
        for (int i = 0; i < PassCount; i++) AssertEqual(i, seen[i], "body 应按递增索引调用。");
        AssertEqual(1, p.Diagnostics.FramesRecorded, "应登记 1 帧。");
        AssertEqual(PassCount, p.Diagnostics.PassesBegun, "应登记 begin 数。");
        AssertEqual(PassCount, p.Diagnostics.PassesEnded, "应登记 end 数。");
        AssertEqual(WorldGpuTimerFrameState.Resolved, p.State, "应结束于 Resolved。");
        AssertEqual(0, p.Diagnostics.FrameGuardViolations,
            "正常 RecordFrame 不应触发任何帧守卫违规。");
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 管线接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>管线暴露 GPU Timer 诊断属性，未初始化时显式为 null / uninitialized。</summary>
    public static void TestPipelineExposesGpuTimerDiagnostics()
    {
        var pipeline = new WorldRenderPipeline(null!);
        AssertTrue(pipeline.GpuTimerDiagnostics == null, "未初始化时诊断应为 null。");
        AssertTrue(pipeline.GpuTimestampQueryHeap == null, "未初始化时查询堆应为 null。");
        var text = pipeline.GetDiagnosticsString();
        AssertTrue(text.Contains("GPU Timer: uninitialized"), "诊断字符串应含 GPU Timer 状态。");
        AssertTrue(text.Contains("=== WorldRenderPipeline Diagnostics ==="),
            "原有诊断头部应保持。");
    }
}
