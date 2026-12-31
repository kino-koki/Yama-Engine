namespace YamaUI.Core
{
    /// <summary>
    /// 帧调度器：不绑定 UI 线程，由宿主在每帧显式 Tick。
    /// 去掉了线程亲和与 DispatcherOperation 优先级队列，只保留「帧序 + 延迟队列 + 动画时钟」。
    /// </summary>
    public sealed class UIDispatcher
    {
        private readonly List<Action> _pending = new List<Action>();
        private readonly List<DelayedItem> _delayed = new List<DelayedItem>();
        private double _time;
        private long _frame;

        private struct DelayedItem { public double Due; public Action Action; public int Id; }

        public double Time => _time;
        public long Frame => _frame;
        public int PendingCount => _pending.Count;

        public void Post(Action action)
        {
            if (action != null) _pending.Add(action);
        }

        public int PostDelayed(double seconds, Action action)
        {
            var item = new DelayedItem { Due = _time + seconds, Action = action, Id = (int)(_frame + _delayed.Count + 1) };
            _delayed.Add(item);
            return item.Id;
        }

        public void Tick(double deltaSeconds)
        {
            if (deltaSeconds < 0) deltaSeconds = 0;
            _time += deltaSeconds;
            _frame++;
            if (_delayed.Count > 0)
            {
                for (int i = _delayed.Count - 1; i >= 0; i--)
                {
                    if (_delayed[i].Due <= _time)
                    { _pending.Add(_delayed[i].Action); _delayed.RemoveAt(i); }
                }
            }
            if (_pending.Count > 0)
            {
                var batch = _pending.ToArray();
                _pending.Clear();
                for (int i = 0; i < batch.Length; i++) batch[i]();
            }
        }

        public void CancelAll() { _pending.Clear(); _delayed.Clear(); }
    }
}
