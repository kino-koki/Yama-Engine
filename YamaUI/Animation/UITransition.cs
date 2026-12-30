using YamaUI.Core;

namespace YamaUI.Animation
{
    /// <summary>单值过渡：与 UIAnimator 的多条动画并存，提供更轻的单属性过渡封装。</summary>
    public sealed class UITransition
    {
        public float From;
        public float To;
        public double Duration;
        public UIEaseKind Ease;
        public double Elapsed;
        public Action<float> Apply;
        public Action OnComplete;
        public bool IsCompleted { get; private set; }
        public float Value { get; private set; }

        public UITransition(float from, float to, double seconds, UIEaseKind ease = UIEaseKind.QuadInOut, Action<float> apply = null)
        {
            From = from; To = to; Duration = seconds; Ease = ease; Apply = apply;
            Value = from;
            if (apply != null) apply(from);
        }

        public void Tick(double dt)
        {
            if (IsCompleted || dt <= 0) return;
            Elapsed += dt;
            float t = Duration <= 0 ? 1f : (float)System.Math.Min(1.0, Elapsed / Duration);
            Value = UIEasing.Evaluate(Ease, t) * (To - From) + From;
            if (Apply != null) Apply(Value);
            if (t >= 1f)
            {
                IsCompleted = true;
                if (OnComplete != null) OnComplete();
            }
        }
        public void Reset()
        {
            Elapsed = 0; IsCompleted = false; Value = From;
            if (Apply != null) Apply(From);
        }
    }
}
