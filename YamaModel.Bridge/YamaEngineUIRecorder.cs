using System;
using System.Collections.Generic;
using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaModel.Bridge
{
    /// <summary>
    /// YamaUI 命令流到引擎 GPU 侧的真实接缝实现：把 UIRenderBatcher 编译出的
    /// UIBatch + UIVertexBuffer 转成每批一份可上传的交错顶点数据（8 float/顶点：
    /// x,y,u,v,r,g,b,a），并保留 clip / opacity / texture 等批次状态。
    ///
    /// 不创建 RHIDevice、不触碰 Vulkan API：无 GPU 的 CI 也能验证数据布局；
    /// 真机接入时把 Interleaved 上传为顶点缓冲、按 Batch.Clip 设置 scissor 即可。
    /// 这是「一行接缝」的落地实例，不再是 UINullGpuRecorder 的纯记账。
    /// </summary>
    public sealed class YamaEngineUIRecorder : IUIGpuRecorder
    {
        public sealed class Snapshot
        {
            public UISize Viewport;
            public UIBatch Batch;
            public float[] Interleaved = Array.Empty<float>();
        }

        public readonly List<Snapshot> Frames = new List<Snapshot>();
        public UISize LastViewport { get; private set; }
        public int FrameCount { get; private set; }
        public int BatchCount => Frames.Count;
        public int VertexCount
        {
            get
            {
                int n = 0;
                foreach (var f in Frames) n += f.Batch.VertexCount;
                return n;
            }
        }

        public void BeginFrame(UISize viewport)
        {
            LastViewport = viewport;
            FrameCount++;
            Frames.Clear();
        }

        public void Record(UIBatch batch, UIVertexBuffer vertices)
        {
            if (vertices == null) throw new ArgumentNullException(nameof(vertices));
            int start = batch.VertexStart, count = batch.VertexCount;
            if (start < 0 || count <= 0 || start + count > vertices.Count)
                throw new ArgumentOutOfRangeException(nameof(batch), "vertex slice outside buffer");
            var data = new float[count * 8];
            for (int i = 0; i < count; i++)
            {
                var v = vertices.Get(start + i);
                int o = i * 8;
                data[o] = v.X; data[o + 1] = v.Y; data[o + 2] = v.U; data[o + 3] = v.V;
                data[o + 4] = v.Color.R / 255f; data[o + 5] = v.Color.G / 255f;
                data[o + 6] = v.Color.B / 255f; data[o + 7] = v.Color.A / 255f;
            }
            Frames.Add(new Snapshot { Viewport = LastViewport, Batch = batch, Interleaved = data });
        }

        public void EndFrame() { }

        /// <summary>给冒烟/诊断的可解析报告。</summary>
        public string Describe() => "ui-gpu frames=" + FrameCount + " batches=" + BatchCount +
            " vertices=" + VertexCount + " viewport=" + LastViewport.Width + "x" + LastViewport.Height;
    }
}
