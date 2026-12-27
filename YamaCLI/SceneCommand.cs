using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using YamaEngine.Projects;
using YamaEngine.Scenes;

namespace YamaCLI;

/// <summary>
/// 场景序列化 roundtrip 的无头验收入口（E2E_ACCEPTANCE.md 的 S3 字段级部分）。
///
/// 加载 startupScene → Materialize → Save → 再次 Load，逐对象逐字段比较
/// 16 个可序列化字段，把「保存后重开字段相等」变成可复现命令与机器判定结果。
///
/// 诚实口径：只验证序列化层字段等价，不覆盖编辑器 UI、GPU 视口、
/// 组件运行行为与场景热编辑语义；S3/S4 终态仍需 Windows 真机验收。
/// </summary>
internal static class SceneCommand
{
    private const string Notes =
        "字段级 roundtrip 断言，仅覆盖 SceneSerializer 可序列化字段；" +
        "不含编辑器 UI、GPU 视口、组件运行行为与场景热编辑语义，S3/S4 终态仍需真机。";

    public static int Run(string[] args)
    {
        if (args.Length < 2) { PrintUsage(); return 1; }

        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!Cli.TryParseOptions(args, 2, options, out string? error, "--out"))
        {
            Console.Error.WriteLine(error);
            PrintUsage();
            return 1;
        }
        string projectPath = Path.GetFullPath(args[1]);
        if (!Cli.RequireProjectDir(projectPath)) return 1;

        try { return Verify(projectPath, options.GetValueOrDefault("--out")); }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"场景验收失败: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int Verify(string projectPath, string? outDir)
    {
        YamaProject project = ProjectSystem.LoadProject(projectPath);
        string scenePath = Path.GetFullPath(Path.Combine(projectPath,
            project.StartupScene.Replace('/', Path.DirectorySeparatorChar)));
        if (!File.Exists(scenePath))
        {
            Console.Error.WriteLine($"启动场景不存在: {scenePath}");
            return 1;
        }

        // 源场景版本键：模板用 "Version"，SceneSerializer 自身产物用 "FormatVersion"
        string sourceVersionKey = "none";
        int? sourceVersion = null;
        using (var doc = JsonDocument.Parse(File.ReadAllText(scenePath)))
        {
            foreach (string key in new[] { "Version", "FormatVersion" })
                if (doc.RootElement.TryGetProperty(key, out var v) && v.TryGetInt32(out int iv))
                {
                    sourceVersionKey = key; sourceVersion = iv; break;
                }
        }

        if (!SceneSerializer.TryLoad(scenePath, out SceneDocument? loaded, out string? loadError) || loaded is null)
        {
            Console.Error.WriteLine($"场景加载失败: {loadError}");
            return 1;
        }

        string tempPath = Path.Combine(Path.GetTempPath(),
            "yama-scene-roundtrip-" + Guid.NewGuid().ToString("N") + ".yama");
        SceneDocument? reloaded;
        try
        {
            SceneSerializer.Save(tempPath, SceneSerializer.Materialize(loaded), loaded.Name);
            if (!SceneSerializer.TryLoad(tempPath, out reloaded, out string? reloadError) || reloaded is null)
            {
                Console.Error.WriteLine($"重开失败: {reloadError}");
                return 1;
            }
        }
        finally
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { /* 临时目录清理失败不影响判定 */ }
        }

        var a = loaded.Objects ?? new List<SceneObjectRecord>();
        var b = reloaded.Objects ?? new List<SceneObjectRecord>();
        var mismatches = new JsonArray();
        int checkedFields = 0;
        if (a.Count != b.Count)
            mismatches.Add(new JsonObject
            {
                ["object"] = -1, ["field"] = "Objects.Count", ["before"] = a.Count, ["after"] = b.Count
            });

