// Adler32Tests.cs — Adler-32 延迟取模算法迭代 + zlib 结构收敛的纯 CPU 回归
// 不创建 RHIDevice、不触碰 GPU、不触网；临时文件全部在 finally 清理。
// 重点：4 处调用点收敛到 YamaEngine.Core.Adler32 后，PNG IDAT 尾校验、
// 打包资源与构建缓存的校验和必须**逐位不变**。
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using YamaEngine.Core;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class Adler32Tests
{
    private const uint ModAdler = 65521;

    /// <summary>独立的**旧逐字节取模**参考实现：每字节 2 次取模。</summary>
    private static uint LegacyEveryByte(byte[] data)
    {
        uint a = 1, b = 0;
        for (int i = 0; i < data.Length; i++)
        {
            a = (a + data[i]) % ModAdler;
            b = (b + a) % ModAdler;
        }
        return (b << 16) | a;
    }

    private static byte[] RandomBytes(int n, int seed)
    {
        var d = new byte[n];
        new Random(seed).NextBytes(d);
        return d;
    }

    private static MethodInfo Private(Type t, string name)
        => t.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)
           ?? throw new InvalidOperationException($"缺方法 {t.FullName}.{name}");

    public static void TestAdler32StandardVectors()
    {
        AssertEqual(1u, Adler32.Compute(Array.Empty<byte>()), "空输入初值 a=1,b=0");
        AssertEqual(0x11E60398u, Adler32.Compute(Encoding.ASCII.GetBytes("Wikipedia")),
                    "RFC 1950 示例 \"Wikipedia\" → 0x11E60398");
        AssertEqual(0x11E60398u, LegacyEveryByte(Encoding.ASCII.GetBytes("Wikipedia")),
                    "旧逐字节实现也给出标准向量（确认参考实现有效）");
        AssertEqual(65521u, Adler32.ModAdler, "模数常量");
        AssertEqual(5552, Adler32.Nmax, "延迟取模分块常量（zlib NMAX）");
    }

    public static void TestAdler32DeferredModuloEqualsLegacyEveryByte()
    {
        // 算法迭代的核心等价：延迟取模 ≡ 每字节两次取模
        foreach (int n in new[] { 0, 1, 2, 7, 255, 4096,
                                 Adler32.Nmax - 1, Adler32.Nmax, Adler32.Nmax + 1,
                                 Adler32.Nmax * 2, Adler32.Nmax * 2 + 1, 65536, 200000 })
        {
            var d = RandomBytes(n, 700 + n % 97);
            AssertEqual(LegacyEveryByte(d), Adler32.Compute(d),
                        $"延迟取模与旧逐字节一致: n={n}");
        }
        // 极端位型：全 0 / 全 0xFF（验证块内 uint 不溢出）
        AssertEqual(LegacyEveryByte(new byte[Adler32.Nmax * 3 + 17]),
                    Adler32.Compute(new byte[Adler32.Nmax * 3 + 17]), "全 0 跨多块一致");
        var ff = Enumerable.Repeat((byte)0xFF, Adler32.Nmax * 3 + 17).ToArray();
        AssertEqual(LegacyEveryByte(ff), Adler32.Compute(ff), "全 0xFF 跨多块一致（uint 边界）");
    }

    public static void TestAdler32SpanAndByteArrayOverloadsAgree()
    {
        var d = RandomBytes(33333, 811);
        AssertEqual(LegacyEveryByte(d), Adler32.Compute(d.AsSpan()), "Span 重载");
        AssertEqual(LegacyEveryByte(d), Adler32.Compute((byte[])d.Clone()), "byte[] 重载");
        AssertEqual(Adler32.Compute(d), Adler32.Update(1u, d.AsSpan()), "Update(1, span) 与全量一致");
    }

    public static void TestAdler32IncrementalChunksEqualFull()
    {
        var data = RandomBytes(Adler32.Nmax * 7 + 123, 907);
        uint adler = 1u;
        int off = 0;
        // 刻意用与 Nmax 不对齐的分段，覆盖跨块的延迟取模状态
        foreach (int len in new[] { 1, 17, Adler32.Nmax, Adler32.Nmax + 5, 3, 9000, 100000 })
        {
            if (off + len > data.Length) break;
            adler = Adler32.Update(adler, data.AsSpan(off, len));
            off += len;
        }
        adler = Adler32.Update(adler, data.AsSpan(off));
        AssertEqual(LegacyEveryByte(data), adler, "不对齐分段增量 ≡ 全量");
    }

    public static void TestAdler32StreamEqualsByteArrayAndDoesNotBufferWholeFile()
    {
        var dir = Path.Combine(Path.GetTempPath(), "yama-adler-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            const int size = 4 * 1024 * 1024;
            var data = RandomBytes(size, 1009);
            var p = Path.Combine(dir, "large.bin");
            File.WriteAllBytes(p, data);

            long before = GC.GetAllocatedBytesForCurrentThread();
            uint got;
            using (var s = File.OpenRead(p)) got = Adler32.Compute(s);
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual(LegacyEveryByte(data), got, "4MB 流式与旧逐字节整文件结果一致");
            AssertTrue(delta < 1024 * 1024,
                       $"4MB 流式 Adler32 线程分配 {delta} 字节，不得整文件缓冲");
        }
        finally { Directory.Delete(dir, true); }
    }

    public static void TestZlibCompressFormatEqualsLegacyFormula()
    {
        foreach (int n in new[] { 0, 1, 31, 4096, 60000 })
        {
            var data = RandomBytes(n, 1100 + n % 53);
            var got = ZlibUtil.Compress(data);

            // 独立按旧公式构造一份（同样的头 / DeflateStream / Adler 大端尾）
            using var ms = new MemoryStream();
            ms.WriteByte(0x78);
            ms.WriteByte(0x9C);
            using (var ds = new DeflateStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                ds.Write(data, 0, data.Length);
            uint legacyAdler = LegacyEveryByte(data);
            ms.WriteByte((byte)(legacyAdler >> 24));
            ms.WriteByte((byte)(legacyAdler >> 16));
            ms.WriteByte((byte)(legacyAdler >> 8));
            ms.WriteByte((byte)legacyAdler);
            var expected = ms.ToArray();

            AssertTrue(got.SequenceEqual(expected), $"zlib 容器与旧公式逐字节一致: n={n}");
            AssertEqual((byte)0x78, got[0], "CMF 头");
            AssertEqual((byte)0x9C, got[1], "FLG 头");
            uint tail = ((uint)got[^4] << 24) | ((uint)got[^3] << 16) |
                        ((uint)got[^2] << 8) | got[^1];
            AssertEqual(legacyAdler, tail, "尾部为旧逐字节 Adler-32");

            // 解压体应还原原始数据
            using var inMs = new MemoryStream(got, 2, got.Length - 6);
            using var ds2 = new DeflateStream(inMs, CompressionMode.Decompress);
            using var outMs = new MemoryStream();
            ds2.CopyTo(outMs);
            AssertTrue(outMs.ToArray().SequenceEqual(data), $"deflate 体可还原: n={n}");
        }
    }

    public static void TestPrivateAdler32WrappersUseSharedCore()
    {
        var data = RandomBytes(Adler32.Nmax * 2 + 77, 1201);
        uint expected = Adler32.Compute(data);

        // 反射核对 4 个历史私有壳确实委托同一算法
        var wrappers = new (Type, string)[]
        {
            (typeof(YamaEngine.Animation.MovieRenderer), "Adler32"),
            (typeof(YamaEngine.Core.ReplayExporter), "Adler32"),
            (typeof(YamaEngine.Build.AssetPackagerReal), "ComputeAdler32"),
            (typeof(YamaEngine.Build.BuildPipelineReal), "ComputeAdler32"),
        };
        foreach (var (t, name) in wrappers)
        {
            var m = Private(t, name);
            AssertEqual(expected, (uint)m.Invoke(null, new object[] { data })!,
                        $"{t.Name}.{name} 与共享核心一致");
            AssertEqual(LegacyEveryByte(data), (uint)m.Invoke(null, new object[] { data })!,
                        $"{t.Name}.{name} 与旧逐字节一致");
        }
    }

    public static void TestPrivateZlibWrappersUseSharedCore()
    {
        var data = RandomBytes(8192, 1301);
        byte[] expected = ZlibUtil.Compress(data);
        foreach (var t in new[] { typeof(YamaEngine.Animation.MovieRenderer),
                                 typeof(YamaEngine.Core.ReplayExporter) })
        {
            var m = Private(t, "ZlibCompress");
            var got = (byte[])m.Invoke(null, new object[] { data })!;
            AssertTrue(got.SequenceEqual(expected), $"{t.Name}.ZlibCompress 与共享容器逐字节一致");
        }
    }

    public static void TestAdler32ConstantsGuardDeferredModuloBound()
    {
        // 延迟取模成立的前提：块内 uint 不溢出
        long maxBIncrement = (long)Adler32.Nmax * (Adler32.ModAdler - 1);
        AssertTrue(maxBIncrement < uint.MaxValue,
                   $"Nmax*(ModAdler-1)={maxBIncrement} 必须 < 2^32");
        AssertEqual(363767040L, maxBIncrement, "zlib NMAX 推导值");
    }
}
