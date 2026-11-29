using System;
using System.IO;
using System.Text.Json;
using YamaEngine.Editor.CodeOss;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十八轮回归（10 项）：E7 编辑器↔运行时相机 transform 双向同步。
    /// 覆盖逐位 pose / JSON 往返、echo suppression、显式冲突、
    /// 确定性状态回放、帧协议闭环与 fail-closed、以及**真实例化**
    /// EditorCameraController 的 Capture/Apply 往返。
    /// </summary>
    public static class CameraSyncTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R28_FAIL: " + msg);
        }
        private static string Err(string json)
        {
            using var d = JsonDocument.Parse(json);
            var e = d.RootElement.GetProperty("error");
            return e.ValueKind == JsonValueKind.Null ? string.Empty : (e.GetString() ?? "");
        }
        /// <summary>合法值：pitch 在 ±(π/2-0.01) 内、FOV 1..179、distance 0.1..10000，
        /// 保证 RestoreSnapshot 的 clamp 不改变数值，往返可逐位比较。</summary>
        private static YamaCameraPose Pose(float x = 1.25f)
        {
            return new YamaCameraPose
            {
                Px = x, Py = 2.5f, Pz = 9.75f,
                Yaw = -0.45f, Pitch = 0.3f, Roll = 0.125f,
                Fov = 60.0f, Near = 0.1f, Far = 10000.0f,
                Ortho = false, OrthoWidth = 20.0f,
                Otx = 0.25f, Oty = 1.5f, Otz = -2.0f,
                OrbitDistance = 12.0f, Mode = (int)YamaEngine.Editor.CameraMode.Fly
            };
        }

        public static void TestR28PoseJsonRoundtripIsBitExact()
        {
            var p = Pose();
            p.Revision = 7; p.Origin = YamaCameraPose.OriginRuntime;
            string json = p.ToJson();
            var q = YamaCameraPose.FromJson(json);
            Require(q.ExactEquals(p), "JSON 往返应逐位一致");
            Require(q.Revision == 7 && q.Origin == "runtime", "元数据应保留");
            Require(q.ToJson() == json, "二次序列化应逐字相同");
            Require(!q.ExactEquals(Pose(9.0f)), "不同位置应判为不等");
            // 单个 ulp 的差异也必须被发现
            var r = Pose(); r.Px = BitConverter.Int32BitsToSingle(
                BitConverter.SingleToInt32Bits(r.Px) + 1);
            Require(!r.ExactEquals(p), "1 ulp 差异必须判为不等");
        }

        public static void TestR28PoseFromJsonRejectsMissingFields()
        {
            bool threw = false;
            try { YamaCameraPose.FromJson("{\"px\":1.0}"); }
            catch (InvalidDataException) { threw = true; }
            Require(threw, "缺字段必须显式拒绝");
            threw = false;
            try { YamaCameraPose.FromJson("not json"); }
            catch (Exception) { threw = true; }
            Require(threw, "非法 JSON 必须拒绝");
        }

        public static void TestR28LinkPushLocalAssignsRevisionAndOutbound()
        {
            var link = new YamaCameraSyncLink();
            Require(link.Revision == 0 && link.Local == null, "初始应为空");
            var p0 = link.PushLocal(Pose());
            Require(p0.Revision == 1 && p0.Origin == "editor", "本地 revision 应为 1");
            Require(link.AppliedLocal == 1, "本地应用计数");
            Require(link.PendingOutboundCount == 1, "应产生 1 条待发");
            var drain = link.DrainOutbound();
            Require(drain.Count == 1 && drain[0].ExactEquals(p0), "待发内容应一致");
            Require(link.PendingOutboundCount == 0, "取走后应清空");
            var p1 = link.PushLocal(Pose(3.0f));
            Require(p1.Revision == 2, "revision 应递增");
            Require(link.PendingOutboundCount == 1, "再次产生待发");
        }

        public static void TestR28RemoteApplyNeverEchoesBack()
        {
            var link = new YamaCameraSyncLink();
            link.PushLocal(Pose());
            link.DrainOutbound();
            var remote = Pose(7.0f);
            remote.Revision = 5; remote.Origin = "runtime";
            var dec = link.ReceiveRemote(remote);
            Require(dec.Applied && dec.EchoSuppressed, "较新远端应被应用");
            Require(dec.Reason == "remote-newer-revision", "原因应可观测");
            Require(link.AppliedRemote == 1, "远端应用计数");
            Require(link.PendingOutboundCount == 0,
                "应用远端姿态后绝不能产生回环 outbound（echo suppression）");
            Require(link.Local!.ExactEquals(remote), "本地应更新为远端姿态");
            // 重复收到同一帧：识别为 echo，不重复应用、不回环
            var dec2 = link.ReceiveRemote(remote);
            Require(dec2.EchoSuppressed && !dec2.Applied && dec2.Reason == "echo",
                "重复帧应识别为 echo");
            Require(link.AppliedRemote == 1 && link.PendingOutboundCount == 0,
                "echo 不得重复应用或回环");
        }

        public static void TestR28SameRevisionDivergenceIsExplicitConflict()
        {
            var link = new YamaCameraSyncLink();
            link.PushLocal(Pose());
            link.DrainOutbound();
            var divergent = Pose(42.0f);
            divergent.Revision = 1;   // 同 revision，内容不同
            var dec = link.ReceiveRemote(divergent);
            Require(dec.Conflict && !dec.Applied, "同 revision 分歧应显式冲突");
            Require(dec.Reason == "same-revision-divergent-pose", "冲突原因");
            Require(link.Conflicts == 1, "冲突计数应为 1");
            Require(link.Local!.ExactEquals(Pose()), "冲突时保留本地、不静默覆盖");
            Require(link.PendingOutboundCount == 0, "冲突不得回环");
            // 更旧的 revision 直接抑制
            var stale = Pose(99.0f); stale.Revision = 0;
            var dec2 = link.ReceiveRemote(stale);
            Require(dec2.EchoSuppressed && !dec2.Applied && dec2.Reason == "stale-revision",
                "过期 revision 应抑制");
        }

        public static void TestR28LinkStateSnapshotRestoresBitExact()
        {
            var a = new YamaCameraSyncLink();
            a.PushLocal(Pose()); a.DrainOutbound();
            var r = Pose(6.0f); r.Revision = 4;
            a.ReceiveRemote(r);
            var divergent = Pose(8.0f); divergent.Revision = 4;
            a.ReceiveRemote(divergent);
            var state = a.SnapshotState();
            Require(state.LocalJson != null && state.Conflicts == 1, "快照应含状态");

            var b = new YamaCameraSyncLink();
            b.RestoreState(state);
            Require(b.SnapshotState().LocalJson == state.LocalJson, "local 应逐字恢复");
            Require(b.Revision == a.Revision && b.AppliedLocal == a.AppliedLocal,
                "计数应逐位恢复");
            Require(b.AppliedRemote == a.AppliedRemote
                 && b.EchoesSuppressed == a.EchoesSuppressed
                 && b.Conflicts == a.Conflicts, "全部计数应恢复");
            Require(b.Local!.ExactEquals(a.Local!), "姿态应逐位恢复");
            Require(b.PendingOutboundCount == 0, "恢复后队列应为空");
        }

        public static void TestR28EndpointFrameLoopRoundtrip()
        {
            var editorLink = new YamaCameraSyncLink();
            var runtimeLink = new YamaCameraSyncLink();
            var endpoint = new YamaCameraSyncEndpoint(runtimeLink);
            var a2b = new MemoryStream();
            var b2a = new MemoryStream();
            var editorCh = new YamaDebugFrameChannel(b2a, a2b);
            var runtimeCh = new YamaDebugFrameChannel(a2b, b2a);

            // 编辑器侧本地产生姿态（用独立 link 模拟），把帧发往运行时
            var p = editorLink.PushLocal(Pose(4.0f));
            editorLink.DrainOutbound();
            string req = "{\"protocolVersion\":1,\"direction\":\"editor->runtime\","
                + "\"type\":\"camera_pose\",\"requestId\":\"cam-1\","
                + "\"payload\":{\"pose\":" + p.ToJson() + "}}";
            editorCh.Send(req);
            Require(endpoint.ServeOne(runtimeCh), "运行时应处理 1 帧");
            string? ack = editorCh.Receive();
            Require(ack != null, "编辑器应收到 ack");
            Require(Err(ack!) == "", "成功时 error 应为 null");
            using (var d = JsonDocument.Parse(ack!))
            {
                var r = d.RootElement;
                Require(r.GetProperty("type").GetString() == "camera_ack", "类型");
                Require(r.GetProperty("requestId").GetString() == "cam-1", "requestId 回显");
                var pl = r.GetProperty("payload");
                Require(pl.GetProperty("applied").GetBoolean(), "应标记已应用");
                Require(pl.GetProperty("echoSuppressed").GetBoolean(), "应标记抑制回环");
                Require(pl.GetProperty("revision").GetInt64() == 1, "revision 回显");
            }
            Require(runtimeLink.Local!.ExactEquals(p), "运行时应真的拿到姿态");
            Require(runtimeLink.PendingOutboundCount == 0, "运行时不得回环");
            Require(endpoint.HandledRequests == 1 && endpoint.FailedRequests == 0,
                "请求计数");
            Require(endpoint.AcksGenerated == 1, "ack 计数");
            Require(!endpoint.ServeOne(runtimeCh), "流结束后应干净返回 false");
        }

        public static void TestR28EndpointSendPoseHelperAndFailClosed()
        {
            var link = new YamaCameraSyncLink();
            var endpoint = new YamaCameraSyncEndpoint(link);
            var a2b = new MemoryStream();
            var b2a = new MemoryStream();
            var ch = new YamaDebugFrameChannel(b2a, a2b);
            var sent = endpoint.SendPose(ch, Pose(), "cam-2");
            Require(sent.Revision == 1 && link.PendingOutboundCount == 0,
                "SendPose 应发出并清空积压");
            string? wire = new YamaDebugFrameChannel(a2b, b2a).Receive();
            Require(wire != null && wire.Contains("\"type\":\"camera_pose\""),
                "帧内容应为 camera_pose");

            string u = endpoint.Handle("{\"protocolVersion\":1,\"type\":\"no_such\","
                                     + "\"requestId\":\"x\",\"payload\":{}}");
            Require(Err(u).Contains("未知消息 type"), "未知 type 必须显式报错");
            string a = endpoint.Handle("{\"protocolVersion\":1,\"type\":\"camera_ack\","
                                     + "\"requestId\":\"x\",\"payload\":{}}");
            Require(Err(a).Contains("响应类型"), "ack 当请求必须拒绝");
            string m = endpoint.Handle("not json at all");
            Require(Err(m).Length > 0, "非法 JSON 必须拒绝");
            string v = endpoint.Handle("{\"protocolVersion\":9,\"type\":\"camera_pose\","
                                      + "\"requestId\":\"x\",\"payload\":{\"pose\":{}}}");
            Require(Err(v).Contains("protocolVersion"), "版本号不符必须拒绝");
            string miss = endpoint.Handle("{\"protocolVersion\":1,\"type\":\"camera_pose\","
                                         + "\"requestId\":\"x\",\"payload\":{}}");
            Require(Err(miss).Contains("缺 payload.pose"), "缺 pose 必须拒绝");
            Require(endpoint.FailedRequests == 5, "五次失败都要计数");
        }

        public static void TestR28AdapterCaptureApplyRoundtripOnRealController()
        {
            // 真实例化 EditorCameraController()：无参构造不拉 RHI / GPU。
            using var controller = new YamaEngine.Editor.EditorCameraController();
            var adapter = new YamaEditorCameraAdapter(controller);
            Require(adapter.Attached, "应真挂载控制器");
            var before = adapter.Capture();
            Require(before != null, "Capture 应返回真实快照");
            var target = Pose(3.5f);
            Require(adapter.Apply(target), "Apply 应成功");
            Require(adapter.Matches(target), "Capture/Apply 往返应逐位一致");
            Require(adapter.Capture()!.Mode == (int)YamaEngine.Editor.CameraMode.Fly,
                "Mode 应往返");
            // 再应用另一组，确认真的是双向可写，不是只测了默认值
            var second = Pose(-2.25f);
            second.Mode = (int)YamaEngine.Editor.CameraMode.Orbit;
            Require(adapter.Apply(second) && adapter.Matches(second),
                "第二组姿态也应往返一致");
        }

        public static void TestR28AdapterOfflineFallbackDoesNotLie()
        {
            var adapter = new YamaEditorCameraAdapter();
            Require(!adapter.Attached, "未注入时不得谎报已挂载");
            Require(adapter.Capture() == null, "未注入时 Capture 应返回 null");
            Require(!adapter.Apply(Pose()), "未注入时 Apply 应返回 false");
            Require(!adapter.Matches(Pose()), "未注入时 Matches 应为 false");
            using var controller = new YamaEngine.Editor.EditorCameraController();
            adapter.Attach(controller);
            Require(adapter.Attached && adapter.Capture() != null, "注入后应可用");
            adapter.Attach(null);
            Require(!adapter.Attached && adapter.Capture() == null,
                "置 null 应退回到降级路径");
        }
    }
}
