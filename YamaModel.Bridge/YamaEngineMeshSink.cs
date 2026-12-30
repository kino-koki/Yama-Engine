using System.Numerics;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using YamaUI.Modeling;

namespace YamaModel.Bridge
{
    /// <summary>
    /// IYamaMeshSink 的真实引擎实现：把 UI/编辑器提交的 float 位置/法线 + uint 索引
    /// 组装成引擎 48B RenderVertex，调用 MeshGpuResource 在 RHIDevice 上创建 Vulkan
    /// 顶点/索引缓冲，并可一次性挂进 SimpleSceneRenderer 的渲染列表。
    /// 这是 r6 抽象接缝的落地版本；没有 GPU 时不会构造任何资源。
    /// </summary>
    public sealed class YamaEngineMeshSink : IYamaMeshSink, IDisposable
    {
        private readonly RHIDevice _device;
        private readonly List<MeshGpuResource> _resources = new();
        public IReadOnlyList<MeshGpuResource> Resources => _resources;
        public int SubmittedCount { get; private set; }
        public string? LastName { get; private set; }
        public int LastVertexCount { get; private set; }
        public int LastIndexCount { get; private set; }

        public YamaEngineMeshSink(RHIDevice device)
        {
            _device = device ?? throw new ArgumentNullException(nameof(device));
        }

        public void Upload(string name, float[] positions, float[] normals, uint[] indices)
        {
            if (positions is null) throw new ArgumentNullException(nameof(positions));
            if (normals is null) throw new ArgumentNullException(nameof(normals));
            if (indices is null) throw new ArgumentNullException(nameof(indices));
            int nv = positions.Length / 3;
            var vertices = new RenderVertex[nv];
            for (int i = 0; i < nv; i++)
            {
                var p = new Vector3(positions[i * 3], positions[i * 3 + 1], positions[i * 3 + 2]);
                var n = i * 3 + 2 < normals.Length
                    ? new Vector3(normals[i * 3], normals[i * 3 + 1], normals[i * 3 + 2])
                    : Vector3.UnitY;
                vertices[i] = new RenderVertex(p, n, Vector2.Zero, Vector4.One);
            }
            var gpu = new MeshGpuResource(_device, vertices, indices, name ?? "YamaModel");
            _resources.Add(gpu);
            SubmittedCount++;
            LastName = name;
            LastVertexCount = nv;
            LastIndexCount = indices.Length;
        }

        /// <summary>把本 sink 累积的所有 GPU 网格挂进场景渲染器。</summary>
        public int AddAllToScene(SimpleSceneRenderer renderer, Vector4? color = null)
        {
            if (renderer is null) throw new ArgumentNullException(nameof(renderer));
            foreach (var gpu in _resources)
                renderer.AddMesh(gpu, Vector3.Zero, Vector3.One, color ?? Vector4.One, gpu.Name);
            return _resources.Count;
        }

        public void Dispose()
        {
            foreach (var r in _resources) r.Dispose();
            _resources.Clear();
        }
    }
}
