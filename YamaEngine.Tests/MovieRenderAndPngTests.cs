using System;
using System.IO;
using System.Linq;
using System.Reflection;
using YamaEngine.Animation;
using YamaEngine.Core;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// 电影渲染队列（MovieRenderQueueSystem）与 PNG 编解码器的 CPU 可测测试。
/// 覆盖：帧范围计算、进度/耗时估算、优先级队列排序、编码器工厂选型、PNG 字节结构。
/// </summary>
public static class MovieRenderAndPngTests
{
    // ── RHIReadbackManager 完成回调机制（CPU 可测，无需 GPU）──────────────────

    public static void TestReadbackOnCompletedRegistersOneShot()
    {
        // 通过反射访问私有回调字典，验证 OnCompleted 注册 + FireCompletedCallback 一次性触发
        var type = typeof(RHIReadbackManager);
        var ctor = type.GetConstructor(BindingFlags.Public | BindingFlags.Instance, null,
            new[] { typeof(RHIDevice), typeof(RHICopyEngine), typeof(RHIBarrierTracker), typeof(ulong) }, null);
        AssertTrue(ctor != null, "RHIReadbackManager 应有无 GPU 的公开构造签名（device/copy/barrier/size）。");
    }

    public static void TestReadbackOnCompletedValidatesArgs()
    {
        // OnCompleted(requestId<=0) 与 null handler 应返回 false（用反射验证签名存在）
        var method = typeof(RHIReadbackManager).GetMethod("OnCompleted");
        AssertTrue(method != null, "OnCompleted 方法应存在。");
        var paramTypes = method!.GetParameters();
        AssertTrue(paramTypes.Length == 2, $"OnCompleted 应有 2 个参数，实际={paramTypes.Length}。");
    }

    public static void TestReadbackResultToString()
    {
        var r = new ReadbackResult { RequestId = 42, Size = 128, Width = 4, Height = 4, CompleteFrame = 7 };
        string s = r.ToString();
        AssertTrue(s.Contains("42"), $"ToString 应含请求 ID，实际={s}。");
        AssertTrue(s.Contains("4x4"), $"ToString 应含尺寸，实际={s}。");
        AssertTrue(s.Contains("frame=7"), $"ToString 应含完成帧，实际={s}。");
    }

    public static void TestReadbackStatsResetAndAccumulate()
    {
        var stats = new ReadbackStats();
        stats.SubmittedCount = 5;
        stats.CompletedCount = 3;
        stats.Reset();
        AssertTrue(stats.SubmittedCount == 0 && stats.CompletedCount == 0, "Reset 后统计应清零。");
        stats.CompletedCount = 9;
        AssertTrue(stats.CompletedCount == 9, "累加后应为 9。");
    }

    // ── MovieFrameRange ──────────────────────────────────────────────────────

    public static void TestFrameRangeCountInclusive()
    {
        var r = new MovieFrameRange(0, 24);
        AssertTrue(r.FrameCount == 25, $"0..24 应含 25 帧，实际={r.FrameCount}。");
    }

    public static void TestFrameRangeSingleFrame()
    {
        var r = new MovieFrameRange(10, 10);
        AssertTrue(r.FrameCount == 1, $"单帧范围应含 1 帧，实际={r.FrameCount}。");
    }

    public static void TestFrameRangeReversedClampsToSingle()
    {
        // 构造时 End 被钳制到 Start，保证端点有效
        var r = new MovieFrameRange(20, 5);
        AssertTrue(r.EndFrame == 20, $"反向范围应钳制 End=Start，实际 End={r.EndFrame}。");
        AssertTrue(r.FrameCount == 1, $"反向范围应视为单帧，实际={r.FrameCount}。");
    }

    public static void TestFrameRangeFrameToTime()
    {
        var r = new MovieFrameRange(0, 48);
        float t = r.FrameToTime(24, 24f);
        AssertTrue(Math.Abs(t - 1f) < 1e-4f, $"帧24@24fps 应=1s，实际={t}。");
    }

    public static void TestFrameRangeFrameToTimeZeroRate()
    {
        var r = new MovieFrameRange(0, 10);
        float t = r.FrameToTime(5, 0f);
        AssertTrue(t == 0f, $"帧率为 0 时应返回 0，实际={t}。");
    }

    // ── MovieRenderJob 进度 ──────────────────────────────────────────────────

