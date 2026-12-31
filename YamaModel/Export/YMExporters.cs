using System.Text;
using YamaModel.Core;

namespace YamaModel.Export
{
    /// <summary>纯 C# 网格 I/O：STL（二进制 + ASCII）、OBJ；STL 可回读形成闭环。</summary>
    public static class YMExporters
    {
        public static byte[] ToStlBinary(YMMesh mesh)
        {
            using (var ms = new MemoryStream())
            using (var w = new BinaryWriter(ms))
            {
                var header = new byte[80];
                var tag = System.Text.Encoding.ASCII.GetBytes("YamaModel binary STL");
                System.Array.Copy(tag, header, System.Math.Min(tag.Length, header.Length));
                w.Write(header);
                w.Write((uint)mesh.Triangles.Count);
                for (int i = 0; i < mesh.Triangles.Count; i++)
                {
                    var n = mesh.TriangleNormal(i);
                    w.Write((float)n.X); w.Write((float)n.Y); w.Write((float)n.Z);
                    var t = mesh.Triangles[i];
                    WriteVec(w, mesh.Vertices[t.A]);
                    WriteVec(w, mesh.Vertices[t.B]);
                    WriteVec(w, mesh.Vertices[t.C]);
                    w.Write((ushort)0);
                }
                w.Flush();
                return ms.ToArray();
            }
        }
        private static void WriteVec(BinaryWriter w, YMVector3 v)
        { w.Write((float)v.X); w.Write((float)v.Y); w.Write((float)v.Z); }

        public static string ToStlAscii(YMMesh mesh)
        {
            var sb = new StringBuilder();
            sb.AppendLine("solid " + mesh.Name);
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var n = mesh.TriangleNormal(i);
                sb.Append("  facet normal ").Append(F(n.X)).Append(' ').Append(F(n.Y)).Append(' ').AppendLine(F(n.Z));
                sb.AppendLine("    outer loop");
                var t = mesh.Triangles[i];
                sb.AppendLine("      vertex " + F(mesh.Vertices[t.A].X) + " " + F(mesh.Vertices[t.A].Y) + " " + F(mesh.Vertices[t.A].Z));
                sb.AppendLine("      vertex " + F(mesh.Vertices[t.B].X) + " " + F(mesh.Vertices[t.B].Y) + " " + F(mesh.Vertices[t.B].Z));
                sb.AppendLine("      vertex " + F(mesh.Vertices[t.C].X) + " " + F(mesh.Vertices[t.C].Y) + " " + F(mesh.Vertices[t.C].Z));
                sb.AppendLine("    endloop");
                sb.AppendLine("  endfacet");
            }
            sb.AppendLine("endsolid " + mesh.Name);
            return sb.ToString();
        }
        private static string F(double v) => v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);

        public static string ToObj(YMMesh mesh)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# YamaModel OBJ export");
            sb.AppendLine("o " + mesh.Name);
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                sb.Append("v ").Append(F(v.X)).Append(' ').Append(F(v.Y)).Append(' ').AppendLine(F(v.Z));
            }
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                sb.AppendLine("f " + (t.A + 1) + " " + (t.B + 1) + " " + (t.C + 1));
            }
            return sb.ToString();
        }

        public static void WriteStl(string path, YMMesh mesh) => File.WriteAllBytes(path, ToStlBinary(mesh));
        public static void WriteObj(string path, YMMesh mesh) => File.WriteAllText(path, ToObj(mesh));
    }

    public static class YMImporters
    {
        public static YMMesh FromStlBinary(byte[] data)
        {
            var m = new YMMesh { Name = "stl" };
            if (data == null || data.Length < 84) return m;
            using (var ms = new MemoryStream(data))
            using (var r = new BinaryReader(ms))
            {
                ms.Position = 80;
                uint n = r.ReadUInt32();
                if (n > (data.Length - 84) / 50) n = (uint)((data.Length - 84) / 50);
                for (uint i = 0; i < n; i++)
                {
                    r.ReadSingle(); r.ReadSingle(); r.ReadSingle();
                    var a = new YMVector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    var b = new YMVector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    var c = new YMVector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    r.ReadUInt16();
                    m.AddTriangle(a, b, c);
                }
            }
            // 不删零面积面：布尔网格的共线扇形面承载子边配对，删掉会破坏水密与面数一致性。
            return m.Weld(YMMesh.Epsilon, false).EnsureOutward();
        }
        public static YMMesh ReadStl(string path) => FromStlBinary(File.ReadAllBytes(path));
    }
}
