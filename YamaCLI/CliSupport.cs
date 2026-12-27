using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using YamaEngine.Assets;

namespace YamaCLI;

/// <summary>
/// 三个 CLI 命令共享的基建：参数/平台校验、输出目录守卫、确定性文件收集、
/// 流式 SHA256（含单遍「边拷边算」）、清单写出与 runtimeReady 诚实标注。
/// 抽到这里是为了让 export / cook / scene 只保留各自的业务语义，
/// 同时避免把大文件（仓库内含 22 MB DLL、13 MB PNG）整体读进内存。
/// </summary>
internal static class Cli
{
    public static readonly string[] Platforms = { "windows", "linux", "macos", "web", "android", "ios" };

    private static readonly JsonSerializerOptions ManifestOptions = new() { WriteIndented = true };
    private static readonly string[] GeneratedMarkers =
        { "yama-export-manifest.json", "cook-manifest.json", "scene-roundtrip.json", "platform-matrix.json" };
    private const int BufferSize = 1 << 20;

    // ── 参数与平台 ──────────────────────────────────────────────────

    /// <summary>解析 <c>--key value</c>；未知参数返回错误文案。</summary>
    public static bool TryParseOptions(string[] args, int start, Dictionary<string, string> options,
        out string? error, params string[] allowed)
    {
        for (int i = start; i < args.Length; i++)
        {
            if (!allowed.Contains(args[i]) || i + 1 >= args.Length)
            {
                error = $"无法识别的参数: {args[i]}";
                return false;
            }
            options[args[i]] = args[++i];
        }
        error = null;
        return true;
    }

    public static bool CheckPlatform(string? value, out string platform)
    {
        platform = string.Empty;
        if (string.IsNullOrEmpty(value))
        {
            Console.Error.WriteLine("缺少 --platform 参数。");
            return false;
        }
        platform = value.ToLowerInvariant();
        if (!Platforms.Contains(platform))
        {
            Console.Error.WriteLine($"未知平台: {platform}");
            Console.Error.WriteLine("可用平台: " + string.Join(", ", Platforms));
            return false;
        }
        return true;
    }

    public static bool RequireProjectDir(string path)
    {
        if (File.Exists(Path.Combine(path, "yama.project.json"))) return true;
        Console.Error.WriteLine($"不是 Yama 项目（缺 yama.project.json）: {path}");
        return false;
    }

    public static CookTargetPlatform MapCookPlatform(string p) => p switch
    {
        "windows" => CookTargetPlatform.Windows,
        "linux" => CookTargetPlatform.Linux,
        "macos" => CookTargetPlatform.macOS,
        "ios" => CookTargetPlatform.iOS,
        "android" => CookTargetPlatform.Android,
        _ => CookTargetPlatform.WebAssembly
    };

    // ── 输出目录 ────────────────────────────────────────────────────

    /// <summary>仅在目录为空或由本工具生成时才复用，拒绝覆盖无关目录。</summary>
    public static bool PrepareOutput(string destination)
    {
        if (Directory.Exists(destination))
        {
            if (!GeneratedMarkers.Any(m => File.Exists(Path.Combine(destination, m))))
            {
                Console.Error.WriteLine($"输出目录已存在且非本工具生成，拒绝覆盖: {destination}");
                return false;
            }
            Directory.Delete(destination, true);
        }
        Directory.CreateDirectory(destination);
        return true;
    }

    // ── 确定性文件收集与哈希 ────────────────────────────────────────

    /// <summary>按相对路径 Ordinal 排序；统一排除 Library/、Builds/、.git/。</summary>
    public static List<(string Full, string Rel)> CollectFiles(string root, bool skipMeta = false)
    {
        var list = new List<(string Full, string Rel)>();
        foreach (string full in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            string rel = Path.GetRelativePath(root, full).Replace('\\', '/');
            if (rel.StartsWith("Library/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith("Builds/", StringComparison.OrdinalIgnoreCase) ||
                rel.StartsWith(".git/", StringComparison.OrdinalIgnoreCase) ||
                (skipMeta && rel.EndsWith(".shmeta", StringComparison.OrdinalIgnoreCase)))
                continue;
            list.Add((full, rel));
        }
        list.Sort((a, b) => string.CompareOrdinal(a.Rel, b.Rel));
        return list;
    }

    public static (long Bytes, string Sha) HashFile(string path)
    {
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            BufferSize, FileOptions.SequentialScan);
        return HashCore(input, null);
    }

    /// <summary>单遍 IO：拷贝同时计算 SHA256，不产生整文件字节数组。</summary>
    public static (long Bytes, string Sha) CopyHash(string source, string target)
    {
        using var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read,
            BufferSize, FileOptions.SequentialScan);
        using var output = new FileStream(target, FileMode.Create, FileAccess.Write, FileShare.None,
            BufferSize, FileOptions.SequentialScan);
        return HashCore(input, output);
    }

    private static (long Bytes, string Sha) HashCore(Stream input, Stream? output)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer = new byte[BufferSize];
        long total = 0;
        int read;
        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            hash.AppendData(buffer, 0, read);
            output?.Write(buffer, 0, read);
            total += read;
        }
        return (total, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }

    // ── 清单 ────────────────────────────────────────────────────────

    public static void WriteManifest(string path, JsonObject manifest) =>
        File.WriteAllText(path, manifest.ToJsonString(ManifestOptions));

    /// <summary>契约包一律显式标注非可运行发行包，附原因。</summary>
    public static void MarkRuntimeNotReady(JsonObject manifest, string reason)
    {
        manifest["runtimeReady"] = false;
        manifest["runtimeReadyReason"] = reason;
    }
}
