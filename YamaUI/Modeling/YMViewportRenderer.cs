using System.Collections.Generic;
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
    /// 把 YMMesh 投影成 YamaUI 的 2D 绘制命令流（画家算法 + CPU 材质着色 + 背面剔除 + 网格/坐标轴）。
    /// 纯托管、零 GPU：软件光栅后端即可出图；接入 Vulkan 时同一份网格走 YamaRhiBridge。
    /// 显示档位与材质由 YMViewportMaterial.Shade 纯函数求值，录像双跑字节确定。
    /// </summary>
    public sealed class YMViewportRenderer
    {
        // 权威档位；Shaded 是兼容旧接线的代理（Wireframe 档 = 不填充）。
        public YMShadingMode ShadingMode { get; set; } = YMShadingMode.Lit;
        public int MaterialIndex
        {
            get => _materialIndex;
            set => _materialIndex = value < 0 ? 0 :
                (value >= YMViewportMaterial.Presets.Length ? YMViewportMaterial.Presets.Length - 1 : value);
        }
        private int _materialIndex;
        public YMViewportMaterial Material => YMViewportMaterial.Presets[MaterialIndex];
        public bool Shaded
        {
            get => ShadingMode != YMShadingMode.Wireframe;
            set => ShadingMode = value ? YMShadingMode.Lit : YMShadingMode.Wireframe;
        }
        public bool Wireframe { get; set; } = true;
        public bool ShowGrid { get; set; } = true;
        public bool ShowAxes { get; set; } = true;
        /// <summary>视口取色层：亮/暗切换时与控件树共用同一套令牌，避免"界面暗了视口还是亮色板"。</summary>
        public Dictionary<string, string> TokenLayer { get; set; } = WebDesignTokens.Light;
        // 默认色全部取自 Web 工作台令牌层（见 WebDesignTokens.cs），
        // 不再硬编码早期 YamaDark 的冷蓝；调用方可继续覆盖。
        // 字段初始化器不能引用实例属性；默认值取浅色层，切换时由 ApplyTheme 显式同步。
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
            list.FillRect(bounds, WebDesignTokens.C(TokenLayer, "--sunken"));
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
                    // 每面独立视线向量：高光随视角变化，不是整屏统一 tint。
                    var view = (camera.Eye - mesh.TriangleCenter(i)).Normalized;
                    // 背面剔除后法线仍可能朝内，翻向观察者再求光照（双面材质口径）。
                    if (YMVector3.Dot(n, view) < 0.0) n = -n;
                    double depth = (da + db + dc) / 3.0;
                    var color = YMViewportMaterial.Shade(
                        ShadingMode, n, view, camera.Light, Material, depth, ModelColor, TokenLayer);
                    tris.Add(new YMScreenTriangle { A = a, B = b, C = c, Color = color, Depth = depth });
                }
                tris.Sort((x, y) => y.Depth.CompareTo(x.Depth)); // 远到近
                bool fill = ShadingMode != YMShadingMode.Wireframe;
                bool edges = Wireframe || ShadingMode == YMShadingMode.Wireframe;
                for (int i = 0; i < tris.Count; i++)
                {
                    var t = tris[i];
                    if (fill) list.FillTriangle(t.A, t.B, t.C, t.Color);
                    if (edges)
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
            var c = WebDesignTokens.C(TokenLayer, "--line");
            for (float x = -GridExtent; x <= GridExtent; x += GridStep)
                ProjectLine(list, bounds, cam, new YMVector3(x, 0, -GridExtent), new YMVector3(x, 0, GridExtent), c);
            for (float z = -GridExtent; z <= GridExtent; z += GridStep)
                ProjectLine(list, bounds, cam, new YMVector3(-GridExtent, 0, z), new YMVector3(GridExtent, 0, z), c);
        }
        private void DrawAxes(UIRenderList list, UIRect bounds, YM3DCamera cam)
        {
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(1.5, 0, 0),
                WebDesignTokens.C(TokenLayer, "--danger"));
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(0, 1.5, 0),
                WebDesignTokens.C(TokenLayer, "--moss"));
            ProjectLine(list, bounds, cam, YMVector3.Zero, new YMVector3(0, 0, 1.5),
                WebDesignTokens.C(TokenLayer, "--info"));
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
