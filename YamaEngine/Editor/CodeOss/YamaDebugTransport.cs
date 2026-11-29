using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using YamaEngine.CodeEditing;

namespace YamaEngine.Editor.CodeOss
{
    /// <summary>
    /// 标准 DAP Content-Length 帧编解码（第二十六轮）。
    ///
    /// 之前 YamaDapClient.cs 只把 request 拼成 JSON 字符串、再解析 stackTrace
    /// 响应，全仓没有任何消费端。本类补的是**字节流边界**：
    /// `Content-Length: N\r\n\r\n` + UTF-8 JSON，与 VS Code / Code - OSS 的
    /// debug adapter 传输格式一致。非法头、负/零长度、超长帧、截断帧都显式
    /// 抛 InvalidDataException，不静默吞。
    /// </summary>
    public static class YamaDebugFrameCodec
    {
        public const int DefaultMaxFrameBytes = 1 << 20;
        public const int MaxHeaderBytes = 4096;

        public static byte[] Encode(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            byte[] body = Encoding.UTF8.GetBytes(json);
            byte[] header = Encoding.ASCII.GetBytes(
                "Content-Length: " + body.Length.ToString() + "\r\n\r\n");
            var frame = new byte[header.Length + body.Length];
            Buffer.BlockCopy(header, 0, frame, 0, header.Length);
            Buffer.BlockCopy(body, 0, frame, header.Length, body.Length);
            return frame;
        }

        /// <summary>读一帧；流干净结束（无半帧）返回 null，否则返回 JSON 文本。</summary>
        public static string? Decode(Stream input, int maxFrameBytes = DefaultMaxFrameBytes)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (maxFrameBytes < 1) throw new ArgumentOutOfRangeException(nameof(maxFrameBytes));
            var header = new List<byte>(128);
            while (true)
            {
                int b = input.ReadByte();
                if (b < 0) return null;
                if (header.Count >= MaxHeaderBytes)
                    throw new InvalidDataException("DAP 头超过 " + MaxHeaderBytes + " 字节上限");
                header.Add((byte)b);
                int n = header.Count;
                if (n >= 4 && header[n - 4] == (byte)'\r' && header[n - 3] == (byte)'\n'
                           && header[n - 2] == (byte)'\r' && header[n - 1] == (byte)'\n')
                    break;
            }
            string head = Encoding.ASCII.GetString(header.ToArray(), 0, header.Count - 4);
            int length = -1;
            foreach (string line in head.Split('\n'))
            {
                string t = line.Trim('\r');
                const string key = "Content-Length:";
                if (t.StartsWith(key, StringComparison.OrdinalIgnoreCase))
                {
                    string v = t.Substring(key.Length).Trim();
                    if (!int.TryParse(v, out length))
                        throw new InvalidDataException("Content-Length 不是整数: " + v);
                }
            }
            if (length < 0) throw new InvalidDataException("DAP 帧缺 Content-Length 头");
            if (length == 0) throw new InvalidDataException("DAP 帧体长度为 0");
            if (length > maxFrameBytes)
                throw new InvalidDataException("DAP 帧超过 " + maxFrameBytes + " 字节上限");

