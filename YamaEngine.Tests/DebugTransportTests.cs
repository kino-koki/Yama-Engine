using System;
using System.IO;
using System.Text;
using System.Text.Json;
using YamaEngine.CodeEditing;
using YamaEngine.Editor.CodeOss;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十六轮回归（10 项）：YamaDapClient 生成的帧不再是「没人消费的字符串」。
    /// 覆盖标准 Content-Length 帧边界、Stream 双工通道、会话适配器闭环。
    /// 所有失败路径都断言真的抛异常 / success=false，不吞、不放宽容差。
    /// </summary>
    public static class DebugTransportTests
    {
        private const string Decl = "Templates/Basic2D/Content/Scripts/PlayerController.yscript";

        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R26_FAIL: " + msg);
        }
        private static bool Throws(Action a)
        {
            try { a(); return false; }
            catch (InvalidDataException) { return true; }
        }
        private sealed class ProbeScript { public double Speed = 7.5; }

        public static void TestR26FrameCodecRoundtrip()
        {
            const string json = "{\"seq\":1,\"type\":\"request\",\"command\":\"continue\"}";
            byte[] frame = YamaDebugFrameCodec.Encode(json);
            string head = Encoding.ASCII.GetString(frame, 0, 18);
            Require(head.StartsWith("Content-Length: ", StringComparison.Ordinal),
                "帧应以 Content-Length 头开始");
            using var ms = new MemoryStream(frame);
            Require(YamaDebugFrameCodec.Decode(ms) == json, "编解码应逐字往返");
            Require(ms.Position == frame.Length, "解码后应恰好消费整帧");
        }

        public static void TestR26FrameCodecUsesUtf8ByteLength()
        {
            const string json = "{\"msg\":\"断点命中：物理步长\"}";
            int bytes = Encoding.UTF8.GetByteCount(json);
            byte[] frame = YamaDebugFrameCodec.Encode(json);
            string head = Encoding.ASCII.GetString(frame).Split("\r\n\r\n")[0];
            Require(head == "Content-Length: " + bytes,
                "Content-Length 必须是 UTF-8 字节数而不是字符数");
            using var ms = new MemoryStream(frame);
            Require(YamaDebugFrameCodec.Decode(ms) == json, "中文帧应原样往返");
        }

        public static void TestR26FrameCodecRejectsMissingHeader()
        {
            byte[] bad = Encoding.ASCII.GetBytes("Hello: 3\r\n\r\n{\"a\":1}");
            using var ms = new MemoryStream(bad);
            Require(Throws(() => YamaDebugFrameCodec.Decode(ms)), "缺 Content-Length 必须拒绝");
        }

        public static void TestR26FrameCodecRejectsNonIntegerAndOversized()
        {
            byte[] b1 = Encoding.ASCII.GetBytes("Content-Length: abc\r\n\r\n{}");
            using var m1 = new MemoryStream(b1);
            Require(Throws(() => YamaDebugFrameCodec.Decode(m1)), "非整数长度必须拒绝");
            byte[] frame = YamaDebugFrameCodec.Encode("{\"a\":123456}");
            using var m2 = new MemoryStream(frame);
            Require(Throws(() => YamaDebugFrameCodec.Decode(m2, 8)), "超上限帧必须拒绝");
        }

        public static void TestR26FrameCodecCleanEofAndTruncatedBody()
        {
            using var empty = new MemoryStream();
            Require(YamaDebugFrameCodec.Decode(empty) == null, "干净 EOF 应返回 null");
            byte[] cut = Encoding.ASCII.GetBytes("Content-Length: 20\r\n\r\n{\"a\":1}");
            using var ms = new MemoryStream(cut);
            Require(Throws(() => YamaDebugFrameCodec.Decode(ms)), "截断帧体必须拒绝");
        }

        public static void TestR26FrameChannelCarriesMultipleFramesInOrder()
        {
            var a2b = new MemoryStream();
            var b2a = new MemoryStream();
            var client = new YamaDebugFrameChannel(b2a, a2b);
            var server = new YamaDebugFrameChannel(a2b, b2a);
            client.Send("{\"n\":1}");
            client.Send("{\"n\":2}");
            Require(server.Receive() == "{\"n\":1}", "第 1 帧应保序");
            server.Send("{\"ok\":1}");
            Require(server.Receive() == "{\"n\":2}", "第 2 帧应保序");
            Require(client.Receive() == "{\"ok\":1}", "反向帧应可达");
            Require(client.FramesSent == 2 && server.FramesReceived == 2,
                "发送 / 接收计数应可观测");
            Require(server.FramesSent == 1 && client.FramesReceived == 1,
                "反向计数应可观测");
            Require(server.Receive() == null, "读完后应干净 EOF");
        }

        public static void TestR26AdapterSetBreakpointsDrivesRealSession()
        {
            var session = new DebugSession();
            session.Attach();
            var adapter = new YamaDebugSessionAdapter(session);
            var dap = new YamaDapClient();
            string req = dap.SetBreakpoints(Decl, new[] { 1, 3 });
            string resp = adapter.Handle(req);
            Require(session.Breakpoints.Count == 2, "会话应真的登记 2 个断点");
            using var d = JsonDocument.Parse(resp);
            var r = d.RootElement;
            Require(r.GetProperty("success").GetBoolean(), "响应应成功");
            Require(r.GetProperty("request_seq").GetInt32() == 1, "request_seq 应回显");
            Require(r.GetProperty("body").GetProperty("breakpoints").GetArrayLength() == 2,
                "应返回 2 个已验证断点");
            Require(adapter.HandledRequests == 1 && adapter.FailedRequests == 0,
                "计数应可观测");
            // DAP 语义：再次 setBreakpoints 是全量替换，不是累加
            adapter.Handle(dap.SetBreakpoints(Decl, new[] { 5 }));
            Require(session.Breakpoints.Count == 1 && session.Breakpoints[0].Line == 5,
                "重复 setBreakpoints 应全量替换");
        }

        public static void TestR26AdapterContinueAndStackTrace()
        {
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(Decl, 1);
            var adapter = new YamaDebugSessionAdapter(session);
            var dap = new YamaDapClient();
            Require(session.OnBeforeFrame(Decl, 1, new ProbeScript()), "应命中");
            Require(session.State == DebugState.Paused, "命中后应暂停");

            string stackResp = adapter.Handle(dap.StackTrace(1));
            var frames = YamaDapClient.ParseStackTrace(stackResp);
            Require(frames.Count == 1, "stackTrace 应返回 1 帧");
            Require(frames[0].Line == 1 && frames[0].Name.Contains("ProbeScript"),
                "帧内容应来自真实会话");

            string contResp = adapter.Handle(dap.Continue(1));
            Require(session.State == DebugState.Running, "continue 应真的恢复会话");
            Require(adapter.LastContinueChangedState, "状态变化应可观测");
            using var d = JsonDocument.Parse(contResp);
            Require(d.RootElement.GetProperty("command").GetString() == "continue",
                "响应 command 应回显");
        }

        public static void TestR26AdapterEvaluateAndExceptionFilters()
        {
            var session = new DebugSession();
            session.Attach();
            session.SetBreakpoint(Decl, 1);
            var adapter = new YamaDebugSessionAdapter(session);
            var dap = new YamaDapClient();
            session.OnBeforeFrame(Decl, 1, new ProbeScript());

            string evalResp = adapter.Handle(dap.Evaluate(0, "Speed"));
            using var d = JsonDocument.Parse(evalResp);
            string result = d.RootElement.GetProperty("body").GetProperty("result").GetString() ?? "";
            Require(result.Contains("7.5", StringComparison.Ordinal), "求值应读到 7.5");

            string filtersResp = adapter.Handle(dap.SetExceptionBreakpoints(new[] { "all", "uncaught" }));
            Require(adapter.LastExceptionFilters.Count == 2, "过滤器应被登记");
            using var d2 = JsonDocument.Parse(filtersResp);
            Require(d2.RootElement.GetProperty("success").GetBoolean(),
                "登记过滤器应返回成功（但不谎报引擎已实现）");
        }

        public static void TestR26FullDapLoopOverStreamChannelAndUnknownCommand()
        {
            var session = new DebugSession();
            session.Attach();
            var adapter = new YamaDebugSessionAdapter(session);
            var dap = new YamaDapClient();

            var a2b = new MemoryStream();
            var b2a = new MemoryStream();
            var client = new YamaDebugFrameChannel(b2a, a2b);
            var server = new YamaDebugFrameChannel(a2b, b2a);

            // 真实字节流闭环：request 帧 → 通道 → 适配器 → response 帧 → 通道 → 解析
            client.Send(dap.SetBreakpoints(Decl, new[] { 1 }));
            string? wireReq = server.Receive();
            Require(wireReq != null, "服务端应收到 request 帧");
            Require(server.FramesReceived == 1, "服务端接收计数应为 1");
            string responseJson = adapter.Handle(wireReq!);
            server.Send(responseJson);
            string? wireResp = client.Receive();
            Require(wireResp != null, "客户端应收到 response 帧");
            using var d = JsonDocument.Parse(wireResp!);
            Require(d.RootElement.GetProperty("success").GetBoolean(), "闭环响应应成功");
            Require(session.Breakpoints.Count == 1, "闭环应真的作用到 DebugSession");
            Require(client.FramesReceived == 1 && server.FramesSent == 1,
                "双向计数应可观测");

            // 未知 command / 非法帧：显式失败，不制造假绿
            string unknown = adapter.Handle("{\"seq\":9,\"type\":\"request\",\"command\":\"noSuch\"}");
            using var du = JsonDocument.Parse(unknown);
            Require(!du.RootElement.GetProperty("success").GetBoolean(), "未知命令必须失败");
            Require(du.RootElement.GetProperty("message").GetString().Contains("未知 DAP command"),
                "失败原因必须显式暴露");
            Require(adapter.FailedRequests == 1, "失败次数必须可观测");
            string malformed = adapter.Handle("not json at all");
            using var dm = JsonDocument.Parse(malformed);
            Require(!dm.RootElement.GetProperty("success").GetBoolean(), "非法 JSON 必须失败");
            Require(adapter.FailedRequests == 2, "两次失败都要计数");
        }
    }
}
