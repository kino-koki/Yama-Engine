// 由 scripts/gen_parity_matrix.py 生成；数据快照 docs/capability_parity_matrix.json
// Godot 4.x 官方功能面 -> Yama 静态证据对照。基准与边界见 docs/CAPABILITY_PARITY_MATRIX.md。
// 证据 = typeof 登记 / 执行层真实执行 / 审计强分级行数；不是运行时画质或性能等价。
using System;
using System.Collections.Generic;

namespace YamaEngine.Diagnostics
{
    /// <summary>单个功能域组的可核对证据。</summary>
    public readonly struct ParityEvidence
    {
        public readonly string Group;
        public readonly string Domains;
        public readonly int Registry;
        public readonly int Execution;
        public readonly int A1a;
        public readonly int A1b;
        public readonly int A2;
        public readonly string State;
        public ParityEvidence(string group, string domains, int registry, int execution,
                             int a1a, int a1b, int a2, string state)
        {
            Group = group; Domains = domains; Registry = registry; Execution = execution;
            A1a = a1a; A1b = a1b; A2 = a2; State = state;
        }
        public int StrongLines => A1a + A1b;
        public override string ToString()
            => Group + " reg=" + Registry.ToString() + " exec=" + Execution.ToString() +
               " a1a=" + A1a.ToString() + " a1b=" + A1b.ToString() +
               " a2=" + A2.ToString() + " state=" + State;
    }

    /// <summary>Godot 功能面对照矩阵：18 组，证据来自可复现清单，不手工填数。</summary>
    public static class CapabilityParityMatrix
    {
        public const int GroupCount = 18;
        public const int ExecutedGroupCount = 18;
        public const int TotalExecutionEntries = 825;
        public const int TotalRegistryEntries = 1639;

        private static readonly ParityEvidence[] _items = new ParityEvidence[]
        {
            new ParityEvidence("NodeSceneSystem", "Gameplay,GameFramework,Runtime,Core", 120, 95, 55204, 233728, 359, "executed"),
            new ParityEvidence("ScriptingLanguages", "Scripting,VisualScript,CodeEditing", 12, 18, 23681, 1978, 0, "executed"),
            new ParityEvidence("NativeExtension", "PluginSystem,DCC,Projects", 25, 23, 10008, 1879, 126, "executed"),
            new ParityEvidence("Dedicated2D", "Cel2D,UI", 46, 50, 15022, 3345, 0, "executed"),
            new ParityEvidence("3DRendering", "Rendering,RHI,Vulkan,MicroCluster", 292, 121, 107501, 22558, 2403, "executed"),
            new ParityEvidence("RendererVariants", "Rendering,Vulkan,Platform", 282, 120, 98047, 22845, 2403, "executed"),
            new ParityEvidence("ShaderAuthoring", "Rendering,Scripting", 217, 115, 84550, 17331, 2403, "executed"),
            new ParityEvidence("AnimationEditor", "Animation,Skinning,Character", 43, 20, 26970, 4306, 43, "executed"),
            new ParityEvidence("Physics3D2D", "Physics,Reality", 100, 74, 63036, 10570, 322, "executed"),
            new ParityEvidence("NavigationPathfinding", "AI,NPC", 96, 43, 40923, 4793, 706, "executed"),
            new ParityEvidence("AudioBusEffects", "Audio", 83, 32, 27491, 4819, 0, "executed"),
            new ParityEvidence("Internationalization", "Localization", 19, 12, 4110, 1858, 0, "executed"),
            new ParityEvidence("ProfilerDebugger", "Diagnostics,Testing", 32, 8, 6769, 1574, 3545, "executed"),
            new ParityEvidence("MultiplayerNetworking", "Network", 13, 18, 24653, 2216, 0, "executed"),
            new ParityEvidence("CrossPlatformEditor", "Editor,Platform,Input", 45, 16, 41357, 4183, 3392, "executed"),
            new ParityEvidence("XRTools", "Platform,RHI", 37, 4, 13636, 3113, 0, "executed"),
            new ParityEvidence("ExportAndPackaging", "Build,Assets,Memory", 83, 23, 37149, 8843, 0, "executed"),
            new ParityEvidence("AssetAndContentTools", "Assets,Modeling,Particles,DataSystem", 94, 33, 50645, 11313, 0, "executed"),
        };

        public static IReadOnlyList<ParityEvidence> Items() => _items;

        /// <summary>按组名取证据；未找到返回 false。</summary>
        public static bool TryGet(string group, out ParityEvidence evidence)
        {
            for (int i = 0; i < _items.Length; i++)
                if (string.Equals(_items[i].Group, group, StringComparison.Ordinal))
                { evidence = _items[i]; return true; }
            evidence = default;
            return false;
        }

        /// <summary>没有真实执行证据的组（如实列出，不粉饰）。</summary>
        public static string[] Gaps()
        {
            var acc = new List<string>();
            for (int i = 0; i < _items.Length; i++)
                if (_items[i].State != "executed") acc.Add(_items[i].Group);
            return acc.ToArray();
        }

        /// <summary>执行证据覆盖率（组级，18 组为分母）。</summary>
        public static double Coverage()
            => GroupCount == 0 ? 0 : (double)ExecutedGroupCount / GroupCount;

        /// <summary>强有效代码行合计（A1a + A1b），按组口径求和。</summary>
        public static long StrongLinesTotal()
        {
            long sum = 0;
            for (int i = 0; i < _items.Length; i++) sum += _items[i].StrongLines;
            return sum;
        }

        /// <summary>自校验：数组长度、常量一致、状态合法、名称唯一。</summary>
        public static bool Verify(out string reason)
        {
            reason = "";
            if (_items.Length != GroupCount) { reason = "组数不一致"; return false; }
            int ex = 0; long reg = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < _items.Length; i++)
            {
                var e = _items[i];
                if (!seen.Add(e.Group)) { reason = "组名重复: " + e.Group; return false; }
                if (e.State != "executed" && e.State != "registered" && e.State != "gap")
                { reason = "状态非法: " + e.Group; return false; }
                if (e.State == "executed" && e.Execution <= 0)
                { reason = "执行态却无执行条目: " + e.Group; return false; }
                if (e.State == "gap" && e.Execution > 0)
                { reason = "gap 态却有执行条目: " + e.Group; return false; }
                if (e.State == "executed") ex++;
                reg += e.Execution;
            }
            if (ex != ExecutedGroupCount) { reason = "已执行组数不一致"; return false; }
            if (reg != TotalExecutionEntries) { reason = "执行条目合计不一致"; return false; }
            return true;
        }

        /// <summary>可核对诊断：组数、覆盖、执行条目、缺口数、强链行数。</summary>
        public static string Diagnostics()
        {
            return "groups=" + GroupCount.ToString() +
                   " executed=" + ExecutedGroupCount.ToString() +
                   " gaps=" + Gaps().Length.ToString() +
                   " execEntries=" + TotalExecutionEntries.ToString() +
                   " registryEntries=" + TotalRegistryEntries.ToString() +
                   " strongLines=" + StrongLinesTotal().ToString();
        }
    }
}

