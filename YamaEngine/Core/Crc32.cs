// Crc32.cs — 共享 CRC32(IEEE 802.3) 算法核心
//
// 背景：全仓曾有 8 份各自实现的 CRC32，混用两种算法：
//   · 逐位法：每字节 8 次移位/异或（O(8n)），出现在 SequencerSystem、
//     Core/SaveSystem、AssetBundleSystem 等 4 处；
//   · 查表法：每字节 1 次查表（O(n)），但 2 份用 [ThreadStatic] 每线程
//     重建 256 项表、3 份用 static readonly 各建一份、还有 1 份内联在
//     公开工具类里，且多项式常量/表生成逻辑重复 8 次。
//
// 本类把「多项式 → 表 → 逐字节状态转移」收敛到一处，用进程级
// static readonly 表（只构建一次）替代逐位内循环与每线程表。
// **输出逐位等价**：查表项 T[n] 正是把 n 经 8 次逐位迭代的结果，
// 因此 table[(crc ^ b) & 0xFF] ^ (crc >> 8) 与原来的 8 次循环恒等；
// 初值 0xFFFFFFFF、末值取反（~crc == crc ^ 0xFFFFFFFFu）口径不变。
//
// 同时提供 Stream 重载，让文件校验不再需要先 File.ReadAllBytes 整文件数组。
using System;
using System.IO;

namespace YamaEngine.Core;

/// <summary>CRC32 (IEEE 802.3，反转多项式 0xEDB88320) 的单一算法来源。</summary>
public static class Crc32
{
    /// <summary>IEEE 802.3 多项式的反转形式。</summary>
    public const uint Polynomial = 0xEDB88320u;

    // 进程级唯一一份表：替代 2 份 [ThreadStatic] 每线程表 + 3 份各自 static 表。
    private static readonly uint[] Table = BuildTable();

    /// <summary>表已就绪（与既有公开 API 的 IsTableReady 语义对应）。</summary>
    public static bool IsTableReady => Table.Length == 256;

    private static uint[] BuildTable()
    {
        var t = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
                c = (c & 1u) != 0u ? (Polynomial ^ (c >> 1)) : (c >> 1);
            t[n] = c;
        }
        return t;
    }

    /// <summary>从中间状态追加一段数据，返回新的**未取反**中间值。</summary>
    public static uint Update(uint intermediate, ReadOnlySpan<byte> data)
    {
        uint crc = intermediate;
        for (int i = 0; i < data.Length; i++)
            crc = (crc >> 8) ^ Table[(crc ^ data[i]) & 0xFF];
        return crc;
    }

    /// <summary>byte[] + offset/count 重载；保持原有循环下标与越界异常语义。</summary>
    public static uint Update(uint intermediate, byte[] data, int offset, int count)
    {
        uint crc = intermediate;
        int end = offset + count;
        for (int i = offset; i < end; i++)
            crc = (crc >> 8) ^ Table[(crc ^ data[i]) & 0xFF];
        return crc;
    }

    /// <summary>单字节状态转移（未取反中间值）。</summary>
    public static uint AppendByte(uint intermediate, byte b)
        => (intermediate >> 8) ^ Table[(intermediate ^ b) & 0xFF];

    /// <summary>把中间值转为最终 CRC32。</summary>
    public static uint Finalize(uint intermediate) => ~intermediate;

    /// <summary>计算一段数据的 CRC32。</summary>
    public static uint Compute(ReadOnlySpan<byte> data) => Finalize(Update(0xFFFFFFFFu, data));

    /// <summary>计算两段数据的 CRC32（PNG 的 type + data 语义，不拼接、不分配）。</summary>
    public static uint Compute(ReadOnlySpan<byte> first, ReadOnlySpan<byte> second)
        => Finalize(Update(Update(0xFFFFFFFFu, first), second));

    /// <summary>byte[] + offset/count 语义的 CRC32；count &lt; 0 表示到末尾。</summary>
    public static uint Compute(byte[] data, int offset = 0, int count = -1)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (count < 0) count = data.Length - offset;
        return Finalize(Update(0xFFFFFFFFu, data, offset, count));
    }

    /// <summary>流式 CRC32：固定 64KB 缓冲，不分配整文件数组。</summary>
    public static uint Compute(Stream stream)
    {
        uint crc = 0xFFFFFFFFu;
        var buffer = new byte[64 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            crc = Update(crc, buffer.AsSpan(0, read));
        return Finalize(crc);
    }
}
