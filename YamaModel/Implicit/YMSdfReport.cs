using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using YamaModel.Core;

namespace YamaModel.Implicit
{
    /// <summary>
    /// SDF 表达式网格的结构化观察报告：表达式统计 / 表达式指纹 / 参数 /
    /// 校验结论 / 网格内容指纹，串成"文本 → 等值面 → 可复现实体"的证据链。
    /// 纯 BCL（System.Text.Json），零依赖、零反射 DTO 序列化控件。
    /// </summary>
    public static class YMSdfReport
    {
        public const string Kind = "yama-sdf-report";
        public const int Version = 1;

        public sealed class Model
        {
            public string kind = Kind;
            public int version = Version;
            public string expression = "";
            public string expressionFingerprint = "";
            public string meshFingerprint = "";
            public int tokens, nodes, primitives, operators;
            public int resolution;
            public double[] min = new double[3];
            public double[] max = new double[3];
            public int triangles, boundaryEdges, nonManifoldEdges, flippedPairs;
            public bool watertight;
            public double volume;
        }

        /// <summary>表达式文本规范化指纹（去空白 + 小写，SHA256 hex）。</summary>
        public static string Fingerprint(string text)
        {
            var sb = new StringBuilder();
            foreach (char c in text ?? "")
                if (!char.IsWhiteSpace(c)) sb.Append(char.ToLowerInvariant(c));
            using (var sha = SHA256.Create())
            {
                byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
                var o = new StringBuilder(h.Length * 2);
                foreach (byte b in h) o.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                return o.ToString();
            }
        }

        public static Model Build(string expr, YMMesh mesh, YMVector3 min, YMVector3 max, int resolution)
        {
            if (mesh == null) mesh = new YMMesh();
            var st = YMSdfExpr.Analyze(expr ?? "");
            var rep = YMValidator.Validate(mesh);
            var m = new Model
            {
                expression = expr ?? "",
                expressionFingerprint = Fingerprint(expr ?? ""),
                meshFingerprint = YMFingerprint.Compute(mesh),
                tokens = st.Tokens, nodes = st.Nodes, primitives = st.Primitives,
                operators = st.Operators, resolution = resolution,
                min = new[] { min.X, min.Y, min.Z }, max = new[] { max.X, max.Y, max.Z },
                triangles = mesh.TriangleCount,
                boundaryEdges = rep.BoundaryEdges, nonManifoldEdges = rep.NonManifoldEdges,
                flippedPairs = rep.FlippedPairs, watertight = rep.IsWatertight,
                volume = rep.Volume
            };
            return m;
        }

        // Model 用 public 字段做轻量 DTO；System.Text.Json 默认只序列化属性，
        // 必须 IncludeFields，否则报告退化成 {} 且 TryLoad 永远失败。
        public static string ToJson(Model m) =>
            JsonSerializer.Serialize(m, new JsonSerializerOptions
            { WriteIndented = true, IncludeFields = true });

        public static void Save(string path, Model m) => File.WriteAllText(path, ToJson(m));

        /// <summary>回读并校验结构完整性（kind/version/指纹格式/字段一致性），不伪造数据。</summary>
        public static bool TryLoad(string json, out Model m)
        {
            m = new Model();
            if (string.IsNullOrEmpty(json)) return false;
            try
            {
                using var doc = JsonDocument.Parse(json);
                var r = doc.RootElement;
                if (!r.TryGetProperty("kind", out var k) || k.GetString() != Kind) return false;
                if (!r.TryGetProperty("version", out var v) || v.GetInt32() != Version) return false;
                string expr = r.GetProperty("expression").GetString() ?? "";
                string efp = r.GetProperty("expressionFingerprint").GetString() ?? "";
                string mfp = r.GetProperty("meshFingerprint").GetString() ?? "";
                if (efp.Length != 64 || mfp.Length != 64 || efp != Fingerprint(expr)) return false;
                m = new Model
                {
                    expression = expr, expressionFingerprint = efp, meshFingerprint = mfp,
                    tokens = r.GetProperty("tokens").GetInt32(),
                    nodes = r.GetProperty("nodes").GetInt32(),
                    primitives = r.GetProperty("primitives").GetInt32(),
                    operators = r.GetProperty("operators").GetInt32(),
                    resolution = r.GetProperty("resolution").GetInt32(),
                    triangles = r.GetProperty("triangles").GetInt32(),
                    boundaryEdges = r.GetProperty("boundaryEdges").GetInt32(),
                    nonManifoldEdges = r.GetProperty("nonManifoldEdges").GetInt32(),
                    flippedPairs = r.GetProperty("flippedPairs").GetInt32(),
                    watertight = r.GetProperty("watertight").GetBoolean(),
                    volume = r.GetProperty("volume").GetDouble()
                };
                var mn = r.GetProperty("min"); var mx = r.GetProperty("max");
                m.min = new[] { mn[0].GetDouble(), mn[1].GetDouble(), mn[2].GetDouble() };
                m.max = new[] { mx[0].GetDouble(), mx[1].GetDouble(), mx[2].GetDouble() };
                return true;
            }
            catch (Exception) { m = new Model(); return false; }
        }

        public static string Describe(Model m) => Kind + " expr=" + m.expressionFingerprint.Substring(0, 12) +
            " mesh=" + m.meshFingerprint.Substring(0, 12) + " tris=" + m.triangles +
            " watertight=" + m.watertight;
    }
}
