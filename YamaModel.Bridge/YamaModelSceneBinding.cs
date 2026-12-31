using System.Numerics;
using YamaEngine.Modeling;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using YamaModel.Core;
using YamaModel.Pipe;
using YamaUI.Modeling;

namespace YamaModel.Bridge
{
    /// <summary>
    /// 编辑器/AI 管道到引擎场景的一步接线：
    /// UIModelDocument（UI 文档）-> IYamaMeshSink -> YamaEngineMeshSink -> SimpleSceneRenderer。
    /// 同时提供不触碰 GPU 的 Describe / SmokeCheck，供无头 CI 与 CLI 验证装配正确性。
    /// </summary>
    public static class YamaModelSceneBinding
    {
        /// <summary>把 UI 文档当前零件上传为 GPU 网格并挂进场景。</summary>
        public static int Bind(UIModelDocument doc, RHIDevice device, SimpleSceneRenderer renderer)
        {
            if (doc is null) throw new ArgumentNullException(nameof(doc));
            if (device is null) throw new ArgumentNullException(nameof(device));
            if (renderer is null) throw new ArgumentNullException(nameof(renderer));
            using var sink = new YamaEngineMeshSink(device);
            doc.SubmitTo(sink);
            return sink.AddAllToScene(renderer);
        }

        /// <summary>AI 管道脚本直接上 GPU：YMPipe -> YMMesh -> RenderVertex[] -> MeshGpuResource -> Scene。</summary>
        public static MeshGpuResource BindPipe(string script, RHIDevice device, SimpleSceneRenderer renderer)
        {
            var result = YMPipe.Eval(script);
            if (!result.Ok || result.Mesh is null)
                throw new InvalidOperationException("pipe failed: " + string.Join(" | ", result.Log));
            return YamaModelBridge.AddToScene(device, renderer, result.Mesh);
        }

        /// <summary>纯数据描述：不涉及 RHIDevice，可在无 GPU 环境自检三层布局一致性。</summary>
        public static string Describe(YMMesh mesh)
        {
            var em = YamaModelBridge.ToEditableMesh(mesh);
            var verts = YamaModelBridge.ToRenderVertices(mesh);
            var idx = YamaModelBridge.ToRenderIndices(mesh);
            var report = YMValidator.Validate(mesh);
            return "YMMesh(tris=" + mesh.Triangles.Count + ") -> EditableMesh(verts=" + em.Vertices.Count +
                   ", faces=" + em.Faces.Count + ", invalid=" + em.Validate().Count + ") -> RenderVertex[" +
                   verts.Length + "] stride=" + RenderVertex.SizeInBytes + " indices=" + idx.Length +
                   " | " + report;
        }

        /// <summary>无 GPU 冒烟检查；返回失败数（0 表示装配正确）。</summary>
        public static void Diagnostics()
        {
            void Show(string tag, YMMesh m)
            {
                var r = YMValidator.Validate(m);
                Console.WriteLine("::error file=YamaModel.Bridge/YamaModelSceneBinding.cs,line=1::DIAG " +
                    tag + " verts=" + m.VertexCount + " tris=" + m.TriangleCount + " " + r);
            }
            var b = YamaModel.Primitives.YMPrimitives.Box(2, 2, 2);
            var c = YamaModel.Primitives.YMPrimitives.Cylinder(0.6, 3.0, 24);
            Show("box-diff-cyl", YamaModel.Boolean.YMBoolean.Subtract(b, c));
            Show("box-minus-inner", YamaModel.Boolean.YMBoolean.Subtract(b,
                YamaModel.Primitives.YMPrimitives.Box(1, 1, 1)));
            Show("union-disjoint", YamaModel.Boolean.YMBoolean.Union(
                YamaModel.Primitives.YMPrimitives.Box(1, 1, 1),
                YamaModel.Primitives.YMPrimitives.Box(1, 1, 1).Translate(new YMVector3(2, 0, 0))));
            Show("intersect-overlap", YamaModel.Boolean.YMBoolean.Intersect(b,
                YamaModel.Primitives.YMPrimitives.Box(2, 2, 2).Translate(new YMVector3(1, 0, 0))));
            Show("gear", YamaModel.Primitives.YMPrimitives.Gear(12, 1.0, 0.5, 1.0));
            var sub = YamaModel.Boolean.YMBoolean.Subtract(b, c);
            Show("stl-roundtrip", YamaModel.Export.YMImporters.FromStlBinary(YamaModel.Export.YMExporters.ToStlBinary(sub)));
            var em = YamaModelBridge.ToEditableMesh(sub);
            Show("editablemesh-roundtrip", YamaModelBridge.FromEditableMesh(em));
        }

        public static int SmokeCheck()
        {
            int fails = 0;
            void Check(bool ok, string what)
            {
                Console.WriteLine((ok ? "  [ok] " : "  [FAIL] ") + what);
                if (!ok)
                {
                    fails++;
                    Console.WriteLine("YamaBridgeSmoke failed: " + what);
                }
            }
            var mesh = YamaModel.Primitives.YMPrimitives.Box(2, 2, 2);
            var em = YamaModelBridge.ToEditableMesh(mesh);
            Check(em.Vertices.Count == mesh.VertexCount && em.Faces.Count == mesh.TriangleCount,
                "YMMesh -> EditableMesh counts");
            Check(em.Validate().Count == 0, "EditableMesh.Validate clean");
            var back = YamaModelBridge.FromEditableMesh(em);
            Check(YMValidator.Validate(back).IsWatertight, "EditableMesh -> YMMesh watertight");
            var verts = YamaModelBridge.ToRenderVertices(mesh);
            var idx = YamaModelBridge.ToRenderIndices(mesh);
            Check(verts.Length == mesh.VertexCount && idx.Length == mesh.TriangleCount * 3,
                "RenderVertex / index layout");
            Check(RenderVertex.SizeInBytes == 48, "RenderVertex stride 48B");
            var pipe = YMPipe.Eval("box(2,2,2) | diff(cylinder(0.6,3))");
            Check(pipe.Ok && pipe.Mesh != null && pipe.Mesh.Triangles.Count > 0, "pipe builds mesh");
            var doc = new UIModelDocument();
            Check(doc.Add(pipe.Mesh!, "Pipe"), "pipe mesh into UI document");
            Check(doc.SubmitTo(new YMNullMeshSink()) > 0, "UI document -> IYamaMeshSink seam");
            Check(YamaModelBridge.ToRenderVertices(pipe.Mesh!).Length > 0, "pipe mesh -> engine vertices");
            Console.WriteLine("YamaBridgeSmoke failures=" + fails);
            return fails;
        }
    }
}
