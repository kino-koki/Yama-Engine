// HashUtil.cs — 共享 SHA-256 热路径辅助（缓存键 / 清单 / 签名 / 热重载检测）
//
// 背景：全仓曾有 37 处 `SHA256.Create()`（一次性 ComputeHash 即释放）与 27 处
// 三段式 hex 格式化 `BitConverter.ToString(x).Replace("-","").ToLowerInvariant()`。
// 前者每次调用分配并初始化一个 HashAlgorithm 实例，后者产生 95 字符带连字符
// 中间串、Replace 新串、ToLower 新串共 3 次字符串分配；它们集中在缓存键、
// 文件清单、资产签名、着色器变体热重载等频繁路径上。
//
// 本类用 .NET 6+ 静态 `SHA256.HashData`（无算法实例、无 IDisposable）与
// .NET 9+ `Convert.ToHexStringLower`（一次分配出小写 hex）收敛这两类开销。
// **哈希结果与输出格式逐字节不变**：
//   Convert.ToHexString(bytes).ToLowerInvariant()
//     == BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant()
//     == Convert.ToHexStringLower(bytes)
// 大写口径同理对应 Convert.ToHexString(bytes)。
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YamaEngine.Core;

/// <summary>无实例的 SHA-256 与 hex 格式化辅助；不改变任何既有哈希口径或格式。</summary>
public static class HashUtil
{
    /// <summary>SHA256(UTF8(text))，等价于 using sha.ComputeHash(Encoding.UTF8.GetBytes(text))。</summary>
    public static byte[] Sha256(string text) => SHA256.HashData(Encoding.UTF8.GetBytes(text));

    /// <summary>SHA256(stream)，等价于 using sha.ComputeHash(stream)。</summary>
    public static byte[] Sha256(Stream stream) => SHA256.HashData(stream);

    /// <summary>SHA256(UTF8(text)) 的小写 hex（64 字符），一次 hex 分配。</summary>
    public static string Sha256HexLower(string text) => Convert.ToHexStringLower(Sha256(text));

    /// <summary>SHA256(stream) 的小写 hex（64 字符），一次 hex 分配。</summary>
    public static string Sha256HexLower(Stream stream) => Convert.ToHexStringLower(Sha256(stream));

    /// <summary>SHA256(UTF8(text)) 的大写 hex（64 字符）。</summary>
    public static string Sha256HexUpper(string text) => Convert.ToHexString(Sha256(text));

    /// <summary>字节数组的小写 hex，取代 BitConverter.ToString + Replace + ToLower 三段式。</summary>
    public static string HexLower(byte[] bytes) => Convert.ToHexStringLower(bytes);

    /// <summary>字节数组的大写 hex，取代 BitConverter.ToString + Replace 两段式。</summary>
    public static string HexUpper(byte[] bytes) => Convert.ToHexString(bytes);
}
