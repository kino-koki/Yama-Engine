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
    ///  - 第二十五轮：OnPhysics 改由 FixedStepClock 按固定步长派发（唯一入口），
    ///    OnProcess 仍每帧一次；这是**调度层**固定步长，不是物理求解器精度。
    ///  - 不是 VM、不是 DSL 解释器、不执行脚本字节码。
    ///  - 单个脚本抛错由既有 LifecycleDispatcher 隔离，不中断整帧循环，
    ///    但异常会完整暴露在 LifecycleErrors / Errors 里，不吞。
    ///  - 调试暂停（State=Paused）期间每帧仍过 OnBeforeFrame 并计入
    ///    DebugPausedFrames，与 DebugSession "Paused 即不执行" 的契约对齐。
    ///  - 调试暂停 / 引擎暂停的帧在 return 前**不调用 FixedStep.Advance**，
    ///    即物理时间冻结；AccumulatorSeconds 不增长、TotalSteps 不增长。
    ///    注意：这只冻结脚本侧时钟，不改变 EngineSystems.IsPaused，
    ///    PhysicsScene.Update 仍按帧执行（且是传空 transforms 的 stub）。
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
        /// <summary>脚本 _physics_process 的唯一时间源（第二十五轮指定）。</summary>
        public FixedStepClock FixedStep { get; } = new FixedStepClock();
        private DebugSession? _debug;
        private int _reportedLifecycleErrors;

        public bool IsAttached => _instances.Count > 0;
        public int AttachedScriptCount => _instances.Count;
        public int RegisteredLifecycleCount => _lifecycle.Count;
        public long FramesDriven { get; private set; }
        public long ProcessInvocations { get; private set; }
        /// <summary>OnPhysics 成功派发次数 = 固定步累计执行次数（第二十五轮语义）。</summary>
        public long PhysicsInvocations { get; private set; }
        /// <summary>本帧确实派发了至少 1 个固定物理步的帧数。</summary>
        public long PhysicsTicksWithSteps { get; private set; }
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
            FixedStep.Reset();  // 新的一次挂载从零累计，不继承上一轮余量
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

            // 第二十五轮：物理不再「每帧一次」，而是按固定步长累加器派发。
            // 每步传入同一个 FixedDeltaTime（不是本帧 delta），对齐 Godot 3
            // 的 _physics_process(delta)。断点/引擎暂停的帧已提前 return，
            // 不会走到这里 —— 物理时间随之冻结。
            int steps = FixedStep.Advance(deltaSeconds);
            if (steps > 0) PhysicsTicksWithSteps++;
            for (int i = 0; i < steps; i++)
                PhysicsInvocations += _lifecycle.DispatchPhysics(FixedStep.FixedDeltaTime);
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
            FixedStep.Reset();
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
