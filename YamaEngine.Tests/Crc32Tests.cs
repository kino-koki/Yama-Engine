// Crc32Tests.cs — CRC32 算法收敛（逐位 → 表驱动）的纯 CPU 等价性回归
// 不创建 RHIDevice、不触碰 GPU、不触网；临时文件全部在 finally 清理。
// 重点：8 处调用点收敛到 YamaEngine.Core.Crc32 后，PNG 块校验、网络消息
// 完整性、存档校验与 bundle 清单的 CRC 值必须**逐位不变**。
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using YamaEngine.Core;
using YamaEngine.Network;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class Crc32Tests
{
    /// <summary>独立的**旧逐位法**参考实现：每字节 8 次移位/异或。</summary>
    private static uint LegacyBitwise(byte[] data)
    {
        uint crc = 0xFFFFFFFFu;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];
            for (int j = 0; j < 8; j++)
                crc = (crc & 1u) != 0u ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
        }
        return ~crc;
    }

    private static byte[] RandomBytes(int n, int seed)
    {
        var d = new byte[n];
        new Random(seed).NextBytes(d);
        return d;
    }

    private static string TempDir()
    {
        var d = Path.Combine(Path.GetTempPath(), "yama-crc32-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        return d;
    }

    private static MethodInfo Private(Type t, string name, bool isStatic)
        => t.GetMethod(name, (isStatic ? BindingFlags.Static : BindingFlags.Instance) | BindingFlags.NonPublic)
           ?? throw new InvalidOperationException($"缺方法 {t.FullName}.{name}");

    public static void TestCrc32StandardCheckVector()
    {
        // CRC32/ISO-HDLC 标准检验向量
        AssertEqual(0xCBF43926u, Crc32.Compute(Encoding.ASCII.GetBytes("123456789")),
                    "\"123456789\" 应为 0xCBF43926");
        AssertEqual(0u, Crc32.Compute(Array.Empty<byte>()), "空输入应为 0");
        AssertEqual(0xCBF43926u, LegacyBitwise(Encoding.ASCII.GetBytes("123456789")),
                    "旧逐位法也应给出标准向量（确认参考实现有效）");
    }

    public static void TestCrc32TableDrivenEqualsLegacyBitwise()
    {
        // 算法迭代的核心等价：表驱动 1 步/字节 ≡ 旧逐位 8 步/字节
        foreach (var (n, seed) in new[] { (0, 1), (1, 2), (7, 3), (255, 4), (4096, 5), (65537, 6) })
        {
            var d = RandomBytes(n, seed);
            AssertEqual(LegacyBitwise(d), Crc32.Compute(d, 0, d.Length),
                        $"表驱动与逐位法一致: n={n}");
        }
        // 全 0 / 全 0xFF 极端位型
        AssertEqual(LegacyBitwise(new byte[512]), Crc32.Compute(new byte[512]), "全 0 位型一致");
        AssertEqual(LegacyBitwise(Enumerable.Repeat((byte)0xFF, 513).ToArray()),
                    Crc32.Compute(Enumerable.Repeat((byte)0xFF, 513).ToArray()), "全 1 位型一致");
    }

    public static void TestCrc32TwoSegmentEqualsConcatenated()
    {
        // PNG 的 type + data 语义：两参数重载不得引入拼接差异
        byte[] type = Encoding.ASCII.GetBytes("IDAT");
        foreach (int n in new[] { 0, 1, 31, 4096 })
        {
            var data = RandomBytes(n, 100 + n);
            var concat = type.Concat(data).ToArray();
            AssertEqual(LegacyBitwise(concat), Crc32.Compute(type, data),
                        $"两参数与拼接等价: n={n}");
        }
    }

    public static void TestCrc32OffsetCountEqualsSegment()
    {
        var d = RandomBytes(1024, 77);
        foreach (var (off, cnt) in new[] { (0, 1024), (0, 0), (1, 1), (17, 300), (1000, 24) })
        {
            var seg = d.Skip(off).Take(cnt).ToArray();
            AssertEqual(LegacyBitwise(seg), Crc32.Compute(d, off, cnt),
                        $"offset/count 与分段等价: {off}/{cnt}");
        }
        AssertEqual(LegacyBitwise(d), Crc32.Compute(d, 0, -1), "count=-1 表示到末尾");
    }

    public static void TestCrc32IncrementalStateMachineEqualsFull()
    {
        var data = RandomBytes(2048, 89);
        uint mid = 0xFFFFFFFFu;
        foreach (byte b in data) mid = Crc32.AppendByte(mid, b);
        AssertEqual(LegacyBitwise(data), Crc32.Finalize(mid), "逐字节 AppendByte 与全量一致");

        uint half = Crc32.Update(0xFFFFFFFFu, data.AsSpan(0, 900));
        uint full = Crc32.Update(half, data.AsSpan(900));
        AssertEqual(LegacyBitwise(data), Crc32.Finalize(full), "分两段的 Update 与全量一致");
        AssertTrue(Crc32.IsTableReady, "共享表应就绪");
        AssertEqual(0xEDB88320u, Crc32.Polynomial, "多项式常量为 IEEE 802.3 反转形式");
    }

    public static void TestCrc32StreamEqualsByteArrayAndDoesNotBufferWholeFile()
    {
        var d = TempDir();
        try
        {
            const int size = 4 * 1024 * 1024;
            var data = RandomBytes(size, 123);
            var p = Path.Combine(d, "large.bin");
            File.WriteAllBytes(p, data);

            long before = GC.GetAllocatedBytesForCurrentThread();
            uint got;
            using (var s = File.OpenRead(p)) got = Crc32.Compute(s);
            long delta = GC.GetAllocatedBytesForCurrentThread() - before;

            AssertEqual(LegacyBitwise(data), got, "流式与旧逐位整文件结果一致");
            AssertTrue(delta < 1024 * 1024,
                       $"4MB 流式 CRC 线程分配 {delta} 字节，不得整文件缓冲");
        }
        finally { Directory.Delete(d, true); }
    }

    public static void TestCrc32PublicUtilityDelegatesKeepResults()
    {
        byte[] data = RandomBytes(777, 201);

        AssertEqual(LegacyBitwise(data), CRC32Utility.ComputeCRC32(data),
                    "CRC32Utility.ComputeCRC32(byte[]) 委托后结果不变");
        AssertEqual(LegacyBitwise(data.Skip(10).Take(500).ToArray()),
                    CRC32Utility.ComputeCRC32(data, 10, 500),
                    "CRC32Utility offset/count 与该子段逐位法结果一致");
        AssertEqual(LegacyBitwise(data), CRC32Utility.ComputeCRC32(data.AsSpan()),
                    "CRC32Utility Span 重载结果不变");
        AssertEqual(LegacyBitwise(data), NetworkCRC32.Compute(data),
                    "NetworkCRC32.Compute 结果不变");
        AssertEqual(LegacyBitwise(data), YamaEngine.Gameplay.SaveSerializer.ComputeCrc32(data),
                    "Gameplay.SaveSerializer.ComputeCrc32 结果不变");

        AssertTrue(CRC32Utility.IsTableReady, "CRC32Utility.IsTableReady 语义保留");
        // 增量与单字节 API 的语义（含 Finalize 取反）
        uint mid = 0xFFFFFFFFu;
        foreach (byte b in data) mid = CRC32Utility.AppendByte(mid, b);
        AssertEqual(LegacyBitwise(data), CRC32Utility.Finalize(mid), "CRC32Utility 增量链一致");
        AssertEqual(Crc32.AppendByte(0xFFFFFFFFu, data[0]), NetworkCRC32.Append(0xFFFFFFFFu, data[0]),
                    "NetworkCRC32.Append 与共享 AppendByte 一致");
        AssertEqual(LegacyBitwise(data),
                    CRC32Utility.ComputeCRC32Incremental(0u, data, 0, data.Length),
                    "ComputeCRC32Incremental(0, 全量) 与全量一致");
    }

    public static void TestCrc32PrivatePngEncodersUseSharedCore()
    {
        // 反射核对两个 PNG 编码器的私有两参数壳确实委托同一算法
        byte[] type = Encoding.ASCII.GetBytes("IDAT");
        byte[] data = RandomBytes(333, 301);
        uint expected = Crc32.Compute(type, data);

        var pngCodec = typeof(PngCodec);
        var m1 = Private(pngCodec, "Crc32", true);
        AssertEqual(expected, (uint)m1.Invoke(null, new object[] { type, data })!,
                    "PngCodec.Crc32 与共享两参数核心一致");

        var pngEncoder = typeof(YamaEngine.Animation.PngEncoder);
        var m2 = Private(pngEncoder, "Crc32", true);
        AssertEqual(expected, (uint)m2.Invoke(null, new object[] { type, data })!,
                    "PngEncoder.Crc32 与共享两参数核心一致");
    }

    public static void TestCrc32PrivateSerializersUseSharedCore()
    {
        byte[] data = RandomBytes(511, 401);
        uint expected = Crc32.Compute(data, 0, data.Length);

        // Core.ReplayExporter 的私有逐位壳 → 表驱动核心
        var core = typeof(YamaEngine.Core.ReplayExporter);
        var m = Private(core, "Crc32", true);
        AssertEqual(expected, (uint)m.Invoke(null, new object[] { data })!,
                    "Core.ReplayExporter.Crc32 与共享核心一致");

        // Animation.MovieRenderer 的私有逐位壳 → 表驱动核心
        var renderer = typeof(YamaEngine.Animation.MovieRenderer);
        var m2 = Private(renderer, "Crc32", true);
        AssertEqual(expected, (uint)m2.Invoke(null, new object[] { data })!,
                    "MovieRenderer.Crc32 与共享核心一致");
    }

    public static void TestCrc32AssetBundleStreamingFileCrcEqualsLegacy()
    {
        // AssetBundleSystem.ComputeCrc32 从「整文件数组 + 逐位」改为「流式 + 表驱动」
        var d = TempDir();
        try
        {
            var data = RandomBytes(12345, 501);
            var p = Path.Combine(d, "bundle.pak");
            File.WriteAllBytes(p, data);

            var t = typeof(YamaEngine.Build.AssetBundleBuilder);
            var m = Private(t, "ComputeCrc32", true);
            AssertEqual(LegacyBitwise(data), (uint)m.Invoke(null, new object[] { p })!,
                        "bundle 流式 CRC 与旧逐位整文件结果一致");
        }
        finally { Directory.Delete(d, true); }
    }
}
