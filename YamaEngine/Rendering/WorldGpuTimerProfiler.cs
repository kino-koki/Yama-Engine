// WorldGpuTimerProfiler.cs — 世界渲染管线的 GPU 时间戳查询编排层
//
// 背景：WorldRenderPipeline 里 CreateGPUTimer / BeginGPUTimer / EndGPUTimer 三个方法
// 全是注释空壳（"在真实实现中创建 Timestamp Query Heap" / "插入 Begin Timestamp Query"）；
// RHITimestampQueryHeap 也只是个只有 Capacity 的空壳；ExecuteManualPasses 用
// Stopwatch 测 pass 调度耗时却写进 stats.GPUTimeMs，注释里也承认 RHI 层暂无
// GPU Timestamp Query 抽象。于是"GPU 时间"既没有查询录制，也没有 resolve/读取。
//
// 本模块把三处空壳做成真实、可回归的编排闭环：
//   * RHICommandList.WriteTimestamp(heap, queryIndex)：后端可扩展的 query 录制点
//     （默认不写入任何时间戳，不伪造 GPU 时间）；
//   * RHITimestampQueryHeap：按 slot 记录写入/resolve 状态、时钟频率与毫秒换算；
//   * WorldGpuTimerProfiler：帧状态机 + 每 Pass 一对 begin/end query + 严格守卫
//     + resolve + 可观察诊断。
//
// 口径：这是 CPU 侧的查询编排与状态管理，不是 GPU 时间测量。只有后端重写
// WriteTimestamp 并回填 resolve 后的 ticks、且频率已注入时，TryGetPassGpuTimeMs
// 才返回真实换算值；否则一律返回 false。Stopwatch 调度耗时与 GPU query 时间是
// 两套独立口径，不再混用。
using System;
using System.Globalization;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>GPU 计时编排的帧状态。</summary>
    public enum WorldGpuTimerFrameState
    {
        /// <summary>未开始帧（或已 Dispose）。</summary>
        Idle,
        /// <summary>帧已打开，可录制 Pass query。</summary>
        FrameOpen,
        /// <summary>本帧 query 录制完毕，等待 resolve。</summary>
        FrameRecorded,
        /// <summary>已 resolve，结果可读。</summary>
        Resolved
    }

    /// <summary>GPU 计时编排的可观察诊断（不是性能测量）。</summary>
    public sealed class WorldGpuTimerDiagnostics
    {
        public int FramesRecorded { get; internal set; }
        public int FramesResolved { get; internal set; }
        public int PassesBegun { get; internal set; }
        public int PassesEnded { get; internal set; }
        public int QueriesSubmitted { get; internal set; }
        public int ResolvedSlots { get; internal set; }
        public int AvailablePassResults { get; internal set; }
        public int InvalidPassIndex { get; internal set; }
        public int UnexpectedBegin { get; internal set; }
        public int UnexpectedEnd { get; internal set; }
        public int UnclosedPasses { get; internal set; }
        public int FrameGuardViolations { get; internal set; }
        public int PassCount { get; internal set; }
        public int HeapCapacity { get; internal set; }
        public bool TimestampFrequencyKnown { get; internal set; }

        public string Describe()
        {
            return "gpuTimer(frames=" + FramesRecorded.ToString(CultureInfo.InvariantCulture) +
                   " resolved=" + FramesResolved.ToString(CultureInfo.InvariantCulture) +
                   " passes(begin/end)=" + PassesBegun.ToString(CultureInfo.InvariantCulture) + "/" +
                   PassesEnded.ToString(CultureInfo.InvariantCulture) +
                   " queries=" + QueriesSubmitted.ToString(CultureInfo.InvariantCulture) +
                   " resolvedSlots=" + ResolvedSlots.ToString(CultureInfo.InvariantCulture) +
                   " results=" + AvailablePassResults.ToString(CultureInfo.InvariantCulture) +
                   " guards(invalid/unexpectedBegin/unexpectedEnd/unclosed/frame)=" +
                   InvalidPassIndex.ToString(CultureInfo.InvariantCulture) + "/" +
                   UnexpectedBegin.ToString(CultureInfo.InvariantCulture) + "/" +
                   UnexpectedEnd.ToString(CultureInfo.InvariantCulture) + "/" +
                   UnclosedPasses.ToString(CultureInfo.InvariantCulture) + "/" +
                   FrameGuardViolations.ToString(CultureInfo.InvariantCulture) +
                   " freqKnown=" + (TimestampFrequencyKnown ? "1" : "0") + ")";
        }
    }

    /// <summary>
    /// 每帧的 GPU 时间戳 query 编排器：一个 Pass 对应一对 query slot（begin/end），
    /// 帧状态机严格约束录制顺序，resolve 之后才允许读取耗时。
    /// 纯 CPU 确定性，不持有 RHIDevice，不主动伪造任何 GPU 时间戳。
    /// </summary>
    public sealed class WorldGpuTimerProfiler
    {
        private readonly RHITimestampQueryHeap _heap;
        private readonly int _passCount;
        private readonly string[] _passNames;
        private readonly bool[] _passBegun;
        private readonly WorldGpuTimerDiagnostics _diagnostics = new();
        private WorldGpuTimerFrameState _state = WorldGpuTimerFrameState.Idle;

        /// <summary>当前帧状态。</summary>
        public WorldGpuTimerFrameState State => _state;
        /// <summary>底层查询堆（供后端回填 resolve 后的 ticks、供回归注入确定性数据）。</summary>
        public RHITimestampQueryHeap Heap => _heap;
        /// <summary>Pass 数量（每 Pass 一对 query）。</summary>
        public int PassCount => _passCount;
        /// <summary>诊断。</summary>
        public WorldGpuTimerDiagnostics Diagnostics => _diagnostics;

        public WorldGpuTimerProfiler(RHITimestampQueryHeap heap, int passCount, string[]? passNames = null)
        {
            _heap = heap ?? throw new ArgumentNullException(nameof(heap));
            if (passCount <= 0) throw new ArgumentOutOfRangeException(nameof(passCount));
            _passCount = passCount;
            _passNames = passNames ?? new string[passCount];
            if (_passNames.Length < passCount)
            {
                var grown = new string[passCount];
                Array.Copy(_passNames, grown, _passNames.Length);
                _passNames = grown;
            }
            _passBegun = new bool[passCount];
            _diagnostics.PassCount = passCount;
            _diagnostics.HeapCapacity = heap.Capacity;
            _diagnostics.TimestampFrequencyKnown = heap.TimestampFrequency != 0;
        }

        private int BeginSlot(int passIndex) => passIndex * 2;
        private int EndSlot(int passIndex) => passIndex * 2 + 1;

        private bool GuardIndex(int passIndex)
        {
            if (passIndex >= 0 && passIndex < _passCount) return true;
            _diagnostics.InvalidPassIndex++;
            return false;
        }

        private bool GuardState(WorldGpuTimerFrameState expected)
        {
            if (_state == expected) return true;
            _diagnostics.FrameGuardViolations++;
            return false;
        }

        /// <summary>
        /// 打开一帧：清空查询堆上一帧数据并重置各 Pass 状态。
        /// 只有 Idle / Resolved 状态允许开新帧。
        /// </summary>
        public bool BeginFrame()
        {
            if (_state != WorldGpuTimerFrameState.Idle &&
                _state != WorldGpuTimerFrameState.Resolved)
            {
                _diagnostics.FrameGuardViolations++;
                return false;
            }
            _heap.ResetFrame();
            Array.Clear(_passBegun, 0, _passBegun.Length);
            _state = WorldGpuTimerFrameState.FrameOpen;
            _diagnostics.FramesRecorded++;
            return true;
        }

        /// <summary>
        /// 录制一个 Pass 的 begin 时间戳：提交 query 到命令列表并打开调试事件区间。
        /// 返回 false 表示守卫拒绝（非法索引 / 重复 begin / 帧状态不符），不提交任何 query。
        /// </summary>
        public bool BeginPass(RHICommandList cmd, int passIndex)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (!GuardIndex(passIndex) || !GuardState(WorldGpuTimerFrameState.FrameOpen))
                return false;
            if (_passBegun[passIndex])
            {
                _diagnostics.UnexpectedBegin++;
                return false;
            }
            _passBegun[passIndex] = true;
            cmd.BeginDebugEvent(_passNames[passIndex] ?? ("Pass" + passIndex.ToString(CultureInfo.InvariantCulture)));
            cmd.WriteTimestamp(_heap, (uint)BeginSlot(passIndex));
            _diagnostics.QueriesSubmitted++;
            _diagnostics.PassesBegun++;
            return true;
        }

        /// <summary>
        /// 录制一个 Pass 的 end 时间戳：提交 query 并关闭调试事件区间。
        /// 返回 false 表示守卫拒绝（非法索引 / 未 begin / 帧状态不符）。
        /// </summary>
        public bool EndPass(RHICommandList cmd, int passIndex)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (!GuardIndex(passIndex) || !GuardState(WorldGpuTimerFrameState.FrameOpen))
                return false;
            if (!_passBegun[passIndex])
            {
                _diagnostics.UnexpectedEnd++;
                return false;
            }
            cmd.WriteTimestamp(_heap, (uint)EndSlot(passIndex));
            cmd.EndDebugEvent();
            _passBegun[passIndex] = false;
            _diagnostics.QueriesSubmitted++;
            _diagnostics.PassesEnded++;
            return true;
        }

        /// <summary>
        /// 关闭本帧：不允许仍有未闭合的 Pass 区间（有则补齐调试事件并登记违规）。
        /// 成功后状态变为 FrameRecorded，等待 Resolve。
        /// </summary>
        public bool EndFrame(RHICommandList cmd)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (!GuardState(WorldGpuTimerFrameState.FrameOpen)) return false;
            for (int i = 0; i < _passCount; i++)
            {
                if (_passBegun[i])
                {
                    cmd.EndDebugEvent();
                    _passBegun[i] = false;
                    _diagnostics.UnclosedPasses++;
                }
            }
            _state = WorldGpuTimerFrameState.FrameRecorded;
            return true;
        }

        /// <summary>
        /// resolve 本帧 query：把已写入的槽位标记为可读。
        /// 返回本次新 resolve 的槽位数；未 resolve 任何数据时返回 0，不伪造结果。
        /// 允许在 FrameRecorded / Resolved 状态下调用（幂等）。
        /// </summary>
        public int Resolve()
        {
            if (_state != WorldGpuTimerFrameState.FrameRecorded &&
                _state != WorldGpuTimerFrameState.Resolved)
            {
                _diagnostics.FrameGuardViolations++;
                return 0;
            }
            int n = _heap.Resolve();
            _state = WorldGpuTimerFrameState.Resolved;
            _diagnostics.ResolvedSlots += n;
            if (n > 0) _diagnostics.FramesResolved++;
            return n;
        }

        /// <summary>
        /// 读取某 Pass 的真实 GPU 耗时（毫秒）。只在帧已 resolve、索引合法、且
        /// 查询堆已有可读时间戳与时钟频率时返回 true；否则返回 false 且不猜测。
        /// </summary>
        public bool TryGetPassGpuTimeMs(int passIndex, out double milliseconds)
        {
            milliseconds = 0;
            if (passIndex < 0 || passIndex >= _passCount) return false;
            if (_state != WorldGpuTimerFrameState.Resolved) return false;
            bool ok = _heap.TryGetElapsedMilliseconds(BeginSlot(passIndex), EndSlot(passIndex),
                out milliseconds);
            if (ok) _diagnostics.AvailablePassResults++;
            return ok;
        }

        /// <summary>
        /// 便捷入口：录制一整帧的 Pass 区间（供纯 CPU 编排回归与集成路径使用）。
        /// body 按 passIndex 递增调用；不注入任何 GPU 时间戳。
        /// </summary>
        public void RecordFrame(RHICommandList cmd, Action<int> body)
        {
            if (body == null) throw new ArgumentNullException(nameof(body));
            if (!BeginFrame()) return;
            for (int i = 0; i < _passCount; i++)
            {
                if (!BeginPass(cmd, i)) continue;
                body(i);
                EndPass(cmd, i);
            }
            EndFrame(cmd);
            Resolve();
        }
    }
}
