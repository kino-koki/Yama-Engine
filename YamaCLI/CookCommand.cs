using System.Security.Cryptography;
using System.Text;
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
/// 不宣称 Cooked/ 产物在干净机器上可被运行时加载（S11 终态仍需真机）。
/// </summary>
internal static class CookCommand
{
    private const string RuntimeReadyReason =
        "输入登记、依赖图与源文件哈希清单可复现；Cooked/ 产物能否被真实运行时加载仍需真机 S11 验收。";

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

        try { return Cook(projectPath, platform, options.GetValueOrDefault("--out")); }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"烘焙失败: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int Cook(string projectPath, string platform, string? outDir)
    {
        YamaProject project = ProjectSystem.LoadProject(projectPath);
        var config = CookPlatformConfig.ForPlatform(Cli.MapCookPlatform(platform));
        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", "cook-" + platform)
            : Path.GetFullPath(outDir);
        if (!Cli.PrepareOutput(destination, "cook-manifest.json")) return 1;

        var db = new AssetDatabase(projectPath);
        try
        {
            // 1. 确定性源文件登记（流式哈希，不整文件入内存）
            var entries = new List<(string Path, string Guid, string Type, long Bytes, string Sha)>();
            foreach (var (full, rel) in Cli.CollectFiles(projectPath, skipMeta: true))
            {
                Guid guid = DeterministicGuid(rel);
                AssetType type = GuessType(rel);
                db.RegisterAsset(rel, guid, type, Path.GetFileNameWithoutExtension(rel));
                var (bytes, sha) = Cli.HashFile(full);
                entries.Add((rel, guid.ToString("D"), type.ToString(), bytes, sha));
            }

            // 2. 真实依赖图（节点 / 边 / 缺失引用）
            AssetDependencyGraph graph = AssetDependencyGraph.Build(new AssetDependencyGraphOptions
            {
                Assets = db, ProjectRoot = projectPath, SceneName = "Main"
            });

            // 3. 调用引擎真实烘焙器；报告含时间戳，单独放 reports/ 不进入确定性清单
            CookReport report;
            try { report = new AssetCooker(db, config).CookAll(Path.Combine(destination, "Cooked"), graph); }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"引擎 CookAll 调用失败: {ex.Message}");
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
                    ["path"] = e.Path, ["bytes"] = e.Bytes, ["sha256"] = e.Sha,
                    ["assetType"] = e.Type, ["guid"] = e.Guid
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
                ["files"] = filesNode
            };
            Cli.MarkRuntimeNotReady(manifest, RuntimeReadyReason);
            Cli.WriteManifest(Path.Combine(destination, "cook-manifest.json"), manifest);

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
        finally { db.Dispose(); }
    }

    private static Guid DeterministicGuid(string rel) =>
        new(MD5.HashData(Encoding.UTF8.GetBytes("yama-cook:" + rel)));

    private static AssetType GuessType(string rel) => Path.GetExtension(rel).ToLowerInvariant() switch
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

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama cook <项目路径> --platform <平台> [--out <目录>]");
        Console.Error.WriteLine("平台: " + string.Join(", ", Cli.Platforms));
        Console.Error.WriteLine("说明: 确定性登记源文件、构建依赖图、调用引擎烘焙器并产出可复现清单。");
    }
}
