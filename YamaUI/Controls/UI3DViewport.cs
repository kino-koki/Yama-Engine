using System;
using YamaModel.Core;
using YamaUI.Core;
using YamaUI.Modeling;
using YamaUI.Rendering;

namespace YamaUI.Controls
{
    /// <summary>
    /// 3D 视口控件：把 YMMesh 交给 YMViewportRenderer 投影成同一份 UIRenderList。
    /// 拖拽轨道、滚轮缩放、Shift+拖拽平移、F 键复位；与 2D 控件共用命中/焦点/裁剪/命令后端。
    /// </summary>
    public class UI3DViewport : UIControl
    {
        public readonly YM3DCamera Camera = new YM3DCamera();
        public readonly YMViewportRenderer Renderer = new YMViewportRenderer();
        public YMMesh Mesh { get; set; }
        public int LastTriangleCount { get; private set; }
        /// <summary>选中三角面变化（含取消选中传 -1）；供编辑器外壳接 Details/证据面。</summary>
        public Action<int> SelectionChanged;
        public int SelectedTriangle => Renderer.SelectedTriangle;

        public UI3DViewport(YMMesh mesh = null)
        {
            Mesh = mesh;
            Focusable = true;
            ClipToBounds = true;
            AutoState = false;
            CornerRadius = 3f;
            BorderThickness = 1f;
            AddHandler("Click", OnClick);
            AddHandler("Drag", OnDrag);
            AddHandler("Wheel", OnWheel);
            AddHandler("KeyDown", OnKey);
        }

        /// <summary>
        /// r38：点选三角面。拾取几何与渲染几何同为 Renderer.BuildTriangles，
        /// 空白处点击清空选择；不设 Handled，保留原有焦点链与冒泡。
        /// </summary>
        private void OnClick(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            int idx;
            Renderer.Pick(p.Position, Bounds, Mesh, Camera, out idx);
            Renderer.SelectedTriangle = idx;
            InvalidateRender();
            if (SelectionChanged != null) SelectionChanged(idx);
        }

        private void OnDrag(UIElement s, UIEventArgs e)
        {
            var p = e as UIPointerEventArgs;
            if (p == null) return;
            if (p.Shift) Camera.Pan(p.Delta.X, p.Delta.Y);
            else Camera.Orbit(p.Delta.X, p.Delta.Y);
            InvalidateRender();
            p.Handled = true;
        }
        private void OnWheel(UIElement s, UIEventArgs e)
        {
            var w = e as UIWheelEventArgs;
            if (w == null) return;
            Camera.Zoom(-w.DeltaY);
            InvalidateRender();
            w.Handled = true;
        }
        private void OnKey(UIElement s, UIEventArgs e)
        {
            var k = e as UIKeyEventArgs;
            if (k == null) return;
            if (k.Key == UIKey.F) { Camera.Yaw = 0.7; Camera.Pitch = 0.45; Camera.Distance = 8.0; Camera.Target = YMVector3.Zero; InvalidateRender(); k.Handled = true; }
            if (k.Key == UIKey.Up) { Camera.Zoom(-0.4); InvalidateRender(); k.Handled = true; }
            if (k.Key == UIKey.Down) { Camera.Zoom(0.4); InvalidateRender(); k.Handled = true; }
        }

        public void Fit(YMMesh mesh = null)
        {
            var m = mesh ?? Mesh;
            if (m == null || m.Vertices.Count == 0) return;
            var b = m.Bounds();
            Camera.Target = b.Center;
            Camera.Distance = System.Math.Max(2.0, b.Size.Length * 1.8);
            InvalidateRender();
        }

        protected override UIColor CurrentBackground() => Theme.Background;
        protected override UIColor CurrentBorder() => Theme.Border;

        protected override void OnRender(UIRenderList list)
        {
            base.OnRender(list);
            LastTriangleCount = Renderer.Render(list, Bounds, Mesh, Camera);
        }
    }
}
