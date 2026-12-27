using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace YamaCLI;

/// <summary>
/// 平台导出契约包生成器：把项目内容与 Templates/Export/&lt;platform&gt;/template.json 的
/// 平台契约合并为一个可核对、可复现的导出目录（E2E_ACCEPTANCE.md 的 S12 落点）。
///
/// 诚实口径：本命令产出的是「资源 + 清单 + 平台契约」包，不是可运行发行包。
/// runtimeBinary / requiredNative 仍由模板声明，是否具备可执行运行时需真机编译后确认，
/// manifest 中 runtimeReady 固定为 false，不谎报已能导出可运行游戏。
/// </summary>
internal static class ExportCommand
{
    private static readonly string[] KnownPlatforms =
        { "windows", "linux", "macos", "web", "android", "ios" };

    public static int Run(string[] args)
    {
        if (args.Length < 3)
        {
            PrintUsage();
            return 1;
        }

        string projectPath = Path.GetFullPath(args[1]);
        string? platform = null;
        string? outDir = null;

        for (int i = 2; i < args.Length; i++)
        {
            if (args[i] == "--platform" && i + 1 < args.Length)
                platform = args[++i];
            else if (args[i] == "--out" && i + 1 < args.Length)
                outDir = args[++i];
            else
            {
                Console.Error.WriteLine($"无法识别的参数: {args[i]}");
                PrintUsage();
                return 1;
            }
        }

        if (string.IsNullOrEmpty(platform))
        {
            Console.Error.WriteLine("缺少 --platform 参数。");
            PrintUsage();
            return 1;
        }

        platform = platform.ToLowerInvariant();
        if (!KnownPlatforms.Contains(platform))
        {
            Console.Error.WriteLine($"未知平台: {platform}");
            Console.Error.WriteLine("可用平台: " + string.Join(", ", KnownPlatforms));
            return 1;
        }

        if (!Directory.Exists(projectPath))
        {
            Console.Error.WriteLine($"项目目录不存在: {projectPath}");
            return 1;
        }

        string projectManifest = Path.Combine(projectPath, "yama.project.json");
        if (!File.Exists(projectManifest))
        {
            Console.Error.WriteLine($"不是 Yama 项目（缺 yama.project.json）: {projectPath}");
            return 1;
        }

        string? repoRoot = FindRepoRoot();
        if (repoRoot is null)
        {
            Console.Error.WriteLine("未找到包含 Templates/Export 的仓库根目录；请在仓库内运行或置于可定位目录。");
            return 1;
        }

        string templatePath = Path.Combine(repoRoot, "Templates", "Export", platform, "template.json");
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"平台导出契约不存在: {templatePath}");
            return 1;
        }

        try
        {
            return Export(projectPath, platform, outDir, templatePath, projectManifest);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"导出失败: {ex.Message}");
            return 1;
        }
    }

    private static int Export(string projectPath, string platform, string? outDir,
        string templatePath, string projectManifest)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(templatePath));
        JsonElement root = doc.RootElement;

        int formatVersion = root.GetProperty("formatVersion").GetInt32();
        if (formatVersion != 1)
        {
            Console.Error.WriteLine($"不支持的导出契约版本: {formatVersion}");
            return 1;
        }

        string templatePlatform = root.GetProperty("platform").GetString() ?? string.Empty;
        if (!string.Equals(templatePlatform, platform, StringComparison.Ordinal))
        {
            Console.Error.WriteLine($"契约平台不匹配: 期望 {platform}，契约声明 {templatePlatform}");
            return 1;
        }

        string displayName = root.GetProperty("displayName").GetString() ?? platform;
        string renderer = root.GetProperty("renderer").GetString() ?? string.Empty;
        string runtimeBinary = root.GetProperty("runtimeBinary").GetString() ?? string.Empty;
        string resourceRoot = root.GetProperty("resourceRoot").GetString() ?? "Content";
        string startupScene = root.GetProperty("startupScene").GetString() ?? string.Empty;
        string status = root.GetProperty("status").GetString() ?? string.Empty;
        string notes = root.GetProperty("notes").GetString() ?? string.Empty;
        JsonNode? entryArgs = JsonNode.Parse(root.GetProperty("entryArgs").GetRawText());
        JsonNode? requiredNative = JsonNode.Parse(root.GetProperty("requiredNative").GetRawText());

        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", platform)
            : Path.GetFullPath(outDir);

        if (Directory.Exists(destination))
        {
            if (!File.Exists(Path.Combine(destination, "yama-export-manifest.json")))
            {
                Console.Error.WriteLine($"输出目录已存在且非本工具生成，拒绝覆盖: {destination}");
                return 1;
            }
            Directory.Delete(destination, true);
        }
        Directory.CreateDirectory(destination);

        // 先收集再写，避免把输出目录自身（项目内 Builds/<platform>）复制进去
        var sourceFiles = new List<(string Full, string Relative)>();
        foreach (string full in Directory.EnumerateFiles(projectPath, "*", SearchOption.AllDirectories))
        {
            string rel = Path.GetRelativePath(projectPath, full).Replace('\\', '/');
            if (rel.StartsWith("Builds/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith("Library/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith(".git/", StringComparison.OrdinalIgnoreCase))
                continue;
            sourceFiles.Add((full, rel));
        }
        sourceFiles.Sort((a, b) => string.CompareOrdinal(a.Relative, b.Relative));

        var filesNode = new JsonArray();
        long totalBytes = 0;
        foreach (var (full, rel) in sourceFiles)
        {
            byte[] bytes = File.ReadAllBytes(full);
            string hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            string target = Path.Combine(destination, rel.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(full, target, true);
            totalBytes += bytes.Length;
            filesNode.Add(new JsonObject
            {
                ["path"] = rel,
                ["bytes"] = bytes.Length,
                ["sha256"] = hash
            });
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
            ["templateStatus"] = status,
            ["renderer"] = renderer,
            ["runtimeBinary"] = runtimeBinary,
            ["resourceRoot"] = resourceRoot,
            ["startupScene"] = startupScene,
            ["entryArgs"] = entryArgs?.DeepClone(),
            ["requiredNative"] = requiredNative?.DeepClone(),
            ["runtimeReady"] = false,
            ["runtimeReadyReason"] = notes,
            ["fileCount"] = sourceFiles.Count,
            ["totalBytes"] = totalBytes,
            ["files"] = filesNode
        };

        string manifestPath = Path.Combine(destination, "yama-export-manifest.json");
        File.WriteAllText(manifestPath,
            manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        File.Copy(templatePath, Path.Combine(destination, "template.json"), true);

        Console.WriteLine($"导出契约包已生成: {destination}");
        Console.WriteLine($"  平台      : {displayName} ({platform})");
        Console.WriteLine($"  模板状态  : {status}");
        Console.WriteLine($"  文件数    : {sourceFiles.Count}，总计 {totalBytes} 字节");
        Console.WriteLine($"  清单      : yama-export-manifest.json（逐文件 SHA256 可复现核对）");
        Console.WriteLine($"  运行时    : 未就绪（契约包，非可运行发行包）");
        Console.WriteLine($"  说明      : {notes}");
        return 0;
    }

    private static string? FindRepoRoot()
    {
        string[] starts =
        {
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory
        };
        foreach (string start in starts)
        {
            DirectoryInfo? dir = new(start);
            for (int i = 0; i < 8 && dir is not null; i++, dir = dir.Parent)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Templates", "Export")))
                    return dir.FullName;
            }
        }
        return null;
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama export <项目路径> --platform <平台> [--out <目录>]");
        Console.Error.WriteLine("平台: " + string.Join(", ", KnownPlatforms));
        Console.Error.WriteLine("说明: 生成资源 + 清单 + 平台契约包；可运行发行包仍需真机编译。");
    }
}
