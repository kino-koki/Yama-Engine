using System;
using System.Collections.Generic;
using YamaEngine.CodeEditing;

namespace YamaEngine.Scripting.Abi
{
    /// <summary>
    /// 运行时脚本宿主：把 YamaScriptBindingLoadResult 真正接进帧循环。
    ///
    /// 第二十三轮做到「项目契约 → 声明 → ScriptBinding」，但结果集没有任何
    /// 帧循环消费。本类补齐这一层，并由 EngineSystems.Tick 每帧显式调用，
    /// 不是又一个「文件存在但没人调用」的类。
    ///
    /// 诚实边界（不谎报）：
    ///  - 声明式绑定没有可执行 YAMA 源码，这里的断点是**帧级**断点：
    ///    sourcePath 是声明文件路径、line 是约定帧行 FrameLine=1，
    ///    不是 PDB 源码行映射，不是源码级调试。
    ///  - DispatchProcess 与 DispatchPhysics 同帧调用，不是固定步长物理时钟。
    ///  - 不是 VM、不是 DSL 解释器、不执行脚本字节码。
    ///  - 单个脚本抛错由既有 LifecycleDispatcher 隔离，不中断整帧循环，
    ///    但异常会完整暴露在 LifecycleErrors / Errors 里，不吞。
    ///  - 调试暂停（State=Paused）期间每帧仍过 OnBeforeFrame 并计入
    ///    DebugPausedFrames，与 DebugSession "Paused 即不执行" 的契约对齐。
    /// </summary>
    public sealed class YamaScriptHost
    {
        /// <summary>约定帧行：声明文件不是可执行源码，没有 PDB 行映射。</summary>
        public const int FrameLine = 1;

        private readonly LifecycleDispatcher _lifecycle = new LifecycleDispatcher();
        private readonly List<ScriptBinding> _bindings = new List<ScriptBinding>();
        private readonly List<object> _instances = new List<object>();
        private readonly List<string> _sources = new List<string>();
        private readonly List<string> _errors = new List<string>();
        private DebugSession? _debug;
        private int _reportedLifecycleErrors;

        public bool IsAttached => _instances.Count > 0;
        public int AttachedScriptCount => _instances.Count;
        public int RegisteredLifecycleCount => _lifecycle.Count;
        public long FramesDriven { get; private set; }
        public long ProcessInvocations { get; private set; }
        public long PhysicsInvocations { get; private set; }
        public long PausedFrames { get; private set; }
        public long DebugPausedFrames { get; private set; }
        public long DestroyInvocations { get; private set; }
        public IReadOnlyList<ScriptBinding> Bindings => _bindings.AsReadOnly();
        public IReadOnlyList<object> Instances => _instances.AsReadOnly();
        public IReadOnlyList<string> Sources => _sources.AsReadOnly();
        public IReadOnlyList<string> Errors => _errors.AsReadOnly();
        public IReadOnlyList<Exception> LifecycleErrors => _lifecycle.Errors;
        public DebugSession? Debug => _debug;

        /// <summary>
        /// 接管一次项目加载结果。结果不干净（IsClean=false）直接拒绝 attach，
        /// 并把全部原因显式记进 Errors —— fail-closed，不产出半吊子状态。
        /// </summary>
        public bool Attach(YamaScriptBindingLoadResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));
            if (!result.IsClean)
            {
                foreach (var reason in result.Errors)
                    _errors.Add("拒绝 attach（加载结果不干净）: " + reason);
                return false;
            }
            ResetState();   // 保留已附加的调试会话，只清脚本状态
            foreach (var binding in result.Bindings) _bindings.Add(binding);
            foreach (var instance in result.Instances) _instances.Add(instance);
            foreach (var path in result.LoadedFiles) _sources.Add(path);
            foreach (var instance in _instances)
                if (instance is IScriptLifecycle lifecycle) _lifecycle.Register(lifecycle);
            _lifecycle.DispatchReady();   // 对齐 Godot 3 的 _ready，只派发一次
            CollectLifecycleErrors();
            return true;
        }

        public void AttachDebugSession(DebugSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            _debug = session;
        }

        public void DetachDebugSession() { _debug = null; }

        /// <summary>
        /// 由 EngineSystems.Tick 每帧调用。断点命中即阻止本帧脚本执行，
        /// 直到调试会话 Continue()；引擎暂停时只累计 PausedFrames。
        /// </summary>
        public void Tick(double deltaSeconds, bool paused = false)
        {
            FramesDriven++;
            if (!IsAttached) return;
            if (paused) { PausedFrames++; return; }

            string source = _sources.Count > 0 ? _sources[0] : string.Empty;
            object? instance = _instances.Count > 0 ? _instances[0] : null;

            // 与 DebugSession 原设计对齐：OnBeforeFrame 在 Paused 时直接返回
            // true（"已暂停, 不执行"）。Running 命中首帧会置 Paused；后续帧必须
            // 仍以 Paused 进入同一钩子被阻止，DebugPausedFrames 才能如实累计
            // "调试暂停期间跳过脚本的帧数"。只在 Running 时调用会让暂停后的
            // 帧静默跳过脚本却不计入统计，语义与断点契约不一致。
            if (_debug != null && (_debug.State == DebugState.Running
                                || _debug.State == DebugState.Paused))
            {
                if (_debug.OnBeforeFrame(source, FrameLine, instance))
                {
                    DebugPausedFrames++;
                    return;
                }
            }

            ProcessInvocations += _lifecycle.DispatchProcess(deltaSeconds);
            PhysicsInvocations += _lifecycle.DispatchPhysics(deltaSeconds);
            CollectLifecycleErrors();

            if (_debug != null && _debug.State == DebugState.Running)
                _debug.OnAfterFrame(source, FrameLine, instance);
        }

        /// <summary>卸载：派发 _destroy、清空状态、断开调试会话。</summary>
        public void Detach()
        {
            DestroyInvocations += _lifecycle.DispatchDestroy();
            CollectLifecycleErrors();
            foreach (var instance in _instances)
                if (instance is IScriptLifecycle lifecycle) _lifecycle.Unregister(lifecycle);
            _bindings.Clear();
            _instances.Clear();
            _sources.Clear();
            _debug = null;
        }

        private void ResetState()
        {
            foreach (var instance in _instances)
                if (instance is IScriptLifecycle lifecycle) _lifecycle.Unregister(lifecycle);
            _bindings.Clear();
            _instances.Clear();
            _sources.Clear();
            _errors.Clear();
        }

        private void CollectLifecycleErrors()
        {
            var snapshot = _lifecycle.Errors;
            for (int i = _reportedLifecycleErrors; i < snapshot.Count; i++)
                _errors.Add("生命周期脚本异常: " + snapshot[i].Message);
            _reportedLifecycleErrors = snapshot.Count;
        }
    }
}
