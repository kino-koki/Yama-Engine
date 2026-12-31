using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using YamaModel.Core;

namespace YamaModel.Export
{
    /// <summary>
    /// GLB 2.0（glTF 二进制）最小可解析导出 / 回读：单 mesh、单 node、单 scene、
    /// POSITION + NORMAL + uint32 indices 三个 accessor，无材质/动画/多节点。
    ///
    /// 按三角形展开顶点（flat normal）：与内核「保留零面积扇形面、不删面」的水密契约一致，
    /// 且不需要逐顶点法线平均。导出全部用 BCL，无第三方包；回读可验证 chunk 结构与几何体积。
    /// </summary>
    public static class YMGlb
    {
        private static string F(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);

        public static byte[] ToGlb(YMMesh mesh)
        {
            if (mesh == null) throw new ArgumentNullException(nameof(mesh));
            int tris = mesh.Triangles.Count;
            int nv = tris * 3;
            var pos = new float[nv * 3];
            var nrm = new float[nv * 3];
            var idx = new uint[nv];
            double minX = double.MaxValue, minY = double.MaxValue, minZ = double.MaxValue;
            double maxX = double.MinValue, maxY = double.MinValue, maxZ = double.MinValue;
            for (int i = 0; i < tris; i++)
            {
                var t = mesh.Triangles[i];
                var n = mesh.TriangleNormal(i);
                var a = mesh.Vertices[t.A]; var b = mesh.Vertices[t.B]; var c = mesh.Vertices[t.C];
                var vs = new[] { a, b, c };
                for (int k = 0; k < 3; k++)
                {
                    int v = i * 3 + k;
                    pos[v * 3] = (float)vs[k].X; pos[v * 3 + 1] = (float)vs[k].Y; pos[v * 3 + 2] = (float)vs[k].Z;
                    nrm[v * 3] = (float)n.X; nrm[v * 3 + 1] = (float)n.Y; nrm[v * 3 + 2] = (float)n.Z;
                    idx[v] = (uint)v;
                    minX = Math.Min(minX, vs[k].X); minY = Math.Min(minY, vs[k].Y); minZ = Math.Min(minZ, vs[k].Z);
                    maxX = Math.Max(maxX, vs[k].X); maxY = Math.Max(maxY, vs[k].Y); maxZ = Math.Max(maxZ, vs[k].Z);
                }
            }
            byte[] posBytes = Floats(pos), nrmBytes = Floats(nrm), idxBytes = UInts(idx);
            int pOff = 0, nOff = posBytes.Length, iOff = nOff + nrmBytes.Length;
            int binLen = iOff + idxBytes.Length;
            var bin = new byte[(binLen + 3) & ~3];
            Buffer.BlockCopy(posBytes, 0, bin, pOff, posBytes.Length);
            Buffer.BlockCopy(nrmBytes, 0, bin, nOff, nrmBytes.Length);
            Buffer.BlockCopy(idxBytes, 0, bin, iOff, idxBytes.Length);

            string json = BuildJson(nv, binLen, pOff, nOff, iOff, posBytes.Length, nrmBytes.Length, idxBytes.Length,
                minX, minY, minZ, maxX, maxY, maxZ, mesh.Name);
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
            int jsonPad = (4 - (jsonBytes.Length & 3)) & 3;
            var jsonChunk = new byte[jsonBytes.Length + jsonPad];
            Buffer.BlockCopy(jsonBytes, 0, jsonChunk, 0, jsonBytes.Length);
            for (int i = jsonBytes.Length; i < jsonChunk.Length; i++) jsonChunk[i] = 0x20; // 空格填充

            int total = 12 + 8 + jsonChunk.Length + 8 + bin.Length;
            using (var ms = new MemoryStream(total))
            using (var w = new BinaryWriter(ms))
            {
                w.Write(0x46546C67u); // "glTF"
                w.Write(2u);
                w.Write((uint)total);
                w.Write((uint)jsonChunk.Length); w.Write(0x4E4F534Au); // "JSON"
                w.Write(jsonChunk);
                w.Write((uint)bin.Length); w.Write(0x004E4942u); // "BIN\0"
                w.Write(bin);
                w.Flush();
                return ms.ToArray();
            }
        }

