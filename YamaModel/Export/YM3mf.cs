using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using YamaModel.Core;

namespace YamaModel.Export
{
    /// <summary>
    /// 3MF（3D Manufacturing Format）核心规范的最小可解析导出 / 回读。
    /// OPC 包：[Content_Types].xml + _rels/.rels + 3D/3dmodel.model（XML）。
    ///
    /// 单 object / 单 mesh / 单 build item，直接复用内核顶点与三角形索引，
    /// 完整保留 T-junction 消除后的零面积扇形面（不焊点、不删面），
    /// 这正是增材制造格式要求「闭合可切片实体」与内核严格水密契约一致的地方。
    /// 纯 BCL（ZipArchive + XDocument），无第三方包；回读可校验体积/面数/闭合性。
    /// </summary>
    public static class YM3mf
    {
        private static readonly XNamespace Ns = "http://schemas.microsoft.com/3dmanufacturing/core/2015/02";
        private static readonly XNamespace Rel = "http://schemas.openxmlformats.org/package/2006/relationships";
        private static readonly XNamespace Ct = "http://schemas.openxmlformats.org/package/2006/content-types";
        private const string ModelPath = "3D/3dmodel.model";

        private static string F(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);

        public static byte[] To3mf(YMMesh mesh)
        {
            if (mesh == null) throw new ArgumentNullException(nameof(mesh));
            var vertices = new XElement(Ns + "vertices");
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                vertices.Add(new XElement(Ns + "vertex",
                    new XAttribute("x", F(v.X)), new XAttribute("y", F(v.Y)), new XAttribute("z", F(v.Z))));
            }
            var triangles = new XElement(Ns + "triangles");
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                triangles.Add(new XElement(Ns + "triangle",
                    new XAttribute("v1", t.A), new XAttribute("v2", t.B), new XAttribute("v3", t.C)));
            }
            var model = new XElement(Ns + "model",
                new XAttribute("unit", "millimeter"),
                new XAttribute(XNamespace.Xml + "lang", "en-US"),
                new XElement(Ns + "resources",
                    new XElement(Ns + "object",
                        new XAttribute("id", "1"), new XAttribute("type", "model"),
                        new XElement(Ns + "mesh", vertices, triangles))),
                new XElement(Ns + "build", new XElement(Ns + "item", new XAttribute("objectid", "1"))));
            var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), model);

            var types = new XDocument(new XDeclaration("1.0", "utf-8", null),
                new XElement(Ct + "Types",
                    new XElement(Ct + "Default", new XAttribute("Extension", "rels"),
                        new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
                    new XElement(Ct + "Default", new XAttribute("Extension", "model"),
                        new XAttribute("ContentType", "application/vnd.ms-package.3dmanufacturing-3dmodel+xml"))));
            var rels = new XDocument(new XDeclaration("1.0", "utf-8", null),
                new XElement(Rel + "Relationships",
                    new XElement(Rel + "Relationship",
                        new XAttribute("Id", "rel0"),
                        new XAttribute("Target", "/" + ModelPath),
                        new XAttribute("Type", "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel"))));

            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    WriteEntry(zip, "[Content_Types].xml", XmlBytes(types));
                    WriteEntry(zip, "_rels/.rels", XmlBytes(rels));
                    WriteEntry(zip, ModelPath, XmlBytes(doc));
                }
                return ms.ToArray();
            }
        }

        public static void Write3mf(string path, YMMesh mesh) => File.WriteAllBytes(path, To3mf(mesh));

        private static byte[] XmlBytes(XDocument d)
        {
            using (var ms = new MemoryStream())
            {
                using (var w = new StreamWriter(ms, new UTF8Encoding(false)))
                    d.Save(w, SaveOptions.DisableFormatting);
                return ms.ToArray();
            }
        }
        private static void WriteEntry(ZipArchive zip, string name, byte[] data)
        {
            var e = zip.CreateEntry(name, CompressionLevel.Optimal);
            using (var s = e.Open()) s.Write(data, 0, data.Length);
        }

        /// <summary>回读校验：OPC 结构 + XML 几何 + 体积/面数/水密性。</summary>
        public static YM3mfReport Inspect(byte[] data)
        {
            var rep = new YM3mfReport();
            if (data == null || data.Length < 32) return rep;
            try
            {
                using (var ms = new MemoryStream(data))
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                {
                    rep.Entries = zip.Entries.Select(e => e.FullName).ToArray();
                    if (!rep.Entries.Contains("[Content_Types].xml") ||
                        !rep.Entries.Contains("_rels/.rels") || !rep.Entries.Contains(ModelPath)) return rep;
                    var types = XDocument.Load(ReadEntry(zip, "[Content_Types].xml"));
                    rep.HasModelContentType = types.Descendants(Ct + "Default")
                        .Any(x => (string)x.Attribute("Extension") == "model" &&
                                  ((string)x.Attribute("ContentType") ?? "").Contains("3dmanufacturing"));
                    var rels = XDocument.Load(ReadEntry(zip, "_rels/.rels"));
                    rep.HasModelRelationship = rels.Descendants(Rel + "Relationship")
                        .Any(x => ((string)x.Attribute("Target") ?? "").EndsWith("/" + ModelPath, StringComparison.Ordinal));
                    var doc = XDocument.Load(ReadEntry(zip, ModelPath));
                    var root = doc.Root;
                    if (root == null || root.Name != Ns + "model") return rep;
                    rep.Unit = (string)root.Attribute("unit") ?? "";
                    var obj = root.Descendants(Ns + "object").FirstOrDefault();
                    if (obj == null) return rep;
                    rep.ObjectType = (string)obj.Attribute("type") ?? "";
                    rep.BuildItems = root.Descendants(Ns + "item").Count();
                    var m = new YMMesh { Name = "3mf" };
                    foreach (var v in obj.Descendants(Ns + "vertex"))
                        m.AddVertex(new YMVector3(
                            double.Parse((string)v.Attribute("x"), CultureInfo.InvariantCulture),
                            double.Parse((string)v.Attribute("y"), CultureInfo.InvariantCulture),
                            double.Parse((string)v.Attribute("z"), CultureInfo.InvariantCulture)));
                    foreach (var t in obj.Descendants(Ns + "triangle"))
                        m.AddTriangle(int.Parse((string)t.Attribute("v1"), CultureInfo.InvariantCulture),
                                      int.Parse((string)t.Attribute("v2"), CultureInfo.InvariantCulture),
                                      int.Parse((string)t.Attribute("v3"), CultureInfo.InvariantCulture));
                    rep.VertexCount = m.VertexCount;
                    rep.TriangleCount = m.TriangleCount;
                    rep.Volume = m.Volume();
                    rep.Validation = YMValidator.Validate(m);
                    rep.Mesh = m;
                    rep.Valid = rep.HasModelContentType && rep.HasModelRelationship &&
                                rep.Unit == "millimeter" && rep.ObjectType == "model" &&
                                rep.BuildItems == 1 && rep.TriangleCount > 0 && rep.Validation.IsWatertight;
                }
            }
            catch (Exception) { rep.Valid = false; }
            return rep;
        }

        private static Stream ReadEntry(ZipArchive zip, string name)
        {
            var ms = new MemoryStream();
            using (var s = zip.GetEntry(name).Open()) s.CopyTo(ms);
            ms.Position = 0;
            return ms;
        }
    }

    public sealed class YM3mfReport
    {
        public bool Valid;
        public string[] Entries = Array.Empty<string>();
        public bool HasModelContentType;
        public bool HasModelRelationship;
        public string Unit = "";
        public string ObjectType = "";
        public int BuildItems;
        public int VertexCount;
        public int TriangleCount;
        public double Volume;
        public YMValidationReport Validation = new YMValidationReport();
        public YMMesh Mesh = new YMMesh();
        public override string ToString() => "3mf " + (Valid ? "valid" : "INVALID") +
            " verts=" + VertexCount + " tris=" + TriangleCount + " vol=" + Volume.ToString("0.####") +
            " unit=" + Unit + " entries=" + Entries.Length + " " + Validation;
    }
}
