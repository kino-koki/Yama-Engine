// Adler32.cs — 共享 Adler-32 算法核心（延迟取模优化）
//
// 背景：全仓曾有 4 份各自实现的 Adler-32（SequencerSystem、Core/SaveSystem
// 的 `Adler32`，AssetPackagingReal、BuildPipelineReal 的 `ComputeAdler32`），
// 口径一致但都是「每字节 2 次整数取模」：
//     a = (a + data[i]) % 65521;  b = (b + a) % 65521;
// 整数除法/取模是每字节两次的高常数开销，而调用点恰是 PNG 原始扫描线、
// zlib 压缩块、打包资源等大数组。
//
// 本类用 zlib 官方的**延迟取模**（deferred modulo）优化：模加法满足
//   ((x + y) mod M + z) mod M == (x + y + z) mod M
// 因此可以把取模推迟到一段累加结束，只要中途 uint 不溢出。取
// Nmax = 5552（zlib NMAX）：块内 a < 65521，b 最多增加
// 5552 × 65520 = 363,767,040 < 2^32 = 4,294,967,296，uint 安全。
// 于是每字节 2 次取模降为每 5552 字节 2 次取模，**结果逐位等价**。
//
// 同时把常量、分块边界、增量状态机与流式入口集中到一处，供
// ZlibUtil 与 4 个历史调用点共用，避免算法再次分散。
using System;
using System.IO;

namespace YamaEngine.Core;

/// <summary>Adler-32 (RFC 1950) 的单一算法来源；输出与逐字节取模实现逐位等价。</summary>
public static class Adler32
{
    /// <summary>Adler-32 模数：小于 2^16 的最大素数。</summary>
    public const uint ModAdler = 65521;

    /// <summary>延迟取模的安全分块长度（zlib NMAX），见文件头推导。</summary>
    public const int Nmax = 5552;

    /// <summary>从完整 Adler 值（高 16 位 = b，低 16 位 = a）继续累加一段数据。</summary>
    public static uint Update(uint adler, ReadOnlySpan<byte> data)
    {
        uint a = adler & 0xFFFFu;
        uint b = (adler >> 16) & 0xFFFFu;
        while (!data.IsEmpty)
        {
            int n = Math.Min(data.Length, Nmax);
            var block = data[..n];
            data = data[n..];
            // 块内无取模；uint 累加在 Nmax 内不溢出（见文件头）
            for (int i = 0; i < n; i++)
            {
                a += block[i];
                b += a;
            }
            a %= ModAdler;
            b %= ModAdler;
        }
        return (b << 16) | a;
    }

    /// <summary>byte[] 重载；保持「传 null 即报错」的旧语义。</summary>
    public static uint Compute(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Update(1u, data.AsSpan());
    }

    /// <summary>Span 重载：从初值 a=1, b=0 计算。</summary>
    public static uint Compute(ReadOnlySpan<byte> data) => Update(1u, data);

    /// <summary>流式 Adler-32：固定 64KB 缓冲，跨块状态由 Update 保持。</summary>
    public static uint Compute(Stream stream)
    {
        uint adler = 1u;
        var buffer = new byte[64 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            adler = Update(adler, buffer.AsSpan(0, read));
        return adler;
    }
}
