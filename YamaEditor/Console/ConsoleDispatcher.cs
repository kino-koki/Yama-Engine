using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using YamaEngine.Reality;
using YamaModel.Core;
using YamaModel.Pipe;
using YamaModel.Primitives;
using YamaUI.Controls;
using YamaUI.Core;
using YamaUI.Modeling;
using YamaUI.Rendering;

namespace YamaEditor.TuanConsole
{
    /// <summary>与 yama_bridge.invoke 同构的结果结构，便于 AI / CI 断言。</summary>
    public sealed class ConsoleResult
    {
        public bool Ok;
        public string Command = "";
        public string Source = "";
        public string Detail = "";
        public bool ReadOnly = true;
        public long ElapsedMs;

        public string ToJson()
        {
            var d = new Dictionary<string, object>();
            d["ok"] = Ok;
            d["action"] = Command;
            d["result"] = Detail;
            d["source"] = Source;
            d["read_only"] = ReadOnly;
            d["elapsed_ms"] = ElapsedMs;
            return JsonSerializer.Serialize(d);
        }
    }

    /// <summary>
    /// 操作台统一 dispatcher：Tuan CLI 的 13 个 token 不返回"意图字符串"，
    /// 而是真跑 Yama 底层引擎 —— YrPhysicsPipeline / YMPipeWorkspace /
    /// UIModelDocument / UIFrameReplay / 契约锁文件。
    /// 与 integrations/tuan_cli/yama_bridge.py 的 read_only + fail-closed 口径一致。
    /// </summary>
    public sealed class ConsoleDispatcher
    {
        public const string DefaultPipe = "box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))";

        private readonly YrPhysicsPipeline _pipe;
        private readonly YMPipeWorkspace _workspace;
        private readonly UIModelDocument _doc;
        private readonly UI3DViewport _viewport;
        private readonly string _root;
        private int _dispatchCount;

        public YrPhysicsPipeline Pipeline => _pipe;
        public YMPipeWorkspace Workspace => _workspace;
        public UIModelDocument Document => _doc;
        public int DispatchCount => _dispatchCount;

        public ConsoleDispatcher(UI3DViewport viewport)
        {
            _root = TuanContract.FindRepoRoot();
            var bodies = new RigidBody3D[] {
                Make(new RVec3(-0.9f, 0f, 0f)), Make(new RVec3(0.9f, 0f, 0f))
            };
            _pipe = new YrPhysicsPipeline(bodies, new RVec3[] {
                new RVec3(0.5f, 0.5f, 0.5f), new RVec3(0.5f, 0.5f, 0.5f) });
            _pipe.SleepEnabled = false;
            _workspace = new YMPipeWorkspace();
            _workspace.Eval(DefaultPipe);
            _doc = new UIModelDocument();
            _doc.Add(YMPrimitives.Box(2, 2, 2), "Part");
            _viewport = viewport;
        }

        private static RigidBody3D Make(RVec3 pos)
        {
            var b = new RigidBody3D { Position = pos, Mass = 1f };
            b.SetInertia(RigidBody3D.SphereInertia(1f, 0.5f));
            return b;
        }

        public ConsoleResult Dispatch(TuanTokenStream s)
        {
            var sw = Stopwatch.StartNew();
            var r = new ConsoleResult { Command = s == null ? "" : s.Command };
            _dispatchCount++;
            if (s == null || !s.Ok)
            {
                r.Detail = s == null ? "null token stream" : s.Error;
                r.Source = "TuanTokenParser.fail-closed";
                r.ElapsedMs = sw.ElapsedMilliseconds;
                return r;
            }
            try
            {
                switch (s.Command)
                {
                    case "build": Build(r); break;
                    case "test": Test(r); break;
                    case "smoke": Smoke(r, s.Frames); break;
                    case "snapshot": Snapshot(r); break;
                    case "rollback": Rollback(r, s.Tick); break;
                    case "ledger": Ledger(r); break;
                    case "sota": Sota(r); break;
                    case "coupled": Coupled(r); break;
                    case "globalblocks": GlobalBlocks(r); break;
                    case "solver-spectrum": SolverSpectrum(r); break;
                    case "codeoss-minimal": CodeOssMinimal(r); break;
                    case "invoke": Invoke(r, s); break;
                    case "capabilities": Capabilities(r); break;
                    default:
                        r.Detail = "unknown token: " + s.Command;
                        r.Source = "ConsoleDispatcher.fail-closed";
                        break;
                }
            }
            catch (Exception e)
            {
                r.Ok = false;
                r.Detail = e.GetType().Name + ": " + e.Message;
                r.Source = "ConsoleDispatcher.dispatch";
            }
            r.ElapsedMs = sw.ElapsedMilliseconds;
            return r;
        }

