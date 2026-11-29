using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace YamaEngine.Editor.CodeOss
{
    /// <summary>
    /// 编辑器↔运行时相机姿态（第二十八轮，E7）。
    ///
    /// 字段与 YamaEngine.Editor.EditorCameraSnapshot 一一对应，但用扁平
    /// 数值 + 自研 JSON，避免跨进程 CLR 类型依赖；float 用 InvariantCulture
    /// 的 "R" 往返，ExactEquals 用 SingleToInt32Bits 逐位比较 —— 不把
    /// 「看起来差不多」当成一致。Revision / Origin 是同步元数据，
    /// 不参与姿态内容比较。
    /// </summary>
    public sealed class YamaCameraPose
    {
        public const string OriginEditor = "editor";
        public const string OriginRuntime = "runtime";

        public float Px, Py, Pz;
        public float Yaw, Pitch, Roll;
        public float Fov, Near, Far;
        public bool Ortho;
        public float OrthoWidth;
        public float Otx, Oty, Otz;
        public float OrbitDistance;
        public int Mode;
        public long Revision;
        public string Origin = OriginEditor;

        public bool ExactEquals(YamaCameraPose? other)
        {
            if (other == null) return false;
            return BitEq(Px, other.Px) && BitEq(Py, other.Py) && BitEq(Pz, other.Pz)
                && BitEq(Yaw, other.Yaw) && BitEq(Pitch, other.Pitch) && BitEq(Roll, other.Roll)
                && BitEq(Fov, other.Fov) && BitEq(Near, other.Near) && BitEq(Far, other.Far)
                && Ortho == other.Ortho && BitEq(OrthoWidth, other.OrthoWidth)
                && BitEq(Otx, other.Otx) && BitEq(Oty, other.Oty) && BitEq(Otz, other.Otz)
                && BitEq(OrbitDistance, other.OrbitDistance) && Mode == other.Mode;
        }

        private static bool BitEq(float a, float b)
            => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

        public YamaCameraPose Clone()
        {
            return new YamaCameraPose
            {
                Px = Px, Py = Py, Pz = Pz, Yaw = Yaw, Pitch = Pitch, Roll = Roll,
                Fov = Fov, Near = Near, Far = Far, Ortho = Ortho, OrthoWidth = OrthoWidth,
                Otx = Otx, Oty = Oty, Otz = Otz, OrbitDistance = OrbitDistance,
                Mode = Mode, Revision = Revision, Origin = Origin
            };
        }

        private static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        private static string Q(string? s) => JsonSerializer.Serialize(s ?? string.Empty);

        public string ToJson()
        {
            var sb = new StringBuilder(512);
            sb.Append("{\"px\":").Append(F(Px)).Append(",\"py\":").Append(F(Py))
              .Append(",\"pz\":").Append(F(Pz)).Append(",\"yaw\":").Append(F(Yaw))
              .Append(",\"pitch\":").Append(F(Pitch)).Append(",\"roll\":").Append(F(Roll))
              .Append(",\"fov\":").Append(F(Fov)).Append(",\"near\":").Append(F(Near))
              .Append(",\"far\":").Append(F(Far))
              .Append(",\"ortho\":").Append(Ortho ? "true" : "false")
              .Append(",\"orthoWidth\":").Append(F(OrthoWidth))
              .Append(",\"otx\":").Append(F(Otx)).Append(",\"oty\":").Append(F(Oty))
              .Append(",\"otz\":").Append(F(Otz))
              .Append(",\"orbitDistance\":").Append(F(OrbitDistance))
              .Append(",\"mode\":").Append(Mode)
              .Append(",\"revision\":").Append(Revision)
              .Append(",\"origin\":").Append(Q(Origin)).Append('}');
            return sb.ToString();
        }

        public static YamaCameraPose FromJson(JsonElement e)
        {
            if (e.ValueKind != JsonValueKind.Object) throw new InvalidDataException("pose 应为对象");
            var p = new YamaCameraPose();
            p.Px = GetF(e, "px"); p.Py = GetF(e, "py"); p.Pz = GetF(e, "pz");
            p.Yaw = GetF(e, "yaw"); p.Pitch = GetF(e, "pitch"); p.Roll = GetF(e, "roll");
            p.Fov = GetF(e, "fov"); p.Near = GetF(e, "near"); p.Far = GetF(e, "far");
            p.Ortho = GetB(e, "ortho"); p.OrthoWidth = GetF(e, "orthoWidth");
            p.Otx = GetF(e, "otx"); p.Oty = GetF(e, "oty"); p.Otz = GetF(e, "otz");
            p.OrbitDistance = GetF(e, "orbitDistance");
            p.Mode = GetI(e, "mode");
            p.Revision = GetL(e, "revision");
            p.Origin = GetS(e, "origin");
            return p;
        }

        public static YamaCameraPose FromJson(string json)
        {
            using var d = JsonDocument.Parse(json);
            return FromJson(d.RootElement.Clone());
        }

        private static float GetF(JsonElement e, string n)
            => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number
                ? v.GetSingle() : throw new InvalidDataException("pose 缺 " + n);
        private static bool GetB(JsonElement e, string n)
            => e.TryGetProperty(n, out var v) && (v.ValueKind == JsonValueKind.True || v.ValueKind == JsonValueKind.False)
                ? v.GetBoolean() : throw new InvalidDataException("pose 缺 " + n);
        private static int GetI(JsonElement e, string n)
            => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number
                ? v.GetInt32() : throw new InvalidDataException("pose 缺 " + n);
        private static long GetL(JsonElement e, string n)
            => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number
                ? v.GetInt64() : throw new InvalidDataException("pose 缺 " + n);
        private static string GetS(JsonElement e, string n)
            => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String
                ? (v.GetString() ?? string.Empty) : throw new InvalidDataException("pose 缺 " + n);
    }

    /// <summary>ReceiveRemote 的判定结果，全部可观测，不静默覆盖。</summary>
    public sealed class YamaCameraSyncDecision
    {
        public bool Applied { get; init; }
        public bool Conflict { get; init; }
        public bool EchoSuppressed { get; init; }
        public string Reason { get; init; } = string.Empty;
        public long Revision { get; init; }
    }

    /// <summary>可回放的确定性同步状态。</summary>
    public sealed class YamaCameraSyncState
    {
        public string? LocalJson { get; init; }
        public long Revision { get; init; }
        public long AppliedLocal { get; init; }
        public long AppliedRemote { get; init; }
        public long EchoesSuppressed { get; init; }
        public long Conflicts { get; init; }
    }

    /// <summary>
    /// 编辑器↔运行时相机双向同步状态机（第二十八轮）。
    ///
    /// 三件事是硬要求，都做成可观测计数而不是注释：
    ///  1. **echo suppression**：远端姿态应用后绝不产生回环 outbound，
    ///     否则两端会无限来回震荡（Godot 3 远程摄像机复制的经典坑）。
    ///  2. **显式冲突**：同 revision 但姿态内容不同 → Conflicts++ 且
    ///     保留本地、不静默覆盖、不吞。
    ///  3. **确定性回放**：SnapshotState / RestoreState 逐位一致，
    ///     不读时钟、不读全局状态、不用 Dictionary 遍历顺序。
    ///
    /// 这是状态层，不是传输层；传输由 YamaCameraSyncEndpoint 走
    /// Content-Length 帧通道，跨进程由宿主注入 Stream。
    /// </summary>
    public sealed class YamaCameraSyncLink
    {
        private readonly Queue<YamaCameraPose> _outbound = new();
        private YamaCameraPose? _local;
        private long _revision;

        public long AppliedLocal { get; private set; }
        public long AppliedRemote { get; private set; }
        public long EchoesSuppressed { get; private set; }
        public long Conflicts { get; private set; }
        public int PendingOutboundCount => _outbound.Count;
        public YamaCameraPose? Local => _local?.Clone();
        public long Revision => _revision;

        /// <summary>本地（编辑器）产生新姿态：revision++ 并入 outbound 队列。</summary>
        public YamaCameraPose PushLocal(YamaCameraPose pose)
        {
            if (pose == null) throw new ArgumentNullException(nameof(pose));
            var p = pose.Clone();
            _revision++;
            p.Revision = _revision;
            p.Origin = YamaCameraPose.OriginEditor;
            _local = p.Clone();
            _outbound.Enqueue(p.Clone());
            AppliedLocal++;
            return p.Clone();
        }

        /// <summary>取走待发姿态（清空队列）。</summary>
        public IReadOnlyList<YamaCameraPose> DrainOutbound()
        {
            var arr = _outbound.ToArray();
            _outbound.Clear();
            return arr;
        }

        /// <summary>收到远端姿态；不产生回环 outbound。</summary>
        public YamaCameraSyncDecision ReceiveRemote(YamaCameraPose pose)
        {
            if (pose == null) throw new ArgumentNullException(nameof(pose));
            var incoming = pose.Clone();
            if (_local == null)
            {
                _local = incoming.Clone();
                _revision = incoming.Revision;
                AppliedRemote++;
                EchoesSuppressed++;
                return new YamaCameraSyncDecision
                {
                    Applied = true, EchoSuppressed = true, Reason = "first-remote-pose",
                    Revision = incoming.Revision
                };
            }
            long localRev = _local.Revision;
            bool sameContent = _local.ExactEquals(incoming);
            if (incoming.Revision < localRev)
            {
                EchoesSuppressed++;
                return new YamaCameraSyncDecision
                {
                    EchoSuppressed = true, Reason = "stale-revision", Revision = localRev
                };
            }
            if (incoming.Revision == localRev)
            {
                if (sameContent)
                {
                    EchoesSuppressed++;
                    return new YamaCameraSyncDecision
                    {
                        EchoSuppressed = true, Reason = "echo", Revision = localRev
                    };
                }
                Conflicts++;
                return new YamaCameraSyncDecision
                {
                    Conflict = true, Reason = "same-revision-divergent-pose", Revision = localRev
                };
            }
            _local = incoming.Clone();
            _revision = incoming.Revision;
            AppliedRemote++;
            EchoesSuppressed++;
            return new YamaCameraSyncDecision
            {
                Applied = true, EchoSuppressed = true,
                Reason = "remote-newer-revision", Revision = incoming.Revision
            };
        }

        public YamaCameraSyncState SnapshotState() => new YamaCameraSyncState
        {
            LocalJson = _local?.ToJson(), Revision = _revision,
            AppliedLocal = AppliedLocal, AppliedRemote = AppliedRemote,
            EchoesSuppressed = EchoesSuppressed, Conflicts = Conflicts
        };

        public void RestoreState(YamaCameraSyncState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            _local = state.LocalJson == null ? null : YamaCameraPose.FromJson(state.LocalJson);
            _revision = state.Revision;
            AppliedLocal = state.AppliedLocal;
            AppliedRemote = state.AppliedRemote;
            EchoesSuppressed = state.EchoesSuppressed;
            Conflicts = state.Conflicts;
            _outbound.Clear();
        }
    }

    /// <summary>
    /// E7 帧协议端点（第二十八轮）。与 E8 共用 YamaDebugFrameCodec 的
    /// Content-Length 帧边界和 debug-protocol 的
    /// protocolVersion / direction / type / requestId / payload / error 结构。
    ///
    /// camera_pose 是请求，camera_ack 是响应；把 camera_ack 当请求发来、
    /// 未知 type、非法 JSON、protocolVersion≠1、缺 pose 一律
    /// error 非空 + FailedRequests++，不吞、不制造假绿。
    /// </summary>
    public sealed class YamaCameraSyncEndpoint
    {
        private readonly YamaCameraSyncLink _link;
        private long _seq;

        public long HandledRequests { get; private set; }
        public long FailedRequests { get; private set; }
        public long AcksGenerated { get; private set; }
        public YamaCameraSyncLink Link => _link;

        public YamaCameraSyncEndpoint(YamaCameraSyncLink link)
            => _link = link ?? throw new ArgumentNullException(nameof(link));

        /// <summary>本地产生姿态并作为 camera_pose 帧发出。</summary>
        public YamaCameraPose SendPose(YamaDebugFrameChannel channel, YamaCameraPose pose,
                                       string requestId)
        {
            if (channel == null) throw new ArgumentNullException(nameof(channel));
            var p = _link.PushLocal(pose);
            _link.DrainOutbound();   // 由本端点直接发，不走积压队列
            string req = "{\"protocolVersion\":1,\"direction\":\"editor->runtime\","
                + "\"type\":\"camera_pose\",\"requestId\":"
                + JsonSerializer.Serialize(requestId)
                + ",\"payload\":{\"pose\":" + p.ToJson() + "}}";
            channel.Send(req);
            return p;
        }

        /// <summary>处理一条请求，返回 runtime->editor 的 camera_ack response。</summary>
        public string Handle(string requestJson)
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
                if (type == "camera_ack")
                    throw new InvalidDataException("camera_ack 是响应类型，不应作为请求");
                if (type != "camera_pose")
                    throw new InvalidDataException("未知消息 type: " + type);
                JsonElement pl = root.TryGetProperty("payload", out var p) ? p : default;
                if (pl.ValueKind != JsonValueKind.Object
                    || !pl.TryGetProperty("pose", out var pe))
                    throw new InvalidDataException("camera_pose 缺 payload.pose");
                var pose = YamaCameraPose.FromJson(pe);
                var dec = _link.ReceiveRemote(pose);
                _seq++;
                var sb = new StringBuilder(256);
                sb.Append("{\"seq\":").Append(_seq)
                  .Append(",\"applied\":").Append(dec.Applied ? "true" : "false")
                  .Append(",\"conflict\":").Append(dec.Conflict ? "true" : "false")
                  .Append(",\"echoSuppressed\":").Append(dec.EchoSuppressed ? "true" : "false")
                  .Append(",\"revision\":").Append(dec.Revision)
                  .Append(",\"reason\":").Append(JsonSerializer.Serialize(dec.Reason))
                  .Append('}');
                payload = sb.ToString();
                AcksGenerated++;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                payload = "{}";
                FailedRequests++;
            }
            var resp = new StringBuilder(256);
            resp.Append("{\"protocolVersion\":1,\"direction\":\"runtime->editor\",")
                .Append("\"type\":\"camera_ack\",\"requestId\":")
                .Append(JsonSerializer.Serialize(requestId))
                .Append(",\"payload\":").Append(payload)
                .Append(",\"error\":").Append(error == null ? "null"
                    : JsonSerializer.Serialize(error)).Append('}');
            return resp.ToString();
        }

        /// <summary>从帧通道收一帧、处理、回一帧；干净 EOF 返回 false。</summary>
        public bool ServeOne(YamaDebugFrameChannel channel)
        {
            if (channel == null) throw new ArgumentNullException(nameof(channel));
            string? req = channel.Receive();
            if (req == null) return false;
            channel.Send(Handle(req));
            return true;
        }
    }

    /// <summary>
    /// 真引用 YamaEngine.Editor.EditorCameraController（第二十八轮）。
    ///
    /// 与 E8 不同：EditorCameraController() 无参构造只 new EditorCamera +
    /// RecalculateVectors()，不拉 RHI / GPU，所以 CI **可以真实例化**。
    /// Capture 走真的 CreateSnapshot()，Apply 走真的 RestoreSnapshot()，
    /// 不改那个 994 行文件一个字。未注入时降级（Attached=false，
    /// Capture 返回 null、Apply 返回 false），不谎报已挂载。
    /// </summary>
    public sealed class YamaEditorCameraAdapter
    {
        private EditorCameraController? _controller;

        public bool Attached => _controller != null;
        public YamaEditorCameraAdapter(EditorCameraController? controller = null)
            => _controller = controller;

        public void Attach(EditorCameraController? controller) => _controller = controller;

        public YamaCameraPose? Capture()
        {
            if (_controller == null) return null;
            EditorCameraSnapshot s = _controller.CreateSnapshot();
            return FromSnapshot(s);
        }

        public bool Apply(YamaCameraPose pose)
        {
            if (_controller == null || pose == null) return false;
            var s = new EditorCameraSnapshot
            {
                Position = new System.Numerics.Vector3(pose.Px, pose.Py, pose.Pz),
                Yaw = pose.Yaw, Pitch = pose.Pitch, Roll = pose.Roll,
                FieldOfView = pose.Fov, NearClip = pose.Near, FarClip = pose.Far,
                IsOrthographic = pose.Ortho, OrthographicWidth = pose.OrthoWidth,
                OrbitTarget = new System.Numerics.Vector3(pose.Otx, pose.Oty, pose.Otz),
                OrbitDistance = pose.OrbitDistance,
                Mode = (YamaEngine.Editor.CameraMode)pose.Mode
            };
            _controller.RestoreSnapshot(s);
            return true;
        }

        /// <summary>Capture 出来的姿态与给定姿态内容逐位一致（忽略 revision / origin）。</summary>
        public bool Matches(YamaCameraPose pose)
        {
            var now = Capture();
            return now != null && now.ExactEquals(pose);
        }

        private static YamaCameraPose FromSnapshot(EditorCameraSnapshot s)
        {
            return new YamaCameraPose
            {
                Px = s.Position.X, Py = s.Position.Y, Pz = s.Position.Z,
                Yaw = s.Yaw, Pitch = s.Pitch, Roll = s.Roll,
                Fov = s.FieldOfView, Near = s.NearClip, Far = s.FarClip,
                Ortho = s.IsOrthographic, OrthoWidth = s.OrthographicWidth,
                Otx = s.OrbitTarget.X, Oty = s.OrbitTarget.Y, Otz = s.OrbitTarget.Z,
                OrbitDistance = s.OrbitDistance, Mode = (int)s.Mode,
                Revision = 0, Origin = YamaCameraPose.OriginEditor
            };
        }
    }
}
