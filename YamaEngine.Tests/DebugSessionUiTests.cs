using System;
using System.Collections.Generic;
using YamaEngine.CodeEditing;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十六轮回归（8 项）：断点 UI **真的订阅** BreakpointHit / StateChanged。
    /// 全部走真实 CodeEditorViewModel + 真实 DebugSession，不是只测一个
    /// 没人调用的绑定类。BreakpointHitCount / PropertyChanged 让「有没有订阅」
    /// 变成可观测断言，而不是靠读注释。
    /// </summary>
    public static class DebugSessionUiTests
    {
        private const string Decl = "Templates/Basic2D/Content/Scripts/PlayerController.yscript";

        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R26_FAIL: " + msg);
        }

        private sealed class ProbeScript
        {
            public double Speed = 7.5;
        }

        private static (CodeEditorViewModel Vm, DebugSession Session) Bound()
        {
            var vm = new CodeEditorViewModel();
            var session = new DebugSession();
            session.Attach();                 // Attach 会清断点，必须在 SetBreakpoint 之前
            vm.DebugSession = session;        // 走 setter 订阅
            session.SetBreakpoint(Decl, 1);
            return (vm, session);
        }

        public static void TestR26ViewModelStartsWithNoSubscription()
        {
            var vm = new CodeEditorViewModel();
            Require(vm.DebugSession == null, "默认不应有调试会话");
            Require(vm.BreakpointHitCount == 0, "默认命中计数应为 0");
            Require(!vm.IsDebugPaused, "默认不应处于暂停");
            Require(vm.DebugUiState == DebugState.Detached, "默认状态应为 Detached");
            Require(vm.DebugCallStack.Count == 0 && vm.DebugLocals.Count == 0,
                "默认不应有陈旧的调用栈 / 局部变量");
            Require(vm.DebugBreakpointLines.Count == 0, "默认不应有会话断点");
            vm.Dispose();
        }

        public static void TestR26BreakpointHitPushesFrameStateIntoViewModel()
        {
            var (vm, session) = Bound();
            var script = new ProbeScript();
            Require(session.OnBeforeFrame(Decl, 1, script), "应命中断点");
            Require(vm.BreakpointHitCount == 1, "BreakpointHit 应被 UI 收到恰好 1 次");
            Require(session.State == DebugState.Paused, "命中后会话应暂停");
            Require(vm.IsDebugPaused, "UI 应反映暂停状态");
            Require(vm.DebugUiState == DebugState.Paused, "UI 状态应同步为 Paused");
            Require(vm.DebugHitLine == 1, "命中行应为约定帧行 1");
            Require(vm.DebugHitFile == Decl, "命中文件应为声明路径");
            Require(vm.DebugCallStack.Count == 1, "调用栈应推到 UI");
            bool sawSpeed = false;
            foreach (var v in vm.DebugLocals) if (v.Name == "Speed") sawSpeed = true;
            Require(sawSpeed, "局部变量 Speed 应能被 UI 读到");
            vm.Dispose();
        }

        public static void TestR26ContinueClearsStaleHitSnapshot()
        {
            var (vm, session) = Bound();
            session.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(vm.DebugHitLine == 1 && vm.DebugCallStack.Count == 1, "先制造命中快照");
            session.Continue();
            Require(!vm.IsDebugPaused, "Continue 后 UI 应退出暂停");
            Require(vm.DebugUiState == DebugState.Running, "UI 状态应为 Running");
            Require(vm.DebugHitLine == 0 && vm.DebugCallStack.Count == 0
                 && vm.DebugLocals.Count == 0 && vm.DebugHitFile.Length == 0,
                    "Continue 后不得显示上一次命中的陈旧帧");
            Require(vm.BreakpointHitCount == 1, "Continue 不应重复计命中次数");
            vm.Dispose();
        }

        public static void TestR26PropertyChangedFiresForDebugBindings()
        {
            var (vm, session) = Bound();
            var seen = new HashSet<string>();
            vm.PropertyChanged += (s, e) => { if (e.PropertyName != null) seen.Add(e.PropertyName); };
            session.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(seen.Contains("IsDebugPaused"), "应通知 IsDebugPaused 变更");
            Require(seen.Contains("DebugHitLine"), "应通知 DebugHitLine 变更");
            Require(seen.Contains("DebugCallStack"), "应通知 DebugCallStack 变更");
            Require(seen.Contains("DebugLocals"), "应通知 DebugLocals 变更");
            Require(seen.Contains("BreakpointHitCount"), "应通知 BreakpointHitCount 变更");
            vm.Dispose();
        }

        public static void TestR26RebindingSessionUnsubscribesOldOne()
        {
            var (vm, first) = Bound();
            first.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(vm.BreakpointHitCount == 1, "旧会话第一次命中应计数");

            var second = new DebugSession();
            second.Attach();
            second.SetBreakpoint(Decl, 1);
            vm.DebugSession = second;       // 换绑
            Require(vm.BreakpointHitCount == 0, "换绑应重置 UI 调试状态");
            first.Continue();
            first.OnBeforeFrame(Decl, 1, new ProbeScript());  // 旧会话再命中
            Require(vm.BreakpointHitCount == 0, "旧会话不得再驱动 UI（退订生效）");
            second.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(vm.BreakpointHitCount == 1, "新会话应正常驱动 UI");
            vm.Dispose();
        }

        public static void TestR26StopDebugUnsubscribes()
        {
            var (vm, session) = Bound();
            vm.StopDebug();
            Require(vm.DebugSession == null, "StopDebug 应清空会话");
            session.Attach();
            session.SetBreakpoint(Decl, 1);
            session.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(vm.BreakpointHitCount == 0, "StopDebug 后旧会话命中不得再驱动 UI");
            Require(!vm.IsDebugPaused && vm.DebugCallStack.Count == 0,
                "StopDebug 后 UI 调试状态应清空");
            vm.Dispose();
        }

        public static void TestR26DisposeUnsubscribes()
        {
            var (vm, session) = Bound();
            vm.Dispose();
            session.OnBeforeFrame(Decl, 1, new ProbeScript());
            Require(vm.BreakpointHitCount == 0, "Dispose 后不得再驱动 UI");
        }

        public static void TestR26DebugBreakpointLinesFollowSession()
        {
            var (vm, session) = Bound();
            Require(vm.DebugBreakpointLines.Count == 1 && vm.DebugBreakpointLines[0] == 1,
                "会话断点行应反映到 UI");
            session.SetBreakpoint(Decl, 3);
            Require(vm.DebugBreakpointLines.Count == 2, "新增断点应可见");
            session.RemoveBreakpoint(session.Breakpoints[0]);
            Require(vm.DebugBreakpointLines.Count == 1 && vm.DebugBreakpointLines[0] == 3,
                "移除断点应可见");
            vm.Dispose();
        }
    }
}
