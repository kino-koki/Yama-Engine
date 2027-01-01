using System.Collections.Generic;
using System.Globalization;
using YamaUI.Core;
using YamaUI.Modeling;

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

        /// <summary>只统计视口矩形内（或外）的变化像素，用于证明变化是某个控件自己的重绘。</summary>
        public static PixelRegion DiffRegion(byte[] a, byte[] b, int width, int height, UIRect region, bool inside)
        {
            int need = width * height * 4;
            if (a == null || b == null || width <= 0 || height <= 0 ||
                a.Length < need || b.Length < need)
                return new PixelRegion(false, width, height, 0, 0, 0, 0, 0);

            int changed = 0;
            int minX = width, minY = height, maxX = -1, maxY = -1;
            float x0 = region.X, y0 = region.Y, x1 = region.Right, y1 = region.Bottom;
            for (int y = 0; y < height; y++)
            {
                int row = y * width * 4;
                for (int x = 0; x < width; x++)
                {
                    bool within = x >= x0 && x < x1 && y >= y0 && y < y1;
                    if (within != inside) continue;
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

    /// <summary>相机可观察面：双精度状态逐字段精确比对，格式化一律 InvariantCulture，
    /// 避免三平台区域设置差异把界面文字/报告写成非确定性数据。</summary>
    public readonly struct CameraSnapshot
    {
        public readonly double Yaw, Pitch, Distance;
        public readonly double TargetX, TargetY, TargetZ;
        public readonly int TriangleCount;

        public CameraSnapshot(YM3DCamera c, int triangles)
        {
            Yaw = c.Yaw; Pitch = c.Pitch; Distance = c.Distance;
            TargetX = c.Target.X; TargetY = c.Target.Y; TargetZ = c.Target.Z;
            TriangleCount = triangles;
        }

        public bool Same(CameraSnapshot o)
        {
            return Yaw == o.Yaw && Pitch == o.Pitch && Distance == o.Distance &&
                   TargetX == o.TargetX && TargetY == o.TargetY && TargetZ == o.TargetZ &&
                   TriangleCount == o.TriangleCount;
        }

        public string Describe()
        {
            var ci = CultureInfo.InvariantCulture;
            return "yaw=" + Yaw.ToString("F3", ci) + " pitch=" + Pitch.ToString("F3", ci) +
                   " dist=" + Distance.ToString("F3", ci) +
                   " target=" + TargetX.ToString("F2", ci) + "," + TargetY.ToString("F2", ci) +
                   "," + TargetZ.ToString("F2", ci) + " tris=" + TriangleCount;
        }

        public Dictionary<string, object> ToReport()
        {
            var d = new Dictionary<string, object>();
            d["yaw"] = Yaw; d["pitch"] = Pitch; d["distance"] = Distance;
            d["target"] = new double[] { TargetX, TargetY, TargetZ };
            d["triangles"] = TriangleCount;
            return d;
        }
    }

    /// <summary>
    /// 模型文档可观察面：建模命令是否真的改了 YMMesh，不能只看"菜单点开了"。
    /// 逐帧记录文档修订、零件表、激活件几何与视口投影三角数，精确比对保确定性。
    /// </summary>
    public readonly struct ModelSnapshot
    {
        public readonly int Revision, Parts, ActiveIndex, TriangleCount, ViewportTriangles;
        public readonly double Volume;
        public readonly bool Watertight;
        public readonly string ActiveName, Message;

        public ModelSnapshot(YamaUI.Modeling.UIModelDocument doc, YamaUI.Controls.UI3DViewport vp)
        {
            var active = doc == null ? null : doc.Active;
            Revision = doc == null ? 0 : doc.Revision;
            Parts = doc == null ? 0 : doc.Parts.Count;
            ActiveIndex = doc == null ? 0 : doc.ActiveIndex;
            ActiveName = active == null ? "" : (active.Name ?? "");
            TriangleCount = active == null ? 0 : active.TriangleCount;
            Volume = active == null ? 0 : active.Volume();
            Watertight = doc != null && doc.LastReport != null && doc.LastReport.IsWatertight;
            Message = doc == null ? "" : (doc.LastMessage ?? "");
            ViewportTriangles = vp == null ? 0 : vp.LastTriangleCount;
        }

        public bool Same(ModelSnapshot o)
        {
            return Revision == o.Revision && Parts == o.Parts && ActiveIndex == o.ActiveIndex &&
                   TriangleCount == o.TriangleCount && ViewportTriangles == o.ViewportTriangles &&
                   Volume == o.Volume && Watertight == o.Watertight &&
                   ActiveName == o.ActiveName && Message == o.Message;
        }

        public bool ChangedFrom(ModelSnapshot o)
        {
            return Revision != o.Revision || Parts != o.Parts || TriangleCount != o.TriangleCount ||
                   ActiveName != o.ActiveName || Volume != o.Volume;
        }

        public string Describe()
        {
            var ci = CultureInfo.InvariantCulture;
            return "rev=" + Revision + " parts=" + Parts + " active=" + ActiveName +
                   " tris=" + TriangleCount + " vp=" + ViewportTriangles +
                   " vol=" + Volume.ToString("F3", ci) + " watertight=" + Watertight;
        }

        public Dictionary<string, object> ToReport()
        {
            var d = new Dictionary<string, object>();
            d["revision"] = Revision; d["parts"] = Parts; d["active_index"] = ActiveIndex;
            d["active_name"] = ActiveName; d["triangles"] = TriangleCount;
            d["viewport_triangles"] = ViewportTriangles; d["volume"] = Volume;
            d["watertight"] = Watertight; d["message"] = Message;
            return d;
        }
    }

    public static class ConsoleModelGate
    {
        public static ModelSnapshot Capture(YamaUI.Modeling.UIModelDocument doc, YamaUI.Controls.UI3DViewport vp)
        {
            return new ModelSnapshot(doc, vp);
        }

        public static bool SameSequence(IList<ModelSnapshot> a, IList<ModelSnapshot> b)
        {
            if (a == null || b == null || a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (!a[i].Same(b[i])) return false;
            return true;
        }

        public static string FirstMismatch(IList<ModelSnapshot> a, IList<ModelSnapshot> b)
        {
            if (a == null || b == null) return "null sequence";
            if (a.Count != b.Count) return "length " + a.Count + " vs " + b.Count;
            for (int i = 0; i < a.Count; i++)
                if (!a[i].Same(b[i])) return "frame " + i + " " + a[i].Describe() + " vs " + b[i].Describe();
            return "";
        }
    }

    public static class ConsoleCameraGate
    {
        public static CameraSnapshot Capture(YamaUI.Controls.UI3DViewport vp)
        {
            return vp == null ? new CameraSnapshot() : new CameraSnapshot(vp.Camera, vp.LastTriangleCount);
        }

        public static bool SameSequence(IList<CameraSnapshot> a, IList<CameraSnapshot> b)
        {
            if (a == null || b == null || a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++) if (!a[i].Same(b[i])) return false;
            return true;
        }

        public static string FirstMismatch(IList<CameraSnapshot> a, IList<CameraSnapshot> b)
        {
            if (a == null || b == null) return "null sequence";
            if (a.Count != b.Count) return "length " + a.Count + " vs " + b.Count;
            for (int i = 0; i < a.Count; i++)
                if (!a[i].Same(b[i])) return "frame " + i + " " + a[i].Describe() + " vs " + b[i].Describe();
            return "";
        }
    }
}
