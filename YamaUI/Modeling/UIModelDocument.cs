using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Export;

namespace YamaUI.Modeling
{
    /// <summary>
    /// 编辑器模型文档：零件表 + 激活件 + 严格模式布尔回滚（呼应 Forma 的事务语义）。
    /// 无效实体不进入文档，因此 Outliner/视口/导出看到的永远是可用模型。
    /// </summary>
    public sealed class UIModelDocument
    {
        private readonly List<YMMesh> _parts = new List<YMMesh>();
        public IList<YMMesh> Parts => _parts;
        public bool Strict { get; set; } = true;
        public int ActiveIndex { get; set; }
        public YMValidationReport LastReport { get; private set; }
        public int Revision { get; private set; }
        public string LastMessage { get; private set; } = "";
        public YMMesh Active => _parts.Count == 0 ? null : _parts[System.Math.Min(System.Math.Max(ActiveIndex, 0), _parts.Count - 1)];

        public bool Add(YMMesh mesh, string name = null)
        {
            if (mesh == null) return false;
            if (name != null) mesh.Name = name;
            var report = YMValidator.Validate(mesh);
            LastReport = report;
            if (Strict && !report.IsWatertight) { LastMessage = "rejected: not watertight"; return false; }
            _parts.Add(mesh);
            ActiveIndex = _parts.Count - 1;
            Revision++;
            LastMessage = "added " + mesh.Name;
            return true;
        }

        public bool ApplyBoolean(YMMesh other, int op)
        {
            var cur = Active;
            if (cur == null || other == null) return false;
            YMMesh result;
            switch (op)
            {
                case 0: result = YMBoolean.Union(cur, other); break;
                case 2: result = YMBoolean.Intersect(cur, other); break;
                default: result = YMBoolean.Subtract(cur, other); break;
            }
            var report = YMValidator.Validate(result);
            LastReport = report;
            if (Strict && !report.IsWatertight) { LastMessage = "rolled back: boolean produced invalid solid"; return false; }
            result.Name = cur.Name + "_" + (op == 0 ? "union" : op == 2 ? "inter" : "cut");
            int idx = System.Math.Min(System.Math.Max(ActiveIndex, 0), _parts.Count - 1);
            _parts[idx] = result;
            Revision++;
            LastMessage = "boolean ok: " + result.Name;
            return true;
        }

        public YMValidationReport Validate()
        {
            LastReport = YMValidator.Validate(Active ?? new YMMesh());
            return LastReport;
        }

        public byte[] ExportStl() => YMExporters.ToStlBinary(Active ?? new YMMesh());
        public string ExportObj() => YMExporters.ToObj(Active ?? new YMMesh());
        public int SubmitTo(IYamaMeshSink sink) => YamaRhiBridge.Submit(Active, sink);
    }
}