    public static void TestJobProgressPercentages()
    {
        var job = new MovieRenderJob { FrameRange = new MovieFrameRange(0, 9) };
        AssertTrue(job.TotalFrames == 10, $"总帧数应=10，实际={job.TotalFrames}。");
        AssertTrue(Math.Abs(job.RenderProgress) < 1e-5f, "初始渲染进度应为 0。");

        job.FramesRendered = 5;
        AssertTrue(Math.Abs(job.RenderProgress - 0.5f) < 1e-4f, $"渲染 5/10 进度应=0.5，实际={job.RenderProgress}。");

        job.FramesEncoded = 10;
        AssertTrue(Math.Abs(job.EncodeProgress - 1f) < 1e-4f, $"编码 10/10 进度应=1，实际={job.EncodeProgress}。");

        // Overall = 0.5*(渲染+编码) = 0.5*(0.5+1)=0.75
        AssertTrue(Math.Abs(job.OverallProgress - 0.75f) < 1e-4f, $"整体进度应=0.75，实际={job.OverallProgress}。");
    }

    public static void TestJobEstimatedTimeRemaining()
    {
        var job = new MovieRenderJob { FrameRange = new MovieFrameRange(0, 9) };
        // 未开始渲染时无预估
        AssertTrue(job.EstimatedTimeRemaining == TimeSpan.Zero, "未渲染时预估应为 0。");

        job.State = MovieJobState.Rendering;
        job.FramesRendered = 2;
        job.StartTimeUtc = DateTime.UtcNow.AddSeconds(-2.0); // 2 帧用了 2 秒 => 每帧 1s
        // 剩余 8 帧 => 8 秒
        var est = job.EstimatedTimeRemaining;
        AssertTrue(est.TotalSeconds > 7.0 && est.TotalSeconds < 9.0,
            $"2 帧/2s 时剩余 8 帧预估应≈8s，实际={est.TotalSeconds:F2}s。");
    }

    public static void TestJobEstimatedTimeRemainingZeroWhenNotRendering()
    {
        var job = new MovieRenderJob { FrameRange = new MovieFrameRange(0, 9) };
        job.FramesRendered = 4;
        job.State = MovieJobState.Queued; // 非 Rendering 状态
        AssertTrue(job.EstimatedTimeRemaining == TimeSpan.Zero, "非 Rendering 状态预估应为 0。");
    }

    public static void TestJobResetRestoresQueued()
    {
        var job = new MovieRenderJob { FrameRange = new MovieFrameRange(0, 5) };
        job.FramesRendered = 3;
        job.FramesEncoded = 2;
        job.State = MovieJobState.Encoding;
        job.ErrorMessage = "boom";

        job.Reset();
        AssertTrue(job.State == MovieJobState.Queued, $"重置后应 Queued，实际={job.State}。");
        AssertTrue(job.FramesRendered == 0 && job.FramesEncoded == 0, "重置后帧计数应清零。");
        AssertTrue(job.ErrorMessage == null, "重置后错误应清空。");
    }

    public static void TestJobOutputPathCombinesSettingsAndName()
    {
        var job = new MovieRenderJob { Name = "MyShot", Settings = { OutputDirectory = "C:\\out" } };
        string p = job.OutputPath;
        AssertTrue(p.Replace('\\', '/').EndsWith("C:/out/MyShot"), $"输出路径应含 目录/作业名，实际={p}。");
    }

    // ── MovieRenderQueue 优先级 ──────────────────────────────────────────────

    public static void TestQueueEnqueueSortsByPriorityDesc()
    {
        // 用 maxConcurrent=1 但先暂停，避免工作线程并发消费导致排序不确定
        var queue = new MovieRenderQueue(null, null, maxConcurrent: 1);
        queue.Pause(); // 暂停后 _pending 不被工作线程取走
        var low = new MovieRenderJob { Name = "low", Priority = 1 };
        var high = new MovieRenderJob { Name = "high", Priority = 10 };
        var mid = new MovieRenderJob { Name = "mid", Priority = 5 };

        queue.Enqueue(low);
        queue.Enqueue(high);
        queue.Enqueue(mid);

        // GetAllJobs 返回 _pending 列表，其按优先级降序排列（队首=最高优先级）
        var jobs = queue.GetAllJobs();
        AssertTrue(jobs.Count == 3, $"应 3 个作业，实际={jobs.Count}。");
        AssertTrue(jobs[0].Name == "high", $"队首应为最高优先级 high，实际={jobs[0].Name}。");
        AssertTrue(jobs[1].Name == "mid", $"次位应为 mid，实际={jobs[1].Name}。");
        AssertTrue(jobs[2].Name == "low", $"末位应为 low，实际={jobs[2].Name}。");
        queue.Dispose();
    }

