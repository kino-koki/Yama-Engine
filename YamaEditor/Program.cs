using YamaUI.Core;
using YamaUI.Platform;

namespace YamaEditor
{
    /// <summary>编辑器入口：显式帧循环，不依赖任何窗口消息泵或 XAML 生成入口；同时做端到端校验与导出。</summary>
    public static class Program
    {
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }

        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0].Equals("console", StringComparison.OrdinalIgnoreCase))
                return YamaEditor.TuanConsole.ConsoleSmoke.Run();
            if (args.Length > 0 && args[0].Equals("console-live", StringComparison.OrdinalIgnoreCase))
            {
                var rest = new string[args.Length - 1];
                System.Array.Copy(args, 1, rest, 0, rest.Length);
                try { return YamaEditor.TuanConsole.ConsoleLiveRunner.Run(rest); }
                catch (Exception ex)
                {
                    // 诊断写 stdout：native stderr 会让 CI 的 pwsh step 直接终止且丢掉全部上下文
                    System.Console.WriteLine("  [FAIL] console-live threw " + ex.GetType().Name + ": " + ex.Message);
                    System.Console.WriteLine("  [FAIL] " + ex.StackTrace);
                    YamaEditor.TuanConsole.ConsoleLiveRunner.ReportFatal(
                        ex.GetType().Name + ": " + ex.Message + " @ " + ex.StackTrace);
                    return 1;
                }
            }

            var host = new UIHeadlessHost { ClientSize = new UISize(1280f, 800f) };
            var app = new UIApp(EditorShell.Build(host), host);
            app.Styles = EditorShell.DefaultStyles(app.Theme);
            int frames = 3;
            if (args.Length > 0 && int.TryParse(args[0], out var n)) frames = n;
            for (int i = 0; i < frames; i++) app.Tick(1.0 / 60.0);

            var doc = EditorShell.LastDocument;
            var viewport = EditorShell.LastViewport;
            Check(doc != null && doc.Parts.Count == 2, "editor document has 2 parts");
            Check(viewport != null && viewport.Mesh != null, "viewport bound to mesh");
            Check(doc.Validate().IsWatertight, "editor active part watertight");
            Check(viewport.LastTriangleCount > 0, "viewport projected triangles");
            Check(EditorShell.LastCommands.Count >= 7, "model commands registered (incl. pipe)");
            Check(EditorShell.LastWorkspace != null && EditorShell.LastWorkspace.Inspect().Contains("watertight"), "AI pipe workspace ready");
            Check(app.Input != null && EditorShell.LastOutliner != null, "input router and outliner wired");

            var list = app.RecordOnly(host.ClientSize);
            Check(list.Count > 100, "frame draw commands");
            int triangles = 0;
            foreach (var c in list.Commands) if (c.Op == YamaUI.Rendering.UIRenderOp.FillTriangle) triangles++;
            Check(triangles > 0, "3D triangles reached the 2D command stream");

            // 真正产出可用文件：STL / OBJ / 视口 PPM
            var stl = doc.ExportStl();
            System.IO.File.WriteAllBytes("yama_editor_part.stl", stl);
            System.IO.File.WriteAllText("yama_editor_part.obj", doc.ExportObj());
            System.IO.File.WriteAllBytes("yama_editor_shell.ppm", host.Backend.ToPpm());
            doc.SubmitTo(EditorShell.LastSink);
            Check(EditorShell.LastSink.SubmittedCount == 1, "RHI bridge submitted buffers");

            System.Console.WriteLine("YamaEditor ready: " + list.Count + " commands / " + list.CountBatches() +
                " batches / " + triangles + " 3D triangles; " + doc.Validate());
            System.Console.WriteLine("files: yama_editor_part.stl (" + stl.Length + "B), yama_editor_part.obj, yama_editor_shell.ppm");
            System.Console.WriteLine("editor-checks failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }
    }
}
