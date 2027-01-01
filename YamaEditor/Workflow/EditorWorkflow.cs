using System;
using System.Collections.Generic;
using YamaUI.Core;
using YamaUI.Modeling;

namespace YamaEditor.Workflow
{
    public enum EditorMode { Select, Move, Rotate }

    /// <summary>一次可撤销事务 = 零件表克隆 + 激活索引。文档 Revision 不回退（诚实口径）。</summary>
    public sealed class EditorTransaction
    {
        public readonly List<YamaModel.Core.YMMesh> Parts = new List<YamaModel.Core.YMMesh>();
        public int ActiveIndex;

        public static EditorTransaction Capture(UIModelDocument doc)
        {
            var t = new EditorTransaction();
            foreach (var m in doc.Parts) t.Parts.Add(m.Clone());
            t.ActiveIndex = doc.ActiveIndex;
            return t;
        }

        public void Apply(UIModelDocument doc)
        {
            doc.Parts.Clear();
            foreach (var m in Parts) doc.Parts.Add(m.Clone());
            doc.ActiveIndex = Math.Max(0, Math.Min(ActiveIndex, doc.Parts.Count - 1));
        }
    }

    /// <summary>
    /// UE 编辑器惯例的状态层：模式（W/E/R）、布局预设、焦点面板、播放/暂停、
    /// 显示标志、事务栈。GUI（YamaEditor）、TUI（YamaTui）Link 同一份源文件，
    /// MCP 的 yama://workflow 资源由 agent_ecosystem.validate_workflow() 与此表逐项比对，
    /// 三端口径代码级同源。纯状态、无渲染、无平台 API、无时间戳。
    /// </summary>
    public sealed class EditorWorkflow
    {
        public EditorMode Mode = EditorMode.Select;
        public int Layout;                      // 0 Default / 1 Modeling / 2 Console
        public int Focus;                       // 0 Outliner / 1 Viewport / 2 Details / 3 Output Log
        public bool Playing;
        public int PlayTicks;
        public bool Grid = true, Axes = true, Shaded = true, Wireframe;
        public int Shading;   // 索引进 ShadingModeNames / YMShadingMode
        public int Material;  // 索引进 MaterialNames / YMViewportMaterial.Presets
        public bool Dark;     // 令牌层：false=浅色 :root，true=深色 html[data-scheme="dark"]

        public static readonly string[] LayoutNames = { "Default", "Modeling", "Console" };
        public static readonly string[] PanelNames = { "Outliner", "Viewport", "Details", "Output Log" };
        public static readonly string[] ModeKeys = { "W", "E", "R" };
        public static readonly string[] ModeNames = { "Select", "Move", "Rotate" };
        public static readonly string[] ShortcutKeys = {
            "Ctrl+Z", "Ctrl+Y", "Ctrl+S", "F", "Space", "Delete", "F1", "Tab",
            "F5", "F6", "F7", "F8", "F9", "F10"
        };
        /// <summary>视口显示档位名；顺序与 YamaUI.Modeling.YMShadingMode 逐项对应。</summary>
        public static readonly string[] ShadingModeNames = { "Lit", "Unlit", "Normals", "Wireframe" };
        /// <summary>材质预设名；顺序与 YamaUI.Modeling.YMViewportMaterial.Presets 逐项对应。</summary>
        public static readonly string[] MaterialNames = { "Clay", "Satin", "Metal", "Paper" };
        /// <summary>令牌方案名；与 WebDesignTokens.Theme() 的 Name 逐项一致。</summary>
        public static readonly string[] ThemeSchemeNames = { "YamaPaper", "YamaPaperDark" };
        /// <summary>布局预设对应的左栏宽度；Default/Console 直接取 Workbench 的
        /// --sidebar-w / --dock-w，Modeling 用紧凑档给视口让位。与 TUI 的 leftW 同口径。</summary>
        public static readonly float[] LayoutLeftWidths =
        { WebDesignTokens.SidebarW, 180f, WebDesignTokens.DockW };

        private readonly List<EditorTransaction> _undo = new List<EditorTransaction>();
        private readonly List<EditorTransaction> _redo = new List<EditorTransaction>();
        private const int Capacity = 32;

        // ── 布局记忆槽（UE 编辑器 Save/Restore Layout 惯例）──
        // 纯内存、不落盘：Build() 每次新建实例即干净会话，录像双跑不会被外部状态污染。
        // 只保存"视图状态"，不碰事务栈与 PIE，避免与可观察证据耦合。
        private bool _hasSlot;
        private int _slotMode, _slotLayout, _slotFocus, _slotShading, _slotMaterial;
        private bool _slotGrid, _slotAxes, _slotShaded, _slotWireframe, _slotDark;
        public bool HasLayoutSlot => _hasSlot;

        public void SaveLayout()
        {
            _slotMode = (int)Mode; _slotLayout = Layout; _slotFocus = Focus;
            _slotShading = Shading; _slotMaterial = Material; _slotDark = Dark;
            _slotGrid = Grid; _slotAxes = Axes; _slotShaded = Shaded; _slotWireframe = Wireframe;
            _hasSlot = true;
        }

