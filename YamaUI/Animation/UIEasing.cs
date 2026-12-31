using YamaUI.Core;

namespace YamaUI.Animation
{
    public enum UIEaseKind { Linear, QuadIn, QuadOut, QuadInOut, CubicIn, CubicOut, CubicInOut, SineInOut, ElasticOut, BounceOut, BackOut }

    /// <summary>纯函数缓动集合，无分配、无依赖。</summary>
    public static class UIEasing
    {
        public static float Evaluate(UIEaseKind kind, float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            switch (kind)
            {
                case UIEaseKind.QuadIn: return t * t;
                case UIEaseKind.QuadOut: return t * (2f - t);
                case UIEaseKind.QuadInOut: return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
                case UIEaseKind.CubicIn: return t * t * t;
                case UIEaseKind.CubicOut: { float u = t - 1f; return u * u * u + 1f; }
                case UIEaseKind.CubicInOut: return t < 0.5f ? 4f * t * t * t : (t - 1f) * (2f * t - 2f) * (2f * t - 2f) + 1f;
                case UIEaseKind.SineInOut: return 0.5f - 0.5f * (float)Math.Cos(3.14159265f * t);
                case UIEaseKind.BackOut: { float u = t - 1f; return u * u * (2.70158f * u + 1.70158f) + 1f; }
                case UIEaseKind.ElasticOut:
                {
                    if (t == 0f || t == 1f) return t;
                    float p = 0.3f;
                    return (float)Math.Pow(2.0, -10.0 * t) * (float)Math.Sin((t - p / 4f) * (2f * 3.14159265f) / p) + 1f;
                }
                case UIEaseKind.BounceOut:
                {
                    float n = 7.5625f, d = 2.75f;
                    if (t < 1f / d) return n * t * t;
                    if (t < 2f / d) { t -= 1.5f / d; return n * t * t + 0.75f; }
                    if (t < 2.5f / d) { t -= 2.25f / d; return n * t * t + 0.9375f; }
                    t -= 2.625f / d; return n * t * t + 0.984375f;
                }
                default: return t;
            }
        }
    }

    /// <summary>一条属性动画：从 from 到 to，按缓动写回 Action&lt;float&gt;。</summary>
    public sealed class UIAnimation
    {
        public float From;
        public float To;
        public double Duration;
        public double Elapsed;
        public UIEaseKind Ease = UIEaseKind.QuadInOut;
        public Action<float> Apply;
        public Action OnComplete;
        public bool Looping;
        public bool Completed;
        public float Value => UIEasing.Evaluate(Ease, Duration <= 0 ? 1f : (float)(Elapsed / Duration)) * (To - From) + From;
    }

    public sealed class UIAnimator
    {
        private readonly List<UIAnimation> _items = new List<UIAnimation>();
        public int ActiveCount => _items.Count;

        public UIAnimation Start(float from, float to, double seconds, Action<float> apply, UIEaseKind ease = UIEaseKind.QuadInOut)
        {
            var a = new UIAnimation { From = from, To = to, Duration = seconds, Apply = apply, Ease = ease };
            _items.Add(a);
            apply(from);
            return a;
        }

        public void Cancel(UIAnimation a) { if (a != null) { a.Completed = true; _items.Remove(a); } }

        public void Tick(double dt)
        {
            if (dt <= 0 || _items.Count == 0) return;
            var snapshot = _items.ToArray();
            foreach (var a in snapshot)
            {
                if (a.Completed) { _items.Remove(a); continue; }
                a.Elapsed += dt;
                if (a.Elapsed >= a.Duration)
                {
                    a.Apply(a.To);
                    if (a.Looping) a.Elapsed = 0;
                    else { a.Completed = true; _items.Remove(a); }
                    if (a.OnComplete != null) a.OnComplete();
                }
                else a.Apply(a.Value);
            }
        }
    }
}
