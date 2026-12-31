using YamaUI.Core;

namespace YamaUI.Immediate
{
    /// <summary>即时模式示例：引擎调试面板，展示与保留模式前端共用命令后端的用法。</summary>
    public static class UIImmediateDemo
    {
        private static float _exposure = 0.65f;
        private static bool _wireframe = false;
        private static int _mode;

        public static void Draw(UIImmediate im)
        {
            im.BeginPanel("Yama Debug", new UIRect(16f, 16f, 280f, 320f));
            im.Text("FPS 60.0  |  YamaUI immediate");
            im.Separator();
            _exposure = im.Slider("Exposure", _exposure, 0f, 2f);
            im.Slider("Bloom", 0.4f, 0f, 1f);
            _wireframe = im.Checkbox("Wireframe", _wireframe);
            _mode = im.Combo("Mode", new string[] { "Lit", "Unlit", "Normals" }, _mode);
            im.Separator();
            if (im.Button("Rebuild shaders")) { /* 由宿主处理 */ }
            im.SameLine();
            if (im.Button("Capture")) { /* 由宿主处理 */ }
            im.EndPanel();
        }
    }
}
