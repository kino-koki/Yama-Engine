// ════════════════════════════════════════════════════════════════════════════
// yama引擎 - PNG 图像编码工具（纯托管，零外部依赖）
//
// 提供标准 PNG 编码（RGBA8）：签名 + IHDR + IDAT（Deflate）+ IEND + CRC32。
// 被 Animation/MovieRenderQueueSystem 和 RHI/RHIReadbackManager 共用。
// ════════════════════════════════════════════════════════════════════════════

using System;
using System.IO;
using System.IO.Compression;

namespace YamaEngine.Core
{
    /// <summary>
    /// PNG 编码器（RGBA8，纯托管实现）。线程安全。
    /// </summary>
    public static class PngCodec
    {
        /// <summary>编码 RGBA8 像素为标准 PNG 字节流。</summary>
        public static byte[] EncodeRgba8(byte[] rgba, int width, int height)
        {
            if (rgba == null) throw new ArgumentNullException(nameof(rgba));
            if (rgba.Length < width * height * 4)
                throw new ArgumentException("RGBA 数据不足", nameof(rgba));

            using var ms = new MemoryStream();
            // PNG 文件签名
            ms.WriteByte(0x89); ms.WriteByte(0x50); ms.WriteByte(0x4E); ms.WriteByte(0x47);
            ms.WriteByte(0x0D); ms.WriteByte(0x0A); ms.WriteByte(0x1A); ms.WriteByte(0x0A);

            // IHDR：宽、高、位深8、颜色类型6(RGBA)、压缩0、过滤0、交错0
            byte[] ihdr = new byte[13];
            WriteBE(ihdr, 0, (uint)width);
            WriteBE(ihdr, 4, (uint)height);
            ihdr[8]  = 8;   // 位深
            ihdr[9]  = 6;   // 颜色类型 RGBA
            ihdr[10] = 0;   // 压缩
            ihdr[11] = 0;   // 过滤
            ihdr[12] = 0;   // 交错
            WriteChunk(ms, "IHDR", ihdr);

            // IDAT：每行前加过滤字节(0=None)，再 Deflate 压缩
            int rowBytes = width * 4;
            byte[] raw = new byte[(rowBytes + 1) * height];
            for (int y = 0; y < height; y++)
            {
                raw[y * (rowBytes + 1)] = 0; // 过滤类型 None
                Buffer.BlockCopy(rgba, y * rowBytes, raw, y * (rowBytes + 1) + 1, rowBytes);
            }
            using var deflated = new MemoryStream();
            using (var ds = new DeflateStream(deflated, CompressionLevel.Optimal, true))
                ds.Write(raw, 0, raw.Length);
            WriteChunk(ms, "IDAT", deflated.ToArray());

            WriteChunk(ms, "IEND", Array.Empty<byte>());
            return ms.ToArray();
        }

        /// <summary>保存 RGBA8 数据为 PNG 文件。</summary>
        public static void SaveRgba8(string filePath, byte[] rgba, int width, int height)
        {
            byte[] png = EncodeRgba8(rgba, width, height);
            File.WriteAllBytes(filePath, png);
        }

        /// <summary>写 PNG chunk：length + type + data + CRC32(type+data)。</summary>
        private static void WriteChunk(Stream stream, string type, byte[] data)
        {
            byte[] len = new byte[4];
            WriteBE(len, 0, (uint)data.Length);
            stream.Write(len, 0, 4);
            byte[] typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
            stream.Write(typeBytes, 0, 4);
            if (data.Length > 0) stream.Write(data, 0, data.Length);
            uint crc = Crc32(typeBytes, data);
            byte[] crcBytes = new byte[4];
            WriteBE(crcBytes, 0, crc);
            stream.Write(crcBytes, 0, 4);
        }

        private static void WriteBE(byte[] buf, int offset, uint value)
        {
            buf[offset]     = (byte)(value >> 24);
            buf[offset + 1] = (byte)(value >> 16);
            buf[offset + 2] = (byte)(value >> 8);
            buf[offset + 3] = (byte)value;
        }

        [ThreadStatic]
        private static uint[]? _crcTable;

        /// <summary>PNG 标准 CRC32（多项式 0xEDB88320）。</summary>
        private static uint Crc32(byte[] typeBytes, byte[] data)
        {
            uint[] table = _crcTable ??= BuildCrcTable();
            uint crc = 0xFFFFFFFFu;
            foreach (byte b in typeBytes) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            foreach (byte b in data)     crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return crc ^ 0xFFFFFFFFu;
        }

        private static uint[] BuildCrcTable()
        {
            uint[] t = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                t[n] = c;
            }
            return t;
        }
    }
}
