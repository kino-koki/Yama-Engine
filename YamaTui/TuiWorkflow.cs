using System;
using System.Collections.Generic;
using YamaModel.Core;
using YamaUI.Modeling;

namespace YamaTui
{
    public enum TuiMode { Select, Move, Rotate }

    /// <summary>一次可撤销事务 = 零件表克隆 + 激活索引。Revision 不回退（诚实口径）。</summary>
    public sealed class TuiTransaction
    {
        public readonly List<YMMesh> Parts = new List<YMMesh>();
        public int ActiveIndex;
        public static TuiTransaction Capture(UIModelDocument doc)
        {
            var t = new TuiTransaction();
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
    /// 借鉴 UE 编辑器操作逻辑的工作流状态层：模式（W/E/R）、布局预设、显示标志、
    /// 播放/暂停、焦点面板、事务栈。快捷键表与 agent_ecosystem.WORKFLOW_GUIDE
    /// 逐项同源，纯状态、无渲染、无平台 API。
    /// </summary>
    public sealed class TuiWorkflow
    {
        public TuiMode Mode = TuiMode.Select;
        public int Layout;                      // 0 Default / 1 Modeling / 2 Console
        public int Focus;                       // 0 Outliner / 1 Viewport / 2 Details / 3 Output Log
        public bool Playing;
        public int PlayTicks;
        public bool Grid = true, Axes = true, Shaded = true, Wireframe;

        public static readonly string[] LayoutNames = { "Default", "Modeling", "Console" };
        public static readonly string[] PanelNames = { "Outliner", "Viewport", "Details", "Output Log" };
        public static readonly string[] ModeKeys = { "W", "E", "R" };
        public static readonly string[] ModeNames = { "Select", "Move", "Rotate" };
        public static readonly string[] ShortcutKeys = {
            "Ctrl+Z", "Ctrl+Y", "Ctrl+S", "F", "Space", "Delete", "F1", "Tab"
        };

        private readonly List<TuiTransaction> _undo = new List<TuiTransaction>();
        private readonly List<TuiTransaction> _redo = new List<TuiTransaction>();
        private const int Capacity = 32;

        public int UndoDepth => _undo.Count;
        public int RedoDepth => _redo.Count;

        /// <summary>结构性改动前记录当前状态；redo 分支按编辑器惯例清空。</summary>
        public void Commit(UIModelDocument doc)
        {
            _undo.Add(TuiTransaction.Capture(doc));
            while (_undo.Count > Capacity) _undo.RemoveAt(0);
            _redo.Clear();
        }

        public bool Undo(UIModelDocument doc)
        {
            if (_undo.Count == 0) return false;
            _redo.Add(TuiTransaction.Capture(doc));
            var t = _undo[_undo.Count - 1];
            _undo.RemoveAt(_undo.Count - 1);
            t.Apply(doc);
            return true;
        }

        public bool Redo(UIModelDocument doc)
        {
            if (_redo.Count == 0) return false;
            _undo.Add(TuiTransaction.Capture(doc));
            var t = _redo[_redo.Count - 1];
            _redo.RemoveAt(_redo.Count - 1);
            t.Apply(doc);
            return true;
        }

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
            d["mode_keys"] = ModeKeys;
            d["shortcuts"] = ShortcutKeys;
            d["panels"] = PanelNames;
            d["layouts"] = LayoutNames;
            return d;
        }
    }
}
