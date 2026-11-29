using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YamaEngine.Editor.CodeOss
{
    /// <summary>宿主会话状态（第二十九轮）。7 个状态，转移表确定性、不查时钟。</summary>
    public enum YamaHostSessionPhase
    {
        Offline, Launching, Connecting, Running, Paused, Stopping, Faulted
    }

    /// <summary>一对双工流：宿主读 inbound、写 outbound。</summary>
    public sealed class YamaHostStreams
    {
        private readonly Stream _inbound;
        private readonly Stream _outbound;

        public YamaHostStreams(Stream inbound, Stream outbound)
        {
            _inbound = inbound ?? throw new ArgumentNullException(nameof(inbound));
            _outbound = outbound ?? throw new ArgumentNullException(nameof(outbound));
            if (!_inbound.CanRead) throw new ArgumentException("inbound 不可读", nameof(inbound));
            if (!_outbound.CanWrite) throw new ArgumentException("outbound 不可写", nameof(outbound));
        }

        /// <summary>宿主侧通道：读运行时来的帧、写发给运行时的帧。</summary>
        public YamaDebugFrameChannel CreateHostChannel() => new YamaDebugFrameChannel(_inbound, _outbound);

        /// <summary>对端（运行时/测试注入）通道：读宿主写的、写宿主读的。</summary>
        public YamaDebugFrameChannel CreatePeerChannel() => new YamaDebugFrameChannel(_outbound, _inbound);
    }

    /// <summary>
    /// 可注入传输工厂（第二十九轮）。CI 注入内存 Stream 假实现，
    /// 真机注入 Process.Start + NamedPipeClientStream 的真实现。
    /// LaunchesRealProcess 是硬声明：假工厂必须返回 false，
    /// 让「没起真实子进程」成为可观测断言而不是注释。
    /// </summary>
    public interface IYamaHostTransportFactory
    {
        string Kind { get; }
        bool LaunchesRealProcess { get; }
        YamaHostStreams Connect(string endpointId);
    }

    /// <summary>内存双工工厂：每个 endpointId 一对 MemoryStream，零进程、零管道。</summary>
    public sealed class YamaMemoryTransportFactory : IYamaHostTransportFactory
    {
        private readonly Dictionary<string, YamaHostStreams> _streams = new(StringComparer.Ordinal);

        public string Kind => "in-memory";
        public bool LaunchesRealProcess => false;
        public int Connections => _streams.Count;
        public IReadOnlyCollection<string> EndpointIds => _streams.Keys;

        public YamaHostStreams Connect(string endpointId)
        {
            if (string.IsNullOrWhiteSpace(endpointId))
                throw new ArgumentException("endpointId 不能为空", nameof(endpointId));
            if (_streams.TryGetValue(endpointId, out var existing)) return existing;
            var toRuntime = new MemoryStream();   // 宿主写，运行时读
            var toHost = new MemoryStream();      // 运行时写，宿主读
            var pair = new YamaHostStreams(toHost, toRuntime);
            _streams.Add(endpointId, pair);
            return pair;
        }
    }

    /// <summary>可回放的会话状态（只覆盖编排层自身，不谎报端点内部计数已回放）。</summary>
    public sealed class YamaHostSessionSnapshot
    {
        public string Phase { get; init; } = nameof(YamaHostSessionPhase.Offline);
        public string TransportKind { get; init; } = "in-memory";
        public bool RealProcessLaunched { get; init; }
        public long HandledDap { get; init; }
        public long HandledInspector { get; init; }
        public long HandledCamera { get; init; }
        public long FailedTransitions { get; init; }
        public long SkippedTicksWhilePaused { get; init; }
        public string LastError { get; init; } = string.Empty;

        public string ToJson() => JsonSerializer.Serialize(this);
        public static YamaHostSessionSnapshot FromJson(string json)
            => JsonSerializer.Deserialize<YamaHostSessionSnapshot>(json)
               ?? throw new InvalidDataException("快照反序列化为 null");
    }

    /// <summary>
    /// 单一宿主会话编排器（第二十九轮）。把第二十六轮 DAP 适配器、
    /// 第二十七轮 E8 远程检查器、第二十八轮 E7 相机同步三个独立端点，
    /// 串成一条有生命周期、有优先级、可观测、可回放的会话。
    ///
    /// 三件硬要求：
    ///  1. **确定性状态机**：合法转移用 switch 白名单，不用 Dictionary
    ///     遍历顺序；非法转移 → Faulted + FailedTransitions++ +
    ///     LastError 非空，不吞、不静默留在旧状态。
    ///  2. **统一 Tick**：只在 Running 分发，优先级 DAP &gt; Inspector &gt;
    ///     Camera；Paused 时物理冻结（只计 SkippedTicksWhilePaused）。
    ///  3. **不谎报**：RealProcessLaunched 直接来自注入工厂；
    ///     内存工厂恒 false。真机注入真工厂前，跨进程会话不算成立。
    ///
    /// 边界：不改前三个端点文件一个字；快照只回放编排层自身状态与分发
    /// 计数，DAP/Inspector/Camera 端点内部的累计计数是会话内累积，
    /// 不纳入回放，文档如实标注。
    /// </summary>
    public sealed class YamaHostSessionCoordinator
    {
        public const string EndpointDap = "dap";
        public const string EndpointInspector = "inspector";
        public const string EndpointCamera = "camera";

        private readonly IYamaHostTransportFactory _factory;
        private YamaHostSessionPhase _phase = YamaHostSessionPhase.Offline;
        private YamaDebugFrameChannel? _dapChannel;
        private YamaDebugFrameChannel? _inspectorChannel;
        private YamaDebugFrameChannel? _cameraChannel;

        public YamaHostSessionCoordinator(IYamaHostTransportFactory factory)
            => _factory = factory ?? throw new ArgumentNullException(nameof(factory));

        public YamaHostSessionPhase Phase => _phase;
        public string TransportKind => _factory.Kind;
        public bool RealProcessLaunched => _factory.LaunchesRealProcess;
        public long HandledDap { get; private set; }
        public long HandledInspector { get; private set; }
        public long HandledCamera { get; private set; }
        public long FailedTransitions { get; private set; }
        public long SkippedTicksWhilePaused { get; private set; }
        public string LastError { get; private set; } = string.Empty;
        public bool IsConnected => _dapChannel != null;

        public YamaDebugSessionAdapter? DapAdapter { get; private set; }
        public YamaRemoteInspectorServer? InspectorServer { get; private set; }
        public YamaCameraSyncEndpoint? CameraEndpoint { get; private set; }

        /// <summary>对端注入通道：测试/运行时侧用它往宿主发帧。</summary>
        public YamaDebugFrameChannel? PeerChannel(string endpointId)
        {
            var f = _factory as YamaMemoryTransportFactory;
            if (f == null) return null;
            foreach (var id in f.EndpointIds)
                if (id == endpointId) return f.Connect(id).CreatePeerChannel();
            return null;
        }

        private static bool IsLegal(YamaHostSessionPhase from, YamaHostSessionPhase to)
        {
            switch (from)
            {
                case YamaHostSessionPhase.Offline:
                    return to == YamaHostSessionPhase.Launching;
                case YamaHostSessionPhase.Launching:
                    return to == YamaHostSessionPhase.Connecting || to == YamaHostSessionPhase.Faulted;
                case YamaHostSessionPhase.Connecting:
                    return to == YamaHostSessionPhase.Running || to == YamaHostSessionPhase.Faulted;
                case YamaHostSessionPhase.Running:
                    return to == YamaHostSessionPhase.Paused
                        || to == YamaHostSessionPhase.Stopping
                        || to == YamaHostSessionPhase.Faulted;
                case YamaHostSessionPhase.Paused:
                    return to == YamaHostSessionPhase.Running
                        || to == YamaHostSessionPhase.Stopping
                        || to == YamaHostSessionPhase.Faulted;
                case YamaHostSessionPhase.Stopping:
                    return to == YamaHostSessionPhase.Offline || to == YamaHostSessionPhase.Faulted;
                case YamaHostSessionPhase.Faulted:
                    return to == YamaHostSessionPhase.Offline;
                default: return false;
            }
        }

        private bool Transition(YamaHostSessionPhase to)
        {
            if (IsLegal(_phase, to)) { _phase = to; return true; }
            FailedTransitions++;
            LastError = "非法状态转移: " + _phase + " -> " + to;
            _phase = YamaHostSessionPhase.Faulted;
            return false;
        }

        /// <summary>启动会话：建三条通道 + 三个端点实例，走 Launching→Connecting→Running。</summary>
        public bool Start()
        {
            if (_phase != YamaHostSessionPhase.Offline)
                return Transition(YamaHostSessionPhase.Launching);  // 非法起点 → Faulted
            if (!Transition(YamaHostSessionPhase.Launching)) return false;
            try
            {
                _dapChannel = _factory.Connect(EndpointDap).CreateHostChannel();
                _inspectorChannel = _factory.Connect(EndpointInspector).CreateHostChannel();
                _cameraChannel = _factory.Connect(EndpointCamera).CreateHostChannel();
                DapAdapter = new YamaDebugSessionAdapter(new YamaEngine.CodeEditing.DebugSession());
                InspectorServer = new YamaRemoteInspectorServer(new YamaInspectorStore());
                CameraEndpoint = new YamaCameraSyncEndpoint(new YamaCameraSyncLink());
            }
            catch (Exception ex)
            {
                LastError = "连接失败: " + ex.Message;
                _phase = YamaHostSessionPhase.Faulted;
                return false;
            }
            if (!Transition(YamaHostSessionPhase.Connecting)) return false;
            return Transition(YamaHostSessionPhase.Running);
        }

        public bool Pause() => Transition(YamaHostSessionPhase.Paused);
        public bool Resume() => Transition(YamaHostSessionPhase.Running);

        public bool Stop()
        {
            if (!Transition(YamaHostSessionPhase.Stopping)) return false;
            return Transition(YamaHostSessionPhase.Offline);
        }

        public bool Reset() => Transition(YamaHostSessionPhase.Offline);

        /// <summary>一次宿主帧：按 DAP → Inspector → Camera 优先级各取一帧，返回处理总数。</summary>
        public int Tick()
        {
            if (_phase != YamaHostSessionPhase.Running)
            {
                if (_phase == YamaHostSessionPhase.Paused) SkippedTicksWhilePaused++;
                return 0;
            }
            int handled = 0;
            if (_dapChannel != null && DapAdapter != null)
            {
                string? req = _dapChannel.Receive();
                if (req != null)
                {
                    _dapChannel.Send(DapAdapter.Handle(req));
                    HandledDap++; handled++;
                }
            }
            if (_inspectorChannel != null && InspectorServer != null
                && InspectorServer.ServeOne(_inspectorChannel))
            {
                HandledInspector++; handled++;
            }
            if (_cameraChannel != null && CameraEndpoint != null
                && CameraEndpoint.ServeOne(_cameraChannel))
            {
                HandledCamera++; handled++;
            }
            return handled;
        }

        public YamaHostSessionSnapshot SnapshotState() => new YamaHostSessionSnapshot
        {
            Phase = _phase.ToString(), TransportKind = TransportKind,
            RealProcessLaunched = RealProcessLaunched,
            HandledDap = HandledDap, HandledInspector = HandledInspector,
            HandledCamera = HandledCamera, FailedTransitions = FailedTransitions,
            SkippedTicksWhilePaused = SkippedTicksWhilePaused, LastError = LastError
        };

        public void RestoreState(YamaHostSessionSnapshot s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            if (!Enum.TryParse<YamaHostSessionPhase>(s.Phase, out var parsed))
                throw new InvalidDataException("未知会话状态: " + s.Phase);
            _phase = parsed;
            HandledDap = s.HandledDap; HandledInspector = s.HandledInspector;
            HandledCamera = s.HandledCamera; FailedTransitions = s.FailedTransitions;
            SkippedTicksWhilePaused = s.SkippedTicksWhilePaused; LastError = s.LastError;
        }
    }
}
