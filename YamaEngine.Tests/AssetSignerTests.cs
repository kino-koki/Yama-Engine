// AssetSignerTests.cs — 资产签名流式哈希优化的纯 CPU 回归
// 不创建 RHIDevice、不触碰 GPU、不触网；临时文件全部在 finally 清理。
// 重点：优化必须与旧实现的哈希结果**逐字节等价**，不得改变签名兼容性。
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using YamaEngine.Assets;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class AssetSignerTests
{
    private static string NewTempDir()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-signer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        return d;
    }

    private static string Write(string dir, string name, byte[] content)
    {
        var p = Path.Combine(dir, name);
        File.WriteAllBytes(p, content);
        return p;
    }

    private static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();

    /// <summary>旧实现的独立参照：SHA256(整文件字节数组)。</summary>
    private static string LegacyHash(string path) => Hex(SHA256.HashData(File.ReadAllBytes(path)));

    /// <summary>旧 SignCookDirectory 的独立参照：各文件大写 hex 拼接后整体再哈希。</summary>
    private static string LegacyRootHash(string dir)
    {
        var all = new StringBuilder();
        foreach (var f in Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories)
                 .Where(f => !f.EndsWith(AssetSigner.SignatureExtension) && !f.EndsWith(".json")))
        {
            using var sha = SHA256.Create();
            using var s = File.OpenRead(f);
            all.Append(BitConverter.ToString(sha.ComputeHash(s)).Replace("-", ""));
        }
        using var root = SHA256.Create();
        return Hex(root.ComputeHash(Encoding.UTF8.GetBytes(all.ToString())));
    }

    public static void TestAssetSignerSignHashEqualsLegacyWholeFileHash()
    {
        var d = NewTempDir();
        try
        {
            var data = Enumerable.Range(0, 8192).Select(i => (byte)(i * 37 % 251)).ToArray();
            var p = Write(d, "asset.bin", data);
            var sig = AssetSigner.Sign(p, "guid-1");
            AssertEqual(LegacyHash(p), sig.Sha256, "流式哈希必须与旧整文件哈希逐字节一致");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerSignRecordsFileSizeAndMetadata()
    {
        var d = NewTempDir();
        try
        {
            var data = new byte[12345];
            new Random(7).NextBytes(data);
            var p = Write(d, "payload.dat", data);
            var sig = AssetSigner.Sign(p, "guid-meta");
            AssertEqual(12345L, sig.FileSize, "FileSize 应取 fs.Length");
            AssertEqual("payload.dat", sig.FilePath, "FilePath 应为文件名");
            AssertEqual("guid-meta", sig.AssetGuid, "AssetGuid 应原样保留");
            AssertTrue(File.Exists(p + AssetSigner.SignatureExtension), "应写出 .sig 签名文件");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerVerifyAcceptsUntampered()
    {
        var d = NewTempDir();
        try
        {
            var p = Write(d, "a.bin", new byte[4096]);
            var sig = AssetSigner.Sign(p, "g");
            AssertTrue(AssetSigner.Verify(p, sig), "未篡改应通过");
            AssertTrue(AssetSigner.Verify(p, AssetSigner.LoadSignature(p + AssetSigner.SignatureExtension)),
                       "从磁盘加载签名后也应通过");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerVerifyRejectsSameSizeContentTamper()
    {
        var d = NewTempDir();
        try
        {
            var data = Enumerable.Repeat((byte)0x5A, 2048).ToArray();
            var p = Write(d, "a.bin", data);
            var sig = AssetSigner.Sign(p, "g");
            data[1024] = 0x00; // 同长度篡改，不能靠 FileSize 短路
            File.WriteAllBytes(p, data);
            AssertTrue(!AssetSigner.Verify(p, sig), "同长度内容篡改必须被哈希比对拦下");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerVerifyRejectsFileSizeMismatch()
    {
        var d = NewTempDir();
        try
        {
            var p = Write(d, "a.bin", new byte[512]);
            var sig = AssetSigner.Sign(p, "g");
            var wrong = new AssetSignature { Sha256 = sig.Sha256, FileSize = 511 };
            AssertTrue(!AssetSigner.Verify(p, wrong), "FileSize 不符应拒绝");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerVerifyRejectsMissingFile()
    {
        var d = NewTempDir();
        try
        {
            var sig = new AssetSignature { Sha256 = new string('0', 64), FileSize = 1 };
            AssertTrue(!AssetSigner.Verify(Path.Combine(d, "missing.bin"), sig), "缺文件应拒绝");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerCookDirectoryRootHashEqualsLegacyFormula()
    {
        var d = NewTempDir();
        try
        {
            Write(d, "alpha.bin", new byte[] { 1, 2, 3 });
            Write(d, "beta.bin", new byte[] { 4, 5, 6, 7 });
            var sub = Path.Combine(d, "sub");
            Directory.CreateDirectory(sub);
            Write(sub, "gamma.bin", new byte[] { 8, 9 });
            // 这两类应被排除，且不影响根哈希
            Write(d, "ignore.json", new byte[] { 42 });
            Write(d, "alpha.bin" + AssetSigner.SignatureExtension, new byte[] { 43 });

            var expected = LegacyRootHash(d);
            var actual = AssetSigner.SignCookDirectory(d, out int count);
            AssertEqual(expected, actual, "IncrementalHash 根哈希必须与旧 StringBuilder 公式一致");
            AssertEqual(3, count, "signedFileCount 应为 3（排除 .sig 与 .json）");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestAssetSignerSignLargeFileDoesNotAllocateWholeBuffer()
    {
        var d = NewTempDir();
        try
        {
            // 4 MB 负载：旧实现会峰值分配整文件 byte[]。流式实现的线程分配量
            // 应远小于文件大小，否则说明又退回了整文件缓冲。
            const int size = 4 * 1024 * 1024;
            var data = new byte[size];
            new Random(11).NextBytes(data);
            var p = Write(d, "large.bin", data);

            long before = GC.GetAllocatedBytesForCurrentThread();
            var sig = AssetSigner.Sign(p, "g-large");
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual((long)size, sig.FileSize, "大文件 FileSize 应完整");
            AssertEqual(LegacyHash(p), sig.Sha256, "大文件哈希仍须与旧实现一致");
            AssertTrue(delta < 1024 * 1024,
                       $"Sign 线程分配 {delta} 字节，应远小于 4MB 文件（不得整文件缓冲）");
            AssertTrue(AssetSigner.Verify(p, sig), "大文件验签应通过");
        }
        finally { Directory.Delete(d, true); }
    }
}