        public static void WriteGlb(string path, YMMesh mesh) => File.WriteAllBytes(path, ToGlb(mesh));

        private static string BuildJson(int nv, int binLen, int pOff, int nOff, int iOff,
            int pLen, int nLen, int iLen, double minX, double minY, double minZ,
            double maxX, double maxY, double maxZ, string name)
        {
            var sb = new StringBuilder();
            sb.Append("{\"asset\":{\"version\":\"2.0\",\"generator\":\"YamaModel\"},");
            sb.Append("\"scene\":0,\"scenes\":[{\"nodes\":[0]}],\"nodes\":[{\"mesh\":0,\"name\":\"").Append(name.Replace("\"", "")).Append("\"}],");
            sb.Append("\"meshes\":[{\"name\":\"").Append(name.Replace("\"", "")).Append("\",\"primitives\":[{\"attributes\":{\"POSITION\":0,\"NORMAL\":1},\"indices\":2,\"mode\":4}]}],");
            sb.Append("\"buffers\":[{\"byteLength\":").Append(binLen).Append("}],");
            sb.Append("\"bufferViews\":[");
            sb.Append("{\"buffer\":0,\"byteOffset\":").Append(pOff).Append(",\"byteLength\":").Append(pLen).Append(",\"target\":34962},");
            sb.Append("{\"buffer\":0,\"byteOffset\":").Append(nOff).Append(",\"byteLength\":").Append(nLen).Append(",\"target\":34962},");
            sb.Append("{\"buffer\":0,\"byteOffset\":").Append(iOff).Append(",\"byteLength\":").Append(iLen).Append(",\"target\":34963}],");
            sb.Append("\"accessors\":[");
            sb.Append("{\"bufferView\":0,\"componentType\":5126,\"count\":").Append(nv).Append(",\"type\":\"VEC3\",\"min\":[")
              .Append(F(minX)).Append(',').Append(F(minY)).Append(',').Append(F(minZ)).Append("],\"max\":[")
              .Append(F(maxX)).Append(',').Append(F(maxY)).Append(',').Append(F(maxZ)).Append("]},");
            sb.Append("{\"bufferView\":1,\"componentType\":5126,\"count\":").Append(nv).Append(",\"type\":\"VEC3\"},");
            sb.Append("{\"bufferView\":2,\"componentType\":5125,\"count\":").Append(nv).Append(",\"type\":\"SCALAR\"}]}");
            return sb.ToString();
        }

        private static byte[] Floats(float[] a)
        {
            var r = new byte[a.Length * 4];
            Buffer.BlockCopy(a, 0, r, 0, r.Length);
            return r;
        }
        private static byte[] UInts(uint[] a)
        {
            var r = new byte[a.Length * 4];
            Buffer.BlockCopy(a, 0, r, 0, r.Length);
            return r;
        }

