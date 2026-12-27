using System.Text.Json;
using System.Text.Json.Nodes;

namespace YamaCLI;

/// <summary>
/// 平台导出契约包生成器：把项目内容与 Templates/Export/&lt;platform&gt;/template.json 的
/// 平台契约合并为一个可核对、可复现的导出目录（E2E_ACCEPTANCE.md 的 S12 落点）。
///
/// <see cref="ExportProject"/> 是单平台核心，被 <c>yama export</c> 与
/// <c>yama matrix</c>（6 平台一次产出）共用，避免两份清单规则漂移。
///
/// 诚实口径：产出「资源 + 清单 + 平台契约」包，不是可运行发行包。
/// runtimeBinary / requiredNative 由模板声明，runtimeReady 固定 false。
/// </summary>
internal static class ExportCommand
{
    public static int Run(string[] args)
    {
        if (args.Length < 3) { PrintUsage(); return 1; }

        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!Cli.TryParseOptions(args, 2, options, out string? error, "--platform", "--out"))
        {
            Console.Error.WriteLine(error);
            PrintUsage();
            return 1;
        }
        if (!Cli.CheckPlatform(options.GetValueOrDefault("--platform"), out string platform))
        {
            PrintUsage();
            return 1;
        }

        string projectPath = Path.GetFullPath(args[1]);
        if (!Cli.RequireProjectDir(projectPath)) return 1;

        string? repoRoot = FindRepoRoot();
        if (repoRoot is null)
        {
            Console.Error.WriteLine("未找到包含 Templates/Export 的仓库根目录；请在仓库内运行或置于可定位目录。");
            return 1;
        }

        try { return ExportProject(projectPath, platform, options.GetValueOrDefault("--out"), repoRoot, true).Code; }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"导出失败: {ex.Message}");
            return 1;
        }
    }

    /// <summary>单平台导出核心；<paramref name="verbose"/> 为 false 时只打一行，供矩阵批量调用。</summary>
    internal static (int Code, string? Destination, JsonObject? Manifest) ExportProject(
        string projectPath, string platform, string? outDir, string repoRoot, bool verbose)
    {
        string templatePath = Path.Combine(repoRoot, "Templates", "Export", platform, "template.json");
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"平台导出契约不存在: {templatePath}");
            return (1, null, null);
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(templatePath));
        JsonElement root = doc.RootElement;
        if (root.GetProperty("formatVersion").GetInt32() != 1)
        {
            Console.Error.WriteLine($"不支持的导出契约版本: {root.GetProperty("formatVersion").GetInt32()}");
            return (1, null, null);
        }
        string templatePlatform = root.GetProperty("platform").GetString() ?? string.Empty;
        if (!string.Equals(templatePlatform, platform, StringComparison.Ordinal))
        {
            Console.Error.WriteLine($"契约平台不匹配: 期望 {platform}，契约声明 {templatePlatform}");
            return (1, null, null);
        }

        string Get(string key) => root.GetProperty(key).GetString() ?? string.Empty;
        string displayName = Get("displayName"), templateStatus = Get("status");
        string renderer = Get("renderer"), runtimeBinary = Get("runtimeBinary");
        string resourceRoot = Get("resourceRoot"), startupScene = Get("startupScene");
        string notes = Get("notes");
        var entryArgs = JsonNode.Parse(root.GetProperty("entryArgs").GetRawText());
        var requiredNative = JsonNode.Parse(root.GetProperty("requiredNative").GetRawText());

        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", platform)
            : Path.GetFullPath(outDir);
        if (!Cli.PrepareOutput(destination, "yama-export-manifest.json")) return (1, null, null);

        // 先收集再写，避免把输出目录自身（项目内 Builds/<platform>）复制进去
        var filesNode = new JsonArray();
        long totalBytes = 0;
        foreach (var (full, rel) in Cli.CollectFiles(projectPath))
        {
            string target = Path.Combine(destination, rel.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            var (bytes, hash) = Cli.CopyHash(full, target);
            totalBytes += bytes;
            filesNode.Add(new JsonObject { ["path"] = rel, ["bytes"] = bytes, ["sha256"] = hash });
        }

        var manifest = new JsonObject
        {
            ["formatVersion"] = 1,
            ["kind"] = "yama-export-contract-package",
            ["engine"] = "Yama Engine",
            ["generatedAtUtc"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            ["projectManifest"] = "yama.project.json",
            ["platform"] = platform,
            ["displayName"] = displayName,
            ["templateStatus"] = templateStatus,
            ["renderer"] = renderer,
            ["runtimeBinary"] = runtimeBinary,
            ["resourceRoot"] = resourceRoot,
            ["startupScene"] = startupScene,
            ["entryArgs"] = entryArgs?.DeepClone(),
            ["requiredNative"] = requiredNative?.DeepClone(),
            ["fileCount"] = filesNode.Count,
            ["totalBytes"] = totalBytes,
            ["files"] = filesNode
        };
        Cli.MarkRuntimeNotReady(manifest, notes);
        Cli.WriteManifest(Path.Combine(destination, "yama-export-manifest.json"), manifest);
        File.Copy(templatePath, Path.Combine(destination, "template.json"), true);

        if (verbose)
        {
            Console.WriteLine($"导出契约包已生成: {destination}");
            Console.WriteLine($"  平台      : {displayName} ({platform})");
            Console.WriteLine($"  模板状态  : {templateStatus}");
            Console.WriteLine($"  文件数    : {filesNode.Count}，总计 {totalBytes} 字节");
            Console.WriteLine($"  清单      : yama-export-manifest.json（逐文件 SHA256 可复现核对）");
            Console.WriteLine($"  运行时    : 未就绪（契约包，非可运行发行包）");
            Console.WriteLine($"  说明      : {notes}");
        }
        return (0, destination, manifest);
    }

    internal static string? FindRepoRoot()
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            DirectoryInfo? dir = new(start);
            for (int i = 0; i < 8 && dir is not null; i++, dir = dir.Parent)
                if (Directory.Exists(Path.Combine(dir.FullName, "Templates", "Export")))
                    return dir.FullName;
        }
        return null;
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama export <项目路径> --platform <平台> [--out <目录>]");
        Console.Error.WriteLine("平台: " + string.Join(", ", Cli.Platforms));
        Console.Error.WriteLine("说明: 生成资源 + 清单 + 平台契约包；可运行发行包仍需真机编译。");
    }
}
