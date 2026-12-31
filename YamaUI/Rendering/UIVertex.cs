using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>一个 UI 顶点：位置 + UV + 顶点色。后端可原样映射到任意图形 API 的顶点格式。</summary>
    public struct UIVertex
    {
        public float X;
        public float Y;
        public float U;
        public float V;
        public UIColor Color;
        public UIVertex(float x, float y, float u, float v, UIColor c)
        { X = x; Y = y; U = u; V = v; Color = c; }
    }

    /// <summary>线性顶点缓冲。每 quad 6 顶点（无索引绘制），数组复用避免每帧分配。</summary>
    public sealed class UIVertexBuffer
    {
        private UIVertex[] _data;
        private int _count;
        public int Count => _count;
        public UIVertex[] Data => _data;
        public int Capacity => _data == null ? 0 : _data.Length;

        public UIVertexBuffer(int capacity = 1024) { _data = new UIVertex[capacity < 6 ? 6 : capacity]; }

        public void Clear() { _count = 0; }
        private void Ensure(int extra)
        {
            if (_data != null && _count + extra <= _data.Length) return;
            int cap = _data == null ? 1024 : _data.Length * 2;
            while (cap < _count + extra) cap *= 2;
            var n = new UIVertex[cap];
            if (_data != null && _count > 0) System.Array.Copy(_data, n, _count);
            _data = n;
        }
        public void Add(UIVertex v) { Ensure(1); _data[_count++] = v; }

        /// <summary>追加一个矩形 quad（两个三角形），UV 可指向字体图集或白纹理。</summary>
        public void AddQuad(UIRect r, UIColor c, UIRect uv)
        {
            Ensure(6);
            float l = r.Left, t = r.Top, rr = r.Right, b = r.Bottom;
            float u0 = uv.Left, v0 = uv.Top, u1 = uv.Right, v1 = uv.Bottom;
            _data[_count++] = new UIVertex(l, t, u0, v0, c);
            _data[_count++] = new UIVertex(rr, t, u1, v0, c);
            _data[_count++] = new UIVertex(l, b, u0, v1, c);
            _data[_count++] = new UIVertex(rr, t, u1, v0, c);
            _data[_count++] = new UIVertex(rr, b, u1, v1, c);
            _data[_count++] = new UIVertex(l, b, u0, v1, c);
        }

        public UIVertex Get(int i) => _data[i];
    }

    /// <summary>一批可一次绘制的图元：相同裁剪域/透明度/纹理/图元类型。</summary>
    public struct UIBatch
    {
        public UIRenderOp Kind;
        public UIRect Clip;
        public float Opacity;
        public int TextureId;
        public int VertexStart;
        public int VertexCount;
        public override string ToString() => Kind + " verts[" + VertexStart + ".." + (VertexStart + VertexCount) + "] clip=" + Clip;
    }

    /// <summary>一帧 GPU 侧数据：批次表 + 顶点缓冲。类似 ImDrawData，但由框架自己的命令流编译而来。</summary>
    public sealed class UICommandBuffer
    {
        private readonly List<UIBatch> _batches = new List<UIBatch>(64);
        public readonly UIVertexBuffer Vertices = new UIVertexBuffer();
        public List<UIBatch> Batches => _batches;
        public int BatchCount => _batches.Count;
        public int VertexCount => Vertices.Count;
        public void Clear() { _batches.Clear(); Vertices.Clear(); }
        public void Add(UIBatch b) { _batches.Add(b); }
    }
}
