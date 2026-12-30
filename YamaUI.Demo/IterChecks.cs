using YamaUI.Animation;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Immediate;
using YamaUI.Input;
using YamaUI.Layout;
using YamaUI.Platform;
using YamaUI.Rendering;
using YamaUI.Text;

namespace YamaUI.Demo
{
    /// <summary>多轮迭代增量自检：每轮追加一组 Run 方法，Program.Main 统一调用。</summary>
    public static class IterChecks
    {
        private static int _checks;
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        public static int RunAll()
        {
            _checks = 0; _fails = 0;
            Round1();
            System.Console.WriteLine("iter-checks=" + _checks + " failures=" + _fails);
            return _fails;
        }

        // ---------- 轮 1：渲染管线 ----------
        private static void Round1()
        {
            System.Console.WriteLine("-- iter1: render pipeline --");
            var vb = new UIVertexBuffer();
            vb.AddQuad(new UIRect(0, 0, 10, 10), UIColor.White, new UIRect(0, 0, 1, 1));
            Check(vb.Count == 6, "quad -> 6 vertices");
            Check(vb.Get(1).X == 10f && vb.Get(5).V == 1f, "quad uv/pos layout");
            vb.Clear(); Check(vb.Count == 0 && vb.Capacity >= 6, "vertex buffer reuse");

            var list = new UIRenderList();
            list.FillRect(new UIRect(0, 0, 10, 10), UIColor.FromRgb(255, 0, 0));
            list.FillRect(new UIRect(20, 0, 10, 10), UIColor.FromRgb(0, 255, 0));
            var cb = new UICommandBuffer();
            new UIRenderBatcher().Compile(list, cb);
            Check(cb.BatchCount == 1, "adjacent fills merged into 1 batch");
            Check(cb.VertexCount == 12, "two quads -> 12 vertices");

            list.Clear();
            list.PushClip(new UIRect(0, 0, 100, 100));
            list.FillRect(new UIRect(0, 0, 10, 10), UIColor.White);
            list.PopClip();
            list.DrawText("AB", new UIPoint(0, 0), UIColor.White, 7f);
            new UIRenderBatcher().Compile(list, cb);
            Check(cb.BatchCount == 3, "clip change + text -> 3 batches");
            Check(cb.VertexCount == 6 + 12, "text emits one quad per glyph");

            var rec = new UINullGpuRecorder();
            var gpu = new UIGpuBackend(rec);
            gpu.Begin(new UISize(200, 100));
            gpu.Execute(list);
            gpu.End();
            Check(rec.Frames == 1 && rec.Batches == 3 && rec.Vertices == 18, "gpu recorder seam");

            var dirty = new UIDirtyRects();
            dirty.Add(new UIRect(0, 0, 10, 10));
            dirty.Add(new UIRect(5, 5, 10, 10));
            dirty.Merge();
            Check(dirty.Count == 1 && System.Math.Abs(dirty.TotalArea() - 225f) < 0.01f, "dirty rect merge");
            dirty.Clip(new UIRect(0, 0, 8, 8));
            Check(System.Math.Abs(dirty.TotalArea() - 64f) < 0.01f, "dirty rect clip");

            var atlas = new UIFontAtlas();
            Check(atlas.Count == 1 && atlas.Default.Name == "YamaBitmap5x7", "font atlas default");
            var g = atlas.Default.GetGlyph('A');
            Check(g.UV.Width > 0f && g.UV.Right <= 1.0001f && g.Advance == 6f, "glyph uv metrics");
            Check(atlas.ByTexture(1) == atlas.Default, "atlas texture lookup");
        }

    }
}
