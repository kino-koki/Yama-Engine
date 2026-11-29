using System;
using System.IO;
using System.Text.Json;
using YamaEngine.Editor.CodeOss;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十九轮回归（8 项）：单一宿主会话编排器。
    /// 覆盖确定性状态机、非法转移 fail-closed、三通道统一分发、
    /// 暂停冻结、不谎报真实进程、快照/回放、以及不谎报端点计数回放。
    /// </summary>
    public static class HostSessionTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R29_FAIL: " + msg);
        }
        // 兼容两种既有格式：debug-protocol 用 error:null/"..."，
        // DAP response 用 success:false + message（没有 error 字段）。
        private static string Err(string json)
        {
            using var d = JsonDocument.Parse(json);
            var r = d.RootElement;
            if (r.TryGetProperty("error", out var e) && e.ValueKind != JsonValueKind.Null)
                return e.GetString() ?? string.Empty;
            if (r.TryGetProperty("success", out var s) && s.ValueKind == JsonValueKind.False)
                return r.TryGetProperty("message", out var m)
                    ? (m.GetString() ?? "success=false") : "success=false";
            return string.Empty;
        }
        private static YamaHostSessionCoordinator Started(out YamaMemoryTransportFactory factory)
        {
            factory = new YamaMemoryTransportFactory();
            var host = new YamaHostSessionCoordinator(factory);
            Require(host.Start(), "Start 应走完 Launching→Connecting→Running");
            return host;
        }

        public static void TestR29StartCreatesThreeChannelsAndRuns()
        {
            var host = Started(out var factory);
            Require(host.Phase == YamaHostSessionPhase.Running, "启动后应为 Running");
            Require(host.IsConnected, "三条通道应已建立");
            Require(factory.Connections == 3, "应恰好 3 个 endpoint");
            Require(factory.Kind == "in-memory", "传输类型应可观测");
            Require(host.TransportKind == "in-memory", "宿主应透传传输类型");
            Require(host.DapAdapter != null && host.InspectorServer != null
                 && host.CameraEndpoint != null, "三个端点都应实例化");
            Require(host.RealProcessLaunched == false,
                "内存工厂不得谎报已起真实子进程");
        }

        public static void TestR29IllegalTransitionIsFailClosed()
        {
            var factory = new YamaMemoryTransportFactory();
            var host = new YamaHostSessionCoordinator(factory);
            // Offline 直接 Pause 是非法转移
            Require(!host.Pause(), "Offline→Paused 必须拒绝");
            Require(host.Phase == YamaHostSessionPhase.Faulted, "应进入 Faulted");
            Require(host.FailedTransitions == 1, "非法转移计数");
            Require(host.LastError.Contains("非法状态转移"), "LastError 应非空且可观测");
            Require(!host.Resume(), "Faulted→Running 必须拒绝");
            Require(host.FailedTransitions == 2, "第二次非法转移也计数");
            Require(host.Reset(), "Faulted→Offline 是唯一合法复位");
            Require(host.Phase == YamaHostSessionPhase.Offline, "复位后应回 Offline");
            // 二次 Start 也必须拒绝并再次 fail-closed
            Require(host.Start(), "复位后可重新 Start");
            Require(!host.Start(), "Running 下二次 Start 必须拒绝");
            Require(host.Phase == YamaHostSessionPhase.Faulted, "二次 Start 应进 Faulted");
        }

        public static void TestR29TickDispatchesDapInspectorCameraInPriority()
        {
            var host = Started(out _);
            // 三通道各注入一帧（用 peer 通道写宿主读的流）
            var dapPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointDap)!;
            var insPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointInspector)!;
            var camPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointCamera)!;
            Require(dapPeer != null && insPeer != null && camPeer != null,
                "peer 通道应可用");
            dapPeer.Send("{\"seq\":1,\"command\":\"stackTrace\"}");
            insPeer.Send("{\"protocolVersion\":1,\"direction\":\"editor->runtime\","
                + "\"type\":\"inspect_node\",\"requestId\":\"i1\","
                + "\"payload\":{\"nodeId\":\"editor/scene\"}}");
            var pose = new YamaCameraPose
            {
                Px = 1.0f, Py = 2.0f, Pz = 3.0f, Fov = 60.0f,
                Near = 0.1f, Far = 10000.0f, OrthoWidth = 20.0f,
                OrbitDistance = 12.0f, Mode = 1
            };
            camPeer.Send("{\"protocolVersion\":1,\"direction\":\"editor->runtime\","
                + "\"type\":\"camera_pose\",\"requestId\":\"c1\","
                + "\"payload\":{\"pose\":" + pose.ToJson() + "}}");
            Require(host.Tick() == 3, "一帧应处理 3 条（DAP/Inspector/Camera 各 1）");
            Require(host.HandledDap == 1 && host.HandledInspector == 1
                 && host.HandledCamera == 1, "三条计数分别可观测");
            Require(host.DapAdapter!.HandledRequests == 1, "DAP 适配器真实处理");
            Require(host.CameraEndpoint!.Link.Local!.ExactEquals(pose),
                "相机端点真的收到姿态");
            Require(host.Tick() == 0, "无新帧应返回 0");
        }

        public static void TestR29PausedFreezesDispatchButObservable()
        {
            var host = Started(out _);
            var dapPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointDap)!;
            dapPeer.Send("{\"seq\":2,\"command\":\"stackTrace\"}");
            Require(host.Pause(), "Running→Paused 应成功");
            Require(host.Tick() == 0, "Paused 时不得分发");
            Require(host.SkippedTicksWhilePaused == 1, "暂停帧应可观测计数");
            Require(host.Tick() == 0 && host.SkippedTicksWhilePaused == 2,
                "连续暂停帧持续计数");
            Require(host.HandledDap == 0, "暂停期间不得处理 DAP");
            Require(host.Resume(), "Paused→Running 应成功");
            Require(host.Tick() == 1, "恢复后应处理积压的 1 帧");
            Require(host.HandledDap == 1, "恢复后计数正确");
            Require(host.SkippedTicksWhilePaused == 2, "恢复后暂停计数不再增长");
        }

        public static void TestR29StopAndResetLifecycle()
        {
            var host = Started(out _);
            Require(host.Stop(), "Running→Stopping→Offline 应成功");
            Require(host.Phase == YamaHostSessionPhase.Offline, "Stop 后 Offline");
            Require(host.Tick() == 0, "Offline 不得分发");
            Require(host.SkippedTicksWhilePaused == 0,
                "Offline 不计入暂停计数（只有 Paused 才计）");
            Require(host.Start(), "Offline 可再次 Start");
            Require(host.Phase == YamaHostSessionPhase.Running, "二次 Start 后 Running");
        }

        public static void TestR29SnapshotRestoreIsBitExact()
        {
            var host = Started(out _);
            var dapPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointDap)!;
            dapPeer.Send("{\"seq\":3,\"command\":\"stackTrace\"}");
            host.Tick();
            host.Pause(); host.Tick(); host.Resume();
            string json = host.SnapshotState().ToJson();
            var snap = YamaHostSessionSnapshot.FromJson(json);
            Require(snap.Phase == "Running" && snap.HandledDap == 1,
                "快照应含状态与计数");
            Require(snap.SkippedTicksWhilePaused == 1, "暂停计数应入快照");
            Require(snap.RealProcessLaunched == false, "快照不得谎报真进程");

            var b = Started(out _);
            b.RestoreState(snap);
            Require(b.SnapshotState().ToJson() == json, "恢复后应逐字一致");
            Require(b.Phase == YamaHostSessionPhase.Running, "状态应恢复");
            Require(b.HandledDap == 1 && b.SkippedTicksWhilePaused == 1,
                "计数应逐位恢复");
            // 明确边界：端点内部累计计数不纳入回放，文档如实标注
            Require(b.DapAdapter!.HandledRequests == 0,
                "新实例的端点计数不回放（不谎报）");
        }

        public static void TestR29FactoryRejectsEmptyEndpointAndIsDeterministic()
        {
            var factory = new YamaMemoryTransportFactory();
            bool threw = false;
            try { factory.Connect(""); }
            catch (ArgumentException) { threw = true; }
            Require(threw, "空 endpointId 必须显式拒绝");
            var a = factory.Connect("dap");
            var b = factory.Connect("dap");
            Require(ReferenceEquals(a, b), "同 id 应返回同一对流（确定性）");
            Require(factory.Connections == 1, "不应重复创建");
            Require(factory.LaunchesRealProcess == false, "工厂硬声明");
        }

        public static void TestR29HostResponsesAreWellFormed()
        {
            var host = Started(out _);
            var dapPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointDap)!;
            dapPeer.Send("not json at all");
            host.Tick();
            string? resp = host.PeerChannel(YamaHostSessionCoordinator.EndpointDap)!.Receive();
            // peer 读的是宿主写的 outbound；宿主已把 response 写回同一流
            Require(resp != null, "非法 DAP 请求也应收到结构化 response");
            Require(Err(resp!).Length > 0, "非法请求必须 error 非空");
            Require(host.DapAdapter!.FailedRequests == 1, "失败计数可观测");
            var camPeer = host.PeerChannel(YamaHostSessionCoordinator.EndpointCamera)!;
            camPeer.Send("{\"protocolVersion\":1,\"type\":\"camera_pose\","
                + "\"requestId\":\"c2\",\"payload\":{}}");
            host.Tick();
            Require(host.CameraEndpoint!.FailedRequests == 1,
                "相机端点缺 pose 也应 fail-closed 并计数");
        }
    }
}
