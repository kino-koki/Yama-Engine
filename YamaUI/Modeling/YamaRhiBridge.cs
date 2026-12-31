using YamaModel.Core;

namespace YamaUI.Modeling
{
    /// <summary>RHI 上传接缝：实现者把缓冲交给 YamaEngine.RHI 的顶点/索引缓冲创建函数，框架不依赖具体 RHI 类型。</summary>
    public interface IYamaMeshSink
    {
        void Upload(string name, float[] positions, float[] normals, uint[] indices);
        int SubmittedCount { get; }
    }

    /// <summary>默认记账实现：无 GPU 环境下保证链路完整、可自检。</summary>
    public sealed class YMNullMeshSink : IYamaMeshSink
    {
        public int SubmittedCount { get; private set; }
        public string LastName;
        public int LastVertexCount;
        public int LastIndexCount;
        public void Upload(string name, float[] positions, float[] normals, uint[] indices)
        {
            SubmittedCount++;
            LastName = name;
            LastVertexCount = positions == null ? 0 : positions.Length / 3;
            LastIndexCount = indices == null ? 0 : indices.Length;
        }
    }

    public sealed class YMRhiBuffers
    {
        public float[] Positions;
        public float[] Normals;
        public uint[] Indices;
    }

    /// <summary>YMMesh -> 渲染缓冲：双精度几何在最后一刻转 float 给 GPU，误差不进入建模链路。</summary>
    public static class YamaRhiBridge
    {
        public static YMRhiBuffers ToBuffers(YMMesh mesh)
        {
            var b = new YMRhiBuffers();
            if (mesh == null) { b.Positions = new float[0]; b.Normals = new float[0]; b.Indices = new uint[0]; return b; }
            int nv = mesh.Vertices.Count, nt = mesh.Triangles.Count;
            b.Positions = new float[nv * 3];
            b.Normals = new float[nv * 3];
            b.Indices = new uint[nt * 3];
            for (int i = 0; i < nv; i++)
            {
                var v = mesh.Vertices[i];
                b.Positions[i * 3] = (float)v.X;
                b.Positions[i * 3 + 1] = (float)v.Y;
                b.Positions[i * 3 + 2] = (float)v.Z;
            }
            // 面法线按面积加权累积到顶点，再归一化
            var acc = new YMVector3[nv];
            for (int i = 0; i < nt; i++)
            {
                var t = mesh.Triangles[i];
                var n = YMVector3.Cross(mesh.Vertices[t.B] - mesh.Vertices[t.A], mesh.Vertices[t.C] - mesh.Vertices[t.A]);
                acc[t.A] = acc[t.A] + n; acc[t.B] = acc[t.B] + n; acc[t.C] = acc[t.C] + n;
                b.Indices[i * 3] = (uint)t.A;
                b.Indices[i * 3 + 1] = (uint)t.B;
                b.Indices[i * 3 + 2] = (uint)t.C;
            }
            for (int i = 0; i < nv; i++)
            {
                var n = acc[i].Normalized;
                b.Normals[i * 3] = (float)n.X;
                b.Normals[i * 3 + 1] = (float)n.Y;
                b.Normals[i * 3 + 2] = (float)n.Z;
            }
            return b;
        }

        public static int Submit(YMMesh mesh, IYamaMeshSink sink, string name = null)
        {
            if (sink == null) return 0;
            var b = ToBuffers(mesh);
            sink.Upload(name ?? (mesh == null ? "mesh" : mesh.Name), b.Positions, b.Normals, b.Indices);
            return b.Indices.Length;
        }
    }
}