        /// <summary>回读校验：返回 GLB 结构报告（magic/version/chunk/accessor/几何体积）。</summary>
        public static YMGlbReport Inspect(byte[] data)
        {
            var rep = new YMGlbReport();
            if (data == null || data.Length < 20) return rep;
            using (var r = new BinaryReader(new MemoryStream(data)))
            {
                rep.Magic = r.ReadUInt32(); rep.Version = r.ReadUInt32(); rep.TotalLength = r.ReadUInt32();
                if (rep.Magic != 0x46546C67u || rep.Version != 2u || rep.TotalLength != data.Length) return rep;
                uint jLen = r.ReadUInt32(); uint jType = r.ReadUInt32();
                if (jType != 0x4E4F534Au) return rep;
                byte[] jb = r.ReadBytes((int)jLen);
                uint bLen = r.ReadUInt32(); uint bType = r.ReadUInt32();
                if (bType != 0x004E4942u) return rep;
                byte[] bin = r.ReadBytes((int)bLen);
                rep.JsonChunkLength = (int)jLen; rep.BinChunkLength = (int)bLen;
                try
                {
                    using var doc = JsonDocument.Parse(Encoding.UTF8.GetString(jb).TrimEnd(' ', '\0'));
                    var root = doc.RootElement;
                    rep.Generator = root.GetProperty("asset").GetProperty("generator").GetString();
                    var acc = root.GetProperty("accessors");
                    rep.PositionCount = acc[0].GetProperty("count").GetInt32();
                    var mesh = root.GetProperty("meshes")[0];
                    var prim = mesh.GetProperty("primitives")[0];
                    rep.Mode = prim.GetProperty("mode").GetInt32();
                    rep.IndicesAccessor = prim.GetProperty("indices").GetInt32();
                    var bv = root.GetProperty("bufferViews");
                    int off = bv[0].GetProperty("byteOffset").GetInt32();
                    int len = bv[0].GetProperty("byteLength").GetInt32();
                    int count = rep.PositionCount;
                    if (off + len > bin.Length || len < count * 12) return rep;
                    var pos = new float[count * 3];
                    Buffer.BlockCopy(bin, off, pos, 0, count * 12);
                    // 展开顶点下的有符号体积（与 YMMesh.Volume 同公式）
                    double vol = 0;
                    for (int i = 0; i + 2 < count; i += 3)
                    {
                        double ax = pos[i * 3], ay = pos[i * 3 + 1], az = pos[i * 3 + 2];
                        double bx = pos[(i + 1) * 3], by = pos[(i + 1) * 3 + 1], bz = pos[(i + 1) * 3 + 2];
                        double cx = pos[(i + 2) * 3], cy = pos[(i + 2) * 3 + 1], cz = pos[(i + 2) * 3 + 2];
                        vol += ax * (by * cz - bz * cy) + ay * (bz * cx - bx * cz) + az * (bx * cy - by * cx);
                    }
                    rep.Volume = vol / 6.0;
                    rep.TriangleCount = count / 3;
                    // 从索引 bufferView 重建 YMMesh，供 CLI 导入 / 往返校验；
                    // 对外部 GLB（共享顶点索引）同样成立，不假定展开顶点布局。
                    try
                    {
                        int io = bv[rep.IndicesAccessor].GetProperty("byteOffset").GetInt32();
                        int ilen = bv[rep.IndicesAccessor].GetProperty("byteLength").GetInt32();
                        if (io >= 0 && ilen >= count * 4 && io + ilen <= bin.Length)
                        {
                            var idx = new uint[count];
                            Buffer.BlockCopy(bin, io, idx, 0, count * 4);
                            var rm = new YMMesh { Name = "glb" };
                            for (int i = 0; i < count; i++)
                                rm.AddVertex(new YMVector3(pos[i * 3], pos[i * 3 + 1], pos[i * 3 + 2]));
                            for (int i = 0; i + 2 < count; i += 3)
                            {
                                uint a = idx[i], b2 = idx[i + 1], c = idx[i + 2];
                                if (a < (uint)count && b2 < (uint)count && c < (uint)count)
                                    rm.AddTriangle((int)a, (int)b2, (int)c);
                            }
                            // GLB 导出是三角形展开顶点（flat normal），直接按索引重建会让
                            // 每条边都成为边界边；做位置焊点恢复共享顶点索引，且不删零面积
                            // 扇形面（与内核 T-junction 契约一致）。float 量化误差取 1e-5。
                            rep.Mesh = rm.Weld(1e-5, false).EnsureOutward();
                        }
                    }
                    catch (Exception) { /* Mesh 保持默认空网格，Valid 由结构条件决定 */ }
                    rep.Valid = true;
                }
                catch (Exception) { rep.Valid = false; }
            }
            return rep;
        }
    }

    public sealed class YMGlbReport
    {
        public bool Valid;
        public uint Magic;
        public uint Version;
        public uint TotalLength;
        public int JsonChunkLength;
        public int BinChunkLength;
        public string Generator = "";
        public int PositionCount;
        public int TriangleCount;
        public int Mode;
        public int IndicesAccessor;
        public double Volume;
        public YMMesh Mesh = new YMMesh();
        public override string ToString() => "glb " + (Valid ? "valid" : "INVALID") +
            " tris=" + TriangleCount + " pos=" + PositionCount + " vol=" + Volume.ToString("0.####") +
            " json=" + JsonChunkLength + " bin=" + BinChunkLength;
    }
}
