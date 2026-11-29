using System;
using YamaEngine.Scripting.Abi;

namespace YamaEngine.Tests
{
    /// <summary>
    /// 第二十五轮回归（10 项）：FixedStepClock 是纯函数式累加器——
    /// 不读 Stopwatch、不持全局状态、不碰渲染；同一串输入永远同一串输出。
    /// 断言全部是精确整数 / 严格大小比较，不用「放宽的浮点容差」凑绿。
    /// </summary>
    public static class FixedStepClockTests
    {
        private static void Require(bool ok, string msg)
        {
            if (!ok) throw new InvalidOperationException("YAMA_R25_FAIL: " + msg);
        }

        public static void TestR25DefaultConfigurationIsOneSixtiethAtEightSteps()
        {
            var clock = new FixedStepClock();
            Require(clock.FixedDeltaTime == FixedStepClock.DefaultFixedDeltaTime,
                "默认步长应为 1/60");
            Require(clock.FixedDeltaTime == 1.0 / 60.0, "默认步长数值须精确等于 1/60");
            Require(clock.MaxStepsPerTick == 8, "默认单帧上限应为 8 步");
            Require(clock.TotalSteps == 0 && clock.AccumulatorSeconds == 0,
                "初始状态应为零");
        }

        public static void TestR25FrameShorterThanStepProducesZeroSteps()
        {
            var clock = new FixedStepClock();
            Require(clock.Advance(0.016) == 0, "0.016s 不足 1/60，应为 0 步");
            Require(clock.TotalSteps == 0, "累计步数不得增长");
            Require(clock.AccumulatorSeconds > 0 && clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "不足一步的时间应留在累加器里");
        }

        public static void TestR25TwoShortFramesProduceExactlyOneStep()
        {
            var clock = new FixedStepClock();
            int a = clock.Advance(0.016);
            int b = clock.Advance(0.016);
            Require(a == 0 && b == 1, "两帧 0.016 应恰好凑出 1 个固定步");
            Require(clock.TotalSteps == 1, "累计应为 1 步");
            Require(clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "执行后余量必须小于一个步长");
            Require(clock.TotalFixedTime == clock.FixedDeltaTime,
                "固定时间总量应等于步数 × 步长");
        }

        public static void TestR25ExactStepLeavesNoAccumulatedTime()
        {
            var clock = new FixedStepClock();
            Require(clock.Advance(1.0 / 60.0) == 1, "精确一个步长应执行 1 步");
            Require(clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "余量必须小于一个步长（double 表示误差不累积成整步）");
        }

        public static void TestR25LongHitchIsClampedAndDroppedTimeIsObservable()
        {
            var clock = new FixedStepClock();
            int steps = clock.Advance(1.0);   // 约 60 步，远超单帧上限
            Require(steps == 8, "单帧最多 8 步，防止死亡螺旋");
            Require(clock.ClampedTicks == 1, "触顶帧必须被显式计数");
            Require(clock.DroppedSeconds > 0, "超额累计必须暴露为 DroppedSeconds，不静默吞掉");
            Require(clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "丢弃后余量必须小于一个步长");
            Require(clock.TotalSteps == 8, "累计步数只算真正执行的 8 步");
        }

        public static void TestR25IllegalDeltaIsRejectedWithoutStateChange()
        {
            var clock = new FixedStepClock();
            clock.Advance(0.016);
            double before = clock.AccumulatorSeconds;
            long stepsBefore = clock.TotalSteps;
            Require(clock.Advance(double.NaN) == 0, "NaN 应被拒绝");
            Require(clock.Advance(double.PositiveInfinity) == 0, "+Inf 应被拒绝");
            Require(clock.Advance(-1.0) == 0, "负 delta 应被拒绝");
            Require(clock.RejectedTicks == 3, "三次非法输入都要计数");
            Require(clock.AccumulatorSeconds == before && clock.TotalSteps == stepsBefore,
                "非法输入不得改变任何时间状态");
        }

        public static void TestR25CustomStepAndMaxAreHonored()
        {
            var clock = new FixedStepClock(0.01, 3);
            Require(clock.FixedDeltaTime == 0.01 && clock.MaxStepsPerTick == 3,
                "构造参数应生效");
            int steps = clock.Advance(0.1);
            Require(steps == 3, "0.1s / 0.01 步长、上限 3 → 3 步");
            Require(clock.ClampedTicks == 1, "剩余 0.07s 应触发丢弃");
            Require(clock.DroppedSeconds > 0, "丢弃量应可观测");
            Require(clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "丢弃后余量小于一个自定义步长");
        }

        public static void TestR25ConstructorRejectsInvalidConfiguration()
        {
            bool threw = false;
            try { new FixedStepClock(0, 8); }
            catch (ArgumentOutOfRangeException) { threw = true; }
            Require(threw, "零步长必须拒绝");
            threw = false;
            try { new FixedStepClock(1.0 / 60.0, 0); }
            catch (ArgumentOutOfRangeException) { threw = true; }
            Require(threw, "上限 0 必须拒绝");
            threw = false;
            try { new FixedStepClock(double.NaN, 8); }
            catch (ArgumentOutOfRangeException) { threw = true; }
            Require(threw, "NaN 步长必须拒绝");
        }

        public static void TestR25ResetClearsEveryObservableCounter()
        {
            var clock = new FixedStepClock();
            clock.Advance(1.0);
            clock.Advance(double.NaN);
            Require(clock.TotalSteps > 0 && clock.ClampedTicks > 0
                 && clock.DroppedSeconds > 0 && clock.RejectedTicks > 0, "先制造非零状态");
            clock.Reset();
            Require(clock.TotalSteps == 0 && clock.AccumulatorSeconds == 0
                 && clock.ClampedTicks == 0 && clock.DroppedSeconds == 0
                 && clock.RejectedTicks == 0, "Reset 应清空全部可观测计数");
        }

        public static void TestR25SixtyExactFramesProduceSixtyStepsWithoutDrift()
        {
            var clock = new FixedStepClock();
            for (int i = 0; i < 60; i++) clock.Advance(1.0 / 60.0);
            Require(clock.TotalSteps == 60, "60 个精确步长帧应恰好 60 步");
            Require(clock.ClampedTicks == 0, "正常帧率不应触发丢弃");
            Require(clock.AccumulatorSeconds < clock.FixedDeltaTime,
                "累计余量必须严格小于一个步长（无漂移成整步）");
            Require(clock.TotalFixedTime == 60 * clock.FixedDeltaTime,
                "固定时间总量应精确等于 60 × 步长");
        }
    }
}
