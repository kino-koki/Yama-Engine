using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaModel.Core;

namespace YamaModel.Pipe
{
    /// <summary>
    /// 管道操作日志：记录成功提交过的脚本序列与每步内容指纹，支持落盘 / 载入 / 重放。
    /// AI 智能体可用它复现一整段建模过程，并用最终指纹断言「重放结果一致」。
    /// 这不是撤销栈（撤销栈见 YMPipeWorkspace 的快照），而是**可复现的操作序列证据**。
    /// 纯 BCL（System.Text.Json），零依赖、零反射 DTO 序列化控件。
    /// </summary>
    public sealed class YMPipeLog
    {
        public const string Kind = "yama-pipe-log";
        public const int Version = 1;

        public sealed class Entry
        {
            public string Script { get; set; } = "";
            public string Fingerprint { get; set; } = "";
            public int Triangles { get; set; }
        }

        public List<Entry> Entries { get; } = new List<Entry>();
        public string FinalFingerprint => Entries.Count == 0 ? "" : Entries[Entries.Count - 1].Fingerprint;

        /// <summary>按脚本执行结果追加一步；只记录成功且水密的实体。</summary>
        public bool Append(string script, YMMesh mesh)
        {
            if (string.IsNullOrWhiteSpace(script) || mesh == null) return false;
            var rep = YMValidator.Validate(mesh);
            if (!rep.IsWatertight) return false;
            Entries.Add(new Entry
            {
                Script = script,
                Fingerprint = YMFingerprint.Compute(mesh),
                Triangles = mesh.TriangleCount
            });
            return true;
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(new
            {
                kind = Kind,
                version = Version,
                entries = Entries
            }, new JsonSerializerOptions { WriteIndented = true });
        }

        public void Save(string path) => File.WriteAllText(path, ToJson());

        public static bool TryLoad(string json, out YMPipeLog log)
        {
            log = new YMPipeLog();
            if (string.IsNullOrEmpty(json)) return false;
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (!root.TryGetProperty("kind", out var k) || k.GetString() != Kind) return false;
                if (!root.TryGetProperty("version", out var v) || v.GetInt32() != Version) return false;
                if (!root.TryGetProperty("entries", out var arr) || arr.ValueKind != JsonValueKind.Array) return false;
                foreach (var e in arr.EnumerateArray())
                {
                    string s = e.TryGetProperty("Script", out var sv) ? (sv.GetString() ?? "") : "";
                    string f = e.TryGetProperty("Fingerprint", out var fv) ? (fv.GetString() ?? "") : "";
                    int t = e.TryGetProperty("Triangles", out var tv) ? tv.GetInt32() : 0;
                    if (s.Length == 0 || f.Length == 0) return false;
                    log.Entries.Add(new Entry { Script = s, Fingerprint = f, Triangles = t });
                }
                return true;
            }
            catch (Exception) { log = new YMPipeLog(); return false; }
        }

        public static bool TryLoadFile(string path, out YMPipeLog log)
        {
            log = new YMPipeLog();
            try { return File.Exists(path) && TryLoad(File.ReadAllText(path), out log); }
            catch (Exception) { log = new YMPipeLog(); return false; }
        }

        /// <summary>
        /// 从空状态顺序重放全部脚本；每步比对内容指纹，最终返回网格。
        /// 任何一步失败或指纹不一致即返回 false（不吞异常、不伪造结果）。
        /// </summary>
        public bool TryReplay(out YMMesh mesh, out string message)
        {
            mesh = new YMMesh();
            message = "";
            var ws = new YMPipeWorkspace();
            for (int i = 0; i < Entries.Count; i++)
            {
                var e = Entries[i];
                if (!ws.Eval(e.Script))
                {
                    message = "step " + i + " eval failed: " + ws.LastMessage;
                    return false;
                }
                string fp = YMFingerprint.Compute(ws.Current!);
                if (fp != e.Fingerprint)
                {
                    message = "step " + i + " fingerprint mismatch: " + fp + " != " + e.Fingerprint;
                    return false;
                }
                if (ws.Current!.TriangleCount != e.Triangles)
                {
                    message = "step " + i + " triangle count mismatch";
                    return false;
                }
            }
            if (ws.Current != null) mesh = ws.Current;
            message = "replayed " + Entries.Count + " steps, final=" + mesh.TriangleCount + " tris";
            return true;
        }

        public string Describe() => Kind + " entries=" + Entries.Count + " final=" +
            (FinalFingerprint.Length >= 12 ? FinalFingerprint.Substring(0, 12) : FinalFingerprint);
    }
}
