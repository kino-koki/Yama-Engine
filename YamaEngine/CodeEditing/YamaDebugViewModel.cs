using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace YamaEngine.CodeEditing
{
    /// <summary>
    /// 统一调试绑定源（第二十九轮）。纯 C# INotifyPropertyChanged，
    /// 不引用任何 WinUI / XAML 类型，因此能在 dotnet CLI 的 CI 里真编译真测试。
    ///
    /// 把三条原本分散的信息聚到一处：
    ///  - E3 调试会话：BreakpointHit / StateChanged → 状态、命中、调用栈、
    ///    局部变量；
    ///  - 第二十九轮宿主会话：RefreshHost 读 YamaHostSessionCoordinator 的
    ///    阶段、传输类型、是否真起进程、三通道分发计数；
    ///  - E7 / E8：ApplyCameraPose / ApplyInspectorNodeCount 由宿主 Tick 后
    ///    显式喂入，不偷偷订阅跨层事件。
    ///
    /// xamlBindingApplied=false 是硬声明：XAML 文件一行未改，
    /// 这里只提供可绑定数据源，不谎报 UI 已绑定。
    /// </summary>
    public sealed class YamaDebugViewModel : INotifyPropertyChanged, IDisposable
    {
        private DebugSession? _session;
        private string _debugStateText = nameof(DebugState.Detached);
        private bool _isPaused;
        private long _breakpointHitCount;
        private int _hitLine;
        private string _hitFunction = string.Empty;
        private int _callStackCount;
        private int _localsCount;
        private string _hostPhase = nameof(YamaEngine.Editor.CodeOss.YamaHostSessionPhase.Offline);
        private string _hostTransportKind = string.Empty;
        private bool _hostRealProcessLaunched;
        private long _hostHandledDap;
        private long _hostHandledInspector;
        private long _hostHandledCamera;
        private string _cameraPoseJson = string.Empty;
        private int _inspectorNodeCount;
        private long _refreshCount;

        public event PropertyChangedEventHandler? PropertyChanged;

        public YamaDebugViewModel(DebugSession? session = null) => Attach(session);

        public void Attach(DebugSession? session)
        {
            Unsubscribe();
            _session = session;
            if (_session == null) return;
            _session.BreakpointHit += OnBreakpointHit;
            _session.StateChanged += OnStateChanged;
            OnStateChanged(_session, _session.State);
        }

        private void Unsubscribe()
        {
            if (_session == null) return;
            _session.BreakpointHit -= OnBreakpointHit;
            _session.StateChanged -= OnStateChanged;
        }

        private void OnBreakpointHit(object? sender, EventArgs e)
        {
            var s = _session;
            if (s == null) return;
            _breakpointHitCount++;
            _hitLine = s.CurrentLine;
            var frames = s.GetCallStack();
            _callStackCount = frames.Count;
            _hitFunction = frames.Count > 0 ? (frames[0].Function ?? string.Empty) : string.Empty;
            _localsCount = s.GetLocalVariables().Count;
            Raise(nameof(BreakpointHitCount)); Raise(nameof(HitLine));
            Raise(nameof(HitFunction)); Raise(nameof(CallStackCount));
            Raise(nameof(LocalsCount));
        }

        private void OnStateChanged(object? sender, DebugState state)
        {
            _debugStateText = state.ToString();
            _isPaused = state == DebugState.Paused;
            Raise(nameof(DebugStateText)); Raise(nameof(IsPaused));
        }

        /// <summary>由宿主帧循环显式调用，不隐式订阅跨层事件。</summary>
        public void RefreshHost(YamaEngine.Editor.CodeOss.YamaHostSessionCoordinator host)
        {
            if (host == null) throw new ArgumentNullException(nameof(host));
            var snap = host.SnapshotState();
            _hostPhase = snap.Phase;
            _hostTransportKind = snap.TransportKind;
            _hostRealProcessLaunched = snap.RealProcessLaunched;
            _hostHandledDap = snap.HandledDap;
            _hostHandledInspector = snap.HandledInspector;
            _hostHandledCamera = snap.HandledCamera;
            _refreshCount++;
            Raise(nameof(HostPhase)); Raise(nameof(HostTransportKind));
            Raise(nameof(HostRealProcessLaunched)); Raise(nameof(HostHandledDap));
            Raise(nameof(HostHandledInspector)); Raise(nameof(HostHandledCamera));
            Raise(nameof(RefreshCount));
        }

        public void ApplyCameraPose(string poseJson)
        {
            _cameraPoseJson = poseJson ?? string.Empty;
            Raise(nameof(CameraPoseJson));
        }

        public void ApplyInspectorNodeCount(int count)
        {
            _inspectorNodeCount = count;
            Raise(nameof(InspectorNodeCount));
        }

        /// <summary>统一导出，便于契约/日志/未来 XAML 绑定层复用。</summary>
        public string ToJson() => JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["debugState"] = DebugStateText, ["isPaused"] = IsPaused,
            ["breakpointHitCount"] = BreakpointHitCount, ["hitLine"] = HitLine,
            ["hitFunction"] = HitFunction, ["callStackCount"] = CallStackCount,
            ["localsCount"] = LocalsCount,
            ["hostPhase"] = HostPhase, ["hostTransportKind"] = HostTransportKind,
            ["hostRealProcessLaunched"] = HostRealProcessLaunched,
            ["hostHandledDap"] = HostHandledDap,
            ["hostHandledInspector"] = HostHandledInspector,
            ["hostHandledCamera"] = HostHandledCamera,
            ["cameraPoseJson"] = CameraPoseJson,
            ["inspectorNodeCount"] = InspectorNodeCount,
            ["refreshCount"] = RefreshCount,
            ["xamlBindingApplied"] = false
        });

        private void Raise([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void Dispose() { Unsubscribe(); _session = null; }

        public string DebugStateText => _debugStateText;
        public bool IsPaused => _isPaused;
        public long BreakpointHitCount => _breakpointHitCount;
        public int HitLine => _hitLine;
        public string HitFunction => _hitFunction;
        public int CallStackCount => _callStackCount;
        public int LocalsCount => _localsCount;
        public string HostPhase => _hostPhase;
        public string HostTransportKind => _hostTransportKind;
        public bool HostRealProcessLaunched => _hostRealProcessLaunched;
        public long HostHandledDap => _hostHandledDap;
        public long HostHandledInspector => _hostHandledInspector;
        public long HostHandledCamera => _hostHandledCamera;
        public string CameraPoseJson => _cameraPoseJson;
        public int InspectorNodeCount => _inspectorNodeCount;
        public long RefreshCount => _refreshCount;
        public bool XamlBindingApplied => false;
    }
}
