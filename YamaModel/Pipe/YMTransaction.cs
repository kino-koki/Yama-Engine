using YamaModel.Core;

namespace YamaModel.Pipe
{
    /// <summary>
    /// 事务式工作区：copy-on-write 快照 + 严格模式回滚 + delta-first 观察字符串。
    /// 呼应 Forma 的 tx / MCP eval-inspect-export 语义，供 AI 智能体安全迭代模型。
    /// </summary>
    public sealed class YMPipeWorkspace
    {
        private readonly Stack<YMMesh> _snapshots = new Stack<YMMesh>();
        public bool Strict { get; set; } = true;
        public YMMesh Current { get; private set; }
        public YMPipeResult LastResult { get; private set; }
        public YMValidationReport LastReport { get; private set; }
        public int Revision { get; private set; }
        public int SnapshotCount => _snapshots.Count;
        public string LastMessage { get; private set; } = "";

        public bool Eval(string script)
        {
            var before = Current == null ? null : Current.Clone();
            var result = YMPipe.Eval(script);
            LastResult = result;
            LastReport = result.Report;
            if (!result.Ok || result.Mesh == null ||
                (Strict && result.Report != null && !result.Report.IsWatertight))
            {
                Current = before;
                LastMessage = "rolled back: " + string.Join(" | ", result.Log);
                return false;
            }
            _snapshots.Push(before);
            Current = result.Mesh;
            Revision++;
            LastMessage = "committed rev " + Revision;
            return true;
        }

        public bool Rollback()
        {
            if (_snapshots.Count == 0) { LastMessage = "nothing to roll back"; return false; }
            Current = _snapshots.Pop();
            Revision++;
            LastMessage = "rolled back to rev " + Revision;
            return true;
        }

        /// <summary>给 AI/CLI 的紧凑观察串：修订号 + 网格统计 + 校验结论。</summary>
        public string Inspect()
        {
            var m = Current;
            if (m == null) return "rev=" + Revision + " mesh=null " + LastMessage;
            var report = YMValidator.Validate(m);
            return "rev=" + Revision + " name=" + m.Name + " tris=" + m.TriangleCount +
                   " vol=" + m.Volume().ToString("0.####") +
                   (report.IsWatertight ? " watertight" : " INVALID") + " " + LastMessage;
        }

        public void ExportStl(string path)
        {
            if (Current != null) YamaModel.Export.YMExporters.WriteStl(path, Current);
        }
    }
}
