using System;
using System.Collections.Generic;

namespace YamaEditor.TuanConsole
{
    /// <summary>
    /// 与 integrations/tuan_cli/yama_bridge.py 的 INTENTS 逐项同源的可执行意图表。
    /// `invoke --action command_intent --params {"tool":"yama_smoke","arguments":{"frames":17}}`
    /// 在 UI 上返回与 CLI 的 _command_intent(params) 同一个 intent 字符串。
    /// 契约同源校验会比对键集合与 contract.json 的 mcp_tools，漂移即拒绝启动。
    /// </summary>
    public static class TuanIntents
    {
        public static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            { "yama_build", "dotnet build YamaEngine/YamaEngine.csproj -c Debug -p:Platform=x64 -warnaserror" },
            { "yama_test", "dotnet test YamaEngine.Tests/YamaEngine.Tests.csproj -c Debug -p:Platform=x64 --no-build" },
            { "yama_smoke", "dotnet run --project YamaCLI/YamaCLI.csproj -c Debug -- smoke {frames}" },
            { "yama_snapshot", "YrPhysicsPipeline.Snapshot() -> 位级字节" },
            { "yama_rollback", "YrPhysicsPipeline.RewindTo(tick) -> Restore" },
            { "yama_ledger", "ConservationLedger: mass/elements/energy/momentum 显式过账" },
            { "yama_sota_status", "G0-G3 已闭合(云端 CI); G4-G8 未闭合(需真机/SDK/团队/时间)" },
            { "yama_coupled_mass", "YrPhysicsPipeline.UseCoupledMassMatrix + LastCoupledTrace" },
            { "yama_global_blocks", "YrPhysicsPipeline.UseGlobalBlockSolve + LastGlobalBlockTrace" },
            { "yama_solver_spectrum", "YrBlockLinearSolvers + YrBlockLinearTrace | dual-gate: residual AND solution drift" },
            { "yama_codeoss_minimal", "scripts/build_codeoss_minimal.py --check (真实离线校验)" },
            { "yama_invoke", "yama_bridge.invoke(action, params) 通用委派" },
            { "yama_capabilities", "contract.json 真实 13/13 能力清单" },
        };

        public static string[] Tools
        {
            get
            {
                var a = new string[Map.Count];
                Map.Keys.CopyTo(a, 0);
                Array.Sort(a);
                return a;
            }
        }

        /// <summary>与 _command_intent 同口径：tool 查表、yama_smoke 用 arguments.frames 替换占位符。</summary>
        public static string Resolve(string tool, int frames)
        {
            string t;
            if (string.IsNullOrEmpty(tool) || !Map.TryGetValue(tool, out t)) return "";
            if (tool == "yama_smoke") t = t.Replace("{frames}", frames.ToString());
            return t;
        }
    }
}
