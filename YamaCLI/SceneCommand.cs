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
/// 加载项目 startupScene → SceneSerializer.Materialize → Save → 再次 Load，
/// 逐个对象逐字段比较 16 个可序列化字段，把「保存后重开字段相等」从真机
/// 手工步骤变成可复现命令与机器判定结果。
///
/// 诚实口径：只验证序列化层的字段等价，不覆盖编辑器 UI、GPU 视口、
/// 组件运行行为与场景热编辑语义；S3/S4 终态仍需 Windows 真机验收。
/// </summary>
internal static class SceneCommand
{
    private const string Notes =
        "字段级 roundtrip 断言，仅覆盖 SceneSerializer 可序列化字段；" +
        "不含编辑器 UI、GPU 视口、组件运行行为与场景热编辑语义，S3/S4 终态仍需真机。";

    public static int Run(string[] args)
    {
        if (args.Length < 2)
        {
            PrintUsage();
            return 1;
        }

        string projectPath = Path.GetFullPath(args[1]);
        string? outDir = null;
        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--out" && i + 1 < args.Length)
                outDir = args[++i];
            else
            {
                Console.Error.WriteLine($"无法识别的参数: {args[i]}");
                PrintUsage();
                return 1;
            }
        }

        string manifestPath = Path.Combine(projectPath, "yama.project.json");
        if (!File.Exists(manifestPath))
        {
            Console.Error.WriteLine($"不是 Yama 项目（缺 yama.project.json）: {projectPath}");
            return 1;
        }

        try
        {
            return Verify(projectPath, outDir);
        }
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
            if (doc.RootElement.TryGetProperty("Version", out var v) && v.TryGetInt32(out int iv))
            {
                sourceVersionKey = "Version"; sourceVersion = iv;
            }
            else if (doc.RootElement.TryGetProperty("FormatVersion", out var fv) && fv.TryGetInt32(out int ifv))
            {
                sourceVersionKey = "FormatVersion"; sourceVersion = ifv;
            }
        }

        if (!SceneSerializer.TryLoad(scenePath, out SceneDocument? loaded, out string? loadError) || loaded is null)
        {
            Console.Error.WriteLine($"场景加载失败: {loadError}");
            return 1;
        }

        var objects = SceneSerializer.Materialize(loaded);
        string tempPath = Path.Combine(Path.GetTempPath(),
            "yama-scene-roundtrip-" + Guid.NewGuid().ToString("N") + ".yama");

        SceneDocument? reloaded;
        string? reloadError;
        try
        {
            SceneSerializer.Save(tempPath, objects, loaded.Name);
            if (!SceneSerializer.TryLoad(tempPath, out reloaded, out reloadError) || reloaded is null)
            {
                Console.Error.WriteLine($"重开失败: {reloadError}");
                return 1;
            }
        }
        finally
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { /* 临时目录清理失败不影响判定 */ }
        }

        var mismatches = new JsonArray();
        var a = loaded.Objects ?? new List<SceneObjectRecord>();
        var b = reloaded.Objects ?? new List<SceneObjectRecord>();
        int checkedFields = 0;

        if (a.Count != b.Count)
        {
            mismatches.Add(new JsonObject
            {
                ["object"] = -1, ["field"] = "Objects.Count",
                ["before"] = a.Count, ["after"] = b.Count
            });
        }

        int common = Math.Min(a.Count, b.Count);
        for (int i = 0; i < common; i++)
        {
            Dictionary<string, string> before = Describe(a[i]);
            Dictionary<string, string> after = Describe(b[i]);
            checkedFields += before.Count;
            foreach (var kv in before)
            {
                if (!after.TryGetValue(kv.Key, out string? value) || value != kv.Value)
                {
                    mismatches.Add(new JsonObject
                    {
                        ["object"] = i,
                        ["name"] = a[i].Name,
                        ["field"] = kv.Key,
                        ["before"] = kv.Value,
                        ["after"] = value ?? "(missing)"
                    });
                }
            }
        }

        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", "scene-roundtrip")
            : Path.GetFullPath(outDir);
        Directory.CreateDirectory(destination);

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
        File.WriteAllText(reportPath,
            report.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

        Console.WriteLine($"场景 roundtrip 验收: {project.StartupScene}");
        Console.WriteLine($"  源版本键    : {sourceVersionKey} = {sourceVersion?.ToString(CultureInfo.InvariantCulture) ?? "N/A"}");
        Console.WriteLine($"  对象 / 字段 : {common} 个对象 / {checkedFields} 个字段");
        Console.WriteLine($"  不一致      : {mismatches.Count}");
        Console.WriteLine($"  判定        : {(mismatches.Count == 0 ? "pass" : "fail")}");
        Console.WriteLine($"  报告        : {reportPath}");
        Console.WriteLine($"  口径        : {Notes}");

        return mismatches.Count == 0 ? 0 : 1;
    }

    private static Dictionary<string, string> Describe(SceneObjectRecord r)
    {
        Vector3 p = r.Position.ToVector3();
        System.Numerics.Quaternion q = r.Rotation.ToQuaternion();
        Vector3 s = r.Scale.ToVector3();
        Vector3 c = r.BaseColor.ToVector3();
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
