using YamaModel.Core;

namespace YamaModel.Implicit
{
    /// <summary>
    /// Surface Nets（简化对偶轮廓）：SDF 采样 -> 符号变化体素放一个顶点 -> 相邻体素连成 quad。
    /// 比 Marching Cubes 表驱动更轻（无需 256 项查找表），呼应 Fidget 的 Manifold Dual Contouring
    /// 与 Manifold 的 SDF level set 思路，C# 重写，无第三方源码。
    /// </summary>
    public static class YMSurfaceNets
    {
        private static readonly int[,] CubeEdges = new int[12, 2]
        {
            {0,1},{1,2},{2,3},{3,0},{4,5},{5,6},{6,7},{7,4},{0,4},{1,5},{2,6},{3,7}
        };
        private static readonly int[,] CubeCorners = new int[8, 3]
        {
            {0,0,0},{1,0,0},{1,1,0},{0,1,0},{0,0,1},{1,0,1},{1,1,1},{0,1,1}
        };

        /// <summary>调用契约：场在采样盒边界上应为正（外部），否则等值面被采样域截断必然开放。</summary>
        public static YMMesh Generate(YMSdf.Field field, YMVector3 min, YMVector3 max, int resolution = 24)
        {
            if (resolution < 4) resolution = 4;
            int nx = resolution, ny = resolution, nz = resolution;
            var step = new YMVector3((max.X - min.X) / nx, (max.Y - min.Y) / ny, (max.Z - min.Z) / nz);
            var values = new double[nx + 1, ny + 1, nz + 1];
            for (int k = 0; k <= nz; k++)
                for (int j = 0; j <= ny; j++)
                    for (int i = 0; i <= nx; i++)
                    {
                        // HR-N：场委托可能返回 NaN/Infinity（表达式数值溢出、除零、用户自定义场）。
                        // 非有限采样会让符号判定与零交点插值 t = v[a]/(v[a]-v[b]) 产出 NaN 顶点，
                        // 污染 Weld 的哈希键与 GPU 顶点缓冲。统一净化为有限的大幅值：
                        // NaN/+Inf -> +Big（外部），-Inf -> -Big（内部）。
                        double fv = field(new YMVector3(min.X + i * step.X, min.Y + j * step.Y, min.Z + k * step.Z));
                        const double Big = 1e6;
                        if (double.IsNaN(fv) || double.IsPositiveInfinity(fv)) fv = Big;
                        else if (double.IsNegativeInfinity(fv)) fv = -Big;
                        values[i, j, k] = fv;
                    }

            var mesh = new YMMesh { Name = "sdf" };
            var cellVertex = new int[nx, ny, nz];
            for (int k = 0; k < nz; k++)
                for (int j = 0; j < ny; j++)
                    for (int i = 0; i < nx; i++) cellVertex[i, j, k] = -1;

            // 1) 每个符号变化体素放一个顶点（12 条边零交点平均）
            for (int k = 0; k < nz; k++)
                for (int j = 0; j < ny; j++)
                    for (int i = 0; i < nx; i++)
                    {
                        double[] v = new double[8];
                        bool hasNeg = false, hasPos = false;
                        for (int c = 0; c < 8; c++)
                        {
                            v[c] = values[i + CubeCorners[c, 0], j + CubeCorners[c, 1], k + CubeCorners[c, 2]];
                            if (v[c] < 0) hasNeg = true; else hasPos = true;
                        }
                        if (!hasNeg || !hasPos) continue;
                        var sum = YMVector3.Zero;
                        int count = 0;
                        for (int e = 0; e < 12; e++)
                        {
                            int a = CubeEdges[e, 0], b = CubeEdges[e, 1];
                            if ((v[a] < 0) == (v[b] < 0)) continue;
                            double t = v[a] / (v[a] - v[b]);
                            var pa = Corner(i, j, k, a);
                            var pb = Corner(i, j, k, b);
                            sum = sum + YMVector3.Lerp(pa, pb, t);
                            count++;
                        }
                        if (count == 0) continue;
                        cellVertex[i, j, k] = mesh.AddVertex(new YMVector3(
                            min.X + (sum.X / count) * step.X,
                            min.Y + (sum.Y / count) * step.Y,
                            min.Z + (sum.Z / count) * step.Z));
                    }

            // 2) 沿三个轴连接相邻体素顶点成 quad（按角点符号决定绕向）
            for (int k = 0; k < nz; k++)
                for (int j = 0; j < ny; j++)
                    for (int i = 0; i < nx; i++)
                    {
                        double v000 = values[i, j, k];
                        // X 方向边 (i,j,k)-(i+1,j,k)
                        if (i + 1 <= nx && (v000 < 0) != (values[i + 1, j, k] < 0))
                            Quad(mesh, cellVertex, nx, ny, nz, i, j, k, 0, v000 < 0);
                        // Y 方向边
                        if (j + 1 <= ny && (v000 < 0) != (values[i, j + 1, k] < 0))
                            Quad(mesh, cellVertex, nx, ny, nz, i, j, k, 1, v000 < 0);
                        // Z 方向边
                        if (k + 1 <= nz && (v000 < 0) != (values[i, j, k + 1] < 0))
                            Quad(mesh, cellVertex, nx, ny, nz, i, j, k, 2, v000 < 0);
                    }

            var result = mesh.Weld(1e-6).EnsureOutward();
            return YMOrientation.Orient(result).EnsureOutward();
        }

        private static YMVector3 Corner(int i, int j, int k, int c) =>
            new YMVector3(i + CubeCorners[c, 0], j + CubeCorners[c, 1], k + CubeCorners[c, 2]);

        private static int Cell(int[,,] arr, int i, int j, int k)
        {
            if (i < 0 || j < 0 || k < 0 || i >= arr.GetLength(0) || j >= arr.GetLength(1) || k >= arr.GetLength(2)) return -1;
            return arr[i, j, k];
        }

        private static void Quad(YMMesh mesh, int[,,] cells, int nx, int ny, int nz,
            int i, int j, int k, int axis, bool flip)
        {
            int a, b, c, d;
            if (axis == 0)
            {
                a = Cell(cells, i, j - 1, k - 1); b = Cell(cells, i, j, k - 1);
                c = Cell(cells, i, j, k); d = Cell(cells, i, j - 1, k);
            }
            else if (axis == 1)
            {
                a = Cell(cells, i - 1, j, k - 1); b = Cell(cells, i, j, k - 1);
                c = Cell(cells, i, j, k); d = Cell(cells, i - 1, j, k);
            }
            else
            {
                a = Cell(cells, i - 1, j - 1, k); b = Cell(cells, i, j - 1, k);
                c = Cell(cells, i, j, k); d = Cell(cells, i - 1, j, k);
            }
            if (a < 0 || b < 0 || c < 0 || d < 0) return;
            if (flip) { mesh.AddTriangle(a, b, c); mesh.AddTriangle(a, c, d); }
            else { mesh.AddTriangle(a, c, b); mesh.AddTriangle(a, d, c); }
        }
    }
}
