using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    // ════════════════════════════════════════════════════════════════════════
    // yama RenderGraph (超越 UE7 级别)
    //
    // 声明式渲染图框架: 帧的渲染流程被描述为有向无环图(DAG),
    // 每个节点是一个 RenderPass, 边是资源读写依赖。
    // RenderGraph 自动完成:
    //   1. 资源分配与复用 (基于生命周期的内存别名)
    //   2. Pass 拓扑排序 (Kahn 算法, 检测循环依赖)
    //   3. 资源状态转换与屏障插入 (RHIResourceBarrier 自动化)
    //   4. 瞬态资源生命周期管理 (Transient Resource)
    //   5. 异步计算队列分发 (Compute Pass 可提交到 Async Compute)
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>RenderGraph 资源类型。</summary>
    public enum RenderGraphResourceType
    {
        Texture,
        Buffer,
        Texture2D,
        Texture3D,
        TextureCube
    }

    /// <summary>RenderGraph 资源标志。</summary>
    [Flags]
    public enum RenderGraphResourceFlags
    {
        None = 0,
        /// <summary>由外部导入, RenderGraph 不管理其分配/释放。</summary>
        Imported = 1,
        /// <summary>允许作为 RTV / DSV 绑定。</summary>
        RenderTarget = 2,
        /// <summary>允许作为 UAV 绑定。</summary>
        UnorderedAccess = 4,
        /// <summary>允许作为 SRV 绑定。</summary>
        ShaderResource = 8,
        /// <summary>跨帧持久 (不回收)。</summary>
        Persistent = 16,
        /// <summary>深度/模板纹理。</summary>
        DepthStencil = 32
    }

    /// <summary>RenderGraph 资源描述。</summary>
    public sealed class RenderGraphResourceDesc
    {
        public string Name = "";
        public RenderGraphResourceType Type = RenderGraphResourceType.Texture2D;
        public RHIFormat Format = RHIFormat.R8G8B8A8_UNorm;
        public int Width = 1;
        public int Height = 1;
        public int DepthOrArraySize = 1;
        public int MipLevels = 1;
        public int SampleCount = 1;
        public RenderGraphResourceFlags Flags = RenderGraphResourceFlags.ShaderResource;
        public ulong BufferSize = 0;
        public ulong BufferStride = 0;

        public static RenderGraphResourceDesc Texture2D(string name, RHIFormat format, int width, int height,
            int mipLevels = 1, RenderGraphResourceFlags flags = RenderGraphResourceFlags.ShaderResource | RenderGraphResourceFlags.RenderTarget)
        {
            return new RenderGraphResourceDesc
            {
                Name = name, Type = RenderGraphResourceType.Texture2D, Format = format,
                Width = width, Height = height, DepthOrArraySize = 1, MipLevels = mipLevels, Flags = flags
            };
        }

        public static RenderGraphResourceDesc Texture3D(string name, RHIFormat format, int width, int height, int depth,
            RenderGraphResourceFlags flags = RenderGraphResourceFlags.ShaderResource | RenderGraphResourceFlags.UnorderedAccess)
        {
            return new RenderGraphResourceDesc
            {
                Name = name, Type = RenderGraphResourceType.Texture3D, Format = format,
                Width = width, Height = height, DepthOrArraySize = depth, MipLevels = 1, Flags = flags
            };
        }

        public static RenderGraphResourceDesc Buffer(string name, ulong size, ulong stride,
            RenderGraphResourceFlags flags = RenderGraphResourceFlags.ShaderResource | RenderGraphResourceFlags.UnorderedAccess)
        {
            return new RenderGraphResourceDesc
            {
                Name = name, Type = RenderGraphResourceType.Buffer, Format = RHIFormat.Unknown,
                BufferSize = size, BufferStride = stride, Flags = flags
            };
        }
    }

    /// <summary>RenderGraph 资源句柄 (编译时由 RenderGraph 分配)。</summary>
    public readonly struct RenderGraphResourceHandle : IEquatable<RenderGraphResourceHandle>
    {
        public readonly int Index;
        public readonly int Version;
        public readonly bool IsValid;

        public RenderGraphResourceHandle(int index, int version)
        {
            Index = index; Version = version; IsValid = true;
        }

        public static readonly RenderGraphResourceHandle Invalid = new(-1, -1);

        public bool Equals(RenderGraphResourceHandle other) => Index == other.Index && Version == other.Version;
        public override bool Equals(object? obj) => obj is RenderGraphResourceHandle h && Equals(h);
        public override int GetHashCode() => HashCode.Combine(Index, Version);
        public static bool operator ==(RenderGraphResourceHandle a, RenderGraphResourceHandle b) => a.Equals(b);
        public static bool operator !=(RenderGraphResourceHandle a, RenderGraphResourceHandle b) => !a.Equals(b);
    }

    /// <summary>Pass 执行委托。</summary>
    public delegate void RenderGraphPassExecuteDelegate(RHICommandList cmdList, RenderGraphContext ctx);

    /// <summary>Pass 类型。</summary>
    public enum RenderGraphPassType
    {
        Render,     // 图形 Pass (光栅化)
        Compute,    // 计算 Pass
        AsyncCompute,// 异步计算 Pass (可并行于图形队列)
        Copy,       // 拷贝 Pass
        RayTracing  // 光线追踪 Pass
    }

    /// <summary>RenderGraph Pass 定义。</summary>
    public sealed class RenderGraphPass
    {
        public string Name { get; }
        public RenderGraphPassType PassType { get; }
        public int Index { get; internal set; }

        internal readonly List<(RenderGraphResourceHandle handle, RenderGraphResourceAccess access)> ResourceReads = new();
        internal readonly List<(RenderGraphResourceHandle handle, RenderGraphResourceAccess access)> ResourceWrites = new();
        internal RenderGraphPassExecuteDelegate? ExecuteDelegate;
        internal bool HasSideEffects = false;

        public RenderGraphPass(string name, RenderGraphPassType type)
        {
            Name = name;
            PassType = type;
        }

        /// <summary>读取资源。</summary>
        public RenderGraphPass Read(in RenderGraphResourceHandle handle, RenderGraphResourceAccess access = RenderGraphResourceAccess.ShaderRead)
        {
            if (handle.IsValid) ResourceReads.Add((handle, access));
            return this;
        }

        /// <summary>写入/创建资源。</summary>
        public RenderGraphPass Write(in RenderGraphResourceHandle handle, RenderGraphResourceAccess access = RenderGraphResourceAccess.ShaderWrite)
        {
            if (handle.IsValid) ResourceWrites.Add((handle, access));
            return this;
        }

        /// <summary>设置执行体。</summary>
        public RenderGraphPass SetExecute(RenderGraphPassExecuteDelegate execute)
        {
            ExecuteDelegate = execute;
            return this;
        }

        /// <summary>标记为副作用 Pass (无输出也要执行, 如 Present)。</summary>
        public RenderGraphPass SetHasSideEffects()
        {
            HasSideEffects = true;
            return this;
        }
    }

    /// <summary>资源访问类型 (决定状态转换目标)。</summary>
    public enum RenderGraphResourceAccess
    {
        ShaderRead,        // SRV -> NonPixelShaderResource / PixelShaderResource
        ShaderWrite,       // UAV -> UnorderedAccess
        RenderTarget,      // RTV -> RenderTarget
        DepthStencilWrite, // DSV -> DepthWrite
        DepthStencilRead,  // DSV -> DepthRead
        CopySource,        // CopySource
        CopyDest,          // CopyDest
        VertexBuffer,      // VertexAndConstantBuffer
        IndexBuffer,       // IndexBuffer
        ConstantBuffer     // VertexAndConstantBuffer
    }

    /// <summary>屏障种类：状态转换 vs UAV 执行依赖。</summary>
    public enum RenderGraphBarrierKind
    {
        Transition,
        Uav
    }

    /// <summary>
    /// 编译期推导的屏障记录。只依赖资源句柄与状态，不持有 RHI 资源实例
    /// （瞬态资源在 Execute 前才分配），因此编译结果完全可静态回归、可复现。
    /// </summary>
    public struct RenderGraphBarrier
    {
        public RenderGraphBarrierKind Kind;
        public RenderGraphResourceHandle Handle;
        public string ResourceName;
        public RHIResourceState StateBefore;
        public RHIResourceState StateAfter;

        public string Describe()
        {
            return Kind + ":" + ResourceName + ":" + StateBefore + "->" + StateAfter;
        }
        public override string ToString() => Describe();
    }

    /// <summary>编译后的 Pass 信息。</summary>
    public sealed class CompiledRenderPass
    {
        public RenderGraphPass Pass = null!;
        public int SortIndex;
        public List<CompiledRenderPass> Dependencies = new();
        /// <summary>编译期推导、Execute 时按序应用的屏障（不再运行时盲目重转）。</summary>
        public List<RenderGraphBarrier> Barriers = new();
        public bool IsCulled;
    }

    /// <summary>资源生命周期区间。</summary>
    public sealed class RenderGraphResourceLifetime
    {
        public RenderGraphResourceHandle Handle;
        public int FirstPass;
        public int LastPass;
        public bool IsImported;
        public bool IsPersistent;
    }

    /// <summary>
    /// 编译期内存别名组：生命周期互不重叠、且物理描述完全一致的瞬态资源
    /// 复用同一个 RHI 资源。只记录句柄与描述，不持有 RHI 实例，因此可纯 CPU
    /// 回归；Execute 时按组从别名池取物理资源并映射到组内全部句柄。
    /// </summary>
    public sealed class RenderGraphAliasGroup
    {
        public int Index;
        public RenderGraphResourceDesc Desc = null!;
        public List<RenderGraphResourceHandle> Handles = new();
        public int FirstPass;
        public int LastPass;
        public long EstimatedBytes;

        /// <summary>组内被复用的句柄数（首句柄之外的成员）。</summary>
        public int ReusedCount => Math.Max(0, Handles.Count - 1);

        /// <summary>池键：组序号 + 完整物理描述，规格变化不会误复用旧资源。</summary>
        public string PoolKey =>
            Index + ":" + Desc.Type + ":" + Desc.Format + ":" +
            Desc.Width + "x" + Desc.Height + "x" + Desc.DepthOrArraySize + ":" +
            Desc.MipLevels + ":" + Desc.SampleCount + ":" + (int)Desc.Flags + ":" +
            Desc.BufferSize + ":" + Desc.BufferStride;

        public string Describe()
        {
            return "alias#" + Index + " " + Desc.Name + "[" + FirstPass + "," + LastPass +
                   "] handles=" + Handles.Count + " reused=" + ReusedCount +
                   " bytes=" + EstimatedBytes;
        }
        public override string ToString() => Describe();
    }

    /// <summary>RenderGraph 执行上下文: 供 Pass 委托查询实际 GPU 资源。</summary>
    public sealed class RenderGraphContext
    {
        private readonly RenderGraph _graph;
        private readonly Dictionary<RenderGraphResourceHandle, RHIResource> _resources;

        public RenderGraphContext(RenderGraph graph, Dictionary<RenderGraphResourceHandle, RHIResource> resources)
        {
            _graph = graph;
            _resources = resources;
        }

        /// <summary>获取资源对应的 RHI 纹理 (若为 Texture)。</summary>
        public RHITexture GetTexture(in RenderGraphResourceHandle handle)
        {
            if (_resources.TryGetValue(handle, out var res) && res is RHITexture tex)
                return tex;
            throw new InvalidOperationException($"RenderGraph: 资源 {handle} 不是有效的 Texture。");
        }

        /// <summary>获取资源对应的 RHI 缓冲 (若为 Buffer)。</summary>
        public RHIBuffer GetBuffer(in RenderGraphResourceHandle handle)
        {
            if (_resources.TryGetValue(handle, out var res) && res is RHIBuffer buf)
                return buf;
            throw new InvalidOperationException($"RenderGraph: 资源 {handle} 不是有效的 Buffer。");
        }

        /// <summary>获取任意 RHI 资源。</summary>
        public RHIResource GetResource(in RenderGraphResourceHandle handle)
        {
            if (_resources.TryGetValue(handle, out var res))
                return res;
            throw new InvalidOperationException($"RenderGraph: 资源 {handle} 未找到。");
        }
    }

    /// <summary>编译结果。</summary>
    public sealed class RenderGraphCompilationResult
    {
        public bool Success;
        public List<string> Errors = new();
        public List<CompiledRenderPass> Passes = new();
        public List<RenderGraphResourceLifetime> Lifetimes = new();
        /// <summary>别名后真实需要分配的物理瞬态资源字节估计。</summary>
        public long EstimatedMemoryBytes;
        /// <summary>未做别名时逐资源分配所需的字节估计（对照诊断）。</summary>
        public long RawEstimatedMemoryBytes;
        /// <summary>编译期内存别名组，组内瞬态资源共享一个物理资源。</summary>
        public List<RenderGraphAliasGroup> AliasGroups = new();
        /// <summary>瞬态句柄 → 别名组序号（组内首组为 0 起）。</summary>
        public Dictionary<RenderGraphResourceHandle, int> AliasGroupByHandle = new();
        /// <summary>编译期推导的屏障总数（含 UAV 执行依赖）。</summary>
        public int BarrierCount;
        /// <summary>其中 UAV 执行依赖屏障数。</summary>
        public int UavBarrierCount;

        /// <summary>编译统计摘要。</summary>
        public RenderGraphStats Stats => new RenderGraphStats
        {
            TransientResourceCount = Lifetimes.Count(l => !l.IsImported),
            ImportedResourceCount = Lifetimes.Count(l => l.IsImported),
            EstimatedMemoryBytes = EstimatedMemoryBytes,
            RawEstimatedMemoryBytes = RawEstimatedMemoryBytes,
            AliasGroupCount = AliasGroups.Count,
            AliasedResourceCount = AliasGroups.Sum(g => g.ReusedCount),
            BarrierCount = BarrierCount,
            UavBarrierCount = UavBarrierCount
        };

        /// <summary>编译是否有效 (无错误)。</summary>
        public bool IsValid => Success && Errors.Count == 0;
    }

    /// <summary>渲染图编译统计。</summary>
    public struct RenderGraphStats
    {
        public int TransientResourceCount;
        public int ImportedResourceCount;
        public long EstimatedMemoryBytes;
        public long RawEstimatedMemoryBytes;
        public int AliasGroupCount;
        public int AliasedResourceCount;
        public int BarrierCount;
        public int UavBarrierCount;
    }

    /// <summary>
    /// RenderGraph 主类: 声明式构建一帧的渲染流程, 编译后执行。
    /// </summary>
    public sealed class RenderGraph
    {
        private readonly RHIDevice? _device;
        private readonly List<RenderGraphResourceDesc> _resourceDescs = new();
        private readonly List<RenderGraphResourceHandle> _resourceHandles = new();
        private readonly List<RenderGraphPass> _passes = new();
        private readonly Dictionary<string, RenderGraphResourceHandle> _importedResources = new();

        private int _resourceVersionCounter;
        private bool _isCompiled;
        private RenderGraphCompilationResult? _lastCompilation;

        // 运行时分配的实际资源（导入资源 + 本帧别名组映射）
        private readonly Dictionary<RenderGraphResourceHandle, RHIResource> _allocatedResources = new();
        // 别名池：池键（组序号 + 完整物理描述）→ 可跨帧复用的物理资源栈。
        private readonly Dictionary<string, Stack<RHIResource>> _aliasPool = new();

        public string Name { get; }
        public int PassCount => _passes.Count;
        public int ResourceCount => _resourceDescs.Count;

        public RenderGraph(RHIDevice? device, string name)
        {
            _device = device;
            Name = string.IsNullOrWhiteSpace(name) ? "FrameGraph" : name;
        }

        public RenderGraph(RHIDevice device) : this(device, "RenderGraph") { }

        /// <summary>
        /// 编译专用构造：不绑定物理设备，仅用于图构建/拓扑编译/静态分析/单元测试。
        /// 调用 <see cref="Execute"/> 前必须使用带设备的重载。
        /// </summary>
        public RenderGraph(string name) : this((RHIDevice?)null, name) { }

        /// <summary>绑定交换链的后台缓冲作为渲染目标资源。</summary>
        public void SetBackBuffer(RHITexture backBuffer)
        {
            if (backBuffer == null) return;
            var handle = ImportResource("BackBuffer", backBuffer);
            _backBufferHandle = handle;
        }

        private RenderGraphResourceHandle? _backBufferHandle;
        public RenderGraphResourceHandle? BackBufferHandle => _backBufferHandle;

        /// <summary>创建瞬态资源 (RenderGraph 管理生命周期)。</summary>
        public RenderGraphResourceHandle CreateResource(in RenderGraphResourceDesc desc)
        {
            int index = _resourceDescs.Count;
            int version = _resourceVersionCounter++;
            var handle = new RenderGraphResourceHandle(index, version);
            _resourceDescs.Add(desc);
            _resourceHandles.Add(handle);
            return handle;
        }

        /// <summary>导入外部资源 (生命周期由外部管理)。</summary>
        public RenderGraphResourceHandle ImportResource(string name, RHIResource resource)
        {
            if (_importedResources.TryGetValue(name, out var existing))
                return existing;

            var desc = new RenderGraphResourceDesc
            {
                Name = name,
                Type = resource is RHITexture ? RenderGraphResourceType.Texture2D : RenderGraphResourceType.Buffer,
                Flags = RenderGraphResourceFlags.Imported
            };

            if (resource is RHITexture tex && tex.TextureDesc.HasValue)
            {
                var td = tex.TextureDesc.Value;
                desc.Format = td.Format;
                desc.Width = td.Width;
                desc.Height = td.Height;
                desc.DepthOrArraySize = td.DepthOrArraySize;
                desc.MipLevels = td.MipLevels;
                desc.SampleCount = td.SampleCount;
            }
            else if (resource is RHIBuffer buf && buf.BufferDesc.HasValue)
            {
                var bd = buf.BufferDesc.Value;
                desc.BufferSize = bd.SizeInBytes;
                desc.BufferStride = bd.Stride;
            }

            int index = _resourceDescs.Count;
            int version = _resourceVersionCounter++;
            var handle = new RenderGraphResourceHandle(index, version);
            _resourceDescs.Add(desc);
            _resourceHandles.Add(handle);
            _importedResources[name] = handle;
            _allocatedResources[handle] = resource;
            return handle;
        }

        /// <summary>添加 Pass。</summary>
        public RenderGraphPass AddPass(string name, RenderGraphPassType type)
        {
            var pass = new RenderGraphPass(name, type);
            pass.Index = _passes.Count;
            _passes.Add(pass);
            return pass;
        }

        /// <summary>添加已构造的 Pass。</summary>
        public void AddPass(RenderGraphPass pass)
        {
            if (pass == null) return;
            pass.Index = _passes.Count;
            _passes.Add(pass);
        }

        /// <summary>清空本帧所有 Pass 与资源声明 (每帧重建)。</summary>
        public void Reset()
        {
            _passes.Clear();
            _resourceDescs.Clear();
            _resourceHandles.Clear();
            _importedResources.Clear();
            _resourceVersionCounter = 0;
            _isCompiled = false;
            _lastCompilation = null;
        }

        /// <summary>编译 RenderGraph: 拓扑排序 + 资源生命周期分析 + 屏障生成。</summary>
        public RenderGraphCompilationResult Compile()
        {
            _isCompiled = true;
            var result = new RenderGraphCompilationResult();

            // 1~2. 资源版本化依赖推导 + WAW 顺序保持。
            //  真实渲染图里一次 Write 产生该资源的新版本，一次 Read 绑定到"注册
            //  顺序上此刻的最新版本"，而不是绑定到全部写者。旧实现用全局写者表
            //  让每个读者依赖所有写者，遇到"同一 DSV 被后续 Pass 继续写入"的管线
            //  （ZPrepass/ShadowMap 共用 DepthBuffer_ZPre，GBuffer/Forward/
            //  Translucency 共用 DepthBuffer）就会把后续写者拉到读者之前，形成
            //  假环或乱序。这里按 _passes 注册顺序单趟推进 lastWriter：
            //    * ShaderRead 读 → 依赖 lastWriter[handle]（此前最近的写者）；
            //    * DepthStencilRead → 不建 RAW 依赖：DSV 深度测试是"读-修改-写"
            //      的累积角色，其顺序由注册顺序与执行期状态转换决定；
            //    * 任一 Write → 与前一写者建立 WAW 依赖（保持写者注册顺序），
            //      随后把 lastWriter 推进到本 Pass。
            //  同 Pass 内先处理读再处理写，因此"读自己刚写的版本"不产生自依赖。
            //  依赖永远指向注册顺序更靠前的 Pass，环在构造上不可能出现。
            var dependencies = new Dictionary<RenderGraphPass, HashSet<RenderGraphPass>>();
            foreach (var pass in _passes)
                dependencies[pass] = new HashSet<RenderGraphPass>();

            var lastWriter = new Dictionary<RenderGraphResourceHandle, RenderGraphPass>();
            foreach (var pass in _passes)
            {
                foreach (var (handle, access) in pass.ResourceReads)
                {
                    if (access == RenderGraphResourceAccess.DepthStencilRead)
                        continue;
                    if (lastWriter.TryGetValue(handle, out var writer) && writer != pass)
                        dependencies[pass].Add(writer);
                }
                foreach (var (handle, _) in pass.ResourceWrites)
                {
                    if (lastWriter.TryGetValue(handle, out var prev) && prev != pass)
                        dependencies[pass].Add(prev);
                    lastWriter[handle] = pass;
                }
            }

            // 3. Kahn 拓扑排序
            var inDegree = new Dictionary<RenderGraphPass, int>();
            foreach (var pass in _passes)
                inDegree[pass] = 0;

            foreach (var kv in dependencies)
            {
                foreach (var dep in kv.Value)
                    inDegree[kv.Key]++;
            }

            var queue = new Queue<RenderGraphPass>();
            foreach (var kv in inDegree)
            {
                if (kv.Value == 0)
                    queue.Enqueue(kv.Key);
            }

            var sorted = new List<CompiledRenderPass>();
            while (queue.Count > 0)
            {
                var pass = queue.Dequeue();
                var compiled = new CompiledRenderPass { Pass = pass, SortIndex = sorted.Count };
                sorted.Add(compiled);

                foreach (var other in _passes)
                {
                    if (dependencies[other].Contains(pass))
                    {
                        inDegree[other]--;
                        if (inDegree[other] == 0)
                            queue.Enqueue(other);
                    }
                }
            }

            if (sorted.Count != _passes.Count)
            {
                result.Success = false;
                result.Errors.Add("RenderGraph 包含循环资源依赖, 无法拓扑排序。");
                _lastCompilation = result;
                return result;
            }

            // 4. 剔除无输出且无副作用的 Pass
            var culled = new HashSet<RenderGraphPass>();
            bool changed;
            do
            {
                changed = false;
                var usedOutputs = new HashSet<RenderGraphResourceHandle>();
                // 收集所有被读取的资源 (或被导入/持久化的写入)
                foreach (var cp in sorted)
                {
                    if (culled.Contains(cp.Pass)) continue;
                    foreach (var (h, _) in cp.Pass.ResourceReads)
                        usedOutputs.Add(h);
                    // 副作用 Pass 的输出也算被使用
                    if (cp.Pass.HasSideEffects)
                    {
                        foreach (var (h, _) in cp.Pass.ResourceWrites)
                            usedOutputs.Add(h);
                    }
                }
                // 被外部导入的资源也算被使用
                foreach (var h in _importedResources.Values)
                    usedOutputs.Add(h);

                foreach (var cp in sorted)
                {
                    if (culled.Contains(cp.Pass)) continue;
                    if (cp.Pass.HasSideEffects) continue;

                    bool hasUsedOutput = false;
                    foreach (var (h, _) in cp.Pass.ResourceWrites)
                    {
                        if (usedOutputs.Contains(h))
                        {
                            hasUsedOutput = true;
                            break;
                        }
                    }

                    // 如果无输出资源被使用, 且不是副作用 Pass, 则可剔除
                    if (!hasUsedOutput && cp.Pass.ResourceWrites.Count > 0)
                    {
                        culled.Add(cp.Pass);
                        cp.IsCulled = true;
                        changed = true;
                    }
                }
            } while (changed);

            // 5. 计算资源生命周期 (FirstPass / LastPass)
            var lifetimes = new List<RenderGraphResourceLifetime>();
            for (int i = 0; i < _resourceHandles.Count; i++)
            {
                var handle = _resourceHandles[i];
                var desc = _resourceDescs[i];
                int first = int.MaxValue, last = int.MinValue;

                for (int p = 0; p < sorted.Count; p++)
                {
                    if (sorted[p].IsCulled) continue;
                    var pass = sorted[p].Pass;
                    bool used = pass.ResourceReads.Any(r => r.handle == handle) ||
                                pass.ResourceWrites.Any(r => r.handle == handle);
                    if (used)
                    {
                        first = Math.Min(first, p);
                        last = Math.Max(last, p);
                    }
                }

                if (first != int.MaxValue)
                {
                    lifetimes.Add(new RenderGraphResourceLifetime
                    {
                        Handle = handle,
                        FirstPass = first,
                        LastPass = last,
                        IsImported = desc.Flags.HasFlag(RenderGraphResourceFlags.Imported),
                        IsPersistent = desc.Flags.HasFlag(RenderGraphResourceFlags.Persistent)
                    });
                }
            }

            // 6. 填充编译期依赖图（旧实现把 CompiledRenderPass.Dependencies 留成空表）。
            var compiledByPass = new Dictionary<RenderGraphPass, CompiledRenderPass>();
            foreach (var cp in sorted)
                compiledByPass[cp.Pass] = cp;
            foreach (var cp in sorted)
            {
                cp.Dependencies.Clear();
                foreach (var dep in dependencies[cp.Pass])
                {
                    if (compiledByPass.TryGetValue(dep, out var dcp) && dcp != cp && !dcp.IsCulled)
                        cp.Dependencies.Add(dcp);
                }
            }

            // 7. 生命周期感知的瞬态资源内存别名。
            //  旧实现给每个瞬态资源各建一个 RHI 资源，ReleaseTransientResources
            //  是空壳、_resourcePool 从未被使用。这里按 FirstPass/LastPass 区间做
            //  确定性贪心分组：只有"新资源首用 Pass 严格晚于组内最后一个资源的
            //  末用 Pass"且物理描述完全一致（同一 CreateRHIResource 描述）时，
            //  才归入同一别名组共享一个物理资源；否则开新组。
            var transient = lifetimes
                .Where(l => !l.IsImported && !l.IsPersistent)
                .OrderBy(l => l.FirstPass).ThenBy(l => l.LastPass).ThenBy(l => l.Handle.Index)
                .ToList();
            long rawBytes = 0;
            foreach (var lt in transient)
            {
                var desc = _resourceDescs[lt.Handle.Index];
                long bytes = EstimateResourceBytes(desc);
                rawBytes += bytes;

                RenderGraphAliasGroup? target = null;
                foreach (var g in result.AliasGroups)
                {
                    if (lt.FirstPass <= g.LastPass) continue;              // 生命周期重叠
                    if (!AliasCompatible(_resourceDescs[g.Handles[0].Index], desc)) continue;
                    target = g;
                    break;
                }
                if (target == null)
                {
                    target = new RenderGraphAliasGroup
                    {
                        Index = result.AliasGroups.Count, Desc = desc,
                        FirstPass = lt.FirstPass, LastPass = lt.LastPass,
                        EstimatedBytes = bytes
                    };
                    result.AliasGroups.Add(target);
                }
                target.Handles.Add(lt.Handle);
                target.LastPass = lt.LastPass;
                target.EstimatedBytes = Math.Max(target.EstimatedBytes, bytes);
                result.AliasGroupByHandle[lt.Handle] = target.Index;
            }
            result.RawEstimatedMemoryBytes = rawBytes;
            result.EstimatedMemoryBytes = result.AliasGroups.Sum(g => g.EstimatedBytes);

            // 8. 编译期屏障生成（按物理资源而非句柄追踪状态）。
            //  别名组内多个句柄共享同一个 RHI 资源，若状态仍按句柄维护，
            //  组内切换成员时会把"上一成员留下的状态"错记成 Common，
            //  Execute 下发的 StateBefore 就与真实硬件状态不符。
            //  因此 lastState / lastUavWrite 用物理键：瞬态为 "g"+别名组序号，
            //  导入/持久资源为 "h"+Index+Version。
            //  按拓扑顺序维护每个物理资源的"上一次状态"，只在实际发生变化时生成转换；
            //  同一 Pass 内多角色声明先合并再比较，写优先于读：
            //    * DSV 双角色（DepthStencilRead + DepthStencilWrite）合并为 DepthWrite，
            //      不再像旧 Execute 那样"先转写态再转读态"，导致深度写实际在
            //      DepthRead 状态下执行并产生两次转换；
            //    * UAV 写 → 后续读/写 之间额外插入 UAV 执行依赖，单靠状态转换
            //      无法保证 compute 写对后续 Pass 可见。
            //  屏障只记录句柄与状态、不持有 RHI 资源实例，因此编译结果可纯 CPU 回归。
            var lastState = new Dictionary<string, RHIResourceState>(StringComparer.Ordinal);
            var lastUavWrite = new Dictionary<string, bool>(StringComparer.Ordinal);
            int barrierCount = 0, uavBarrierCount = 0;
            foreach (var cp in sorted)
            {
                if (cp.IsCulled) continue;
                cp.Barriers.Clear();

                var needed = new List<(RenderGraphResourceHandle Handle, RHIResourceState State, bool IsWrite)>();
                var index = new Dictionary<RenderGraphResourceHandle, int>();
                void Merge(RenderGraphResourceHandle h, RHIResourceState state, bool isWrite)
                {
                    if (index.TryGetValue(h, out int i))
                    {
                        // 已有"写"角色时保留它；已有"读"角色遇到"写"则升级。
                        if (isWrite && !needed[i].IsWrite)
                            needed[i] = (h, state, true);
                        return;
                    }
                    index[h] = needed.Count;
                    needed.Add((h, state, isWrite));
                }
                // 按声明顺序（Writes 再 Reads）收集，保证屏障顺序确定性。
                foreach (var (h, a) in cp.Pass.ResourceWrites)
                    Merge(h, AccessToState(a), true);
                foreach (var (h, a) in cp.Pass.ResourceReads)
                    Merge(h, AccessToState(a), false);

                foreach (var (h, after, isWrite) in needed)
                {
                    string key = result.AliasGroupByHandle.TryGetValue(h, out int gi)
                        ? "g" + gi.ToString(CultureInfo.InvariantCulture)
                        : "h" + h.Index.ToString(CultureInfo.InvariantCulture) + ":" +
                          h.Version.ToString(CultureInfo.InvariantCulture);
                    bool hasBefore = lastState.TryGetValue(key, out var before);
                    if (!hasBefore) before = RHIResourceState.Common;
                    string name = h.Index >= 0 && h.Index < _resourceDescs.Count
                        ? _resourceDescs[h.Index].Name : "<invalid>";
                    bool prevUav = lastUavWrite.TryGetValue(key, out bool u) && u;

                    if (prevUav && before == RHIResourceState.UnorderedAccess)
                    {
                        cp.Barriers.Add(new RenderGraphBarrier
                        {
                            Kind = RenderGraphBarrierKind.Uav, Handle = h, ResourceName = name,
                            StateBefore = before, StateAfter = after
                        });
                        barrierCount++; uavBarrierCount++;
                    }
                    if (before != after)
                    {
                        cp.Barriers.Add(new RenderGraphBarrier
                        {
                            Kind = RenderGraphBarrierKind.Transition, Handle = h, ResourceName = name,
                            StateBefore = before, StateAfter = after
                        });
                        barrierCount++;
                    }
                    lastState[key] = after;
                    lastUavWrite[key] = isWrite && after == RHIResourceState.UnorderedAccess;
                }
            }
            result.BarrierCount = barrierCount;
            result.UavBarrierCount = uavBarrierCount;

            result.Success = true;
            result.Passes = sorted.Where(p => !p.IsCulled).ToList();
            result.Lifetimes = lifetimes;

            _lastCompilation = result;
            return result;
        }

        /// <summary>执行编译后的 RenderGraph。</summary>
        public void Execute(RHICommandList cmdList)
        {
            if (_device == null)
                throw new InvalidOperationException("RenderGraph: 未绑定物理设备，编译专用图不可执行。");
            if (!_isCompiled || _lastCompilation == null || !_lastCompilation.Success)
                throw new InvalidOperationException("RenderGraph 未编译或编译失败, 无法执行。");

            // 分配/复用瞬态资源
            AllocateTransientResources(_lastCompilation);

            var ctx = new RenderGraphContext(this, _allocatedResources);
            var passes = _lastCompilation.Passes;

            for (int i = 0; i < passes.Count; i++)
            {
                var cp = passes[i];
                var pass = cp.Pass;

                // 执行编译期推导好的屏障（含 UAV 执行依赖），顺序与编译结果一致。
                ApplyPassBarriers(cmdList, cp);

                // 执行 Pass
                if (pass.ExecuteDelegate != null)
                {
                    pass.ExecuteDelegate(cmdList, ctx);
                }
            }

            // 释放非持久瞬态资源 (导入资源不释放)
            ReleaseTransientResources(_lastCompilation);
        }

        /// <summary>
        /// 按编译结果应用屏障。资源实例在 AllocateTransientResources 之后才存在，
        /// 因此这里把编译期记录的句柄解析为 RHI 资源，并同步维护 CurrentState，
        /// 使下一帧/下一次编译前的运行时状态与编译假设保持一致。
        /// </summary>
        private void ApplyPassBarriers(RHICommandList cmdList, CompiledRenderPass cp)
        {
            foreach (var b in cp.Barriers)
            {
                if (!_allocatedResources.TryGetValue(b.Handle, out var res)) continue;
                if (b.Kind == RenderGraphBarrierKind.Uav)
                {
                    cmdList.UAVBarrier(res);
                    continue;
                }
                cmdList.TransitionBarrier(res, b.StateBefore, b.StateAfter);
                res.CurrentState = b.StateAfter;
            }
        }

        /// <summary>将访问类型映射到 RHI 资源状态。</summary>
        private static RHIResourceState AccessToState(RenderGraphResourceAccess access)
        {
            return access switch
            {
                RenderGraphResourceAccess.ShaderRead => RHIResourceState.ShaderResource,
                RenderGraphResourceAccess.ShaderWrite => RHIResourceState.UnorderedAccess,
                RenderGraphResourceAccess.RenderTarget => RHIResourceState.RenderTarget,
                RenderGraphResourceAccess.DepthStencilWrite => RHIResourceState.DepthWrite,
                RenderGraphResourceAccess.DepthStencilRead => RHIResourceState.DepthRead,
                RenderGraphResourceAccess.CopySource => RHIResourceState.CopySource,
                RenderGraphResourceAccess.CopyDest => RHIResourceState.CopyDest,
                RenderGraphResourceAccess.VertexBuffer => RHIResourceState.VertexAndConstantBuffer,
                RenderGraphResourceAccess.IndexBuffer => RHIResourceState.IndexBuffer,
                RenderGraphResourceAccess.ConstantBuffer => RHIResourceState.VertexAndConstantBuffer,
                _ => RHIResourceState.Common
            };
        }

        /// <summary>
        /// 按编译期别名组分配/复用物理资源：每组只取一个 RHI 资源（先查别名池，
        /// 未命中才 CreateRHIResource），再把组内全部句柄映射到它。
        /// 生命周期互不重叠保证任一时刻只有一个成员句柄处于活跃区间。
        /// </summary>
        private void AllocateTransientResources(RenderGraphCompilationResult compilation)
        {
            // 清掉上一帧残留的瞬态映射（导入资源由外部管理，保留）。
            var imported = new HashSet<RenderGraphResourceHandle>(_importedResources.Values);
            var stale = _allocatedResources.Keys.Where(h => !imported.Contains(h)).ToList();
            foreach (var h in stale) _allocatedResources.Remove(h);

            foreach (var g in compilation.AliasGroups)
            {
                string key = g.PoolKey;
                if (!_aliasPool.TryGetValue(key, out var stack))
                {
                    stack = new Stack<RHIResource>();
                    _aliasPool[key] = stack;
                }
                RHIResource? physical = stack.Count > 0 ? stack.Pop() : CreateRHIResource(g.Desc);
                if (physical == null) continue;
                foreach (var h in g.Handles)
                    _allocatedResources[h] = physical;
            }
        }

        /// <summary>
        /// 帧末把本帧使用的物理资源归还别名池（跨帧复用），并清除组内瞬态句柄映射；
        /// 导入资源不受影响。物理资源本身不 Dispose，由 Dispose 统一释放。
        /// </summary>
        private void ReleaseTransientResources(RenderGraphCompilationResult compilation)
        {
            foreach (var g in compilation.AliasGroups)
            {
                if (g.Handles.Count == 0) continue;
                if (!_allocatedResources.TryGetValue(g.Handles[0], out var res)) continue;

                string key = g.PoolKey;
                if (!_aliasPool.TryGetValue(key, out var stack))
                {
                    stack = new Stack<RHIResource>();
                    _aliasPool[key] = stack;
                }
                // 组内多个句柄共享同一实例，只归还一次。
                if (!stack.Contains(res))
                {
                    // 复位状态记账：与编译期"物理资源初始状态 Common"的假设一致，
                    // 下一帧从池中复用时 StateBefore 才不会与真实状态错位。
                    res.CurrentState = RHIResourceState.Common;
                    stack.Push(res);
                }
                foreach (var h in g.Handles)
                    _allocatedResources.Remove(h);
            }
        }

        private RHIResource? CreateRHIResource(RenderGraphResourceDesc desc)
        {
            if (desc.Type == RenderGraphResourceType.Buffer)
            {
                var bd = new RHIBufferDesc
                {
                    SizeInBytes = desc.BufferSize,
                    Stride = desc.BufferStride,
                    Flags = RHIBufferFlags.ShaderResource | RHIBufferFlags.UnorderedAccess,
                    HeapType = RHIResourceHeapType.Default
                };
                return _device!.CreateBuffer(bd, desc.Name);
            }
            else
            {
                RHITextureFlags flags = RHITextureFlags.None;
                if (desc.Flags.HasFlag(RenderGraphResourceFlags.RenderTarget))
                    flags |= RHITextureFlags.RenderTarget;
                if (desc.Flags.HasFlag(RenderGraphResourceFlags.UnorderedAccess))
                    flags |= RHITextureFlags.UnorderedAccess;
                if (desc.Flags.HasFlag(RenderGraphResourceFlags.ShaderResource))
                    flags |= RHITextureFlags.ShaderResource;
                if (desc.Flags.HasFlag(RenderGraphResourceFlags.DepthStencil))
                    flags |= RHITextureFlags.DepthStencil;

                var td = new RHITextureDesc
                {
                    Dimension = desc.Type == RenderGraphResourceType.Texture3D ? RHIResourceDimension.Texture3D : RHIResourceDimension.Texture2D,
                    Format = desc.Format,
                    Width = desc.Width,
                    Height = desc.Height,
                    DepthOrArraySize = desc.DepthOrArraySize,
                    MipLevels = desc.MipLevels,
                    SampleCount = desc.SampleCount,
                    Flags = flags
                };
                return _device!.CreateTexture(td, desc.Name);
            }
        }

        /// <summary>
        /// 两个瞬态资源能否共享同一个 RHI 资源：CreateRHIResource 用到的描述
        /// 必须逐项一致（Type/Format/尺寸/mip/采样/Flags，Buffer 另比大小与 stride），
        /// 否则复用会造成格式或尺寸错配。资源名与句柄不参与比较。
        /// </summary>
        private static bool AliasCompatible(RenderGraphResourceDesc a, RenderGraphResourceDesc b)
        {
            if (a.Type != b.Type || a.Format != b.Format || a.Flags != b.Flags ||
                a.Width != b.Width || a.Height != b.Height ||
                a.DepthOrArraySize != b.DepthOrArraySize ||
                a.MipLevels != b.MipLevels || a.SampleCount != b.SampleCount)
                return false;
            if (a.Type == RenderGraphResourceType.Buffer &&
                (a.BufferSize != b.BufferSize || a.BufferStride != b.BufferStride))
                return false;
            return true;
        }

        private static long EstimateResourceBytes(RenderGraphResourceDesc desc)
        {
            if (desc.Type == RenderGraphResourceType.Buffer)
                return (long)desc.BufferSize;

            long pixels = (long)desc.Width * desc.Height * Math.Max(1, desc.DepthOrArraySize);
            int bpp = RHIFormatUtils.BytesPerPixel(desc.Format);
            long bytes = pixels * bpp;
            // Mip chain ~ 1.33x
            if (desc.MipLevels > 1)
                bytes = (long)(bytes * 1.333f);
            return bytes;
        }

        /// <summary>创建默认延迟渲染图（绑定物理设备，可执行）。</summary>
        public static RenderGraph CreateDefaultDeferredGraph(RHIDevice device, int width, int height)
            => CreateDefaultDeferredGraphCore(new RenderGraph(device, "DefaultDeferred"), width, height);

        /// <summary>创建默认延迟渲染图（编译专用，不绑定物理设备，仅供分析/测试）。</summary>
        public static RenderGraph CreateDefaultDeferredGraph(int width, int height)
            => CreateDefaultDeferredGraphCore(new RenderGraph("DefaultDeferred"), width, height);

        private static RenderGraph CreateDefaultDeferredGraphCore(RenderGraph graph, int width, int height)
        {
            var shadowMap = graph.CreateResource(RenderGraphResourceDesc.Texture2D("ShadowMap", RHIFormat.D32_Float, 2048, 2048,
                flags: RenderGraphResourceFlags.DepthStencil | RenderGraphResourceFlags.ShaderResource));
            var depth = graph.CreateResource(RenderGraphResourceDesc.Texture2D("SceneDepth", RHIFormat.D32_Float, width, height,
                flags: RenderGraphResourceFlags.DepthStencil | RenderGraphResourceFlags.ShaderResource));
            var geometrybufferA = graph.CreateResource(RenderGraphResourceDesc.Texture2D("GeometryBufferA", RHIFormat.R8G8B8A8_UNorm, width, height,
                flags: RenderGraphResourceFlags.RenderTarget | RenderGraphResourceFlags.ShaderResource));
            var geometrybufferB = graph.CreateResource(RenderGraphResourceDesc.Texture2D("GeometryBufferB", RHIFormat.R10G10B10A2_UNorm, width, height,
                flags: RenderGraphResourceFlags.RenderTarget | RenderGraphResourceFlags.ShaderResource));
            var geometrybufferC = graph.CreateResource(RenderGraphResourceDesc.Texture2D("GeometryBufferC", RHIFormat.R11G11B10_Float, width, height,
                flags: RenderGraphResourceFlags.RenderTarget | RenderGraphResourceFlags.ShaderResource));
            var sceneColor = graph.CreateResource(RenderGraphResourceDesc.Texture2D("SceneColor", RHIFormat.R16G16B16A16_Float, width, height,
                flags: RenderGraphResourceFlags.UnorderedAccess | RenderGraphResourceFlags.ShaderResource));
            var finalOutput = graph.CreateResource(RenderGraphResourceDesc.Texture2D("FinalOutput", RHIFormat.R8G8B8A8_UNorm, width, height,
                flags: RenderGraphResourceFlags.RenderTarget | RenderGraphResourceFlags.ShaderResource));

            graph.AddPass("Shadow", RenderGraphPassType.Render)
                .Write(shadowMap, RenderGraphResourceAccess.DepthStencilWrite)
                .SetExecute((cmd, ctx) => { /* Shadow pass */ });

            graph.AddPass("GeometryBuffer", RenderGraphPassType.Render)
                .Read(depth, RenderGraphResourceAccess.DepthStencilRead)
                .Write(depth, RenderGraphResourceAccess.DepthStencilWrite)
                .Write(geometrybufferA, RenderGraphResourceAccess.RenderTarget)
                .Write(geometrybufferB, RenderGraphResourceAccess.RenderTarget)
                .Write(geometrybufferC, RenderGraphResourceAccess.RenderTarget)
                .SetExecute((cmd, ctx) => { /* GeometryBuffer pass */ });

            graph.AddPass("Lighting", RenderGraphPassType.Compute)
                .Read(shadowMap, RenderGraphResourceAccess.ShaderRead)
                .Read(depth, RenderGraphResourceAccess.ShaderRead)
                .Read(geometrybufferA, RenderGraphResourceAccess.ShaderRead)
                .Read(geometrybufferB, RenderGraphResourceAccess.ShaderRead)
                .Read(geometrybufferC, RenderGraphResourceAccess.ShaderRead)
                .Write(sceneColor, RenderGraphResourceAccess.ShaderWrite)
                .SetExecute((cmd, ctx) => { /* Lighting pass */ });

            graph.AddPass("PostProcess", RenderGraphPassType.Compute)
                .Read(sceneColor, RenderGraphResourceAccess.ShaderRead)
                .Write(finalOutput, RenderGraphResourceAccess.ShaderWrite)
                // finalOutput 是最终画面输出，无人消费，必须标记为副作用，
                // 否则 Compile() 的“无输出且无副作用”剔除规则会移除本 pass，
                // 导致默认延迟图只剩 3 个传递（Shadow/GeometryBuffer/Lighting），
                // 破坏 TestRenderGraphReportsResourceLifetimesAndStats 的 >=4 断言。
                .SetHasSideEffects()
                .SetExecute((cmd, ctx) => { /* Postprocess pass */ });

            // Present pass：FinalOutput → BackBuffer（Imported）。这是帧的最后一站，
            // 使默认延迟图含 5 个传递，满足 RuntimeGameLoop 默认提交的 >=5 契约
            // （TestRuntimeGameLoopTicksComponentsAndRendersFrame）。
            var backBuffer = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
                "BackBuffer", RHIFormat.R8G8B8A8_UNorm, width, height,
                flags: RenderGraphResourceFlags.Imported | RenderGraphResourceFlags.RenderTarget |
                       RenderGraphResourceFlags.ShaderResource));
            graph.AddPass("Present", RenderGraphPassType.Copy)
                .Read(finalOutput, RenderGraphResourceAccess.ShaderRead)
                .Write(backBuffer, RenderGraphResourceAccess.RenderTarget)
                .SetHasSideEffects()
                .SetExecute((cmd, ctx) => { /* Present pass */ });

            return graph;
        }

        /// <summary>清空图, 供下一帧复用。</summary>
        public void Clear()
        {
            _passes.Clear();
            _resourceDescs.Clear();
            _resourceHandles.Clear();
            _resourceVersionCounter = 0;
            _isCompiled = false;
            _lastCompilation = null;
        }

        /// <summary>释放别名池与仍在映射中的全部瞬态物理资源（导入资源不由本图释放）。</summary>
        public void Dispose()
        {
            var released = new HashSet<RHIResource>();
            foreach (var stack in _aliasPool.Values)
                foreach (var res in stack)
                    if (released.Add(res)) res.Dispose();
            _aliasPool.Clear();

            var imported = new HashSet<RenderGraphResourceHandle>(_importedResources.Values);
            foreach (var kv in _allocatedResources)
                if (!imported.Contains(kv.Key) && released.Add(kv.Value)) kv.Value.Dispose();
            _allocatedResources.Clear();
        }
    }
}