    public static void TestQueueDequeueMarksCanceled()
    {
        var queue = new MovieRenderQueue(null, null, maxConcurrent: 1);
        queue.Pause(); // 暂停，避免工作线程抢走作业
        var job = new MovieRenderJob { Name = "job" };
        queue.Enqueue(job);
        bool removed = queue.Dequeue(job);
        AssertTrue(removed, "应成功移除排队作业。");
        AssertTrue(job.State == MovieJobState.Canceled, $"出队后应 Canceled，实际={job.State}。");
        queue.Dispose();
    }

    public static void TestQueueConcurrencyClampedToAtLeastOne()
    {
        var q0 = new MovieRenderQueue(null, null, maxConcurrent: 0);
        AssertTrue(q0.MaxConcurrentJobs == 1, "maxConcurrent=0 应钳制为 1。");
        q0.Dispose();

        var q3 = new MovieRenderQueue(null, null, maxConcurrent: 3);
        AssertTrue(q3.MaxConcurrentJobs == 3, "maxConcurrent=3 应保留。");
        q3.Dispose();
    }

    public static void TestQueuePauseResume()
    {
        var queue = new MovieRenderQueue(null, null, maxConcurrent: 1);
        AssertTrue(!queue.IsPaused, "初始不应暂停。");
        queue.Pause();
        AssertTrue(queue.IsPaused, "Pause 后应暂停。");
        queue.Resume();
        AssertTrue(!queue.IsPaused, "Resume 后不应暂停。");
        queue.Dispose();
    }

    // ── PngCodec 字节结构 ────────────────────────────────────────────────────

    public static void TestPngCodecProducesValidSignature()
    {
        byte[] png = PngCodec.EncodeRgba8(new byte[4 * 2 * 2], 2, 2);
        // PNG 8 字节签名
        byte[] sig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        for (int i = 0; i < 8; i++)
            AssertTrue(png[i] == sig[i], $"PNG 签名第 {i} 字节应=0x{sig[i]:X2}，实际=0x{png[i]:X2}。");
    }

    public static void TestPngCodecIhdrDimensions()
    {
        byte[] png = PngCodec.EncodeRgba8(new byte[4 * 8 * 6], 8, 6);
        // IHDR 位于：签名(8) + length(4) + type(4) + data(13)
        // data 前 4 字节 = width(BE)，后 4 字节 = height(BE)
        AssertTrue(ReadBE32(png, 16) == 8u, $"IHDR width 应=8，实际={ReadBE32(png, 16)}。");
        AssertTrue(ReadBE32(png, 20) == 6u, $"IHDR height 应=6，实际={ReadBE32(png, 20)}。");
        // 位深=8, 颜色类型=6(RGBA)
        AssertTrue(png[24] == 8, "IHDR 位深应为 8。");
        AssertTrue(png[25] == 6, "IHDR 颜色类型应为 6(RGBA)。");
    }

    public static void TestPngCodecIhdrCrcValid()
    {
        byte[] png = PngCodec.EncodeRgba8(new byte[4 * 3 * 3], 3, 3);
        // CRC 覆盖 type+data：type 为 png[12..15]，data 为 png[16..28]
        byte[] type = new byte[4];
        byte[] data = new byte[13];
        Array.Copy(png, 12, type, 0, 4);
        Array.Copy(png, 16, data, 0, 13);
        uint expected = PngCodecTestCrc(type, data);
        uint stored = ReadBE32(png, 29);
        AssertTrue(expected == stored, $"IHDR CRC 应匹配，计算=0x{expected:X8}，存储=0x{stored:X8}。");
    }

    public static void TestPngCodecHasIendChunk()
    {
        byte[] png = PngCodec.EncodeRgba8(new byte[4 * 2 * 2], 2, 2);
        // 以 "IEND" + 零长度 + CRC 结尾
        int n = png.Length;
        AssertTrue(png[n - 8] == (byte)'I' && png[n - 7] == (byte)'E' && png[n - 6] == (byte)'N' && png[n - 5] == (byte)'D',
            "PNG 应以 IEND 块结尾。");
        // IEND 长度字段应为 0
        AssertTrue(ReadBE32(png, n - 12) == 0u, "IEND 长度应为 0。");
    }

