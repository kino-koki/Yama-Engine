// HashUtilTests.cs — 共享 SHA-256 热路径基建的纯 CPU 回归
// 不创建 RHIDevice、不触碰 GPU、不触网；临时文件全部在 finally 清理。
// 重点：收敛到 HashUtil 后，各调用点的**哈希结果与 hex 格式必须逐字节等价**，
// 否则缓存键、资产签名、清单哈希会静默失效。
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using YamaEngine.Core;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class HashUtilTests
{
    private static byte[] Legacy(string text)
    {
        using var sha = SHA256.Create();
        return sha.ComputeHash(Encoding.UTF8.GetBytes(text));
    }

    private static string LegacyHexLower(byte[] h)
        => BitConverter.ToString(h).Replace("-", "").ToLowerInvariant();

    private static string LegacyHexUpper(byte[] h)
        => BitConverter.ToString(h).Replace("-", "");

    private static string LegacyHexLower2(byte[] h)
        => Convert.ToHexString(h).ToLowerInvariant();

    public static void TestHashUtilSha256StringEqualsLegacy()
    {
        var texts = new[] { "", "a", "yama|windows|cfg", new string('x', 8192), "中文与 emoji 🚀" };
        foreach (var t in texts)
            AssertTrue(Legacy(t).SequenceEqual(HashUtil.Sha256(t)), $"Sha256(string) 与旧实现一致: len={t.Length}");
    }

    public static void TestHashUtilStreamEqualsLegacyStringHash()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-hashutil-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        try
        {
            var data = Encoding.UTF8.GetBytes("stream-content-🚀-0123456789");
            var p = Path.Combine(d, "a.bin");
            File.WriteAllBytes(p, data);
            using var stream = File.OpenRead(p);
            AssertTrue(Legacy("stream-content-🚀-0123456789").SequenceEqual(HashUtil.Sha256(stream)),
                       "Sha256(Stream) 与 HashData(byte[]) 一致");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestHashUtilHexLowerEqualsAllThreeLegacyForms()
    {
        for (int n = 0; n < 24; n++)
        {
            var h = Legacy("payload-" + n);
            var got = HashUtil.HexLower(h);
            AssertEqual(LegacyHexLower(h), got, "与 BitConverter+Replace+ToLower 三段式一致");
            AssertEqual(LegacyHexLower2(h), got, "与 Convert.ToHexString+ToLower 两段式一致");
            AssertEqual(Convert.ToHexString(h).ToLowerInvariant(), got, "与 ToHexStringLower 一致");
            AssertEqual(64, got.Length, "小写 hex 固定 64 字符");
        }
    }

    public static void TestHashUtilHexUpperEqualsLegacyBitConverterForm()
    {
        for (int n = 0; n < 16; n++)
        {
            var h = Legacy("upper-" + n);
            AssertEqual(LegacyHexUpper(h), HashUtil.HexUpper(h), "与 BitConverter+Replace 大写 hex 一致");
        }
    }

    public static void TestHashUtilSha256HexLowerStringEqualsLegacyPipeline()
    {
        foreach (var t in new[] { "a", "yama|windows|cfg", new string('z', 4096) })
            AssertEqual(LegacyHexLower(Legacy(t)), HashUtil.Sha256HexLower(t),
                        "Sha256HexLower(string) 与「建实例 → UTF8 → ComputeHash → 三段 hex」一致");
    }

    public static void TestHashUtilSha256HexUpperStringEqualsLegacyPipeline()
    {
        foreach (var t in new[] { "a", "graph-json-like" })
            AssertEqual(LegacyHexUpper(Legacy(t)), HashUtil.Sha256HexUpper(t),
                        "Sha256HexUpper(string) 与旧大写口径一致");
    }

    public static void TestHashUtilStreamHexLowerEqualsLegacyPipeline()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-hashutil-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        try
        {
            var data = Enumerable.Range(0, 6000).Select(i => (byte)(i * 41 % 251)).ToArray();
            var p = Path.Combine(d, "f.bin");
            File.WriteAllBytes(p, data);
            var expected = LegacyHexLower2(SHA256.HashData(data));
            using var s2 = File.OpenRead(p);
            AssertEqual(expected, HashUtil.Sha256HexLower(s2),
                        "Sha256HexLower(stream) 与 Convert.ToHexString(HashData(bytes)).ToLower 一致");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestHashUtilTruncatedKeyFormatsStayEquivalent()
    {
        // 缓存键/源码哈希常用的截断口径：小写 32/16、大写 16、前 16 字节 x2。
        var key = "shader-source-with-defines|VS|ps_5_0";
        var h = Legacy(key);
        AssertEqual(LegacyHexLower2(h).Substring(0, 32), HashUtil.Sha256HexLower(key).Substring(0, 32),
                    "小写 32 位缓存键不变");
        AssertEqual(LegacyHexLower2(h).Substring(0, 16), HashUtil.Sha256HexLower(key).Substring(0, 16),
                    "小写 16 位缓存键不变");
        AssertEqual(LegacyHexUpper(h).Substring(0, 16), HashUtil.Sha256HexUpper(key).Substring(0, 16),
                    "大写 16 位 TestHash 口径不变");
        var manual = new StringBuilder(32);
        for (int i = 0; i < 16; i++) manual.Append(h[i].ToString("x2"));
        AssertEqual(manual.ToString(), HashUtil.HexLower(h)[..32],
                    "前 16 字节 x2 与 HexLower[..32] 一致");
        AssertEqual(BitConverter.ToUInt32(h, 0), BitConverter.ToUInt32(HashUtil.Sha256(key), 0),
                    "ToUInt32(hash,0) 字节口径不变");
    }

    public static void TestHashUtilDoesNotAllocateHashAlgorithmInstance()
    {
        // 一次性哈希不应再承受算法实例 + 三段式 hex 的分配。
        // 旧三段式对 24 个 payload 至少产生 24×(95字符串 + Replace串 + ToLower串)。
        const int n = 64;
        long before = GC.GetAllocatedBytesForCurrentThread();
        string acc = "";
        for (int i = 0; i < n; i++) acc = HashUtil.Sha256HexLower("key-" + i);
        long delta = GC.GetAllocatedBytesForCurrentThread() - before;
        AssertTrue(acc.Length == 64, "结果仍为 64 字符小写 hex");
        AssertTrue(delta < 128 * 1024,
                   $"64 次 HashUtil 分配 {delta} 字节，应远低于旧「实例 + 三段 hex」量级");
    }

    public static void TestHashUtilLargeInputStreamDoesNotBufferWholeFile()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-hashutil-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        try
        {
            const int size = 4 * 1024 * 1024;
            var data = new byte[size];
            new Random(43).NextBytes(data);
            var p = Path.Combine(d, "large.bin");
            File.WriteAllBytes(p, data);

            long before = GC.GetAllocatedBytesForCurrentThread();
            string got;
            using (var s = File.OpenRead(p)) got = HashUtil.Sha256HexLower(s);
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual(LegacyHexLower2(SHA256.HashData(data)), got, "4MB 文件哈希仍与旧实现一致");
            AssertTrue(delta < 1024 * 1024,
                       $"4MB 流式哈希线程分配 {delta} 字节，不得整文件缓冲");
        }
        finally { Directory.Delete(d, true); }
    }
}
