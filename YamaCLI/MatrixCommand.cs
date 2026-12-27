using System.Text.Json.Nodes;
using YamaEngine.Assets;
using YamaEngine.Projects;

namespace YamaCLI;

/// <summary>
/// 多平台矩阵入口：一条命令对 <see cref="Cli.Platforms"/> 的全部平台产出导出契约包，
/// 并把分散在「导出契约模板 / 烘焙平台配置 / 资源清单」三处的数据合并成一份
/// 可机器判定的 <c>platform-matrix.json</c>（E2E_ACCEPTANCE.md 的 S12 多平台落点）。
///
/// 平台配置列全部取自引擎真实 API <see cref="CookPlatformConfig.ForPlatform"/>，
/// 不是另写一份常量表，避免矩阵与烘焙行为漂移。
///
/// 诚实口径：这是契约与配置矩阵，不是 6 个平台的可运行发行包，也不代表
/// 真机编译/启动已验证；runtimeReady 一律 false，平台状态照抄模板 status。
/// </summary>
internal static class MatrixCommand
{
    private const string MatrixKind = "yama-platform-matrix";
    private const string RuntimeReadyReason =
        "契约/配置矩阵，仅核对各平台契约与 CookPlatformConfig 配置；" +
        "6 个平台的可运行发行包与真机启动仍需 Windows/GPU 真机验收（S12 终态）。";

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
        string? repoRoot = ExportCommand.FindRepoRoot();
        if (repoRoot is null)
        {
            Console.Error.WriteLine("未找到包含 Templates/Export 的仓库根目录；请在仓库内运行或置于可定位目录。");
            return 1;
        }

        try { return Build(projectPath, options.GetValueOrDefault("--out"), repoRoot); }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"多平台矩阵生成失败: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    private static int Build(string projectPath, string? outDir, string repoRoot)
    {
        YamaProject project = ProjectSystem.LoadProject(projectPath);
        string destination = outDir is null
            ? Path.Combine(projectPath, "Builds", "platform-matrix")
            : Path.GetFullPath(outDir);
        if (!Cli.PrepareOutput(destination, "platform-matrix.json")) return 1;

        var rows = new JsonArray();
        long totalBytes = 0;
        int totalFiles = 0;
        int failed = 0;

        foreach (string platform in Cli.Platforms)
        {
            var (code, _, manifest) = ExportCommand.ExportProject(
                projectPath, platform, Path.Combine(destination, "export-" + platform), repoRoot, false);
            if (code != 0 || manifest is null)
            {
                Console.Error.WriteLine($"  [FAIL] {platform}: 导出契约包生成失败");
                failed++;
                continue;
            }

            // 平台配置取自引擎真实烘焙配置，与 yama cook 使用同一份 API
            CookPlatformConfig config = CookPlatformConfig.ForPlatform(Cli.MapCookPlatform(platform));
            int fileCount = manifest["fileCount"]!.GetValue<int>();
            long bytes = manifest["totalBytes"]!.GetValue<long>();
            totalFiles += fileCount;
            totalBytes += bytes;

            rows.Add(new JsonObject
            {
                ["platform"] = platform,
                ["targetPlatform"] = config.Platform.ToString(),
                ["displayName"] = manifest["displayName"]!.GetValue<string>(),
                ["templateStatus"] = manifest["templateStatus"]!.GetValue<string>(),
                ["renderer"] = manifest["renderer"]!.GetValue<string>(),
                ["runtimeBinary"] = manifest["runtimeBinary"]!.GetValue<string>(),
                ["resourceRoot"] = manifest["resourceRoot"]!.GetValue<string>(),
                ["startupScene"] = manifest["startupScene"]!.GetValue<string>(),
                ["manifestPath"] = $"export-{platform}/yama-export-manifest.json",
                ["fileCount"] = fileCount,
                ["totalBytes"] = bytes,
                ["defaultTextureFormat"] = config.DefaultTextureFormat.ToString(),
                ["normalMapFormat"] = config.NormalMapFormat.ToString(),
                ["hdrFormat"] = config.HdrFormat.ToString(),
                ["defaultAudioCodec"] = config.DefaultAudioCodec.ToString(),
                ["defaultSampleRate"] = config.DefaultSampleRate,
                ["supportsMicroCluster"] = config.SupportsMicroCluster,
                ["supportsMeshShaders"] = config.SupportsMeshShaders,
                ["maxTextureResolution"] = config.MaxTextureResolution,
                ["runtimeReady"] = false
            });
            Console.WriteLine($"  [OK] {platform,-9} -> export-{platform}/  ({fileCount} 文件, {bytes} 字节, {config.Platform})");
        }

        var matrix = new JsonObject
        {
            ["formatVersion"] = 1,
            ["kind"] = MatrixKind,
            ["engine"] = "Yama Engine",
            ["project"] = project.Name,
            ["startupScene"] = project.StartupScene,
            ["platformCount"] = rows.Count,
            ["requestedPlatformCount"] = Cli.Platforms.Length,
            ["failedCount"] = failed,
            ["totalFiles"] = totalFiles,
            ["totalBytes"] = totalBytes,
            ["runtimeReady"] = false,
            ["runtimeReadyReason"] = RuntimeReadyReason,
            ["caveat"] = "本矩阵不含时间戳，相同项目与契约输入产生相同内容；" +
                         "子包 yama-export-manifest.json 含 generatedAtUtc，其逐字节内容不参与本矩阵比对。",
            ["platforms"] = rows
        };
        Cli.WriteManifest(Path.Combine(destination, "platform-matrix.json"), matrix);

        Console.WriteLine($"多平台矩阵已生成: {destination}");
        Console.WriteLine($"  平台      : {rows.Count}/{Cli.Platforms.Length} 成功，失败 {failed}");
        Console.WriteLine($"  合计      : {totalFiles} 文件登记，{totalBytes} 字节");
        Console.WriteLine($"  总账      : platform-matrix.json（{MatrixKind}）");
        Console.WriteLine($"  运行时    : 未就绪（{RuntimeReadyReason}）");
        return failed == 0 && rows.Count == Cli.Platforms.Length ? 0 : 1;
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine("用法: yama matrix <项目路径> [--out <目录>]");
        Console.Error.WriteLine("平台: " + string.Join(", ", Cli.Platforms) + "（全部，一次产出）");
        Console.Error.WriteLine("说明: 逐平台产出导出契约包 + 跨平台配置总账；可运行发行包仍需真机编译。");
    }
}
