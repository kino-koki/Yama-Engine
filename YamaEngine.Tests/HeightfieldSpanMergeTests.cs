// HeightfieldSpanMergeTests.cs — NavMeshGenerator.Heightfield.AddSpan 的 span 合并回归
// 覆盖: 同 area 重叠 / 相邻(+1 容差) / 连锁合并 / 不同 area 不黏连 / 有 gap 不合并 /
//       乱序插入仍保持 YMin 升序 / 反向区间归一 / 越界列不抛。
// 全部纯 CPU 确定性, 不依赖 RHI/GPU。
using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.AI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests
{
    public static class HeightfieldSpanMergeTests
    {
        private static Heightfield MakeField()
            => new Heightfield(4, 32, 4, Vector3.Zero, new Vector3(4f, 6.4f, 4f), 0.2f, 0.2f);

        private static List<(int Min, int Max, byte Area)> Chain(Heightfield hf, int x, int z)
        {
            var list = new List<(int, int, byte)>();
            var cur = hf.GetSpan(x, z);
            while (cur != null)
            {
                list.Add(((int)cur.YMin, (int)cur.YMax, cur.Area));
                cur = cur.Next;
            }
            return list;
        }

        /// <summary>同 area 重叠的 span 应合并为覆盖并集的单个 span。</summary>
        public static void TestOverlappingSpansMerge()
        {
            var hf = MakeField();
            hf.AddSpan(1, 1, 0, 5, 1);
            hf.AddSpan(1, 1, 3, 9, 1);

            var chain = Chain(hf, 1, 1);
            AssertEqual(1, chain.Count, "同 area 重叠应合并为 1 个 span。");
            AssertEqual(0, chain[0].Min, "合并后下界应取最小。");
            AssertEqual(9, chain[0].Max, "合并后上界应取最大。");
            AssertEqual((byte)1, chain[0].Area, "合并后 area 不变。");
        }

        /// <summary>同 area 首尾相接 (差 1 个体素) 的 span 应合并。</summary>
        public static void TestAdjacentSpansMerge()
        {
            var hf = MakeField();
            hf.AddSpan(2, 0, 0, 4, 1);
            hf.AddSpan(2, 0, 5, 9, 1);

            var chain = Chain(hf, 2, 0);
            AssertEqual(1, chain.Count, "相邻 (maxY+1) 的同 area span 应合并。");
            AssertEqual(0, chain[0].Min, "合并后下界不变。");
            AssertEqual(9, chain[0].Max, "合并后上界应扩展。");
        }

        /// <summary>不同 area 即使重叠也不得黏连，且保持按 YMin 升序。</summary>
        public static void TestDifferentAreaSpansStaySeparate()
        {
            var hf = MakeField();
            hf.AddSpan(0, 0, 0, 5, 1);
            hf.AddSpan(0, 0, 3, 9, 2);

            var chain = Chain(hf, 0, 0);
            AssertEqual(2, chain.Count, "不同 area 应保持 2 个独立 span。");
            AssertEqual((0, 5, (byte)1), chain[0], "第一个 span 应保持原区间与 area。");
            AssertEqual((3, 9, (byte)2), chain[1], "第二个 span 应保持原区间与 area。");
            AssertTrue(chain[0].Min <= chain[1].Min, "链表须按 YMin 升序。");
        }

        /// <summary>同 area 但有真实间隙的 span 不得合并。</summary>
        public static void TestSeparatedSpansNotMerged()
        {
            var hf = MakeField();
            hf.AddSpan(3, 3, 0, 2, 1);
            hf.AddSpan(3, 3, 6, 9, 1);

            var chain = Chain(hf, 3, 3);
            AssertEqual(2, chain.Count, "存在间隙时不应合并。");
            AssertEqual((0, 2, (byte)1), chain[0], "低区间保持不变。");
            AssertEqual((6, 9, (byte)1), chain[1], "高区间保持不变。");
        }

        /// <summary>乱序插入触发连锁合并：多个同 area span 最终收敛为 1 个，且插入不同 area 仍有序。</summary>
        public static void TestChainMergeAndOrdering()
        {
            var hf = MakeField();
            hf.AddSpan(1, 2, 8, 10, 1);
            hf.AddSpan(1, 2, 0, 2, 1);
            hf.AddSpan(1, 2, 3, 5, 1);
            hf.AddSpan(1, 2, 6, 7, 1);

            var chain = Chain(hf, 1, 2);
            AssertEqual(1, chain.Count, "四段连续同 area span 应连锁合并为 1 个。");
            AssertEqual(0, chain[0].Min, "连锁合并下界应取最小。");
            AssertEqual(10, chain[0].Max, "连锁合并上界应取最大。");

            hf.AddSpan(1, 2, 20, 22, 3);
            chain = Chain(hf, 1, 2);
            AssertEqual(2, chain.Count, "插入不同 area 的不相连 span 后应为 2 个。");
            AssertEqual((0, 10, (byte)1), chain[0], "合并结果不被后续插入破坏。");
            AssertEqual((20, 22, (byte)3), chain[1], "新 span 保持自身区间与 area。");
        }

        /// <summary>反向区间归一、越界列静默忽略，不抛异常也不产生倒置 span。</summary>
        public static void TestReversedRangeAndOutOfBounds()
        {
            var hf = MakeField();
            hf.AddSpan(0, 1, 9, 4, 1);
            var chain = Chain(hf, 0, 1);
            AssertEqual(1, chain.Count, "反向区间应归一为 1 个有效 span。");
            AssertEqual(4, chain[0].Min, "归一后下界为较小值。");
            AssertEqual(9, chain[0].Max, "归一后上界为较大值。");

            hf.AddSpan(-1, 0, 0, 3, 1);
            hf.AddSpan(99, 99, 0, 3, 1);
            AssertEqual(1, Chain(hf, 0, 1).Count, "越界列不应影响既有列数据。");
        }
    }
}
