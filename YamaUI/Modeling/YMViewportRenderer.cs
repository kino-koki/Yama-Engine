using YamaModel.Core;
using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaUI.Modeling
{
    internal struct YMScreenTriangle
    {
        public UIPoint A;
        public UIPoint B;
        public UIPoint C;
        public UIColor Color;
        public double Depth;
    }

    /// <summary>
    /// 把 YMMesh 投影成 YamaUI 的 2D 绘制命令流（画家算法 + Lambert 着色 + 背面剔除 + 网格/坐标轴）。
    /// 纯托管、零 GPU：软件光栅后端即可出图；接入 Vulkan 时同一份网格走 YamaRhiBridge。
    /// </summary>
    public sealed class YMViewportRenderer
    {
        public bool Shaded { get; set; } = true;
        public bool Wireframe { get; set; } = true;
        public bool ShowGrid { get; set; } = true;
        public bool ShowAxes { get; set; } = true;
        // 默认色全部取自 TUAN Web Workbench 令牌层（见 WebDesignTokens.cs），
        // 不再硬编码早期 YamaDark 的冷蓝；调用方可继续覆盖。
        public UIColor ModelColor { get; set; } = WebDesignTokens.C(WebDesignTokens.Light, "--moss");
        public UIColor LineColor { get; set; } = WebDesignTokens.C(WebDesignTokens.Light, "--ink-2");
        public float GridExtent { get; set; } = 6f;
        public float GridStep { get; set; } = 1f;
        public int LastTriangleCount { get; private set; }

        public int Render(UIRenderList list, UIRect bounds, YMMesh mesh, YM3DCamera camera)
        {
            LastTriangleCount = 0;
            if (list == null || bounds.Width <= 0f || bounds.Height <= 0f) return 0;
            list.PushClip(bounds);
            list.FillRect(bounds, WebDesignTokens.C(WebDesignTokens.Light, "--sunken"));
            if (ShowGrid) DrawGrid(list, bounds, camera);
            if (ShowAxes) DrawAxes(list, bounds, camera);
            if (mesh != null && mesh.Triangles.Count > 0)
            {
                var tris = new List<YMScreenTriangle>(mesh.Triangles.Count);
                for (int i = 0; i < mesh.Triangles.Count; i++)
                {
                    var t = mesh.Triangles[i];
                    UIPoint a, b, c;
                    double da, db, dc;
                    if (!camera.Project(mesh.Vertices[t.A], bounds, out a, out da)) continue;
                    if (!camera.Project(mesh.Vertices[t.B], bounds, out b, out db)) continue;
                    if (!camera.Project(mesh.Vertices[t.C], bounds, out c, out dc)) continue;
                    // 屏幕空间背面剔除
                    float cross = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
                    if (cross >= 0f) continue;
                    var n = mesh.TriangleNormal(i);
                    double lambert = System.Math.Max(0.18, System.Math.Abs(YMVector3.Dot(n, camera.Light)));
                    var color = UIColor.Lerp(
                        WebDesignTokens.C(WebDesignTokens.Light, "--olive"), ModelColor, (float)lambert);
                    tris.Add(new YMScreenTriangle { A = a, B = b, C = c, Color = color, Depth = (da + db + dc) / 3.0 });
                }
                tris.Sort((x, y) => y.Depth.CompareTo(x.Depth)); // 远到近
                for (int i = 0; i < tris.Count; i++)
                {
                    var t = tris[i];
                    if (Shaded) list.FillTriangle(t.A, t.B, t.C, t.Color);
                    if (Wireframe)
                    {
                        list.DrawLine(t.A, t.B, LineColor, 1f);
                        list.DrawLine(t.B, t.C, LineColor, 1f);
                        list.DrawLine(t.C, t.A, LineColor, 1f);
                    }
                }
                LastTriangleCount = tris.Count;
            }
            list.PopClip();
            return LastTriangleCount;
        }

        private void DrawGrid(UIRenderList list, UIRect bounds, YM3DCamera cam)
        {
            var c = WebDesignTokens.C(WebDesignTokens.Light, "--line");
            for (float x = -GridExtent; x <= GridExtent; x += GridStep)
                ProjectLine(list, bounds, cam, new YMVector3(x, 0, -GridExtent), new YMVector3(x, 0, GridExtent), c);
            for (float z = -GridExtent; z <= GridExtent; z += GridStep)
                ProjectLine(list, bounds, cam, new YMVector3(-GridExtent, 0, z), new YMVector3(GridExtent, 0, z), c);
        }
        private void DrawAxes(UIRenderList list, UIRect bounds, YM3DCamera cam)
        {
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(1.5, 0, 0),
                WebDesignTokens.C(WebDesignTokens.Light, "--danger"));
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(0, 1.5, 0),
                WebDesignTokens.C(WebDesignTokens.Light, "--moss"));
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(0, 0, 1.5),
                WebDesignTokens.C(WebDesignTokens.Light, "--info"));
        }
        private static void ProjectLine(UIRenderList list, UIRect bounds, YM3DCamera cam,
            YMVector3 a, YMVector3 b, UIColor c)
        {
            UIPoint pa, pb; double da, db;
            if (cam.Project(a, bounds, out pa, out da) && cam.Project(b, bounds, out pb, out db))
                list.DrawLine(pa, pb, c, 1f);
        }
    }
}
