using System.Collections.Generic;

namespace YamaEditor.TuanConsole
{
    /// <summary>RGBA8 两帧的像素级差分：变化像素数与变化包围盒。纯整数运算，跨平台一致。</summary>
    public readonly struct PixelRegion
    {
        public readonly bool Valid;
        public readonly int Width, Height;
        public readonly int ChangedPixels;
        public readonly int MinX, MinY, MaxX, MaxY;

        public PixelRegion(bool valid, int w, int h, int changed, int minX, int minY, int maxX, int maxY)
        {
            Valid = valid; Width = w; Height = h; ChangedPixels = changed;
            MinX = minX; MinY = minY; MaxX = maxX; MaxY = maxY;
        }

        public override string ToString()
        {
            return Valid
                ? ChangedPixels + " px in [" + MinX + "," + MinY + " .. " + MaxX + "," + MaxY + "] of " + Width + "x" + Height
                : "invalid (null or short RGBA buffer)";
        }
    }

    /// <summary>
    /// 交互录像的回归契约：同一份事件脚本重放两次，逐帧像素哈希序列必须完全相同；
    /// 首末帧还要给出像素级差分包围盒，证明变化是局部界面重绘而非整屏噪声。
    /// 与 YrPhysicsPipeline.Snapshot 的「位级确定性」口径一致，硬编码基线不跨机器。
    /// </summary>
    public static class ConsolePixelGate
    {
        public static PixelRegion Diff(byte[] a, byte[] b, int width, int height)
        {
            int need = width * height * 4;
            if (a == null || b == null || width <= 0 || height <= 0 ||
                a.Length < need || b.Length < need)
                return new PixelRegion(false, width, height, 0, 0, 0, 0, 0);

            int changed = 0;
            int minX = width, minY = height, maxX = -1, maxY = -1;
            for (int y = 0; y < height; y++)
            {
                int row = y * width * 4;
                for (int x = 0; x < width; x++)
                {
                    int i = row + x * 4;
                    if (a[i] == b[i] && a[i + 1] == b[i + 1] &&
                        a[i + 2] == b[i + 2] && a[i + 3] == b[i + 3]) continue;
                    changed++;
                    if (x < minX) minX = x;
                    if (y < minY) minY = y;
                    if (x > maxX) maxX = x;
                    if (y > maxY) maxY = y;
                }
            }
            if (changed == 0) return new PixelRegion(true, width, height, 0, 0, 0, 0, 0);
            return new PixelRegion(true, width, height, changed, minX, minY, maxX, maxY);
        }

        public static bool SameSequence(IList<uint> a, IList<uint> b)
        {
            if (a == null || b == null || a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (a[i] != b[i]) return false;
            return true;
        }

        public static string FirstMismatch(IList<uint> a, IList<uint> b)
        {
            if (a == null || b == null) return "null sequence";
            if (a.Count != b.Count) return "length " + a.Count + " vs " + b.Count;
            for (int i = 0; i < a.Count; i++)
                if (a[i] != b[i]) return "frame " + i + " 0x" + a[i].ToString("X8") + " vs 0x" + b[i].ToString("X8");
            return "";
        }

        public static Dictionary<string, object> ToReport(PixelRegion r)
        {
            var d = new Dictionary<string, object>();
            d["valid"] = r.Valid;
            d["changed_pixels"] = r.ChangedPixels;
            d["width"] = r.Width;
            d["height"] = r.Height;
            d["bbox"] = new int[] { r.MinX, r.MinY, r.MaxX, r.MaxY };
            return d;
        }
    }
}
