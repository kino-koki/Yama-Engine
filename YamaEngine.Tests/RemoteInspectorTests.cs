using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaEngine.Editor.CodeOss;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十七轮回归（10 项）：E8 远程检查器。
    /// 覆盖属性注册表「改动不持久化」硬语义、schema 六类消息的服务端分发、
    /// 未知消息 fail-closed、Content-Length 帧通道闭环、真实命名管道类型构造、
    /// 以及 EditorEngineBridge 未注入时的降级路径。
    /// </summary>
    public static class RemoteInspectorTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R27_FAIL: " + msg);
        }
        private static string Q(string s) => JsonSerializer.Serialize(s);
        private static string Msg(string type, string requestId, string payload)
            => "{\"protocolVersion\":1,\"direction\":\"editor->runtime\",\"type\":"
               + Q(type) + ",\"requestId\":" + Q(requestId) + ",\"payload\":" + payload + "}";
        private static string Field(string json, string name)
        {
            using var d = JsonDocument.Parse(json);
            return d.RootElement.GetProperty(name).ToString();
        }
        private static string Err(string json)
        {
            using var d = JsonDocument.Parse(json);
            var e = d.RootElement.GetProperty("error");
            return e.ValueKind == JsonValueKind.Null ? string.Empty : (e.GetString() ?? "");
        }

        public static void TestR27InspectorStoreRegistersAndSnapshots()
        {
            var store = new YamaInspectorStore();
            Require(store.NodeCount == 0, "初始应为空");
            Require(store.Register("scene/root", "Root", "Node",
                new[] { new KeyValuePair<string, string>("speed", "7.5") }), "注册应成功");
            Require(store.NodeCount == 1, "应有 1 个节点");
            var n = store.Find("scene/root");
            Require(n != null && n.Name == "Root" && n.TypeName == "Node", "节点元信息");
            var snap = store.Snapshot("scene/root");
            Require(snap.Count == 1 && snap["speed"] == "7.5", "快照应含 speed");
            Require(store.Find("missing") == null, "缺失节点应返回 null");
            Require(store.Snapshot("missing").Count == 0, "缺失节点快照应为空");
            Require(!store.Register("", "x", "y"), "空 nodeId 应拒绝");
        }

        public static void TestR27SetPropertyMutatesMemoryButNeverPersists()
        {
            var store = new YamaInspectorStore();
            store.Register("n1", "N", "T", new[] { new KeyValuePair<string, string>("hp", "100") });
            Require(store.SetProperty("n1", "hp", "42"), "写入应成功");
            Require(store.Snapshot("n1")["hp"] == "42", "内存值应改变");
            Require(store.WriteCount == 1, "内存写计数应为 1");
            Require(store.PersistedWrites == 0, "持久化写必须恒为 0（改动不持久化）");
            store.SetProperty("n1", "newKey", "v");
            Require(store.WriteCount == 2 && store.PersistedWrites == 0,
                "多次写也不得落盘");
        }

        public static void TestR27SetPropertyOnMissingNodeFailsExplicitly()
        {
            var store = new YamaInspectorStore();
            Require(!store.SetProperty("ghost", "hp", "1"), "缺失节点写入应返回 false");
            Require(store.WriteCount == 0, "失败不应计入写计数");
            Require(!store.SetProperty("ghost", "", "1"), "空属性名应拒绝");
            var srv = new YamaRemoteInspectorServer(store);
            string resp = srv.Dispatch(Msg("set_property", "r1",
                "{\"nodeId\":\"ghost\",\"name\":\"hp\",\"value\":\"1\"}"));
            Require(Err(resp).Contains("节点不存在"), "服务端应显式报错");
            Require(srv.FailedRequests == 1, "失败应可观测");
        }

        public static void TestR27InspectNodeDispatchReturnsProperties()
        {
            var store = new YamaInspectorStore();
            store.Register("editor/scene", "Main", "EditorScene",
                new[] { new KeyValuePair<string, string>("objectCount", "12") });
            var srv = new YamaRemoteInspectorServer(store);
            string resp = srv.Dispatch(Msg("inspect_node", "req-7",
                "{\"nodeId\":\"editor/scene\"}"));
            using var d = JsonDocument.Parse(resp);
            var r = d.RootElement;
            Require(r.GetProperty("direction").GetString() == "runtime->editor", "方向");
            Require(r.GetProperty("type").GetString() == "response", "类型");
            Require(r.GetProperty("requestId").GetString() == "req-7", "requestId 应回显");
            Require(Err(resp) == "", "成功时 error 应为 null");
            var pl = r.GetProperty("payload");
            Require(pl.GetProperty("found").GetBoolean(), "节点应存在");
            Require(pl.GetProperty("name").GetString() == "Main", "节点名");
            Require(pl.GetProperty("properties").GetProperty("objectCount").GetString() == "12",
                "属性应返回");
            Require(srv.HandledRequests == 1 && srv.FailedRequests == 0, "计数");
            // 找不到的节点：显式 found=false，不抛
            string miss = srv.Dispatch(Msg("inspect_node", "r8", "{\"nodeId\":\"nope\"}"));
            using var dm = JsonDocument.Parse(miss);
            Require(!dm.RootElement.GetProperty("payload").GetProperty("found").GetBoolean(),
                "缺失节点应 found=false");
        }

        public static void TestR27SetPropertyDispatchReportsNotPersisted()
        {
            var store = new YamaInspectorStore();
            store.Register("n", "N", "T");
            var srv = new YamaRemoteInspectorServer(store);
            string resp = srv.Dispatch(Msg("set_property", "r2",
                "{\"nodeId\":\"n\",\"name\":\"speed\",\"value\":\"9.0\"}"));
            using var d = JsonDocument.Parse(resp);
            var pl = d.RootElement.GetProperty("payload");
            Require(pl.GetProperty("applied").GetBoolean(), "应已应用");
            Require(!pl.GetProperty("persisted").GetBoolean(), "必须明确未持久化");
            Require(pl.GetProperty("value").GetString() == "9.0", "值应回显");
            Require(store.Snapshot("n")["speed"] == "9.0", "内存应真改了");
            Require(store.PersistedWrites == 0, "仍不得落盘");
            Require(Err(resp) == "", "成功时 error 应为 null");
        }

        public static void TestR27UnknownTypeAndMalformedJsonFailClosed()
        {
            var srv = new YamaRemoteInspectorServer(new YamaInspectorStore());
            string u = srv.Dispatch(Msg("no_such_type", "r3", "{}"));
            Require(Err(u).Contains("未知消息 type"), "未知 type 必须显式报错");
            string m = srv.Dispatch("not json at all");
            Require(Err(m).Length > 0, "非法 JSON 必须显式报错");
            string v = srv.Dispatch("{\"protocolVersion\":9,\"direction\":\"editor->runtime\","
                                  + "\"type\":\"pause\",\"payload\":{}}");
            Require(Err(v).Contains("protocolVersion"), "版本号不符必须拒绝");
            Require(srv.FailedRequests == 3, "三次失败都要计数");
            Require(srv.HandledRequests == 3, "三次请求都要计数");
            Require(!srv.IsPaused, "非法消息不得改变暂停状态");
        }

        public static void TestR27WatchAndPauseAndLocalsDispatch()
        {
            var srv = new YamaRemoteInspectorServer(new YamaInspectorStore());
            srv.SetLocal("deltaTime", "0.0167");
            srv.Dispatch(Msg("watch_add", "r4", "{\"expression\":\"hp\"}"));
            srv.Dispatch(Msg("watch_add", "r5", "{\"expression\":\"hp\"}"));
            Require(srv.Watches.Count == 1, "重复 watch 不应重复登记");
            srv.Dispatch(Msg("watch_add", "r6", "{\"expression\":\"speed\"}"));
            Require(srv.Watches.Count == 2, "应有 2 个 watch");
            srv.Dispatch(Msg("watch_remove", "r7", "{\"expression\":\"hp\"}"));
            Require(srv.Watches.Count == 1 && srv.Watches[0] == "speed", "移除应生效");
            string pause = srv.Dispatch(Msg("pause", "r8", "{}"));
            using var dp = JsonDocument.Parse(pause);
            Require(srv.IsPaused && dp.RootElement.GetProperty("payload")
                .GetProperty("paused").GetBoolean(), "pause 应生效");
            string locals = srv.Dispatch(Msg("get_locals", "r9", "{}"));
            using var dl = JsonDocument.Parse(locals);
            Require(dl.RootElement.GetProperty("payload").GetProperty("locals")
                .GetProperty("deltaTime").GetString() == "0.0167", "locals 应返回注入值");
            Require(srv.FailedRequests == 0, "全部应成功");
        }

        public static void TestR27ServeOneOverFrameChannelRoundtrip()
        {
            var store = new YamaInspectorStore();
            store.Register("node/a", "A", "T",
                new[] { new KeyValuePair<string, string>("x", "1") });
            var srv = new YamaRemoteInspectorServer(store);
            var a2b = new MemoryStream();
            var b2a = new MemoryStream();
            var client = new YamaDebugFrameChannel(b2a, a2b);
            var server = new YamaDebugFrameChannel(a2b, b2a);

            client.Send(Msg("inspect_node", "wire-1", "{\"nodeId\":\"node/a\"}"));
            Require(srv.ServeOne(server), "服务端应处理 1 帧");
            string? wire = client.Receive();
            Require(wire != null, "客户端应收到 response 帧");
            Require(Field(wire!, "requestId") == "wire-1", "帧往返应回显 requestId");
            Require(Err(wire!) == "", "帧往返应成功");

            client.Send(Msg("set_property", "wire-2",
                "{\"nodeId\":\"node/a\",\"name\":\"x\",\"value\":\"99\"}"));
            Require(srv.ServeOne(server), "第二帧应处理");
            string? wire2 = client.Receive();
            Require(wire2 != null && Err(wire2!) == "", "第二帧应成功");
            Require(store.Snapshot("node/a")["x"] == "99", "帧往返应真的改了属性");
            Require(store.PersistedWrites == 0, "帧往返仍不得落盘");
            Require(client.FramesSent == 2 && server.FramesReceived == 2,
                "双向帧计数应可观测");
            Require(!srv.ServeOne(server), "流结束后应干净返回 false");
        }

        public static void TestR27EditorEngineAdapterOfflineFallback()
        {
            var store = new YamaInspectorStore();
            var adapter = new YamaEditorEngineInspectorAdapter(store);
            adapter.Attach(null);   // CI 无 GPU：不构造 EditorEngineBridge
            Require(!adapter.BridgeAttached, "未注入桥接时不得谎报已挂载");
            Require(store.NodeCount == 1, "应注册 1 个降级节点");
            var off = store.Find("editor/offline");
            Require(off != null, "降级节点应存在");
            Require(off!.Properties["attached"] == "false", "降级节点应标注未挂载");
            adapter.Refresh();
            Require(store.NodeCount == 1 && !adapter.BridgeAttached,
                "Refresh 不得凭空变出桥接实例");
        }

        public static void TestR27NamedPipeHostCreatesRealStreams()
        {
            var host = new YamaNamedPipeDebugHost();
            Require(host.ServerStreamTypeName == "System.IO.Pipes.NamedPipeServerStream",
                "服务端类型名应为真实 NamedPipeServerStream");
            Require(host.ClientStreamTypeName == "System.IO.Pipes.NamedPipeClientStream",
                "客户端类型名应为真实 NamedPipeClientStream");
            string pipe = "yama-r27-" + Guid.NewGuid().ToString("N");
            using (var s = host.CreateServerStream(pipe))
            {
                Require(s.GetType() == typeof(System.IO.Pipes.NamedPipeServerStream),
                    "CreateServerStream 应真构造 NamedPipeServerStream");
                Require(s.GetType().FullName == host.ServerStreamTypeName, "类型应一致");
            }
            using (var cl = host.CreateClientStream(pipe))
            {
                Require(cl.GetType() == typeof(System.IO.Pipes.NamedPipeClientStream),
                    "CreateClientStream 应真构造 NamedPipeClientStream");
            }
            Require(host.ListenersCreated == 1 && host.ClientsCreated == 1,
                "构造计数应可观测");
            Require(YamaNamedPipeDebugHost.DefaultPipeName == "yama-remote-inspector",
                "默认管道名应稳定");
            bool threw = false;
            try { host.CreateServerStream(""); } catch (ArgumentException) { threw = true; }
            Require(threw, "空管道名应拒绝");
        }
    }
}
