// BuildHashStreamingTests.cs — 构建/着色器管线流式哈希优化的纯 CPU 回归
// 三处被优化的 ComputeFileHash/ComputeScriptHashes 均为 private，走反射调用；
// 不创建 RHIDevice、不触碰 GPU、不触网；临时文件全部在 finally 清理。
// 重点：输出格式与哈希结果必须与旧实现**逐字节等价**，不得改变缓存键语义。
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using YamaEngine.Build;
using YamaEngine.Shaders;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class BuildHashStreamingTests
{
    private static string NewTempDir()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-buildhash-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        return d;
    }

    private static string Write(string dir, string name, byte[] content)
    {
        var p = Path.Combine(dir, name);
        File.WriteAllBytes(p, content);
        return p;
    }

    private static MethodInfo PrivateStatic(Type t, string name)
        => t.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)
           ?? throw new InvalidOperationException($"缺私有静态方法 {t.Name}.{name}");

    private static MethodInfo PrivateInstance(Type t, string name)
        => t.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)
           ?? throw new InvalidOperationException($"缺私有实例方法 {t.Name}.{name}");

    private static string CallFileHash(Type t, string path)
        => (string)PrivateStatic(t, "ComputeFileHash").Invoke(null, new object[] { path })!;

    /// <summary>旧实现的独立参照：整文件字节数组交给 SHA256。</summary>
    private static string LegacyUpperHex(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));

    /// <summary>旧 ComputeScriptHashes 的独立参照：排序后逐文件 base64 行。</summary>
    private static string LegacyScriptHashes(string[] files)
    {
        var sb = new StringBuilder();
        foreach (var f in files.OrderBy(x => x))
            sb.AppendLine($"{f}:{Convert.ToBase64String(SHA256.HashData(File.ReadAllBytes(f)))}");
        return sb.ToString();
    }

    public static void TestBuildFileHashEqualsLegacyWholeFileHash()
    {
        var d = NewTempDir();
        try
        {
            var data = Enumerable.Range(0, 9000).Select(i => (byte)(i * 53 % 251)).ToArray();
            var p = Write(d, "asset.bin", data);
            AssertEqual(LegacyUpperHex(p), CallFileHash(typeof(BuildPipelineReal), p),
                        "BuildPipelineReal 流式哈希须与旧整文件哈希一致（大写 hex）");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestShaderFileHashEqualsLegacyWholeFileHash()
    {
        var d = NewTempDir();
        try
        {
            var data = Enumerable.Range(0, 7777).Select(i => (byte)(i * 31 % 239)).ToArray();
            var p = Write(d, "shader.hlsl", data);
            var expected = LegacyUpperHex(p).ToLowerInvariant();
            AssertEqual(expected, CallFileHash(typeof(ShaderVariantManager), p),
                        "ShaderVariantManager 流式哈希须与旧整文件哈希一致（小写 hex）");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestShaderFileHashMissingFileReturnsEmpty()
    {
        var d = NewTempDir();
        try
        {
            AssertEqual("", CallFileHash(typeof(ShaderVariantManager), Path.Combine(d, "missing.hlsl")),
                        "缺文件应沿用 catch 返回空串");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestScriptHashesEqualsLegacyAndIsSorted()
    {
        var d = NewTempDir();
        try
        {
            var a = Write(d, "z.cs", new byte[] { 1, 2, 3 });
            var b = Write(d, "a.cs", new byte[] { 4, 5, 6, 7 });
            var c = Write(d, "m.cs", new byte[] { 8, 9, 10 });
            var files = new[] { c, a, b }; // 故意乱序，验证 OrderBy 仍生效

            var expected = LegacyScriptHashes(files);
            var m = PrivateInstance(typeof(BuildPipelineReal), "ComputeScriptHashes");
            var actual = (string)m.Invoke(new BuildPipelineReal(), new object[] { files })!;

            AssertEqual(expected, actual, "ComputeScriptHashes 输出须与旧公式逐字节一致");
            int lines = actual.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            AssertEqual(3, lines, "应恰有 3 行清单");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestScriptHashesDoesNotAllocateWholeFiles()
    {
        var d = NewTempDir();
        try
        {
            // 3 × 2MB = 6MB：旧实现会为每个文件分配整文件 byte[]。
            // 流式实现的线程分配量应远小于总文件大小。
            const int size = 2 * 1024 * 1024;
            var data = new byte[size];
            new Random(29).NextBytes(data);
            var files = new[] { Write(d, "one.cs", data), Write(d, "two.cs", data), Write(d, "three.cs", data) };
            var m = PrivateInstance(typeof(BuildPipelineReal), "ComputeScriptHashes");
            var instance = new BuildPipelineReal();

            long before = GC.GetAllocatedBytesForCurrentThread();
            var actual = (string)m.Invoke(instance, new object[] { files })!;
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertTrue(actual.Length > 0, "应产出清单");
            AssertTrue(delta < 2 * 1024 * 1024,
                       $"ComputeScriptHashes 线程分配 {delta} 字节，应远小于 6MB 输入（不得整文件缓冲；阈值 2MB 仍可拦旧实现的 6MB）");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestBuildFileHashDoesNotAllocateWholeFile()
    {
        var d = NewTempDir();
        try
        {
            const int size = 4 * 1024 * 1024;
            var data = new byte[size];
            new Random(31).NextBytes(data);
            var p = Write(d, "large.bin", data);
            var m = PrivateStatic(typeof(BuildPipelineReal), "ComputeFileHash");

            long before = GC.GetAllocatedBytesForCurrentThread();
            var hash = (string)m.Invoke(null, new object[] { p })!;
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual(LegacyUpperHex(p), hash, "大文件哈希仍须与旧实现一致");
            AssertTrue(delta < 2 * 1024 * 1024,
                       $"ComputeFileHash 线程分配 {delta} 字节，应远小于 4MB 文件（不得整文件缓冲；阈值 2MB 仍可拦旧实现的 4MB）");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestShaderFileHashDoesNotAllocateWholeFile()
    {
        var d = NewTempDir();
        try
        {
            const int size = 4 * 1024 * 1024;
            var data = new byte[size];
            new Random(37).NextBytes(data);
            var p = Write(d, "large.hlsl", data);
            var m = PrivateStatic(typeof(ShaderVariantManager), "ComputeFileHash");

            long before = GC.GetAllocatedBytesForCurrentThread();
            var hash = (string)m.Invoke(null, new object[] { p })!;
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual(LegacyUpperHex(p).ToLowerInvariant(), hash, "大文件哈希仍须与旧实现一致");
            AssertTrue(delta < 2 * 1024 * 1024,
                       $"ShaderVariantManager.ComputeFileHash 线程分配 {delta} 字节，应远小于 4MB 文件");
        }
        finally { Directory.Delete(d, true); }
    }
}
