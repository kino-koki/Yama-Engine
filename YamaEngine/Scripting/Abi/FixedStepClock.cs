using System;

namespace YamaEngine.Scripting.Abi
{
    /// <summary>
    /// 确定性固定步长时钟：脚本 _physics_process 的**唯一入口**（第二十五轮指定）。
    ///
    /// 为什么不再用仓库里已有的两套：
    ///  - Core.TimeManager.Instance.GetFixedStepCount 是全局单例且基于 Stopwatch
    ///    真实时间，无头冒烟 / 单测不可复现，多个 EngineSystems 还会共享累加器。
    ///  - Runtime.RuntimeGameLoop.RunFixedSteps 绑 RuntimeWorld + IRenderDevice，
    ///    RenderFrame 走渲染设备，引入 GPU/渲染依赖，不能给无头 Tick 用。
    /// 本类不读时钟、不持全局状态、不碰渲染，只把调用方给的帧 delta 累加，
    /// 返回本帧应执行的固定步数，因此同一串输入永远得到同一串输出。
    ///
    /// 诚实边界：这是**调度层**固定步长（决定脚本 OnPhysics 何时被调用、传
    /// 多大 delta），不是物理求解器精度。EngineSystems.PhysicsScene.Update
    /// 仍每帧一次且传空 transforms；Reality 物理内核未接入该帧循环。
    /// 不谎报精确锥互补、不谎报 LCP/SOCP、不谎报真机 GPU 帧。
    /// </summary>
    public sealed class FixedStepClock
    {
        /// <summary>默认物理步长：1/60 秒。</summary>
        public const double DefaultFixedDeltaTime = 1.0 / 60.0;
        /// <summary>默认单帧最多步数，防止「死亡螺旋」。</summary>
        public const int DefaultMaxStepsPerTick = 8;

        private const double Epsilon = 1e-9;

        public double FixedDeltaTime { get; }
        public int MaxStepsPerTick { get; }
        public double AccumulatorSeconds { get; private set; }
        public long TotalSteps { get; private set; }
        /// <summary>单帧步数触顶、超额累计被丢弃的次数。</summary>
        public long ClampedTicks { get; private set; }
        /// <summary>因触顶被丢弃的累计秒数（可观测，不静默吞掉）。</summary>
        public double DroppedSeconds { get; private set; }
        /// <summary>被拒绝的非法帧 delta（NaN / Infinity / 负数）次数。</summary>
        public long RejectedTicks { get; private set; }
        public double TotalFixedTime => TotalSteps * FixedDeltaTime;

        public FixedStepClock(double fixedDeltaTime = DefaultFixedDeltaTime,
                              int maxStepsPerTick = DefaultMaxStepsPerTick)
        {
            if (double.IsNaN(fixedDeltaTime) || double.IsInfinity(fixedDeltaTime) || fixedDeltaTime <= 0)
                throw new ArgumentOutOfRangeException(nameof(fixedDeltaTime),
                    "固定步长必须为正的有限值。");
            if (maxStepsPerTick < 1)
                throw new ArgumentOutOfRangeException(nameof(maxStepsPerTick),
                    "单帧最大步数至少为 1。");
            FixedDeltaTime = fixedDeltaTime;
            MaxStepsPerTick = maxStepsPerTick;
        }

        /// <summary>
        /// 喂入一帧的时间增量，返回本帧应执行的固定步数。
        /// 非法输入不推进任何状态，只累计 RejectedTicks。
        /// </summary>
        public int Advance(double frameDeltaSeconds)
        {
            if (double.IsNaN(frameDeltaSeconds) || double.IsInfinity(frameDeltaSeconds)
                || frameDeltaSeconds < 0)
            {
                RejectedTicks++;
                return 0;
            }

            AccumulatorSeconds += frameDeltaSeconds;
            int steps = 0;
            while (AccumulatorSeconds + Epsilon >= FixedDeltaTime
                   && steps < MaxStepsPerTick)
            {
                AccumulatorSeconds -= FixedDeltaTime;
                steps++;
            }
            TotalSteps += steps;

            // 触顶后仍有整步以上的余量：丢弃**剩余全部**累计时间并清零，
            // 防止长时间 hitch 后追赶爆炸。不用 floor 取模是为了避开
            // double 除法在整步边界上的表示误差；丢弃量完整暴露在 DroppedSeconds。
            if (steps == MaxStepsPerTick && AccumulatorSeconds + Epsilon >= FixedDeltaTime)
            {
                DroppedSeconds += AccumulatorSeconds;
                AccumulatorSeconds = 0;
                ClampedTicks++;
            }
            return steps;
        }

        public void Reset()
        {
            AccumulatorSeconds = 0;
            TotalSteps = 0;
            ClampedTicks = 0;
            DroppedSeconds = 0;
            RejectedTicks = 0;
        }
    }
}