        /// <summary>恢复视图状态；无槽时 fail-closed 返回 false，不猜默认布局。</summary>
        public bool RestoreLayout()
        {
            if (!_hasSlot) return false;
            Mode = (EditorMode)_slotMode;
            Layout = Math.Max(0, Math.Min(_slotLayout, LayoutNames.Length - 1));
            Focus = Math.Max(0, Math.Min(_slotFocus, PanelNames.Length - 1));
            Shading = Math.Max(0, Math.Min(_slotShading, ShadingModeNames.Length - 1));
            Material = Math.Max(0, Math.Min(_slotMaterial, MaterialNames.Length - 1));
            Dark = _slotDark;
            Grid = _slotGrid; Axes = _slotAxes; Shaded = _slotShaded; Wireframe = _slotWireframe;
            return true;
        }

        public int UndoDepth => _undo.Count;
        public int RedoDepth => _redo.Count;

        /// <summary>结构性改动前记录当前状态；产生新分支时按编辑器惯例清空 redo。</summary>
        public void Commit(UIModelDocument doc)
        {
            _undo.Add(EditorTransaction.Capture(doc));
            while (_undo.Count > Capacity) _undo.RemoveAt(0);
            _redo.Clear();
        }

        public bool Undo(UIModelDocument doc)
        {
            if (_undo.Count == 0) return false;
            _redo.Add(EditorTransaction.Capture(doc));
            var t = _undo[_undo.Count - 1];
            _undo.RemoveAt(_undo.Count - 1);
            t.Apply(doc);
            return true;
        }

        public bool Redo(UIModelDocument doc)
        {
            if (_redo.Count == 0) return false;
            _undo.Add(EditorTransaction.Capture(doc));
            var t = _redo[_redo.Count - 1];
            _redo.RemoveAt(_redo.Count - 1);
            t.Apply(doc);
            return true;
        }

        public void SetMode(int index)
        {
            if (index < 0 || index >= ModeNames.Length) return;
            Mode = (EditorMode)index;
        }

        public void SetLayout(int index)
        {
            if (index < 0 || index >= LayoutNames.Length) return;
            Layout = index;
        }

        /// <summary>循环切换视口显示档位（F8）；返回新档位名，便于状态栏与证据条复用。</summary>
        public string CycleShading()
        {
            Shading = (Shading + 1) % ShadingModeNames.Length;
            return ShadingModeNames[Shading];
        }

        /// <summary>亮暗令牌层切换（F10）；返回新方案名给状态栏与日志复用。</summary>
        public string ToggleTheme()
        {
            Dark = !Dark;
            return ThemeSchemeNames[Dark ? 1 : 0];
        }

        /// <summary>循环切换材质预设（F9）。</summary>
        public string CycleMaterial()
        {
            Material = (Material + 1) % MaterialNames.Length;
            return MaterialNames[Material];
        }

        public float LeftWidth => LayoutLeftWidths[Math.Max(0, Math.Min(Layout, LayoutLeftWidths.Length - 1))];

        /// <summary>只读状态摘要，格式化由调用方决定（一律 InvariantCulture）。</summary>
        public Dictionary<string, object> State()
        {
            var d = new Dictionary<string, object>();
            d["mode"] = ModeNames[(int)Mode];
            d["layout"] = LayoutNames[Layout];
            d["focus"] = PanelNames[Focus];
            d["playing"] = Playing;
            d["play_ticks"] = PlayTicks;
            d["grid"] = Grid; d["axes"] = Axes; d["shaded"] = Shaded; d["wireframe"] = Wireframe;
            d["undo_depth"] = UndoDepth; d["redo_depth"] = RedoDepth;
            d["layout_slot"] = _hasSlot ? "saved" : "none";
            d["shading"] = ShadingModeNames[Shading];
            d["material"] = MaterialNames[Material];
            d["theme"] = ThemeSchemeNames[Dark ? 1 : 0];
            d["mode_keys"] = ModeKeys;
            d["shortcuts"] = ShortcutKeys;
            d["panels"] = PanelNames;
            d["layouts"] = LayoutNames;
            return d;
        }

        /// <summary>状态栏紧凑摘要；不含实测耗时，保证录像双跑确定性。</summary>
        public string Describe()
        {
            return "mode=" + ModeNames[(int)Mode] + " layout=" + LayoutNames[Layout] +
                   " focus=" + PanelNames[Focus] + " undo/redo=" + UndoDepth + "/" + RedoDepth +
                   " PIE=" + (Playing ? "PLAY" : "pause") + " ticks=" + PlayTicks +
                   " flags=" + (Grid ? "G" : "-") + (Axes ? "A" : "-") +
                   (Wireframe ? "W" : "-") +
                   " shading=" + ShadingModeNames[Shading] +
                   " material=" + MaterialNames[Material] +
                   " theme=" + ThemeSchemeNames[Dark ? 1 : 0];
        }
    }
}