        int common = Math.Min(a.Count, b.Count);
        for (int i = 0; i < common; i++)
        {
            Dictionary<string, string> before = Describe(a[i]);
            Dictionary<string, string> after = Describe(b[i]);
            checkedFields += before.Count;
            foreach (var kv in before)
                if (!after.TryGetValue(kv.Key, out string? value) || value != kv.Value)
                    mismatches.Add(new JsonObject
                    {
                        ["object"] = i, ["name"] = a[i].Name, ["field"] = kv.Key,
                        ["before"] = kv.Value, ["after"] = value ?? "(missing)"
                    });
        }

        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", "scene-roundtrip")
            : Path.GetFullPath(outDir);
        if (!Cli.EnsureReportOutput(destination, "scene-roundtrip.json")) return 1;
        var report = new JsonObject
        {
            ["formatVersion"] = 1,
            ["kind"] = "yama-scene-roundtrip",
            ["engine"] = "Yama Engine",
            ["project"] = project.Name,
            ["sourceScene"] = project.StartupScene,
            ["sourceVersionKey"] = sourceVersionKey,
            ["sourceVersion"] = sourceVersion.HasValue ? JsonValue.Create(sourceVersion.Value) : null,
            ["engineFormatVersion"] = SceneSerializer.CurrentFormatVersion,
            ["objectsChecked"] = common,
            ["checkedFields"] = checkedFields,
            ["mismatchCount"] = mismatches.Count,
            ["mismatches"] = mismatches,
            ["verdict"] = mismatches.Count == 0 ? "pass" : "fail",
            ["runtimeReady"] = false,
            ["notes"] = Notes
        };
        string reportPath = Path.Combine(destination, "scene-roundtrip.json");
        Cli.WriteManifest(reportPath, report);

        Console.WriteLine($"场景 roundtrip 验收: {project.StartupScene}");
        Console.WriteLine($"  源版本键    : {sourceVersionKey} = {sourceVersion?.ToString(CultureInfo.InvariantCulture) ?? "N/A"}");
        Console.WriteLine($"  对象 / 字段 : {common} 个对象 / {checkedFields} 个字段");
        Console.WriteLine($"  不一致      : {mismatches.Count}");
        Console.WriteLine($"  判定        : {(mismatches.Count == 0 ? "pass" : "fail")}");
        Console.WriteLine($"  报告        : {reportPath}");
        Console.WriteLine($"  口径        : {Notes}");
        return mismatches.Count == 0 ? 0 : 1;
    }

    /// <summary>SceneSerializer 的 16 个可序列化字段，统一转不变文化字符串以便精确比较。</summary>
    private static Dictionary<string, string> Describe(SceneObjectRecord r)
    {
        Vector3 p = r.Position.ToVector3(), s = r.Scale.ToVector3(), c = r.BaseColor.ToVector3();
        Quaternion q = r.Rotation.ToQuaternion();
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Id"] = r.Id.ToString("D"),
            ["Name"] = r.Name ?? string.Empty,
            ["IsVisible"] = r.IsVisible.ToString(),
            ["Layer"] = r.Layer.ToString(CultureInfo.InvariantCulture),
            ["Position"] = F(p.X, p.Y, p.Z),
            ["Rotation"] = F(q.X, q.Y, q.Z, q.W),
            ["Scale"] = F(s.X, s.Y, s.Z),
            ["MeshAssetPath"] = r.MeshAssetPath ?? string.Empty,
            ["MaterialAssetPath"] = r.MaterialAssetPath ?? string.Empty,
            ["BaseColor"] = F(c.X, c.Y, c.Z),
            ["Metallic"] = r.Metallic.ToString("G9", CultureInfo.InvariantCulture),
            ["Roughness"] = r.Roughness.ToString("G9", CultureInfo.InvariantCulture),
            ["CastShadow"] = r.CastShadow.ToString(),
            ["ReceiveShadow"] = r.ReceiveShadow.ToString(),
            ["PrefabSourceGuid"] = r.PrefabSourceGuid ?? string.Empty,
            ["Components.Count"] = (r.Components?.Count ?? 0).ToString(CultureInfo.InvariantCulture)
        };
    }

    private static string F(params float[] values) =>
        string.Join(",", values.Select(v => v.ToString("G9", CultureInfo.InvariantCulture)));

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama scene <项目路径> [--out <目录>]");
        Console.Error.WriteLine("说明: 场景 Save/Load 字段级 roundtrip 断言，产出 scene-roundtrip.json。");
    }
}
