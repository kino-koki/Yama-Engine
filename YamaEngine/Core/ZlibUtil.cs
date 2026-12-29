// ZlibUtil.cs — zlib (RFC 1950) 压缩的单一来源
//
// 背景：`Animation/SequencerSystem.MovieRenderer` 与
// `Core/SaveSystem.ReplayExporter` 各写了一份逐行相同的 PNG IDAT 压缩
// 壳：0x78 0x9C 头 + DeflateStream(Optimal) + Adler-32 大端四字节尾。
// 两份代码只有注释不同，属于典型的结构重复；任一侧修格式都容易漏另一侧。
//
// 输出格式与既有两份实现**逐字节一致**：CMF/FLG 不变、DeflateStream 的
// CompressionLevel.Optimal 与 leaveOpen:true 不变、尾部取
// Adler32.Compute(data) 的大端 4 字节不变。仅把算法与格式收口到一处。
using System;
using System.IO;
using System.IO.Compression;

namespace YamaEngine.Core;

/// <summary>zlib 压缩容器（PNG IDAT / 回放快照共用）。</summary>
public static class ZlibUtil
{
    /// <summary>
    /// 产出 RFC 1950 zlib 流：0x78 0x9C + raw deflate + Adler-32 大端尾。
    /// </summary>
    public static byte[] Compress(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        using var ms = new MemoryStream();
        ms.WriteByte(0x78); // CMF
        ms.WriteByte(0x9C); // FLG (默认压缩)
        using (var ds = new DeflateStream(ms, CompressionLevel.Optimal, leaveOpen: true))
            ds.Write(data, 0, data.Length);
        uint adler = Adler32.Compute(data);
        ms.WriteByte((byte)(adler >> 24));
        ms.WriteByte((byte)(adler >> 16));
        ms.WriteByte((byte)(adler >> 8));
        ms.WriteByte((byte)adler);
        return ms.ToArray();
    }
}