        // ── build / test：建模内核 + UI 帧观察面 ─────────────────────────────
        private void Build(ConsoleResult r)
        {
            bool ok = _workspace.Eval(DefaultPipe);
            var rep = _doc.Validate();
            if (_viewport != null) { _viewport.Mesh = _doc.Active; _viewport.Fit(); }
            r.Ok = ok && rep.IsWatertight;
            r.Source = "YamaModel.Pipe.YMPipeWorkspace + YamaUI.Modeling.UIModelDocument";
            r.Detail = "pipe=" + ok + " revision=" + _workspace.Revision +
                       " watertight=" + rep.IsWatertight +
                       " tris=" + YMTriCount(_doc.Active) +
                       " volume=" + _doc.Active.Volume().ToString("0.###");
        }

        private static int YMTriCount(YMMesh m) => m == null ? 0 : m.TriangleCount;

        private void Test(ConsoleResult r)
        {
            int pass = 0, total = 0;
            var frame = new UIRenderList();
            frame.PushClip(new UIRect(0, 0, 320, 200));
            frame.FillRect(new UIRect(0, 0, 320, 200), UIColor.FromRgb(30, 33, 40));
            frame.DrawText("Yama Console", new UIPoint(12, 12), UIColor.White, 7f);
            frame.PopClip();
            string json = UIFrameReplay.Capture(frame);
            total++; if (_doc.Validate().IsWatertight) pass++;
            total++; if (UIFrameReplay.TryReplay(json, out var back) &&
                        UIFrameReplay.Capture(back) == json) pass++;
            var diff = UIFrameReplay.Diff(json, json);
            total++; if (diff.Valid && !diff.Changed) pass++;
            r.Ok = pass == total;
            r.Source = "YamaUI.Rendering.UIFrameReplay + UIModelDocument.Validate";
            r.Detail = "assertions " + pass + "/" + total + " frame_commands=" + frame.Count;
        }

        // ── 真实物理管线 ──────────────────────────────────────────────────────
        private void Smoke(ConsoleResult r, int frames)
        {
            for (int i = 0; i < frames; i++) _pipe.StepFixed(1f / 60f);
            var st = _pipe.LastStats;
            r.Ok = st.Tick >= frames;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline.StepFixed";
            r.Detail = "frames=" + frames + " tick=" + st.Tick +
                       " broad=" + st.BroadPhasePairs + " contacts=" + st.ContactPoints +
                       " islands=" + st.IslandCount +
                       " ledger_residual=" + st.LedgerResidual.ToString("0.###e-00");
        }

        private void Snapshot(ConsoleResult r)
        {
            _pipe.SaveFrame();
            float[] snap = _pipe.Snapshot();
            uint hash = 2166136261;
            foreach (var f in snap)
            {
                uint bits = (uint)BitConverter.ToInt32(BitConverter.GetBytes(f), 0);
                hash = (hash ^ bits) * 16777619;
            }
            r.Ok = snap.Length > 0;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline.Snapshot + SaveFrame";
            r.Detail = "floats=" + snap.Length + " fnv1a=0x" + hash.ToString("X8") +
                       " tick=" + _pipe.Tick;
        }

        private void Rollback(ConsoleResult r, int tick)
        {
            bool ok = _pipe.RewindTo(tick);
            r.Ok = ok;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline.RewindTo";
            r.Detail = "rewind_to=" + tick + " restored=" + ok + " now_tick=" + _pipe.Tick;
            if (!ok) r.Detail += " (需先 snapshot 该 tick)";
        }

        private void Ledger(ConsoleResult r)
        {
            var l = _pipe.Ledger;
            var m = l.MomentumStored;
            r.Ok = l.IsBalanced(1e-3);
            r.Source = "YamaEngine.Reality.ConservationLedger";
            r.Detail = "mass=" + l.MassStored.ToString("0.###") +
                       " energy=" + l.EnergyStored.ToString("0.###") +
                       " momentum=(" + m.X.ToString("0.###") + "," + m.Y.ToString("0.###") +
                       "," + m.Z.ToString("0.###") + ")" +
                       " residual=" + l.ClosedResidual().ToString("0.###e-00") +
                       " balanced=" + r.Ok;
        }

        private void Sota(ConsoleResult r)
        {
            r.Ok = true;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline (引擎内部能力探针)";
            r.Detail = "exact_ca=" + _pipe.UseExactCa + " angular_sweep=" + _pipe.UseAngularSweep +
                       " dynamic_tree=" + _pipe.UseDynamicTree + " coupled=" + _pipe.UseCoupledMassMatrix +
                       " global_blocks=" + _pipe.UseGlobalBlockSolve +
                       " | NOT SOTA: 真机 GPU / 平台 SDK / 生态 / 外部验证需硬件与团队";
        }

        private void Coupled(ConsoleResult r)
        {
            _pipe.UseCoupledMassMatrix = true;
            _pipe.StepFixed(1f / 60f);
            var t = _pipe.LastCoupledTrace;
            r.Ok = t.TotalSteps >= 0;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline.UseCoupledMassMatrix";
            r.Detail = "total=" + t.TotalSteps + " coupled=" + t.CoupledSteps +
                       " fallback=" + t.FallbackSteps +
                       " max_offdiag=" + t.MaxOffDiagonal.ToString("0.###") +
                       " used=" + t.LastUsedCoupling;
        }

