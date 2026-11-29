using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YamaEngine.Editor.CodeOss
{
    /// <summary>
    /// 远程检查器节点（第二十七轮，E8）。
    /// 运行时进程里一个可检查对象的属性快照；所有值都是字符串，避免跨进程序列化
    /// 依赖具体 CLR 类型。Properties 是内存字典，**不写磁盘**。
    /// </summary>
    public sealed class YamaInspectorNode
    {
        public string NodeId { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string TypeName { get; init; } = string.Empty;
        public Dictionary<string, string> Properties { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>
    /// 运行时属性注册表。Godot 3.5「远程检查器」的硬语义是**改动不持久化**：
    /// 这里 PersistedWrites 恒为 0，没有任何 File/序列化落盘调用；
    /// WriteCount 只统计内存写，让「改了但不持久化」变成可观测断言。
    /// </summary>
    public sealed class YamaInspectorStore
    {
        private readonly Dictionary<string, YamaInspectorNode> _nodes = new(StringComparer.Ordinal);

        public int NodeCount => _nodes.Count;
        public long WriteCount { get; private set; }
        public long PersistedWrites => 0;
        public IEnumerable<string> NodeIds => _nodes.Keys;

        public bool Register(string nodeId, string name, string typeName,
                             IEnumerable<KeyValuePair<string, string>>? properties = null)
        {
            if (string.IsNullOrWhiteSpace(nodeId)) return false;
            var node = new YamaInspectorNode
            {
                NodeId = nodeId, Name = name ?? string.Empty, TypeName = typeName ?? string.Empty
            };
            if (properties != null)
                foreach (var kv in properties) node.Properties[kv.Key] = kv.Value ?? string.Empty;
            _nodes[nodeId] = node;
            return true;
        }

        public YamaInspectorNode? Find(string nodeId)
            => string.IsNullOrEmpty(nodeId) ? null
               : (_nodes.TryGetValue(nodeId, out var n) ? n : null);

        public bool SetProperty(string nodeId, string name, string value)
        {
            var n = Find(nodeId);
            if (n == null || string.IsNullOrWhiteSpace(name)) return false;
            n.Properties[name] = value ?? string.Empty;
            WriteCount++;
            return true;
        }

        public IReadOnlyDictionary<string, string> Snapshot(string nodeId)
        {
            var n = Find(nodeId);
            return n == null ? new Dictionary<string, string>(StringComparer.Ordinal)
                             : new Dictionary<string, string>(n.Properties, StringComparer.Ordinal);
        }

        public bool Remove(string nodeId)
            => !string.IsNullOrEmpty(nodeId) && _nodes.Remove(nodeId);

        public void Clear() => _nodes.Clear();
    }

    /// <summary>
    /// 远程检查器消息服务端（第二十七轮）。
    ///
    /// schemas/debug-protocol.schema.json 的 type 枚举里早就有
    /// inspect_node / set_property / get_locals / watch_add / watch_remove /
    /// pause，但全仓此前没有任何消费端（InspectNode / SetProperty /
    /// RemoteInspector 均 0 处）。本类把这 6 类消息真的分派到
    /// YamaInspectorStore，帧边界复用 YamaDebugFrameCodec 的
    /// Content-Length 格式 —— 帧层统一，消息层与 DAP 分开。
    ///
    /// 未知 type / 非法 JSON / protocolVersion≠1 一律返回 error 非空的
    /// response 并计入 FailedRequests，不吞异常、不制造假绿。
    /// </summary>
    public sealed class YamaRemoteInspectorServer
    {
        private readonly YamaInspectorStore _store;
        private readonly List<string> _watches = new();
        private readonly Dictionary<string, string> _locals = new(StringComparer.Ordinal);

        public long HandledRequests { get; private set; }
        public long FailedRequests { get; private set; }
        public bool IsPaused { get; private set; }
        public IReadOnlyList<string> Watches => _watches;
        public IReadOnlyDictionary<string, string> Locals => _locals;
        public YamaInspectorStore Store => _store;

        public YamaRemoteInspectorServer(YamaInspectorStore store)
            => _store = store ?? throw new ArgumentNullException(nameof(store));

        /// <summary>宿主注入运行时局部变量快照，供 get_locals 返回。</summary>
        public void SetLocal(string name, string value)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            _locals[name] = value ?? string.Empty;
        }

        /// <summary>处理一条 editor->runtime 消息，返回 runtime->editor response。</summary>
        public string Dispatch(string requestJson)
        {
            HandledRequests++;
            string requestId = string.Empty;
            string type = string.Empty;
            string payload = "{}";
            string? error = null;
            try
            {
                if (string.IsNullOrWhiteSpace(requestJson))
                    throw new InvalidDataException("空消息");
                using var doc = JsonDocument.Parse(requestJson);
                JsonElement root = doc.RootElement;
                int version = root.TryGetProperty("protocolVersion", out var v) ? v.GetInt32() : 0;
                if (version != 1) throw new InvalidDataException("protocolVersion 应为 1");
                if (root.TryGetProperty("requestId", out var rid))
                    requestId = rid.GetString() ?? string.Empty;
                if (root.TryGetProperty("type", out var t))
                    type = t.GetString() ?? string.Empty;
                JsonElement pl = root.TryGetProperty("payload", out var p)
                    ? p : default;

                switch (type)
                {
                    case "inspect_node": payload = HandleInspect(pl); break;
                    case "set_property": payload = HandleSetProperty(pl); break;
                    case "get_locals": payload = HandleLocals(); break;
                    case "watch_add": payload = HandleWatch(pl, true); break;
                    case "watch_remove": payload = HandleWatch(pl, false); break;
                    case "pause":
                        IsPaused = true;
                        payload = "{\"paused\":true}";
                        break;
                    default:
                        throw new InvalidDataException("未知消息 type: " + type);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                payload = "{}";
                FailedRequests++;
            }
            return BuildResponse(requestId, payload, error);
        }

        /// <summary>从帧通道收一帧、分派、回一帧；干净 EOF 返回 false。</summary>
        public bool ServeOne(YamaDebugFrameChannel channel)
        {
            if (channel == null) throw new ArgumentNullException(nameof(channel));
            string? req = channel.Receive();
            if (req == null) return false;
            channel.Send(Dispatch(req));
            return true;
        }

        /// <summary>持续服务直到流干净结束或被取消，返回已服务的帧数。</summary>
        public int ServeUntilClosed(YamaDebugFrameChannel channel, CancellationToken ct = default)
        {
            int served = 0;
            while (!ct.IsCancellationRequested && ServeOne(channel)) served++;
            return served;
        }

        private string HandleInspect(JsonElement pl)
        {
            string id = Str(pl, "nodeId");
            var node = _store.Find(id);
            var sb = new StringBuilder(256);
            sb.Append("{\"nodeId\":").Append(Quote(id));
            if (node == null) return sb.Append(",\"found\":false}").ToString();
            sb.Append(",\"found\":true,\"name\":").Append(Quote(node.Name))
              .Append(",\"typeName\":").Append(Quote(node.TypeName))
              .Append(",\"properties\":").Append(Props(node.Properties))
              .Append('}');
            return sb.ToString();
        }

        private string HandleSetProperty(JsonElement pl)
        {
            string id = Str(pl, "nodeId");
            string name = Str(pl, "name");
            string value = Str(pl, "value");
            if (id.Length == 0 || name.Length == 0)
                throw new InvalidDataException("set_property 缺 nodeId / name");
            bool applied = _store.SetProperty(id, name, value);
            if (!applied) throw new InvalidDataException("节点不存在: " + id);
            return "{\"nodeId\":" + Quote(id) + ",\"name\":" + Quote(name)
                 + ",\"value\":" + Quote(value)
                 + ",\"applied\":true,\"persisted\":false}";
        }

        private string HandleLocals()
            => "{\"locals\":" + Props(_locals) + ",\"count\":" + _locals.Count + "}";

        private string HandleWatch(JsonElement pl, bool add)
        {
            string expr = Str(pl, "expression");
            if (expr.Length == 0) throw new InvalidDataException("watch 缺 expression");
            if (add)
            {
                if (!_watches.Contains(expr)) _watches.Add(expr);
            }
            else _watches.Remove(expr);
            return "{\"expression\":" + Quote(expr)
                 + ",\"watchCount\":" + _watches.Count + "}";
        }

        private string BuildResponse(string requestId, string payload, string? error)
        {
            var sb = new StringBuilder(256);
            sb.Append("{\"protocolVersion\":1,\"direction\":\"runtime->editor\",")
              .Append("\"type\":\"response\",\"requestId\":").Append(Quote(requestId))
              .Append(",\"payload\":").Append(payload)
              .Append(",\"error\":").Append(error == null ? "null" : Quote(error))
              .Append('}');
            return sb.ToString();
        }

        private static string Str(JsonElement pl, string name)
            => pl.ValueKind == JsonValueKind.Object
               && pl.TryGetProperty(name, out var e)
               && e.ValueKind == JsonValueKind.String
                ? e.GetString() ?? string.Empty : string.Empty;

        private static string Props(IReadOnlyDictionary<string, string> props)
        {
            var sb = new StringBuilder(256);
            sb.Append('{');
            bool first = true;
            foreach (var kv in props)
            {
                if (!first) sb.Append(',');
                first = false;
                sb.Append(Quote(kv.Key)).Append(':').Append(Quote(kv.Value));
            }
            return sb.Append('}').ToString();
        }

        private static string Quote(string? s) => JsonSerializer.Serialize(s ?? string.Empty);
    }

    /// <summary>
    /// 把 EditorEngineBridge 的公开只读状态映射成远程检查器节点（第二十七轮）。
    ///
    /// 这是 E8「编辑器↔运行时」的接线点：**真引用 EditorEngineBridge 的公开
    /// API**，但一个字都不改那个 1412 行 GPU 类 —— 它的构造会拉起 ECS /
    /// AssetDatabase / RHI 设备，CI 无 GPU 环境不能碰。桥接实例由宿主注入；
    /// 未注入（null）时注册 editor/offline 降级节点，BridgeAttached=false，
    /// 不谎报已挂载。
    /// </summary>
    public sealed class YamaEditorEngineInspectorAdapter
    {
        private readonly YamaInspectorStore _store;
        private EditorEngineBridge? _bridge;

        public bool BridgeAttached => _bridge != null;
        public YamaInspectorStore Store => _store;

        public YamaEditorEngineInspectorAdapter(YamaInspectorStore store)
            => _store = store ?? throw new ArgumentNullException(nameof(store));

        public void Attach(EditorEngineBridge? bridge)
        {
            _bridge = bridge;
            DetachNodes();
            if (bridge == null)
            {
                _store.Register("editor/offline", "Editor (offline)", "YamaEditor",
                    new[] { KV("attached", "false"), KV("reason", "no-bridge-injected") });
                return;
            }
            var scene = bridge.CurrentScene;
            _store.Register("editor/scene", scene.Name, "EditorScene", new[]
            {
                KV("name", scene.Name), KV("objectCount", scene.ObjectCount.ToString()),
                KV("isActive", scene.IsActive ? "true" : "false"), KV("filePath", scene.FilePath)
            });
            _store.Register("editor/viewport", "Viewport", "RHISwapChain", new[]
            {
                KV("width", bridge.ViewportWidth.ToString()),
                KV("height", bridge.ViewportHeight.ToString())
            });
            _store.Register("editor/runtime", "Runtime", "EditorEngineBridge", new[]
            {
                KV("gpuAvailable", bridge.IsGpuAvailable ? "true" : "false"),
                KV("postProcessEnabled", bridge.IsPostProcessEnabled ? "true" : "false"),
                KV("physicsRenderTargets", bridge.PhysicsRenderTargetCount.ToString()),
                KV("disposed", bridge.IsDisposed ? "true" : "false")
            });
        }

        /// <summary>宿主在 Tick 后调用，重新同步公开状态（仍是内存快照，不落盘）。</summary>
        public void Refresh() => Attach(_bridge);

        private void DetachNodes()
        {
            foreach (var id in new[] { "editor/offline", "editor/scene",
                                       "editor/viewport", "editor/runtime" })
                _store.Remove(id);
        }

        private static KeyValuePair<string, string> KV(string k, string v)
            => new KeyValuePair<string, string>(k, v);
    }

    /// <summary>
    /// 命名管道宿主（第二十七轮）。**真实使用 System.IO.Pipes**：
    /// NamedPipeServerStream 起监听、WaitForConnectionAsync 等连接、把接到的
    /// 双工流交给 YamaDebugFrameChannel 跑远程检查器消息循环；
    /// NamedPipeClientStream 是编辑器侧连接入口。
    ///
    /// 诚实边界：本类建管道、等连接、跑帧循环，但**不启动子进程**
    /// （Process.Start 由宿主注入后才构成完整跨进程会话）；CI 里用可注入
    /// 双工 Stream 验证帧与消息闭环，并断言这里确实构造出真实管道类型，
    /// 不跑 WaitForConnection 端到端。
    /// </summary>
    public sealed class YamaNamedPipeDebugHost
    {
        public const string DefaultPipeName = "yama-remote-inspector";

        public int ListenersCreated { get; private set; }
        public int ClientsCreated { get; private set; }
        public string ServerStreamTypeName => typeof(NamedPipeServerStream).FullName ?? string.Empty;
        public string ClientStreamTypeName => typeof(NamedPipeClientStream).FullName ?? string.Empty;

        public NamedPipeServerStream CreateServerStream(string pipeName)
        {
            if (string.IsNullOrWhiteSpace(pipeName))
                throw new ArgumentException("pipeName 不能为空", nameof(pipeName));
            var s = new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1,
                PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            ListenersCreated++;
            return s;
        }

        public NamedPipeClientStream CreateClientStream(string pipeName)
        {
            if (string.IsNullOrWhiteSpace(pipeName))
                throw new ArgumentException("pipeName 不能为空", nameof(pipeName));
            var c = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut,
                PipeOptions.Asynchronous);
            ClientsCreated++;
            return c;
        }

        /// <summary>起监听 → 等连接 → 跑帧循环，返回服务过的帧数。宿主注入 ct 控制生命周期。</summary>
        public async Task<int> RunAsync(string pipeName, YamaRemoteInspectorServer server,
                                        CancellationToken ct)
        {
            if (server == null) throw new ArgumentNullException(nameof(server));
            using var pipe = CreateServerStream(pipeName);
            await pipe.WaitForConnectionAsync(ct).ConfigureAwait(false);
            var channel = new YamaDebugFrameChannel(pipe, pipe);
            return server.ServeUntilClosed(channel, ct);
        }
    }

    /// <summary>编辑器侧连接助手：连上之后把流交给 YamaDebugFrameChannel 即可发消息。</summary>
    public static class YamaRemoteInspectorClient
    {
        public static NamedPipeClientStream Connect(string pipeName, int timeoutMs,
                                                   YamaNamedPipeDebugHost host)
        {
            if (host == null) throw new ArgumentNullException(nameof(host));
            var c = host.CreateClientStream(pipeName);
            try { c.Connect(timeoutMs); }
            catch { c.Dispose(); throw; }
            return c;
        }
    }
}
