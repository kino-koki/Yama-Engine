using YamaModel.Core;
using YamaModel.Primitives;
using YamaModel.Pipe;
using YamaUI.Core;
using YamaUI.Controls;

namespace YamaUI.Modeling
{
    /// <summary>建模命令集：接到 UICommandRegistry，同时给菜单、快捷键、AI 管道调用同一个入口。</summary>
    public static class UIModelCommands
    {
        public static void Register(UICommandRegistry registry, UIModelDocument doc, UI3DViewport viewport,
            IYamaMeshSink sink = null, string exportPath = "yama_model.stl",
            YMPipeWorkspace workspace = null, string pipeScript = null)
        {
            if (registry == null || doc == null) return;
            registry.Register("Model.AddBox", new UIKeyEventArgs { Key = UIKey.B, Control = true }, () =>
            {
                doc.Add(YMPrimitives.Box(2, 2, 2), "Box");
                Sync(viewport, doc);
            });
            registry.Register("Model.AddCylinder", null, () =>
            {
                doc.Add(YMPrimitives.Cylinder(1, 2, 32), "Cylinder");
                Sync(viewport, doc);
            });
            registry.Register("Model.CutCylinder", new UIKeyEventArgs { Key = UIKey.D, Control = true }, () =>
            {
                doc.ApplyBoolean(YMPrimitives.Cylinder(0.6, 3.0, 32), 1);
                Sync(viewport, doc);
            });
            registry.Register("Model.Validate", null, () => doc.Validate());
            registry.Register("Model.ExportStl", new UIKeyEventArgs { Key = UIKey.S, Control = true }, () =>
            {
                var bytes = doc.ExportStl();
                System.IO.File.WriteAllBytes(exportPath, bytes);
                doc.LastMessage = "exported " + bytes.Length + " bytes -> " + exportPath;
            });
            registry.Register("Model.SubmitRhi", null, () => { if (sink != null) doc.SubmitTo(sink); });
            registry.Register("Viewport.Fit", new UIKeyEventArgs { Key = UIKey.F }, () => { if (viewport != null) viewport.Fit(); });
            if (workspace != null && !string.IsNullOrEmpty(pipeScript))
                registry.Register("Model.RunPipe", null, () =>
                {
                    if (!workspace.Eval(pipeScript)) return;
                    doc.Add(workspace.Current.Clone(), "Pipe");
                    Sync(viewport, doc);
                });
        }

        private static void Sync(UI3DViewport viewport, UIModelDocument doc)
        {
            if (viewport == null) return;
            viewport.Mesh = doc.Active;
            viewport.Fit();
            viewport.InvalidateRender();
        }
    }
}