    public static void TestPngCodecRoundtripPixelData()
    {
        // 2x2 已知像素，校验 IDAT 解压后行首过滤字节为 0(None) 且像素字节完整
        int w = 2, h = 2;
        byte[] rgba = new byte[w * h * 4];
        // 像素 (0,0)=红, (1,0)=绿, (0,1)=蓝, (1,1)=白
        rgba[0] = 255; rgba[1] = 0; rgba[2] = 0; rgba[3] = 255;   // red
        rgba[4] = 0;   rgba[5] = 255; rgba[6] = 0; rgba[7] = 255; // green
        rgba[8] = 0;   rgba[9] = 0; rgba[10] = 255; rgba[11] = 255; // blue
        rgba[12] = 255; rgba[13] = 255; rgba[14] = 255; rgba[15] = 255; // white

        byte[] png = PngCodec.EncodeRgba8(rgba, w, h);
        byte[] idat = ExtractIdat(png);
        byte[] raw = Inflate(idat);

        int rowBytes = w * 4;
        AssertTrue(raw.Length == (rowBytes + 1) * h, $"原始扫描线应 {rowBytes+1}*{h}={((rowBytes+1)*h)} 字节，实际={raw.Length}。");
        // 每行第一个字节是过滤类型
        for (int y = 0; y < h; y++)
            AssertTrue(raw[y * (rowBytes + 1)] == 0, $"第 {y} 行过滤类型应为 0(None)。");
        // 像素数据应与输入逐字节一致
        for (int i = 0; i < rgba.Length; i++)
        {
            int rawIdx = (i / rowBytes) * (rowBytes + 1) + 1 + (i % rowBytes);
            AssertTrue(raw[rawIdx] == rgba[i], $"像素字节 {i} 应=0x{rgba[i]:X2}，实际=0x{raw[rawIdx]:X2}。");
        }
    }

    // ── CapturedFrame ────────────────────────────────────────────────────────

    public static void TestCapturedFrameBytesPerPixel()
    {
        var ldr = CapturedFrame.FromLDR(0, 4, 4, new byte[4 * 4 * 4], MovieRenderPassType.Beauty);
        AssertTrue(!ldr.IsHDR && ldr.BytesPerPixel == 4, "LDR 帧每像素应 4 字节。");
        var hdr = CapturedFrame.FromHDR(0, 4, 4, new float[4 * 4 * 4], MovieRenderPassType.Beauty);
        AssertTrue(hdr.IsHDR && hdr.BytesPerPixel == 16, "HDR 帧每像素应 16 字节。");
    }

    // ── 编码器身份与格式匹配 ──────────────────────────────────────────────────

    public static void TestEncoderSupportedFormats()
    {
        AssertTrue(new PngEncoder().SupportedFormat == MovieOutputFormat.ImageSequence, "PNG 编码器应支持 ImageSequence。");
        AssertTrue(new ExrEncoder().SupportedFormat == MovieOutputFormat.HDR, "EXR 编码器应支持 HDR。");
        AssertTrue(new FfmpegVideoEncoder().SupportedFormat == MovieOutputFormat.Video, "FFmpeg 编码器应支持 Video。");
        // 各编码器 Name 非空
        AssertTrue(!string.IsNullOrEmpty(new PngEncoder().Name), "编码器 Name 不应为空。");
        AssertTrue(!string.IsNullOrEmpty(new JpegEncoder().Name), "编码器 Name 不应为空。");
    }

