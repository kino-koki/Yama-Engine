using System;
using System.ComponentModel;
using System.Text.Json;
using YamaEngine.CodeEditing;
using YamaEngine.Editor.CodeOss;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十九轮回归（4 项）：纯 C# 统一调试绑定源。
    /// 覆盖 PropertyChanged、宿主状态聚合、相机/检查器喂入、
    /// 退订与 xamlBindingApplied=false 硬声明。
    /// </summary>
    public static class DebugViewModelTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R29_FAIL: " + msg);
        }

        public static void TestR29ViewModelRaisesPropertyChangedOnHostRefresh()
        {
            var vm = new YamaDebugViewModel();
            int raised = 0;
            vm.PropertyChanged += (_, e) => { if (e.PropertyName == "HostPhase") raised++; };
            var host = new YamaHostSessionCoordinator(new YamaMemoryTransportFactory());
            Require(host.Start(), "宿主应启动");
            vm.RefreshHost(host);
            Require(raised >= 1, "RefreshHost 应触发 HostPhase 的 PropertyChanged");
            Require(vm.HostPhase == "Running", "应读到 Running");
            Require(vm.HostTransportKind == "in-memory", "传输类型应聚合");
            Require(vm.HostRealProcessLaunched == false, "不得谎报真进程");
            Require(vm.RefreshCount == 1, "刷新次数可观测");
        }

        public static void TestR29ViewModelSubscribesDebugStateAndBreakpoint()
        {
            var session = new DebugSession();
            var vm = new YamaDebugViewModel(session);
            Require(vm.DebugStateText == "Detached" || vm.DebugStateText == "Running",
                "构造时应同步当前调试状态");
            int raised = 0;
            vm.PropertyChanged += (_, e) => { if (e.PropertyName == "DebugStateText") raised++; };
            session.Attach();
            Require(raised >= 1, "StateChanged 应触发 PropertyChanged");
            Require(vm.DebugStateText == "Running", "Attach 后应为 Running");
            Require(!vm.IsPaused, "Running 不应标记为暂停");
            vm.Dispose();
        }

        public static void TestR29ViewModelAggregatesCameraInspectorAndExportsJson()
        {
            var vm = new YamaDebugViewModel();
            var pose = new YamaCameraPose
            {
                Px = 4.0f, Py = 5.0f, Pz = 6.0f, Fov = 60.0f,
                Near = 0.1f, Far = 10000.0f, OrthoWidth = 20.0f,
                OrbitDistance = 12.0f, Mode = 1
            };
            vm.ApplyCameraPose(pose.ToJson());
            vm.ApplyInspectorNodeCount(7);
            Require(vm.CameraPoseJson == pose.ToJson(), "姿态应原样保存");
            Require(vm.InspectorNodeCount == 7, "检查器节点数应聚合");
            using var doc = JsonDocument.Parse(vm.ToJson());
            var r = doc.RootElement;
            Require(r.GetProperty("cameraPoseJson").GetString() == pose.ToJson(),
                "导出 JSON 应含姿态");
            Require(r.GetProperty("inspectorNodeCount").GetInt32() == 7,
                "导出 JSON 应含节点数");
            Require(r.GetProperty("xamlBindingApplied").GetBoolean() == false,
                "导出必须如实声明 XAML 未绑定");
            Require(vm.XamlBindingApplied == false, "属性硬声明");
        }

        public static void TestR29ViewModelUnsubscribeStopsUpdates()
        {
            var session = new DebugSession();
            var vm = new YamaDebugViewModel(session);
            var other = new DebugSession();
            vm.Attach(other);            // 换绑：应先退订旧 session
            int raised = 0;
            vm.PropertyChanged += (_, e) => { if (e.PropertyName == "DebugStateText") raised++; };
            session.Attach();            // 旧 session 变化不应再影响 vm
            Require(raised == 0, "换绑后旧 session 事件不得触发 vm 更新");
            other.Attach();              // 新 session 应生效
            Require(raised >= 1, "新 session 事件应触发更新");
            vm.Dispose();
            Require(vm.HostPhase == "Offline", "Dispose 不清空已聚合数据");
        }
    }
}
