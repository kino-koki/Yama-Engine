using YamaUI.Core;

namespace YamaUI.Rendering
{
    /// <summary>GPU 录制接缝：Vulkan / Metal / WebGPU 后端只需实现这一个接口，不接触 UI 树。</summary>
    public interface IUIGpuRecorder
    {
        void BeginFrame(UISize viewport);
        void Record(UIBatch batch, UIVertexBuffer vertices);
        void EndFrame();
    }

    /// <summary>默认录制器：只记账，用于自检与后端对接调试，无 GPU 依赖。</summary>
    public sealed class UINullGpuRecorder : IUIGpuRecorder
    {
        public int Frames;
        public int Batches;
        public int Vertices;
        public UISize LastViewport;
        public void BeginFrame(UISize v) { Frames++; LastViewport = v; }
        public void Record(UIBatch b, UIVertexBuffer v) { Batches++; Vertices += b.VertexCount; }
        public void EndFrame() { }
    }

    /// <summary>
    /// 可插拔 GPU 后端：把命令流经 UIRenderBatcher 编译后交给 IUIGpuRecorder。
    /// 接入 YamaEngine.RHI.Vulkan 时，让 recorder.Record 把 quad 追加进 command buffer 即可。
    /// </summary>
    public sealed class UIGpuBackend : IUIRenderBackend
    {
        public readonly UIRenderBatcher Batcher = new UIRenderBatcher();
        public readonly UICommandBuffer Commands = new UICommandBuffer();
        private readonly IUIGpuRecorder _recorder;
        public IUIGpuRecorder Recorder => _recorder;
        public int LastBatchCount => Commands.BatchCount;

        public UIGpuBackend(IUIGpuRecorder recorder) { _recorder = recorder ?? new UINullGpuRecorder(); }
        public void Begin(UISize viewport) { _recorder.BeginFrame(viewport); }
        public void Execute(UIRenderList list)
        {
            Batcher.Compile(list, Commands);
            for (int i = 0; i < Commands.Batches.Count; i++)
                _recorder.Record(Commands.Batches[i], Commands.Vertices);
        }
        public void End() { _recorder.EndFrame(); }
    }
}
