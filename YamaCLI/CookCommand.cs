using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using YamaEngine.Assets;
using YamaEngine.Projects;

namespace YamaCLI;

/// <summary>
/// 确定性资产烘焙入口（E2E_ACCEPTANCE.md 的 S11 无头落点）。
///
/// 与引擎内 AssetDatabase.ImportAsset 的区别：后者用 Guid.NewGuid() 生成导入路径，
/// 两次运行产物不可复现。本命令改用「相对路径 → MD5 → Guid」的确定性登记，
/// 使依赖图与源文件哈希清单在相同输入下逐字节一致，可被静态脚本核对。
///
/// 诚实口径：CookAll 产出的报告与签名含时间戳，不纳入确定性清单；
/// 本命令验证的是「输入登记 + 依赖图 + 烘焙结果统计」可复现，
/// 不宣称 Cooked/ 产物在干净机器上可被运行时加载（S11 终态仍需真机）。
/// </summary>
internal static class CookCommand
{
    private static readonly string[] KnownPlatforms =
        { "windows", "linux", "macos", "web", "android", "ios" };

    private const string RuntimeReadyReason =
        "输入登记、依赖图与源文件哈希清单可复现；Cooked/ 产物能否被真实运行时加载仍需真机 S11 验收。";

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

        string manifestPath = Path.Combine(projectPath, "yama.project.json");
        if (!File.Exists(manifestPath))
        {
            Console.Error.WriteLine($"不是 Yama 项目（缺 yama.project.json）: {projectPath}");
            return 1;
        }