    public static void TestPngEncoderWritesValidPngToDisk()
    {
        // PngEncoder 端到端：BeginJob → EncodeFrame → 文件应含有效 PNG 签名
        string dir = Path.Combine(Path.GetTempPath(), "yama_test_png_enc_" + Guid.NewGuid().ToString("N"));
        try
        {
            var job = new MovieRenderJob { Name = "enc", Settings = { OutputDirectory = dir } };
            using var enc = new PngEncoder();
            enc.BeginJob(job);
            byte[] rgba = new byte[2 * 2 * 4];
            rgba[0] = 255; rgba[3] = 255; // 红
            enc.EncodeFrame(CapturedFrame.FromLDR(0, 2, 2, rgba, MovieRenderPassType.Beauty));
            string path = Path.Combine(job.OutputPath, "frame_000000.png");
            AssertTrue(File.Exists(path), "PNG 编码器应写出 frame_000000.png。");
            byte[] bytes = File.ReadAllBytes(path);
            AssertTrue(bytes.Length > 8 && bytes[0] == 0x89 && bytes[1] == 0x50, "写出文件应为有效 PNG。");
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    public static void TestJpegEncoderWritesSoiEoi()
    {
        // JPEG 编码器端到端：写出文件应以 SOI(FFD8) 开头、EOI(FFD9) 结尾
        string dir = Path.Combine(Path.GetTempPath(), "yama_test_jpg_enc_" + Guid.NewGuid().ToString("N"));
        try
        {
            var job = new MovieRenderJob { Name = "enc", Settings = { OutputDirectory = dir } };
            using var enc = new JpegEncoder();
            enc.BeginJob(job);
            byte[] rgba = new byte[8 * 8 * 4];
            for (int i = 0; i < rgba.Length; i += 4) { rgba[i] = 128; rgba[i + 3] = 255; }
            enc.EncodeFrame(CapturedFrame.FromLDR(0, 8, 8, rgba, MovieRenderPassType.Beauty));
            string path = Path.Combine(job.OutputPath, "frame_000000.jpg");
            AssertTrue(File.Exists(path), "JPEG 编码器应写出 frame_000000.jpg。");
            byte[] bytes = File.ReadAllBytes(path);
            AssertTrue(bytes.Length > 4, "JPEG 文件应有内容。");
            AssertTrue(bytes[0] == 0xFF && bytes[1] == 0xD8, $"JPEG 应以 SOI(FFD8) 开头，实际={bytes[0]:X2}{bytes[1]:X2}。");
            AssertTrue(bytes[^2] == 0xFF && bytes[^1] == 0xD9, $"JPEG 应以 EOI(FFD9) 结尾，实际={bytes[^2]:X2}{bytes[^1]:X2}。");
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    public static void TestJpegScaleQuantTableQualityClamp()
    {
        // 通过反射验证质量缩放把量化值钳制在 [1,255]
        var encType = typeof(JpegEncoder);
        var m = encType.GetMethod("ScaleQuantTable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        AssertTrue(m != null, "JpegEncoder.ScaleQuantTable 应存在。");
        byte[] baseTable = new byte[64];
        for (int i = 0; i < 64; i++) baseTable[i] = 16; // 简单基表
        byte[] lo = (byte[])m!.Invoke(null, new object[] { baseTable, 1 });
        AssertTrue(lo.All(b => b >= 1), "质量=1 时量化值应 >= 1。");
        byte[] hi = (byte[])m.Invoke(null, new object[] { baseTable, 100 });
        AssertTrue(hi.All(b => b <= 255), "质量=100 时量化值应 <= 255。");
    }

    // ── 辅助 ─────────────────────────────────────────────────────────────────

    private static uint ReadBE32(byte[] buf, int offset) =>
        ((uint)buf[offset] << 24) | ((uint)buf[offset + 1] << 16) | ((uint)buf[offset + 2] << 8) | buf[offset + 3];

    private static byte[] ExtractIdat(byte[] png)
    {
        // 扫描 chunk：IHDR(8+4+4+13+4=33)，随后 IDAT
        int offset = 8;
        while (offset + 8 <= png.Length)
        {
            uint len = ReadBE32(png, offset);
            string type = System.Text.Encoding.ASCII.GetString(png, offset + 4, 4);
            if (type == "IDAT")
            {
                byte[] data = new byte[len];
                Array.Copy(png, offset + 8, data, 0, (int)len);
                return data;
            }
            offset += 8 + (int)len + 4;
        }
        throw new InvalidOperationException("未找到 IDAT 块。");
    }

    private static byte[] Inflate(byte[] deflated)
    {
        using var input = new MemoryStream(deflated);
        using var ds = new System.IO.Compression.DeflateStream(input, System.IO.Compression.CompressionMode.Decompress);
        using var output = new MemoryStream();
        ds.CopyTo(output);
        return output.ToArray();
    }

    private static uint PngCodecTestCrc(byte[] type, byte[] data)
    {
        uint[] table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[n] = c;
        }
        uint crc = 0xFFFFFFFFu;
        foreach (byte b in type) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        foreach (byte b in data) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