            var body = new byte[length];
            int read = 0;
            while (read < length)
            {
                int r = input.Read(body, read, length - read);
                if (r <= 0) throw new InvalidDataException("DAP 帧体被截断");
                read += r;
            }
            return Encoding.UTF8.GetString(body);
        }
    }

    /// <summary>
    /// 可注入 Stream 的双工帧通道。inbound/outbound 可以是 MemoryStream
    /// （本地回环测试），也可以是 NamedPipeClientStream / NetworkStream
    /// （宿主注入后即为真实跨进程字节流）。对可 seek 的流自行维护读偏移，
    /// 因此两端在同一进程内用 MemoryStream 也能顺序往返多帧。
    ///
    /// 诚实边界：本类只负责帧收发，**不启动子进程、不监听命名管道端口、
    /// 不打开 TCP 监听**。这些宿主集成仍未接线。
    /// </summary>
    public sealed class YamaDebugFrameChannel
    {
        private readonly Stream _inbound;
        private readonly Stream _outbound;
        private long _readOffset;

        public long FramesSent { get; private set; }
        public long FramesReceived { get; private set; }
        public int MaxFrameBytes { get; }

        public YamaDebugFrameChannel(Stream inbound, Stream outbound,
                                     int maxFrameBytes = YamaDebugFrameCodec.DefaultMaxFrameBytes)
        {
            _inbound = inbound ?? throw new ArgumentNullException(nameof(inbound));
            _outbound = outbound ?? throw new ArgumentNullException(nameof(outbound));
            if (!inbound.CanRead) throw new ArgumentException("inbound 不可读", nameof(inbound));
            if (!outbound.CanWrite) throw new ArgumentException("outbound 不可写", nameof(outbound));
            MaxFrameBytes = maxFrameBytes;
        }

        public void Send(string json)
        {
            byte[] frame = YamaDebugFrameCodec.Encode(json);
            if (_outbound.CanSeek) _outbound.Position = _outbound.Length;  // 追加写
            _outbound.Write(frame, 0, frame.Length);
            _outbound.Flush();
            FramesSent++;
        }

        public string? Receive()
        {
            if (_inbound.CanSeek) _inbound.Position = _readOffset;
            string? json = YamaDebugFrameCodec.Decode(_inbound, MaxFrameBytes);
            if (_inbound.CanSeek) _readOffset = _inbound.Position;
            if (json != null) FramesReceived++;
            return json;
        }
    }

    /// <summary>
    /// DAP 消息层 ↔ DebugSession 会话层的适配器（第二十六轮新接线）。
    /// 消费 YamaDapClient 生成的 request 帧，把命令真的作用到 DebugSession，
    /// 再返回标准 DAP response 帧。之前「帧构造完没人消费」的缺口就此闭合。
    ///
    /// 不谎报：setExceptionBreakpoints 只登记过滤器（DebugSession 没有对应
    /// 引擎能力）；未知 command / 非法帧 / 内部异常一律返回 success=false
    /// 且保留 message，并计入 FailedRequests，不吞、不制造假绿。
    /// </summary>
    public sealed class YamaDebugSessionAdapter
    {
        private int _seq = 1;
        private readonly DebugSession _session;

        public int LastSeq { get; private set; }
        public long HandledRequests { get; private set; }
        public long FailedRequests { get; private set; }
        public bool LastContinueChangedState { get; private set; }
        public IReadOnlyList<string> LastExceptionFilters { get; private set; } = Array.Empty<string>();
        public DebugSession Session => _session;

        public YamaDebugSessionAdapter(DebugSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
        }

        public string Handle(string requestJson)
        {
            HandledRequests++;
            int requestSeq = 0;
            string command = string.Empty;
            string body = "{}";
            string error = string.Empty;
            bool success = false;
            try
            {
                if (string.IsNullOrWhiteSpace(requestJson))
                    throw new InvalidDataException("空的 DAP 请求帧");
                using var doc = JsonDocument.Parse(requestJson);
                JsonElement root = doc.RootElement;
                if (root.TryGetProperty("seq", out JsonElement sq)) requestSeq = sq.GetInt32();
                if (root.TryGetProperty("command", out JsonElement cmd))
                    command = cmd.GetString() ?? string.Empty;
                bool hasArgs = root.TryGetProperty("arguments", out JsonElement args);

                switch (command)
                {
                    case "setBreakpoints":
                        body = HandleSetBreakpoints(hasArgs ? args : default);
                        break;
                    case "continue":
                        body = HandleContinue();
                        break;
                    case "stackTrace":
                        body = HandleStackTrace();
                        break;
                    case "evaluate":
                        body = HandleEvaluate(hasArgs ? args : default);
                        break;
                    case "setExceptionBreakpoints":
                        body = HandleExceptionFilters(hasArgs ? args : default);
                        break;
                    default:
                        throw new InvalidDataException("未知 DAP command: " + command);
                }
                success = true;
            }
            catch (Exception ex)
            {
                success = false;
                error = ex.Message;
                body = "{}";
                FailedRequests++;
            }
            return BuildResponse(requestSeq, command, success, body, error);
        }

        private string HandleSetBreakpoints(JsonElement args)
        {
            string path = string.Empty;
            if (args.ValueKind == JsonValueKind.Object
                && args.TryGetProperty("source", out JsonElement src)
                && src.ValueKind == JsonValueKind.Object
                && src.TryGetProperty("path", out JsonElement p))
                path = p.GetString() ?? string.Empty;
            if (path.Length == 0) throw new InvalidDataException("setBreakpoints 缺 source.path");

            // DAP 语义：setBreakpoints 是「该 source 的全量断点」，先清旧再加新。
            var stale = _session.Breakpoints
                .Where(bp => string.Equals(bp.File, path, StringComparison.Ordinal)).ToList();
            foreach (var bp in stale) _session.RemoveBreakpoint(bp);

            var lines = new List<int>();
            if (args.TryGetProperty("breakpoints", out JsonElement bps)
                && bps.ValueKind == JsonValueKind.Array)
                foreach (JsonElement b in bps.EnumerateArray())
                    if (b.TryGetProperty("line", out JsonElement l)) lines.Add(l.GetInt32());

            var sb = new StringBuilder(128);
            sb.Append("{\"breakpoints\":[");
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0) sb.Append(',');
                _session.SetBreakpoint(path, lines[i]);
                sb.Append("{\"verified\":true,\"line\":").Append(lines[i]).Append('}');
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private string HandleContinue()
        {
            DebugState before = _session.State;
            _session.Continue();
            LastContinueChangedState = _session.State != before;
            return "{\"allThreadsContinued\":true}";
        }

        private string HandleStackTrace()
        {
            // 全限定名：主项目有全局 <Using Include="System.Diagnostics" />，
            // 裸写 StackFrame 会与 System.Diagnostics.StackFrame 产生 CS0104。
            IReadOnlyList<YamaEngine.CodeEditing.StackFrame> frames = _session.GetCallStack();
            var sb = new StringBuilder(256);
            sb.Append("{\"stackFrames\":[");
            for (int i = 0; i < frames.Count; i++)
            {
                if (i > 0) sb.Append(',');
                YamaEngine.CodeEditing.StackFrame f = frames[i];
                sb.Append("{\"id\":").Append(i)
                  .Append(",\"name\":").Append(Quote(f.Function))
                  .Append(",\"line\":").Append(f.Line)
                  .Append(",\"source\":{\"path\":").Append(Quote(f.File)).Append("}}");
            }
            sb.Append("],\"totalFrames\":").Append(frames.Count).Append('}');
            return sb.ToString();
        }

        private string HandleEvaluate(JsonElement args)
        {
            string expr = args.ValueKind == JsonValueKind.Object
                && args.TryGetProperty("expression", out JsonElement e)
                ? e.GetString() ?? string.Empty : string.Empty;
            if (expr.Length == 0) throw new InvalidDataException("evaluate 缺 expression");
            VariableInfo? v = _session.EvaluateExpression(expr);
            if (v == null) throw new InvalidDataException("当前无帧实例，无法求值");
            return "{\"result\":" + Quote(v.Value) + ",\"type\":" + Quote(v.Type)
                 + ",\"variablesReference\":0}";
        }

        private string HandleExceptionFilters(JsonElement args)
        {
            var filters = new List<string>();
            if (args.ValueKind == JsonValueKind.Object
                && args.TryGetProperty("filters", out JsonElement fs)
                && fs.ValueKind == JsonValueKind.Array)
                foreach (JsonElement f in fs.EnumerateArray())
                {
                    string? s = f.GetString();
                    if (s != null) filters.Add(s);
                }
            // 只登记过滤器：DebugSession 没有异常断点 API，不谎报引擎已实现。
            LastExceptionFilters = filters;
            return "{}";
        }

        private string BuildResponse(int requestSeq, string command, bool success,
                                     string body, string error)
        {
            LastSeq = _seq++;
            var sb = new StringBuilder(256);
            sb.Append("{\"seq\":").Append(LastSeq)
              .Append(",\"type\":\"response\",\"request_seq\":").Append(requestSeq)
              .Append(",\"success\":").Append(success ? "true" : "false")
              .Append(",\"command\":").Append(Quote(command))
              .Append(",\"body\":").Append(body);
            if (!success) sb.Append(",\"message\":").Append(Quote(error));
            sb.Append('}');
            return sb.ToString();
        }

        private static string Quote(string? s) => JsonSerializer.Serialize(s ?? string.Empty);
    }
}