        try
        {
            return Cook(projectPath, platform, outDir, manifestPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"烘焙失败: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int Cook(string projectPath, string platform, string? outDir, string manifestPath)
    {
        YamaProject project = ProjectSystem.LoadProject(projectPath);
        CookTargetPlatform target = MapPlatform(platform);
        CookPlatformConfig config = CookPlatformConfig.ForPlatform(target);

        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", "cook-" + platform)
            : Path.GetFullPath(outDir);
        string cookRoot = Path.Combine(destination, "Cooked");

        if (Directory.Exists(destination))
        {
            if (!File.Exists(Path.Combine(destination, "cook-manifest.json")) &&
                !File.Exists(Path.Combine(destination, "yama-export-manifest.json")))
            {
                Console.Error.WriteLine($"输出目录已存在且非本工具生成，拒绝覆盖: {destination}");
                return 1;
            }
            Directory.Delete(destination, true);
        }
        Directory.CreateDirectory(destination);

        // 1. 确定性源文件登记
        var sourceFiles = CollectSourceFiles(projectPath);
        var db = new AssetDatabase(projectPath);
        var entries = new List<(string Path, string Guid, string Type, long Bytes, string Sha)>();
        foreach (string full in sourceFiles)
        {
            string rel = Path.GetRelativePath(projectPath, full).Replace('\\', '/');
            byte[] bytes = File.ReadAllBytes(full);
            Guid guid = DeterministicGuid(rel);
            AssetType type = GuessType(rel);
            db.RegisterAsset(rel, guid, type, Path.GetFileNameWithoutExtension(rel));
            entries.Add((rel, guid.ToString("D"), type.ToString(), bytes.Length,
                Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()));
        }

        // 2. 真实依赖图（节点 / 边 / 缺失引用）
        AssetDependencyGraph graph = AssetDependencyGraph.Build(new AssetDependencyGraphOptions
        {
            Assets = db,
            ProjectRoot = projectPath,
            SceneName = "Main"
        });

        // 3. 调用引擎真实烘焙器；报告含时间戳，单独放 reports/ 不进入确定性清单
        var cooker = new AssetCooker(db, config);
        CookReport report;
        try
        {
            report = cooker.CookAll(cookRoot, graph);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"引擎 CookAll 调用失败: {ex.Message}");
            db.Dispose();
            return 1;
        }
        string reportDir = Path.Combine(destination, "reports");
        Directory.CreateDirectory(reportDir);
        report.Write(Path.Combine(reportDir, "cook-report.json"));

        // 4. 确定性清单（不含时间戳字段）
        var filesNode = new JsonArray();
        long totalBytes = 0;
        foreach (var e in entries)
        {
            totalBytes += e.Bytes;
            filesNode.Add(new JsonObject
            {
                ["path"] = e.Path,
                ["bytes"] = e.Bytes,
                ["sha256"] = e.Sha,
                ["assetType"] = e.Type,
                ["guid"] = e.Guid
            });
        }

        var manifest = new JsonObject
        {
            ["formatVersion"] = 1,
            ["kind"] = "yama-cook-manifest",
            ["engine"] = "Yama Engine",
            ["project"] = project.Name,
            ["platform"] = platform,
            ["targetPlatform"] = config.Platform.ToString(),
            ["deterministicGuids"] = true,
            ["guidDerivation"] = "MD5(UTF8(\"yama-cook:\" + relativePath)) -> Guid",
            ["startupScene"] = project.StartupScene,
            ["fileCount"] = entries.Count,
            ["totalBytes"] = totalBytes,
            ["graphNodes"] = graph.Nodes.Count,
            ["graphEdges"] = graph.Edges.Count,
            ["missingReferences"] = graph.MissingReferences.Count,
            ["cookSuccessCount"] = report.SuccessCount,
            ["cookFailureCount"] = report.FailureCount,
            ["reportWarnings"] = report.Warnings.Count,
            ["runtimeReady"] = false,
            ["runtimeReadyReason"] = RuntimeReadyReason,
            ["files"] = filesNode
        };

        File.WriteAllText(Path.Combine(destination, "cook-manifest.json"),
            manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        db.Dispose();

        Console.WriteLine($"烘焙契约清单已生成: {destination}");
        Console.WriteLine($"  平台        : {platform} -> {config.Platform}");
        Console.WriteLine($"  源文件      : {entries.Count} 个，{totalBytes} 字节（逐文件 SHA256）");
        Console.WriteLine($"  依赖图      : {graph.Nodes.Count} 节点 / {graph.Edges.Count} 边 / {graph.MissingReferences.Count} 缺失引用");
        Console.WriteLine($"  引擎烘焙    : 成功 {report.SuccessCount} / 失败 {report.FailureCount}");
        Console.WriteLine($"  可复现      : 确定性 GUID 登记，相同输入产生相同 cook-manifest.json");
        Console.WriteLine($"  运行时      : 未就绪（{RuntimeReadyReason}）");

        if (report.FailureCount > 0)
        {
            Console.Error.WriteLine("引擎烘焙存在失败资产，命令以非零退出码返回：");
            foreach (var r in report.Results.Where(r => !r.Success))
                Console.Error.WriteLine($"  - {r.SourcePath}: {string.Join("; ", r.Warnings)}");
            return 1;
        }
        return 0;
    }

    private static List<string> CollectSourceFiles(string root)
    {
        var list = new List<string>();
        foreach (string full in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            string rel = Path.GetRelativePath(root, full).Replace('\\', '/');
            if (rel.StartsWith("Library/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith("Builds/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith(".git/", StringComparison.OrdinalIgnoreCase) ||
                rel.EndsWith(".shmeta", StringComparison.OrdinalIgnoreCase))
                continue;
            list.Add(full);
        }
        list.Sort((a, b) => string.CompareOrdinal(
            Path.GetRelativePath(root, a).Replace('\\', '/'),
            Path.GetRelativePath(root, b).Replace('\\', '/')));
        return list;
    }

    private static Guid DeterministicGuid(string rel) =>
        new(MD5.HashData(Encoding.UTF8.GetBytes("yama-cook:" + rel)));

    private static AssetType GuessType(string rel)
    {
        string ext = Path.GetExtension(rel).ToLowerInvariant();
        return ext switch
        {
            ".png" or ".jpg" or ".jpeg" or ".bmp" or ".tga" or ".dds" => AssetType.Texture2D,
            ".obj" or ".fbx" or ".dae" or ".ply" or ".stl" or ".gltf" or ".glb" => AssetType.Mesh,
            ".wav" or ".mp3" or ".ogg" or ".flac" => AssetType.Audio,
            ".hlsl" or ".shader" => AssetType.Shader,
            ".shmat" => AssetType.Material,
            ".yama" => AssetType.Scene,
            ".yscript" or ".cs" => AssetType.Script,
            ".json" => AssetType.Config,
            _ => AssetType.Unknown
        };
    }

    private static CookTargetPlatform MapPlatform(string p) => p switch
    {
        "windows" => CookTargetPlatform.Windows,
        "linux" => CookTargetPlatform.Linux,
        "macos" => CookTargetPlatform.macOS,
        "ios" => CookTargetPlatform.iOS,
        "android" => CookTargetPlatform.Android,
        _ => CookTargetPlatform.WebAssembly
    };

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama cook <项目路径> --platform <平台> [--out <目录>]");
        Console.Error.WriteLine("平台: " + string.Join(", ", KnownPlatforms));
        Console.Error.WriteLine("说明: 确定性登记源文件、构建依赖图、调用引擎烘焙器并产出可复现清单。");
    }
}
