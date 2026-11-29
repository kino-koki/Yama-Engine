using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using YamaEngine.Scripting.Abi;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十三轮回归（14 项）：声明 → 运行时加载器 → L2 绑定 ABI 的真实链路。
    /// 锁住三件事：声明带 target 且指向真实场景对象、加载器 fail-closed、
    /// 不谎报已挂载（只有真实现 IScriptLifecycle 的实例才计入）。
    /// </summary>
    public static class YamaScriptBindingLoaderTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R23_FAIL: " + msg);
        }
        private static bool IsRoot(string dir)
            => File.Exists(Path.Combine(dir, "ide", "codeoss", "MINIMAL.lock.json"))
            && File.Exists(Path.Combine(dir, "schemas", "yama-script.schema.json"));
        private static string FindRoot()
        {
            string? env = Environment.GetEnvironmentVariable("YAMA_REPO_ROOT");
            if (!string.IsNullOrEmpty(env) && IsRoot(env)) return env;
            foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var d = new DirectoryInfo(start);
                for (int i = 0; i < 16 && d != null; i++, d = d.Parent)
                    if (IsRoot(d.FullName)) return d.FullName;
            }
            throw new InvalidOperationException("未找到仓库根（MINIMAL.lock.json）");
        }
        private static string R => _r ??= FindRoot();
        private static string? _r;
        private static string Rd(string rel) => File.ReadAllText(
            Path.Combine(R, rel.Replace('/', Path.DirectorySeparatorChar)));
        private static JsonElement J(string rel)
        {
            using var doc = JsonDocument.Parse(Rd(rel));
            return doc.RootElement.Clone();
        }
        private static string T(string t) => Path.Combine(R, "Templates", t);

        private static readonly string[] Templates = { "Basic2D", "Basic3D", "NpcRealityDemo" };
        private static readonly string[] DeclFiles = {
            "PlayerController.yscript", "CameraRig.yscript", "NpcBrain.yscript" };
        private static readonly string[] ExpectedTargets = {
            "Player", "Main Camera", "NPC_Agent" };

        private static ScriptRegistry NewRegistry()
        {
            var reg = new ScriptRegistry();
            reg.Register("PlayerController", b => new object());
            reg.Register("CameraRig", b => new object());
            reg.Register("NpcBrain", b => new object());
            return reg;
        }

        public static void TestR23SchemaRequiresTargetAndSingleExtension()
        {
            var s = J("schemas/yama-script.schema.json");
            Require(s.GetProperty("title").GetString()!.Contains("*.yscript",
                    StringComparison.Ordinal), "标题应标明 *.yscript");
            Require(!s.GetProperty("title").GetString()!.Contains("*.yama",
                    StringComparison.Ordinal), "标题不得再写 *.yama 声明");
            Require(s.GetProperty("required").GetArrayLength() == 4, "required 4");
            var tgt = s.GetProperty("properties").GetProperty("target");
            Require(tgt.GetProperty("additionalProperties").GetBoolean() == false,
                    "target 禁止额外字段");
            var kind = s.GetProperty("$defs").GetProperty("TypedValue")
                        .GetProperty("properties").GetProperty("kind").GetProperty("enum");
            int n = 0;
            foreach (var _ in kind.EnumerateArray()) n++;
            Require(n == 9, "kind 白名单仍为 9");
        }

        public static void TestR23LanguageProfileDeclaresYscriptAndRuntimeLoader()
        {
            var sb = J("ide/codeoss/language-profile.json").GetProperty("scriptBinding");
            Require(sb.GetProperty("declarationExtension").GetString() == ".yscript",
                    "声明扩展名应为 .yscript");
            Require(sb.GetProperty("runtimeLoader").GetString()!
                    .Contains("YamaScriptBindingLoader.cs", StringComparison.Ordinal),
                    "应指向运行时加载器");
            Require(sb.GetProperty("bindsToSceneObject").GetBoolean(),
                    "应声明 target 场景节点绑定");
            Require(!sb.GetProperty("vmImplemented").GetBoolean(), "不得谎报 VM 已实现");
            string note = sb.GetProperty("note").GetString() ?? "";
            Require(note.Contains("不谎报", StringComparison.Ordinal)
                 && note.Contains("fail-closed", StringComparison.Ordinal), "诚实边界");
        }

        public static void TestR23AllTemplateDeclarationsTargetRealSceneObjects()
        {
            for (int i = 0; i < Templates.Length; i++)
            {
                var d = J("Templates/" + Templates[i] + "/Content/Scripts/" + DeclFiles[i]);
                Require(d.GetProperty("schema").GetString() == "yama.script-binding.v1",
                        Templates[i] + " schema");
                string name = d.GetProperty("target").GetProperty("objectName").GetString() ?? "";
                string id = d.GetProperty("target").GetProperty("objectId").GetString() ?? "";
                Require(name == ExpectedTargets[i], Templates[i] + " 目标名");
                var scene = J("Templates/" + Templates[i] + "/Content/Scenes/Main.yama");
                bool foundName = false, foundId = false;
                foreach (var o in scene.GetProperty("Objects").EnumerateArray())
                {
                    if (string.Equals(o.GetProperty("Name").GetString(), name,
                                      StringComparison.Ordinal)) foundName = true;
                    if (string.Equals(o.GetProperty("Id").GetString(), id,
                                      StringComparison.Ordinal)) foundId = true;
                }
                Require(foundName, Templates[i] + " 目标名不在场景里");
                Require(foundId, Templates[i] + " 目标 Id 不在场景里");
            }
        }

        public static void TestR23NoLegacyYamaDeclarationsRemain()
        {
            var paths = Directory.GetFiles(Path.Combine(R, "Templates"),
                                           "*.yama", SearchOption.AllDirectories);
            Require(paths.Length == 3, "Templates 下应只剩 3 个场景 .yama，实际 " + paths.Length);
            foreach (var p in paths)
            {
                var root = J(p.Substring(R.Length).TrimStart(Path.DirectorySeparatorChar)
                              .Replace(Path.DirectorySeparatorChar, '/'));
                Require(root.GetProperty("Version").GetInt32() == 1, p + " 应为场景");
                Require(root.GetProperty("Objects").ValueKind == JsonValueKind.Array,
                        p + " 应有 Objects");
                Require(!root.TryGetProperty("schema", out _), p + " 不得残留声明 schema");
            }
            foreach (var t in Templates)
            {
                string dir = Path.Combine(T(t), "Content", "Scripts");
                var legacy = Directory.GetFiles(dir, "*.yama");
                Require(legacy.Length == 0, t + " 脚本目录仍残留旧 .yama 声明");
                var current = Directory.GetFiles(dir, "*.yscript");
                Require(current.Length == 1, t + " 应恰有 1 个 .yscript 声明");
            }
        }

        public static void TestR23DeclarationParserIsStrictOnTarget()
        {
            string good = Rd("Templates/Basic2D/Content/Scripts/PlayerController.yscript");
            Require(YamaScriptDeclaration.TryParse(good, out var d, out _) && d != null,
                    "合法声明应通过");
            Require(d.TargetObjectName == "Player" && d.TargetObjectId.Length > 0,
                    "target 应被解析");
            string noTarget = good.Replace("  \"target\": {", "  \"noTarget\": {");
            Require(!YamaScriptDeclaration.TryParse(noTarget, out _, out _),
                    "缺 target 应拒绝");
            string emptyName = good.Replace("\"objectName\": \"Player\"",
                                            "\"objectName\": \"\"");
            Require(!YamaScriptDeclaration.TryParse(emptyName, out _, out _),
                    "空 objectName 应拒绝");
            string extraTarget = good.Replace("\"objectId\":", "\"unknown\": 1, \"objectId\":");
            Require(!YamaScriptDeclaration.TryParse(extraTarget, out _, out _),
                    "target 多余字段应拒绝");
        }

        public static void TestR23DeclarationParserRejectsUnknownTopLevelField()
        {
            string good = Rd("Templates/Basic2D/Content/Scripts/PlayerController.yscript");
            string bad = good.Replace("  \"note\":", "  \"vmBytecode\": [],\n  \"note\":");
            Require(bad != good, "替换应生效");
            Require(!YamaScriptDeclaration.TryParse(bad, out _, out var err)
                    && err != null && err.Contains("顶层未知字段", StringComparison.Ordinal),
                    "顶层未知字段应拒绝");
        }

        public static void TestR23DeclarationParserRejectsExtraTypedValueField()
        {
            string good = Rd("Templates/Basic2D/Content/Scripts/PlayerController.yscript");
            string bad = good.Replace("\"kind\": \"double\"",
                                      "\"kind\": \"double\", \"nativePtr\": 1");
            Require(bad != good, "替换应生效");
            Require(!YamaScriptDeclaration.TryParse(bad, out _, out _),
                    "TypedValue 多余字段应拒绝");
        }

        public static void TestR23LoaderLoadsRealProjectDeclarations()
        {
            var project = YamaEngine.Projects.ProjectSystem.LoadProject(T("Basic2D"));
            Require(project.ScriptBinding == "Content/Scripts", "项目契约应读到 scriptBinding");
            var handles = new NodeHandleTable();
            var nodes = new Dictionary<string, object> { ["Player"] = new object() };
            var result = YamaEngine.Projects.ProjectSystem.LoadScriptBindings(
                project, handles, NewRegistry(),
                name => nodes.TryGetValue(name, out var n) ? n : null);
            Require(result.IsClean, "应干净加载: " + string.Join(" | ", result.Errors));
            Require(result.Errors.Count == 0, "Errors 应为空");
            Require(result.Bindings.Count == 1 && result.Instances.Count == 1,
                    "应还原 1 个 binding + 1 个实例");
            Require(result.LoadedFiles.Count == 1, "应记录 1 个已加载文件");
            Require(result.Bindings[0].TypeName == "PlayerController", "TypeName");
            Require(result.Bindings[0].Node.IsValid, "NodeRef 应由句柄表生成");
            Require(result.Bindings[0].Properties.Get("speed", ScriptVariant.Null).AsDouble() > 6.24,
                    "属性应可从 ABI 读回");
            Require(result.RegisteredLifecycleCount == 0,
                    "工厂返回普通 object 时不得谎报已挂载");
        }

        public static void TestR23LoaderIsFailClosedOnUnregisteredType()
        {
            var handles = new NodeHandleTable();
            var nodes = new Dictionary<string, object> { ["Player"] = new object() };
            var result = YamaScriptBindingLoader.LoadProject(
                T("Basic2D"), handles, new ScriptRegistry(),
                name => nodes.TryGetValue(name, out var n) ? n : null);
            Require(!result.IsClean, "不应判为干净");
            Require(result.Bindings.Count == 0, "不得产出半吊子 binding");
            Require(result.Errors.Count == 1 && result.Errors[0].Contains("未注册",
                    StringComparison.Ordinal), "错误应明确为未注册");
        }

        public static void TestR23LoaderIsFailClosedOnUnresolvedNode()
        {
            var handles = new NodeHandleTable();
            var result = YamaScriptBindingLoader.LoadProject(
                T("Basic2D"), handles, NewRegistry(), _ => null);
            Require(!result.IsClean, "不应判为干净");
            Require(result.Bindings.Count == 0, "不得产出半吊子 binding");
            Require(result.Errors.Count == 1 && result.Errors[0].Contains("目标节点未解析",
                    StringComparison.Ordinal), "错误应明确为目标节点未解析");
        }

        public static void TestR23LoaderIsFailClosedOnMalformedDeclaration()
        {
            string dir = Path.Combine(Path.GetTempPath(), "YamaR23_" + Guid.NewGuid().ToString("N"));
            string scripts = Path.Combine(dir, "Content", "Scripts");
            Directory.CreateDirectory(scripts);
            try
            {
                File.WriteAllText(Path.Combine(scripts, "Broken.yscript"), "{ not json");
                var handles = new NodeHandleTable();
                var result = YamaScriptBindingLoader.LoadProject(
                    dir, handles, NewRegistry(), _ => new object());
                Require(!result.IsClean, "坏声明不应判为干净");
                Require(result.Bindings.Count == 0, "不得产出 binding");
                Require(result.Errors.Count >= 1, "错误必须显式记录，不吞异常");
            }
            finally
            {
                try { Directory.Delete(dir, true); } catch { }
            }
        }

        public static void TestR23LoaderRegistersOnlyRealLifecycleImplementations()
        {
            var reg = new ScriptRegistry();
            reg.Register("PlayerController", b => new ReadyOnlyScript());
            var handles = new NodeHandleTable();
            var nodes = new Dictionary<string, object> { ["Player"] = new object() };
            var lifecycle = new LifecycleDispatcher();
            var result = YamaScriptBindingLoader.LoadProject(
                T("Basic2D"), handles, reg,
                name => nodes.TryGetValue(name, out var n) ? n : null, lifecycle);
            Require(result.IsClean, "应干净加载");
            Require(result.RegisteredLifecycleCount == 1, "真实现接口才注册 1 个");
            Require(lifecycle.Count == 1 && lifecycle.DispatchReady() == 1,
                    "注册后可调度");

            var reg2 = new ScriptRegistry();
            reg2.Register("PlayerController", b => new object());
            var lifecycle2 = new LifecycleDispatcher();
            var result2 = YamaScriptBindingLoader.LoadProject(
                T("Basic2D"), new NodeHandleTable(), reg2,
                name => nodes.TryGetValue(name, out var n) ? n : null, lifecycle2);
            Require(result2.IsClean, "普通 object 也应能加载");
            Require(result2.RegisteredLifecycleCount == 0, "普通 object 不得注册");
            Require(lifecycle2.Count == 0, "调度器应仍为空");
        }

        public static void TestR23LoaderRejectsMissingOrEmptyScriptsFolder()
        {
            string dir = Path.Combine(Path.GetTempPath(), "YamaR23Empty_" + Guid.NewGuid().ToString("N"));
            try
            {
                var handles = new NodeHandleTable();
                var result = YamaScriptBindingLoader.LoadProject(
                    dir, handles, NewRegistry(), _ => new object());
                Require(!result.IsClean && result.Errors.Count == 1,
                        "目录不存在应显式记错");
                Directory.CreateDirectory(Path.Combine(dir, "Content", "Scripts"));
                var result2 = YamaScriptBindingLoader.LoadProject(
                    dir, handles, NewRegistry(), _ => new object());
                Require(!result2.IsClean && result2.Errors[0].Contains("无 *.yscript",
                        StringComparison.Ordinal), "空目录应显式记错");
            }
            finally
            {
                try { Directory.Delete(dir, true); } catch { }
            }
        }

        public static void TestR23NineDigestsAndProjectEntryPoint()
        {
            var m = J("ide/codeoss/MINIMAL.lock.json");
            int n = 0;
            foreach (var _ in m.GetProperty("config_sha256").EnumerateObject()) n++;
            Require(n == 9, "摘要仍为 9 键");
            string ps = Rd("YamaEngine/Projects/ProjectSystem.cs");
            Require(ps.Contains("LoadScriptBindings", StringComparison.Ordinal)
                 && ps.Contains("ScriptBinding", StringComparison.Ordinal),
                    "项目系统应有显式加载入口");
            string loader = Rd("YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs");
            Require(loader.Contains("不谎报", StringComparison.Ordinal)
                 && loader.Contains("fail-closed", StringComparison.Ordinal),
                    "加载器应写明诚实边界");
            string round = Rd("docs/ROUND23_DELIVERY.md");
            Require(round.Contains("不谎报", StringComparison.Ordinal), "交付文档应有诚实边界");
        }

        private sealed class ReadyOnlyScript : IScriptLifecycle
        {
            public int Ready;
            public void OnReady() { Ready++; }
            public void OnProcess(double deltaSeconds) { }
            public void OnPhysics(double deltaSeconds) { }
            public void OnDestroy() { }
        }
    }
}
