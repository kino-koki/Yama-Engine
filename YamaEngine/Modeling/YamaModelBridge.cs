using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using YamaModel.Core;

namespace YamaEngine.Modeling
{
    /// <summary>
    /// YamaModel 内核与 YamaEngine 真实类型之间的桥（内置于引擎，无第三方包、无循环依赖）。
    ///
    /// 一条几何链路贯通三层：
    ///   YMMesh（双精度建模内核）
    ///     -> EditableMesh（引擎建模/资产系统，可 Write/Read 并生成 .shmeta）
    ///     -> RenderVertex[]（48B GPU 顶点）+ uint[] 索引
    ///     -> MeshGpuResource（RHIDevice 上的 Vulkan 顶点/索引缓冲）
    ///     -> SimpleSceneRenderer.AddMesh / SceneRenderer.AddRenderItem
    ///
    /// 双精度几何只在最后一刻转 float；布尔与校验始终在 YamaModel 内核内完成。
    /// </summary>
    public static class YamaModelBridge
    {
        public static EditableMesh ToEditableMesh(YMMesh mesh, string? name = null)
        {
            if (mesh is null) throw new ArgumentNullException(nameof(mesh));
            // 双精度 -> float 的边界只做数值近似，索引拓扑逐字搬运：
            // 内核输出已由 Weld + T-junction 消除闭合，其中的零面积扇形面承载子边配对，
            // 任何焊点/删面都会破坏水密性。float 量化可能让个别近邻顶点坐标重合，
            // 但面与边配对不变，YMValidator 仍判定 watertight。
            var em = new EditableMesh { Name = name ?? mesh.Name ?? "YamaModel" };
            foreach (var v in mesh.Vertices)
                em.Vertices.Add(new Vector3((float)v.X, (float)v.Y, (float)v.Z));
            foreach (var t in mesh.Triangles)
                em.Faces.Add(new MeshFace(t.A, t.B, t.C));
            em.RecalculateNormals();
            for (int i = 0; i < em.Vertices.Count; i++)
            {
                em.UV0.Add(Vector2.Zero);
                em.Colors.Add(Vector4.One);
            }
            return em;
        }

        public static YMMesh FromEditableMesh(EditableMesh em)
        {
            if (em is null) throw new ArgumentNullException(nameof(em));
            var m = new YMMesh { Name = em.Name ?? "EditableMesh" };
            foreach (var v in em.Vertices)
                m.AddVertex(new YMVector3(v.X, v.Y, v.Z));
            foreach (var f in em.Faces)
                if (f.IsValidFor(m.Vertices.Count)) m.AddTriangle(f.A, f.B, f.C);
            // 顶点已在内核侧按 1e-6 焊点，引擎侧索引拓扑与内核完全一致。
            // 回读只统一朝外，不做任何 Weld / T-junction 消除：前者会删掉量化产生的
            // 零面积面并留下边界洞（boundary=270），后者会对已闭合网格过剖分
            // （nonmanifold=342）。顶点一一对应即保证每条边仍被两个面反向共享。
            return m.EnsureOutward();
        }

        /// <summary>写引擎 .mesh 资产（EditableMesh.Write 会同时产出 .shmeta 资产元数据）。</summary>
        public static EditableMesh ToEngineAsset(YMMesh mesh, string path)
        {
            var em = ToEditableMesh(mesh);
            em.Write(System.IO.Path.GetFullPath(path));
            return em;
        }

        public static RenderVertex[] ToRenderVertices(YMMesh mesh)
        {
            if (mesh is null) throw new ArgumentNullException(nameof(mesh));
            var normals = ComputeNormals(mesh);
            var result = new RenderVertex[mesh.Vertices.Count];
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                var v = mesh.Vertices[i];
                var n = normals[i];
                result[i] = new RenderVertex(
                    new Vector3((float)v.X, (float)v.Y, (float)v.Z),
                    new Vector3((float)n.X, (float)n.Y, (float)n.Z),
                    Vector2.Zero,
                    Vector4.One);
            }
            return result;
        }

        public static uint[] ToRenderIndices(YMMesh mesh)
        {
            if (mesh is null) throw new ArgumentNullException(nameof(mesh));
            var idx = new uint[mesh.Triangles.Count * 3];
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                idx[i * 3] = (uint)t.A;
                idx[i * 3 + 1] = (uint)t.B;
                idx[i * 3 + 2] = (uint)t.C;
            }
            return idx;
        }

        /// <summary>真实 GPU 上传：由 RHIDevice 创建 Default 堆顶点/索引缓冲并随创建上传初始数据。</summary>
        public static MeshGpuResource ToMeshGpuResource(RHIDevice device, YMMesh mesh, string? name = null)
        {
            if (device is null) throw new ArgumentNullException(nameof(device));
            if (mesh is null) throw new ArgumentNullException(nameof(mesh));
            return new MeshGpuResource(device, ToRenderVertices(mesh), ToRenderIndices(mesh),
                name ?? mesh.Name ?? "YamaModel");
        }

        /// <summary>把已上传的 GPU 网格挂进 SimpleSceneRenderer 的渲染列表。</summary>
        public static void AddToScene(SimpleSceneRenderer renderer, MeshGpuResource gpu,
            Vector4? color = null, Vector3? position = null, Vector3? scale = null)
        {
            if (renderer is null) throw new ArgumentNullException(nameof(renderer));
            if (gpu is null) throw new ArgumentNullException(nameof(gpu));
            renderer.AddMesh(gpu, position ?? Vector3.Zero, scale ?? Vector3.One,
                color ?? Vector4.One, gpu.Name);
        }

        /// <summary>一步到位：YMMesh -> GPU 资源 -> 场景渲染列表。</summary>
        public static MeshGpuResource AddToScene(RHIDevice device, SimpleSceneRenderer renderer,
            YMMesh mesh, string? name = null)
        {
            var gpu = ToMeshGpuResource(device, mesh, name);
            AddToScene(renderer, gpu);
            return gpu;
        }

        private static YMVector3[] ComputeNormals(YMMesh mesh)
        {
            var acc = new YMVector3[mesh.Vertices.Count];
            for (int i = 0; i < mesh.Triangles.Count; i++)
            {
                var t = mesh.Triangles[i];
                var n = YMVector3.Cross(
                    mesh.Vertices[t.B] - mesh.Vertices[t.A],
                    mesh.Vertices[t.C] - mesh.Vertices[t.A]);
                acc[t.A] += n; acc[t.B] += n; acc[t.C] += n;
            }
            for (int i = 0; i < acc.Length; i++) acc[i] = acc[i].Normalized;
            return acc;
        }
    }
}
