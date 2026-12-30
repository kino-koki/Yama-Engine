using YamaUI.Platform;

namespace YamaEditor
{
    /// <summary>编辑器入口：显式帧循环，不依赖任何窗口消息泵或 XAML 生成入口。</summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            var host = new UIHeadlessHost { ClientSize = new UISize(1280f, 800f) };
            var app = new UIApp(EditorShell.Build(host), host);
            app.Styles = EditorShell.DefaultStyles(app.Theme);
            int frames = 3;
            if (args.Length > 0 && int.TryParse(args[0], out var n)) frames = n;
            for (int i = 0; i < frames; i++) app.Tick(1.0 / 60.0);
            var list = app.RecordOnly(host.ClientSize);
            System.Console.WriteLine("YamaEditor shell ready: " + list.Count + " draw commands, " +
                list.CountBatches() + " batches, backend=" + app.Backend.GetType().Name);
            return 0;
        }
    }
}
