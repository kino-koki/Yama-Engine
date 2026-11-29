using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaEngine.CodeEditing;
using YamaEngine.Core;
using YamaEngine.Scripting.Abi;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十四轮回归（12 项）+ 第二十五轮固定步长（6 项）：
    /// 声明 → ScriptBinding → **真实帧循环** → 生命周期派发 / 帧级断点暂停 /
    /// 确定性固定物理步。全部走 new EngineSystems().Tick，
    /// 不是只测一个没人调用的宿主类。
    /// 第二十五轮把 PhysicsInvocations 的语义从「每帧一次」改成「固定步数」，
    /// 因此若干期望值按真实步数改写 —— 这是语义变更，不是删断言或放宽容差。
    /// </summary>
    public static class YamaScriptHostTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R24_FAIL: " + msg);
        }
        private static bool IsRoot(string dir)
            => File.Exists(Path.Combine(dir, "ide", "codeoss", "MINIMAL.lock.json"))
            && File.Exists(Path.Combine(dir, "YamaEngine", "Scripting", "Abi", "YamaScriptHost.cs"));
        private static string FindRoot()
        {
            string? env = Environment.GetEnvironmentVariable("YAMA_REPO_ROOT");
            if (!string.IsNullOrEmpty(env) && IsRoot(env)) return env;
            foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var d = new DirectoryInfo(start);
                for (int i = 0; i < 16 && d != null; i++, d = d.Parent)
                    if (IsRoot(d.FullName)) return d.FullName;
            }
            throw new InvalidOperationException("未找到仓库根（MINIMAL.lock.json / YamaScriptHost.cs）");
        }
        private static string R => _r ??= FindRoot();
        private static string? _r;
        private static string Rd(string rel) => File.ReadAllText(
            Path.Combine(R, rel.Replace('/', Path.DirectorySeparatorChar)));
        private static string T(string t) => Path.Combine(R, "Templates", t);

        private static ScriptRegistry NewRegistry(Func<ScriptBinding, object> factory)
        {
            var reg = new ScriptRegistry();
            reg.Register("PlayerController", factory);
            return reg;
        }

        private static YamaScriptBindingLoadResult Load(Func<ScriptBinding, object> factory)
        {
            var nodes = new Dictionary<string, object> { ["Player"] = new object() };
            return YamaEngine.Projects.ProjectSystem.LoadScriptBindings(
                YamaEngine.Projects.ProjectSystem.LoadProject(T("Basic2D")),
                new NodeHandleTable(), NewRegistry(factory),
                name => nodes.TryGetValue(name, out var n) ? n : null);
        }

        private static string DeclPath => Path.Combine(R, "Templates", "Basic2D",
            "Content", "Scripts", "PlayerController.yscript");

        public static void TestR24EngineSystemsExposesScriptHost()
        {
            var systems = new EngineSystems();
            Require(systems.ScriptHost != null, "EngineSystems 应暴露 ScriptHost");
            Require(!systems.ScriptHost.IsAttached, "默认不应 Attach 任何结果");
            for (int i = 0; i < 5; i++) systems.Tick(0.016f);
            Require(systems.ScriptHost.FramesDriven == 5, "Tick 应真的驱动 host 帧计数");
            Require(systems.ScriptHost.ProcessInvocations == 0,
                    "未 Attach 时不得派发脚本（零回归）");
            Require(systems.ScriptHost.PhysicsInvocations == 0, "未 Attach 不得派发物理");
        }

        public static void TestR24HostAttachDrivesProcessAndPhysics()
        {
            var script = new CountingScript();
            var result = Load(_ => script);
            Require(result.IsClean, "加载应干净");
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(result), "应 Attach 成功");
            Require(systems.ScriptHost.IsAttached, "应已挂载");
            Require(systems.ScriptHost.AttachedScriptCount == 1, "应有 1 个脚本实例");
            Require(systems.ScriptHost.RegisteredLifecycleCount == 1,
                    "真实现 IScriptLifecycle 才注册");
            Require(script.ReadyCalls == 1, "_ready 应只派发一次");
            for (int i = 0; i < 3; i++) systems.Tick(0.016f);
            Require(systems.ScriptHost.ProcessInvocations == 3, "process 应每帧一次");
            // 3 帧 × 0.016f ≈ 0.048s；1/60 步长 → 恰好 2 个固定物理步。
            Require(systems.ScriptHost.PhysicsInvocations == 2,
                    "physics 应按固定步长派发，不是每帧一次");
            Require(script.ProcessCalls == 3 && script.PhysicsCalls == 2,
                    "process 3 次 / physics 2 次，脚本应真被调用");
            Require(systems.ScriptHost.FixedStep.TotalSteps == 2,
                    "时钟累计步数应与派发次数一致");
            systems.ScriptHost.Detach();
            Require(script.DestroyCalls == 1, "_destroy 应在 Detach 时派发");
        }

        public static void TestR24HostSkipsScriptsWhenEngineIsPaused()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.IsPaused = true;
            for (int i = 0; i < 4; i++) systems.Tick(0.016f);
            Require(systems.ScriptHost.PausedFrames == 4, "暂停帧应被计数");
            Require(systems.ScriptHost.ProcessInvocations == 0, "暂停时不得驱动 process");
            Require(systems.ScriptHost.FixedStep.TotalSteps == 0
                 && systems.ScriptHost.FixedStep.AccumulatorSeconds == 0,
                    "暂停帧不得推进固定步长时钟");
            systems.IsPaused = false;
            systems.Tick(0.016f);
            Require(systems.ScriptHost.ProcessInvocations == 1, "恢复后应继续驱动");
        }

        public static void TestR24HostRejectsUncleanLoadResult()
        {
            string dir = Path.Combine(Path.GetTempPath(), "YamaR24Empty_" + Guid.NewGuid().ToString("N"));
            try
            {
                var result = YamaScriptBindingLoader.LoadProject(
                    dir, new NodeHandleTable(), new ScriptRegistry(), _ => new object());
                Require(!result.IsClean, "缺目录结果应不干净");
                var host = new YamaScriptHost();
                Require(!host.Attach(result), "不干净结果必须拒绝 attach");
                Require(!host.IsAttached, "不得留下半吊子挂载状态");
                Require(host.Errors.Count > 0, "拒绝原因必须显式暴露");
            }
            finally
            {
                try { Directory.Delete(dir, true); } catch { }
            }
        }

        public static void TestR24FrameBreakpointStopsFrameDrive()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            int hits = 0;
            session.BreakpointHit += (s, e) => hits++;
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine);
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            for (int i = 0; i < 5; i++) systems.Tick(0.016f);
            Require(hits == 1, "BreakpointHit 应恰好触发 1 次");
            Require(session.State == DebugState.Paused, "命中后应暂停");
            Require(systems.ScriptHost.DebugPausedFrames == 5, "命中后每帧都应被阻止");
            Require(systems.ScriptHost.ProcessInvocations == 0,
                    "断点必须真的阻止本帧脚本执行");
            Require(script.ProcessCalls == 0, "脚本 OnProcess 不得被调用");
            Require(systems.ScriptHost.FixedStep.TotalSteps == 0
                 && systems.ScriptHost.FixedStep.AccumulatorSeconds == 0,
                    "断点暂停期间物理时钟必须冻结");
        }

        public static void TestR24DebugContinueResumesFrameDrive()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine);
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);
            Require(session.State == DebugState.Paused, "首帧应命中");
            session.RemoveBreakpoint(session.Breakpoints[0]);
            session.Continue();
            for (int i = 0; i < 3; i++) systems.Tick(0.016f);
            Require(systems.ScriptHost.ProcessInvocations == 3, "Continue 后应恢复驱动");
            Require(script.ProcessCalls == 3, "脚本应被真调用");
        }

        public static void TestR24HitCountBreakpointFiresOnSecondFrame()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine, null, 2);
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);
            Require(session.State == DebugState.Running, "第 1 帧不应命中");
            systems.Tick(0.016f);
            Require(session.State == DebugState.Paused, "第 2 帧应命中");
            Require(systems.ScriptHost.ProcessInvocations == 1, "命中前只驱动 1 帧");
        }

        public static void TestR24FrameBreakpointExposesLocalsAndCallStack()
        {
            var script = new CountingScript { Speed = 7.5 };
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine);
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);
            var stack = session.GetCallStack();
            Require(stack.Count == 1, "应有 1 个帧栈");
            Require(stack[0].File == DeclPath, "帧栈文件应为声明路径");
            Require(stack[0].Line == YamaScriptHost.FrameLine, "应为约定帧行");
            bool sawSpeed = false;
            foreach (var v in session.GetLocalVariables())
                if (v.Name == "Speed") sawSpeed = true;
            Require(sawSpeed, "局部变量应能读到脚本实例字段");
            var evaluated = session.EvaluateExpression("Speed");
            Require(evaluated != null && evaluated.Value.Contains("7.5",
                    StringComparison.Ordinal), "表达式求值应读到 7.5");
        }

        public static void TestR24ConditionalFrameBreakpoint()
        {
            var script = new CountingScript { Speed = 9.0 };
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine, "Speed > 8.0");
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);
            Require(session.State == DebugState.Paused, "条件满足应命中");
            Require(systems.ScriptHost.ProcessInvocations == 0, "命中即阻止执行");
        }

        public static void TestR24LifecycleExceptionIsIsolatedAndExposed()
        {
            var script = new ThrowingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);   // 不得抛出、不得中断帧循环
            systems.Tick(0.016f);
            Require(systems.ScriptHost.FramesDriven == 2, "帧循环不得被脚本异常中断");
            Require(systems.ScriptHost.LifecycleErrors.Count >= 2, "异常必须显式暴露");
            Require(systems.ScriptHost.Errors.Count >= 2, "Errors 应同步记录");
            Require(systems.ScriptHost.ProcessInvocations == 0,
                    "抛错的脚本不计入成功派发次数");
        }

        public static void TestR24DetachClearsStateAndStopsDrive()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.Tick(0.016f);
            systems.ScriptHost.Detach();
            Require(!systems.ScriptHost.IsAttached, "Detach 后应未挂载");
            Require(systems.ScriptHost.Debug == null, "Detach 应断开调试会话");
            long before = systems.ScriptHost.ProcessInvocations;
            systems.Tick(0.016f);
            Require(systems.ScriptHost.ProcessInvocations == before, "Detach 后不得再驱动");
        }

        public static void TestR24ContractsAndDocsDeclareHonestBoundary()
        {
            var lp = JsonDocument.Parse(Rd("ide/codeoss/language-profile.json")).RootElement;
            var sh = lp.GetProperty("scriptHost");
            Require(sh.GetProperty("frameLoopWired").GetBoolean(), "应声明帧循环已接线");
            Require(!sh.GetProperty("sourceLevelBreakpoints").GetBoolean(),
                    "不得谎报源码级断点");
            Require(sh.GetProperty("physicsFixedStep").GetBoolean(),
                    "第二十五轮应声明固定步长物理已接线");
            Require(!sh.GetProperty("physicsSolverPrecisionClaimed").GetBoolean(),
                    "不得把调度层谎报成求解器精度");
            Require((sh.GetProperty("fixedStepEntry").GetString() ?? string.Empty).Contains(
                    "FixedStepClock.cs", StringComparison.Ordinal),
                    "必须指定固定步长唯一入口");
            Require(!sh.GetProperty("vmImplemented").GetBoolean(), "不得谎报 VM");
            var ct = JsonDocument.Parse(Rd("integrations/tuan_cli/contract.json")).RootElement;
            Require(ct.GetProperty("script_host").GetProperty("frame_loop_wired").GetBoolean(),
                    "Tuan 契约应同步");
            string spec = Rd("docs/SCRIPTING_ABI_SPEC.md");
            Require(spec.Contains("帧级", StringComparison.Ordinal)
                 && spec.Contains("不是 PDB", StringComparison.Ordinal), "规格文档应写明帧级断点边界");
            string wiring = Rd("docs/EDITOR_WIRING.md");
            Require(wiring.Contains("第二十四轮", StringComparison.Ordinal)
                 && !wiring.Contains("沙盒没有 SDK", StringComparison.Ordinal),
                    "E3 文档口径应更正");
            string sota = Rd("docs/SOTA_GAP_ANALYSIS.md");
            Require(sota.Contains("355 项", StringComparison.Ordinal), "SOTA 计数应同步");
        }



        // ═════════════════════════ 第二十五轮：固定步长 ═════════════════════════

        public static void TestR25PhysicsUsesFixedStepNotOnePerFrame()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            for (int i = 0; i < 3; i++) systems.Tick(0.016f);
            Require(systems.ScriptHost.ProcessInvocations == 3, "process 仍每帧一次");
            Require(systems.ScriptHost.PhysicsInvocations == 2,
                    "3×0.016s 只够 2 个 1/60 固定步，不能是 3");
            // 精确 double 模拟：0.016f×2 凑 1 步，第 3 帧再凑 1 步 → 2 个有步帧。
            Require(systems.ScriptHost.PhysicsTicksWithSteps == 2,
                    "第 2、3 帧各派发 1 个固定步，共 2 个有步帧");
            Require(script.PhysicsCalls == (int)systems.ScriptHost.PhysicsInvocations,
                    "脚本 OnPhysics 次数必须等于固定步数");
        }

        public static void TestR25BreakpointFreezesPhysicsClock()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(DeclPath, YamaScriptHost.FrameLine);
            systems.ScriptHost.AttachDebugSession(session);
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            for (int i = 0; i < 5; i++) systems.Tick(0.016f);
            Require(session.State == DebugState.Paused, "应处于断点暂停");
            Require(systems.ScriptHost.FixedStep.TotalSteps == 0
                 && systems.ScriptHost.FixedStep.AccumulatorSeconds == 0,
                    "断点暂停帧不得 Advance，物理时间必须冻结在 0");
            Require(systems.ScriptHost.PhysicsInvocations == 0, "不得派发任何物理步");
        }

        public static void TestR25EnginePauseDoesNotAdvancePhysicsClock()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.IsPaused = true;
            for (int i = 0; i < 4; i++) systems.Tick(0.25f);   // 大幅超过步长
            Require(systems.ScriptHost.PausedFrames == 4, "暂停帧应被计数");
            Require(systems.ScriptHost.FixedStep.TotalSteps == 0
                 && systems.ScriptHost.FixedStep.AccumulatorSeconds == 0,
                    "即使帧 delta 很大，暂停时也不得推进物理时钟");
        }

        public static void TestR25EveryPhysicsStepReceivesConstantDelta()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            // 故意用不等长的帧 delta：固定步收到的 delta 必须恒定，不能是本帧 delta。
            systems.Tick(0.016f);
            systems.Tick(0.050f);
            systems.Tick(0.005f);
            Require(script.PhysicsDeltas.Count >= 3, "应有多个固定步用于比较");
            double expected = systems.ScriptHost.FixedStep.FixedDeltaTime;
            foreach (double d in script.PhysicsDeltas)
                Require(d == expected, "每个固定步的 delta 必须精确等于 FixedDeltaTime");
        }

        public static void TestR25MaxStepsClampIsExposedThroughHost()
        {
            var script = new CountingScript();
            var systems = new EngineSystems();
            Require(systems.ScriptHost.Attach(Load(_ => script)), "应 Attach 成功");
            systems.ScriptHost.Tick(5.0);   // 直接喂一个超大帧，绕过 EngineSystems
            Require(systems.ScriptHost.FixedStep.MaxStepsPerTick == 8, "上限应为 8");
            Require(systems.ScriptHost.PhysicsInvocations == 8, "超大帧只执行 8 步");
            Require(systems.ScriptHost.FixedStep.ClampedTicks == 1, "触顶必须可观测");
            Require(systems.ScriptHost.FixedStep.DroppedSeconds > 0,
                    "丢弃量必须可观测，不静默吞掉");
        }

        public static void TestR25ContractsDeclareSchedulingOnlyBoundary()
        {
            var lp = JsonDocument.Parse(Rd("ide/codeoss/language-profile.json")).RootElement;
            var sh = lp.GetProperty("scriptHost");
            Require(sh.GetProperty("physicsFixedStep").GetBoolean(), "契约应声明已接线");
            Require(sh.GetProperty("physicsSolverPrecisionClaimed").GetBoolean() == false,
                    "契约不得谎报求解器精度");
            var ct = JsonDocument.Parse(Rd("integrations/tuan_cli/contract.json")).RootElement;
            Require(ct.GetProperty("script_host").GetProperty("physics_fixed_step").GetBoolean(),
                    "Tuan 契约应同步");
            string spec = Rd("docs/SCRIPTING_ABI_SPEC.md");
            Require(spec.Contains("调度层", StringComparison.Ordinal)
                 && spec.Contains("不是物理求解器精度", StringComparison.Ordinal)
                 && spec.Contains("TimeManager", StringComparison.Ordinal),
                    "规格文档应写明唯一入口理由与调度层边界");
            string es = Rd("YamaEngine/Core/EngineSystems.cs");
            Require(es.Contains("PhysicsScene.Update", StringComparison.Ordinal)
                 && es.Contains("stub", StringComparison.Ordinal),
                    "帧循环口径注释应写明 PhysicsScene.Update 是 stub");
            Require(Rd("docs/ROUND25_DELIVERY.md").Contains("调度层", StringComparison.Ordinal),
                    "交付文档应写明调度层边界");
        }

        private sealed class CountingScript : IScriptLifecycle
        {
            public double Speed;
            public int ReadyCalls;
            public int ProcessCalls;
            public int PhysicsCalls;
            public int DestroyCalls;
            public readonly List<double> PhysicsDeltas = new List<double>();
            public void OnReady() { ReadyCalls++; }
            public void OnProcess(double deltaSeconds) { ProcessCalls++; }
            public void OnPhysics(double deltaSeconds)
            { PhysicsCalls++; PhysicsDeltas.Add(deltaSeconds); }
            public void OnDestroy() { DestroyCalls++; }
        }

        private sealed class ThrowingScript : IScriptLifecycle
        {
            public void OnReady() { }
            public void OnProcess(double deltaSeconds)
                => throw new InvalidOperationException("R24 故意抛错，用于验证隔离");
            public void OnPhysics(double deltaSeconds) { }
            public void OnDestroy() { }
        }
    }
}