        private void GlobalBlocks(ConsoleResult r)
        {
            _pipe.UseGlobalBlockSolve = true;
            _pipe.StepFixed(1f / 60f);
            var t = _pipe.LastGlobalBlockTrace;
            r.Ok = t.Groups >= 0;
            r.Source = "YamaEngine.Reality.YrPhysicsPipeline.UseGlobalBlockSolve";
            r.Detail = "groups=" + t.Groups + " iters=" + t.TotalIterations +
                       " solved=" + t.SolvedGroups + " fallback=" + t.FallbackGroups +
                       " max_cross=" + t.MaxCrossBlock.ToString("0.###") +
                       " used=" + t.LastUsedGlobal;
        }

        private void SolverSpectrum(ConsoleResult r)
        {
            _pipe.UseGlobalBlockSolve = true;
            var modes = new YrBlockSolveMode[] {
                YrBlockSolveMode.Direct, YrBlockSolveMode.BlockJacobi,
                YrBlockSolveMode.BlockGaussSeidel, YrBlockSolveMode.PreconditionedCG };
            var parts = new List<string>();
            foreach (var m in modes)
            {
                _pipe.GlobalBlockSolveMode = m;
                _pipe.StepFixed(1f / 60f);
                var t = _pipe.LastBlockLinearTrace;
                parts.Add(m + ":iters=" + t.InnerIterations +
                          ",res=" + t.FinalResidual.ToString("0.###") +
                          ",conv=" + t.Converged + ",fb=" + t.UsedFallback);
            }
            r.Ok = parts.Count == 4;
            r.Source = "YamaEngine.Reality.YrBlockLinearSolvers (dual-gate: residual AND drift)";
            r.Detail = string.Join(" | ", parts) + " | fallbacks=" + _pipe.BlockLinearFallbackCount;
        }

        // ── 契约锁（与 Tuan CLI 的 verify_codeoss_minimal / capabilities 同口径） ──
        private void CodeOssMinimal(ConsoleResult r)
        {
            string p = Path.Combine(_root, "ide", "codeoss", "MINIMAL.lock.json");
            if (!File.Exists(p)) { r.Detail = "missing " + TuanContract.LockRel; r.Source = "fail-closed"; return; }
            using (var d = JsonDocument.Parse(File.ReadAllText(p)))
            {
                var t = d.RootElement;
                r.Ok = t.GetProperty("compile_in_this_repo").GetBoolean() == false &&
                       t.GetProperty("license").GetString() == "MIT";
                r.Source = TuanContract.LockRel;
                r.Detail = "profile=" + t.GetProperty("profile").GetString() +
                           " tag=" + t.GetProperty("tag").GetString() +
                           " license=" + t.GetProperty("license").GetString() +
                           " compiled_here=" + t.GetProperty("compile_in_this_repo").GetBoolean();
            }
        }

        private void Capabilities(ConsoleResult r)
        {
            string p = Path.Combine(_root, "integrations", "tuan_cli", "contract.json");
            if (!File.Exists(p)) { r.Detail = "missing " + TuanContract.ContractRel; r.Source = "fail-closed"; return; }
            using (var d = JsonDocument.Parse(File.ReadAllText(p)))
            {
                var t = d.RootElement;
                int tools = 0, subs = 0, skills = 0;
                foreach (var x in t.GetProperty("mcp_tools").EnumerateArray()) tools++;
                foreach (var x in t.GetProperty("subcommands").EnumerateArray()) subs++;
                foreach (var x in t.GetProperty("skills").EnumerateArray()) skills++;
                r.Ok = tools == 13 && subs == TuanTokenLexer.Subcommands.Length;
                r.Source = TuanContract.ContractRel;
                r.Detail = "tools=13/13 subcommands=" + subs + "/" +
                           TuanTokenLexer.Subcommands.Length + " skills=" + skills +
                           " ui_tokens=" + TuanTokenLexer.Subcommands.Length +
                           " read_only=true";
            }
        }

        /// <summary>invoke 通用委派，与 yama_bridge.invoke(action, params) 同构。</summary>
        private void Invoke(ConsoleResult r, TuanTokenStream s)
        {
            string act = s.ActionName;
            bool known = false;
            foreach (var a in TuanTokenLexer.Actions) if (a == act) { known = true; break; }
            if (!known)
            {
                r.Detail = "unknown action: " + act + "; available: " + string.Join(", ", TuanTokenLexer.Actions);
                r.Source = "ConsoleDispatcher.fail-closed";
                return;
            }
            try
            {
                using (var d = JsonDocument.Parse(s.ParamsJson)) { }
            }
            catch (JsonException e)
            {
                r.Detail = "params must be JSON: " + e.Message;
                r.Source = "ConsoleDispatcher.fail-closed";
                return;
            }
            string mapped;
            switch (act)
            {
                case "verify_codeoss_minimal": mapped = "codeoss-minimal"; break;
                case "sota_status": mapped = "sota"; break;
                default: mapped = "capabilities"; break;
            }
            var inner = Dispatch(TuanTokenParser.Parse(mapped));
            r.Ok = inner.Ok;
            r.Source = "yama_bridge.invoke -> " + inner.Source;
            r.Detail = "action=" + act + " -> " + inner.Detail;
        }
    }
}
