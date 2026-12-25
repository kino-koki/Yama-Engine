// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json
// 真实装配入口：把目录里的每个组件类型接入编译集内的可调用链，而非仅存在于契约字符串里。
using System;
using System.Collections.Generic;
using YamaEngine.Bricks;
using YamaEngine.Diagnostics;

namespace YamaEngine.Bricks
{
    /// <summary>组件目录装配器：按语义名创建并登记预算，供场景/编辑器侧显式调用。</summary>
    public static class BrickCatalogWiring
    {
        public const int ComponentCount = 2400;
        public const int DomainCount = 12;
        public const int VariantCount = 10;

        /// <summary>按目录语义名创建组件；未知名返回 null（不抛异常、不反射）。</summary>
        public static BrickComponent? Create(string kind)
        {
            if (kind == null) return null;
            switch (kind)
            {
                case "BkTraPositionCompact": return new global::YamaEngine.Bricks.Transform.BkTraPositionCompact();
                case "BkTraPositionFast": return new global::YamaEngine.Bricks.Transform.BkTraPositionFast();
                case "BkTraPositionPooled": return new global::YamaEngine.Bricks.Transform.BkTraPositionPooled();
                case "BkTraPositionBatched": return new global::YamaEngine.Bricks.Transform.BkTraPositionBatched();
                case "BkTraPositionCached": return new global::YamaEngine.Bricks.Transform.BkTraPositionCached();
                case "BkTraPositionStreamed": return new global::YamaEngine.Bricks.Transform.BkTraPositionStreamed();
                case "BkTraPositionShared": return new global::YamaEngine.Bricks.Transform.BkTraPositionShared();
                case "BkTraPositionDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraPositionDeterministic();
                case "BkTraPositionIncremental": return new global::YamaEngine.Bricks.Transform.BkTraPositionIncremental();
                case "BkTraPositionVerified": return new global::YamaEngine.Bricks.Transform.BkTraPositionVerified();
                case "BkTraRotationCompact": return new global::YamaEngine.Bricks.Transform.BkTraRotationCompact();
                case "BkTraRotationFast": return new global::YamaEngine.Bricks.Transform.BkTraRotationFast();
                case "BkTraRotationPooled": return new global::YamaEngine.Bricks.Transform.BkTraRotationPooled();
                case "BkTraRotationBatched": return new global::YamaEngine.Bricks.Transform.BkTraRotationBatched();
                case "BkTraRotationCached": return new global::YamaEngine.Bricks.Transform.BkTraRotationCached();
                case "BkTraRotationStreamed": return new global::YamaEngine.Bricks.Transform.BkTraRotationStreamed();
                case "BkTraRotationShared": return new global::YamaEngine.Bricks.Transform.BkTraRotationShared();
                case "BkTraRotationDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraRotationDeterministic();
                case "BkTraRotationIncremental": return new global::YamaEngine.Bricks.Transform.BkTraRotationIncremental();
                case "BkTraRotationVerified": return new global::YamaEngine.Bricks.Transform.BkTraRotationVerified();
                case "BkTraScaleCompact": return new global::YamaEngine.Bricks.Transform.BkTraScaleCompact();
                case "BkTraScaleFast": return new global::YamaEngine.Bricks.Transform.BkTraScaleFast();
                case "BkTraScalePooled": return new global::YamaEngine.Bricks.Transform.BkTraScalePooled();
                case "BkTraScaleBatched": return new global::YamaEngine.Bricks.Transform.BkTraScaleBatched();
                case "BkTraScaleCached": return new global::YamaEngine.Bricks.Transform.BkTraScaleCached();
                case "BkTraScaleStreamed": return new global::YamaEngine.Bricks.Transform.BkTraScaleStreamed();
                case "BkTraScaleShared": return new global::YamaEngine.Bricks.Transform.BkTraScaleShared();
                case "BkTraScaleDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraScaleDeterministic();
                case "BkTraScaleIncremental": return new global::YamaEngine.Bricks.Transform.BkTraScaleIncremental();
                case "BkTraScaleVerified": return new global::YamaEngine.Bricks.Transform.BkTraScaleVerified();
                case "BkTraPivotCompact": return new global::YamaEngine.Bricks.Transform.BkTraPivotCompact();
                case "BkTraPivotFast": return new global::YamaEngine.Bricks.Transform.BkTraPivotFast();
                case "BkTraPivotPooled": return new global::YamaEngine.Bricks.Transform.BkTraPivotPooled();
                case "BkTraPivotBatched": return new global::YamaEngine.Bricks.Transform.BkTraPivotBatched();
                case "BkTraPivotCached": return new global::YamaEngine.Bricks.Transform.BkTraPivotCached();
                case "BkTraPivotStreamed": return new global::YamaEngine.Bricks.Transform.BkTraPivotStreamed();
                case "BkTraPivotShared": return new global::YamaEngine.Bricks.Transform.BkTraPivotShared();
                case "BkTraPivotDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraPivotDeterministic();
                case "BkTraPivotIncremental": return new global::YamaEngine.Bricks.Transform.BkTraPivotIncremental();
                case "BkTraPivotVerified": return new global::YamaEngine.Bricks.Transform.BkTraPivotVerified();
                case "BkTraAnchorCompact": return new global::YamaEngine.Bricks.Transform.BkTraAnchorCompact();
                case "BkTraAnchorFast": return new global::YamaEngine.Bricks.Transform.BkTraAnchorFast();
                case "BkTraAnchorPooled": return new global::YamaEngine.Bricks.Transform.BkTraAnchorPooled();
                case "BkTraAnchorBatched": return new global::YamaEngine.Bricks.Transform.BkTraAnchorBatched();
                case "BkTraAnchorCached": return new global::YamaEngine.Bricks.Transform.BkTraAnchorCached();
                case "BkTraAnchorStreamed": return new global::YamaEngine.Bricks.Transform.BkTraAnchorStreamed();
                case "BkTraAnchorShared": return new global::YamaEngine.Bricks.Transform.BkTraAnchorShared();
                case "BkTraAnchorDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraAnchorDeterministic();
                case "BkTraAnchorIncremental": return new global::YamaEngine.Bricks.Transform.BkTraAnchorIncremental();
                case "BkTraAnchorVerified": return new global::YamaEngine.Bricks.Transform.BkTraAnchorVerified();
                case "BkTraOffsetCompact": return new global::YamaEngine.Bricks.Transform.BkTraOffsetCompact();
                case "BkTraOffsetFast": return new global::YamaEngine.Bricks.Transform.BkTraOffsetFast();
                case "BkTraOffsetPooled": return new global::YamaEngine.Bricks.Transform.BkTraOffsetPooled();
                case "BkTraOffsetBatched": return new global::YamaEngine.Bricks.Transform.BkTraOffsetBatched();
                case "BkTraOffsetCached": return new global::YamaEngine.Bricks.Transform.BkTraOffsetCached();
                case "BkTraOffsetStreamed": return new global::YamaEngine.Bricks.Transform.BkTraOffsetStreamed();
                case "BkTraOffsetShared": return new global::YamaEngine.Bricks.Transform.BkTraOffsetShared();
                case "BkTraOffsetDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraOffsetDeterministic();
                case "BkTraOffsetIncremental": return new global::YamaEngine.Bricks.Transform.BkTraOffsetIncremental();
                case "BkTraOffsetVerified": return new global::YamaEngine.Bricks.Transform.BkTraOffsetVerified();
                case "BkTraSkewCompact": return new global::YamaEngine.Bricks.Transform.BkTraSkewCompact();
                case "BkTraSkewFast": return new global::YamaEngine.Bricks.Transform.BkTraSkewFast();
                case "BkTraSkewPooled": return new global::YamaEngine.Bricks.Transform.BkTraSkewPooled();
                case "BkTraSkewBatched": return new global::YamaEngine.Bricks.Transform.BkTraSkewBatched();
                case "BkTraSkewCached": return new global::YamaEngine.Bricks.Transform.BkTraSkewCached();
                case "BkTraSkewStreamed": return new global::YamaEngine.Bricks.Transform.BkTraSkewStreamed();
                case "BkTraSkewShared": return new global::YamaEngine.Bricks.Transform.BkTraSkewShared();
                case "BkTraSkewDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraSkewDeterministic();
                case "BkTraSkewIncremental": return new global::YamaEngine.Bricks.Transform.BkTraSkewIncremental();
                case "BkTraSkewVerified": return new global::YamaEngine.Bricks.Transform.BkTraSkewVerified();
                case "BkTraShearCompact": return new global::YamaEngine.Bricks.Transform.BkTraShearCompact();
                case "BkTraShearFast": return new global::YamaEngine.Bricks.Transform.BkTraShearFast();
                case "BkTraShearPooled": return new global::YamaEngine.Bricks.Transform.BkTraShearPooled();
                case "BkTraShearBatched": return new global::YamaEngine.Bricks.Transform.BkTraShearBatched();
                case "BkTraShearCached": return new global::YamaEngine.Bricks.Transform.BkTraShearCached();
                case "BkTraShearStreamed": return new global::YamaEngine.Bricks.Transform.BkTraShearStreamed();
                case "BkTraShearShared": return new global::YamaEngine.Bricks.Transform.BkTraShearShared();
                case "BkTraShearDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraShearDeterministic();
                case "BkTraShearIncremental": return new global::YamaEngine.Bricks.Transform.BkTraShearIncremental();
                case "BkTraShearVerified": return new global::YamaEngine.Bricks.Transform.BkTraShearVerified();
                case "BkTraDepthCompact": return new global::YamaEngine.Bricks.Transform.BkTraDepthCompact();
                case "BkTraDepthFast": return new global::YamaEngine.Bricks.Transform.BkTraDepthFast();
                case "BkTraDepthPooled": return new global::YamaEngine.Bricks.Transform.BkTraDepthPooled();
                case "BkTraDepthBatched": return new global::YamaEngine.Bricks.Transform.BkTraDepthBatched();
                case "BkTraDepthCached": return new global::YamaEngine.Bricks.Transform.BkTraDepthCached();
                case "BkTraDepthStreamed": return new global::YamaEngine.Bricks.Transform.BkTraDepthStreamed();
                case "BkTraDepthShared": return new global::YamaEngine.Bricks.Transform.BkTraDepthShared();
                case "BkTraDepthDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraDepthDeterministic();
                case "BkTraDepthIncremental": return new global::YamaEngine.Bricks.Transform.BkTraDepthIncremental();
                case "BkTraDepthVerified": return new global::YamaEngine.Bricks.Transform.BkTraDepthVerified();
                case "BkTraLayerCompact": return new global::YamaEngine.Bricks.Transform.BkTraLayerCompact();
                case "BkTraLayerFast": return new global::YamaEngine.Bricks.Transform.BkTraLayerFast();
                case "BkTraLayerPooled": return new global::YamaEngine.Bricks.Transform.BkTraLayerPooled();
                case "BkTraLayerBatched": return new global::YamaEngine.Bricks.Transform.BkTraLayerBatched();
                case "BkTraLayerCached": return new global::YamaEngine.Bricks.Transform.BkTraLayerCached();
                case "BkTraLayerStreamed": return new global::YamaEngine.Bricks.Transform.BkTraLayerStreamed();
                case "BkTraLayerShared": return new global::YamaEngine.Bricks.Transform.BkTraLayerShared();
                case "BkTraLayerDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraLayerDeterministic();
                case "BkTraLayerIncremental": return new global::YamaEngine.Bricks.Transform.BkTraLayerIncremental();
                case "BkTraLayerVerified": return new global::YamaEngine.Bricks.Transform.BkTraLayerVerified();
                case "BkTraSnapCompact": return new global::YamaEngine.Bricks.Transform.BkTraSnapCompact();
                case "BkTraSnapFast": return new global::YamaEngine.Bricks.Transform.BkTraSnapFast();
                case "BkTraSnapPooled": return new global::YamaEngine.Bricks.Transform.BkTraSnapPooled();
                case "BkTraSnapBatched": return new global::YamaEngine.Bricks.Transform.BkTraSnapBatched();
                case "BkTraSnapCached": return new global::YamaEngine.Bricks.Transform.BkTraSnapCached();
                case "BkTraSnapStreamed": return new global::YamaEngine.Bricks.Transform.BkTraSnapStreamed();
                case "BkTraSnapShared": return new global::YamaEngine.Bricks.Transform.BkTraSnapShared();
                case "BkTraSnapDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraSnapDeterministic();
                case "BkTraSnapIncremental": return new global::YamaEngine.Bricks.Transform.BkTraSnapIncremental();
                case "BkTraSnapVerified": return new global::YamaEngine.Bricks.Transform.BkTraSnapVerified();
                case "BkTraGridCompact": return new global::YamaEngine.Bricks.Transform.BkTraGridCompact();
                case "BkTraGridFast": return new global::YamaEngine.Bricks.Transform.BkTraGridFast();
                case "BkTraGridPooled": return new global::YamaEngine.Bricks.Transform.BkTraGridPooled();
                case "BkTraGridBatched": return new global::YamaEngine.Bricks.Transform.BkTraGridBatched();
                case "BkTraGridCached": return new global::YamaEngine.Bricks.Transform.BkTraGridCached();
                case "BkTraGridStreamed": return new global::YamaEngine.Bricks.Transform.BkTraGridStreamed();
                case "BkTraGridShared": return new global::YamaEngine.Bricks.Transform.BkTraGridShared();
                case "BkTraGridDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraGridDeterministic();
                case "BkTraGridIncremental": return new global::YamaEngine.Bricks.Transform.BkTraGridIncremental();
                case "BkTraGridVerified": return new global::YamaEngine.Bricks.Transform.BkTraGridVerified();
                case "BkTraBoundsCompact": return new global::YamaEngine.Bricks.Transform.BkTraBoundsCompact();
                case "BkTraBoundsFast": return new global::YamaEngine.Bricks.Transform.BkTraBoundsFast();
                case "BkTraBoundsPooled": return new global::YamaEngine.Bricks.Transform.BkTraBoundsPooled();
                case "BkTraBoundsBatched": return new global::YamaEngine.Bricks.Transform.BkTraBoundsBatched();
                case "BkTraBoundsCached": return new global::YamaEngine.Bricks.Transform.BkTraBoundsCached();
                case "BkTraBoundsStreamed": return new global::YamaEngine.Bricks.Transform.BkTraBoundsStreamed();
                case "BkTraBoundsShared": return new global::YamaEngine.Bricks.Transform.BkTraBoundsShared();
                case "BkTraBoundsDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraBoundsDeterministic();
                case "BkTraBoundsIncremental": return new global::YamaEngine.Bricks.Transform.BkTraBoundsIncremental();
                case "BkTraBoundsVerified": return new global::YamaEngine.Bricks.Transform.BkTraBoundsVerified();
                case "BkTraExtentCompact": return new global::YamaEngine.Bricks.Transform.BkTraExtentCompact();
                case "BkTraExtentFast": return new global::YamaEngine.Bricks.Transform.BkTraExtentFast();
                case "BkTraExtentPooled": return new global::YamaEngine.Bricks.Transform.BkTraExtentPooled();
                case "BkTraExtentBatched": return new global::YamaEngine.Bricks.Transform.BkTraExtentBatched();
                case "BkTraExtentCached": return new global::YamaEngine.Bricks.Transform.BkTraExtentCached();
                case "BkTraExtentStreamed": return new global::YamaEngine.Bricks.Transform.BkTraExtentStreamed();
                case "BkTraExtentShared": return new global::YamaEngine.Bricks.Transform.BkTraExtentShared();
                case "BkTraExtentDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraExtentDeterministic();
                case "BkTraExtentIncremental": return new global::YamaEngine.Bricks.Transform.BkTraExtentIncremental();
                case "BkTraExtentVerified": return new global::YamaEngine.Bricks.Transform.BkTraExtentVerified();
                case "BkTraOriginCompact": return new global::YamaEngine.Bricks.Transform.BkTraOriginCompact();
                case "BkTraOriginFast": return new global::YamaEngine.Bricks.Transform.BkTraOriginFast();
                case "BkTraOriginPooled": return new global::YamaEngine.Bricks.Transform.BkTraOriginPooled();
                case "BkTraOriginBatched": return new global::YamaEngine.Bricks.Transform.BkTraOriginBatched();
                case "BkTraOriginCached": return new global::YamaEngine.Bricks.Transform.BkTraOriginCached();
                case "BkTraOriginStreamed": return new global::YamaEngine.Bricks.Transform.BkTraOriginStreamed();
                case "BkTraOriginShared": return new global::YamaEngine.Bricks.Transform.BkTraOriginShared();
                case "BkTraOriginDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraOriginDeterministic();
                case "BkTraOriginIncremental": return new global::YamaEngine.Bricks.Transform.BkTraOriginIncremental();
                case "BkTraOriginVerified": return new global::YamaEngine.Bricks.Transform.BkTraOriginVerified();
                case "BkTraTiltCompact": return new global::YamaEngine.Bricks.Transform.BkTraTiltCompact();
                case "BkTraTiltFast": return new global::YamaEngine.Bricks.Transform.BkTraTiltFast();
                case "BkTraTiltPooled": return new global::YamaEngine.Bricks.Transform.BkTraTiltPooled();
                case "BkTraTiltBatched": return new global::YamaEngine.Bricks.Transform.BkTraTiltBatched();
                case "BkTraTiltCached": return new global::YamaEngine.Bricks.Transform.BkTraTiltCached();
                case "BkTraTiltStreamed": return new global::YamaEngine.Bricks.Transform.BkTraTiltStreamed();
                case "BkTraTiltShared": return new global::YamaEngine.Bricks.Transform.BkTraTiltShared();
                case "BkTraTiltDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraTiltDeterministic();
                case "BkTraTiltIncremental": return new global::YamaEngine.Bricks.Transform.BkTraTiltIncremental();
                case "BkTraTiltVerified": return new global::YamaEngine.Bricks.Transform.BkTraTiltVerified();
                case "BkTraTwistCompact": return new global::YamaEngine.Bricks.Transform.BkTraTwistCompact();
                case "BkTraTwistFast": return new global::YamaEngine.Bricks.Transform.BkTraTwistFast();
                case "BkTraTwistPooled": return new global::YamaEngine.Bricks.Transform.BkTraTwistPooled();
                case "BkTraTwistBatched": return new global::YamaEngine.Bricks.Transform.BkTraTwistBatched();
                case "BkTraTwistCached": return new global::YamaEngine.Bricks.Transform.BkTraTwistCached();
                case "BkTraTwistStreamed": return new global::YamaEngine.Bricks.Transform.BkTraTwistStreamed();
                case "BkTraTwistShared": return new global::YamaEngine.Bricks.Transform.BkTraTwistShared();
                case "BkTraTwistDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraTwistDeterministic();
                case "BkTraTwistIncremental": return new global::YamaEngine.Bricks.Transform.BkTraTwistIncremental();
                case "BkTraTwistVerified": return new global::YamaEngine.Bricks.Transform.BkTraTwistVerified();
                case "BkTraBendCompact": return new global::YamaEngine.Bricks.Transform.BkTraBendCompact();
                case "BkTraBendFast": return new global::YamaEngine.Bricks.Transform.BkTraBendFast();
                case "BkTraBendPooled": return new global::YamaEngine.Bricks.Transform.BkTraBendPooled();
                case "BkTraBendBatched": return new global::YamaEngine.Bricks.Transform.BkTraBendBatched();
                case "BkTraBendCached": return new global::YamaEngine.Bricks.Transform.BkTraBendCached();
                case "BkTraBendStreamed": return new global::YamaEngine.Bricks.Transform.BkTraBendStreamed();
                case "BkTraBendShared": return new global::YamaEngine.Bricks.Transform.BkTraBendShared();
                case "BkTraBendDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraBendDeterministic();
                case "BkTraBendIncremental": return new global::YamaEngine.Bricks.Transform.BkTraBendIncremental();
                case "BkTraBendVerified": return new global::YamaEngine.Bricks.Transform.BkTraBendVerified();
                case "BkTraWarpCompact": return new global::YamaEngine.Bricks.Transform.BkTraWarpCompact();
                case "BkTraWarpFast": return new global::YamaEngine.Bricks.Transform.BkTraWarpFast();
                case "BkTraWarpPooled": return new global::YamaEngine.Bricks.Transform.BkTraWarpPooled();
                case "BkTraWarpBatched": return new global::YamaEngine.Bricks.Transform.BkTraWarpBatched();
                case "BkTraWarpCached": return new global::YamaEngine.Bricks.Transform.BkTraWarpCached();
                case "BkTraWarpStreamed": return new global::YamaEngine.Bricks.Transform.BkTraWarpStreamed();
                case "BkTraWarpShared": return new global::YamaEngine.Bricks.Transform.BkTraWarpShared();
                case "BkTraWarpDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraWarpDeterministic();
                case "BkTraWarpIncremental": return new global::YamaEngine.Bricks.Transform.BkTraWarpIncremental();
                case "BkTraWarpVerified": return new global::YamaEngine.Bricks.Transform.BkTraWarpVerified();
                case "BkTraFollowCompact": return new global::YamaEngine.Bricks.Transform.BkTraFollowCompact();
                case "BkTraFollowFast": return new global::YamaEngine.Bricks.Transform.BkTraFollowFast();
                case "BkTraFollowPooled": return new global::YamaEngine.Bricks.Transform.BkTraFollowPooled();
                case "BkTraFollowBatched": return new global::YamaEngine.Bricks.Transform.BkTraFollowBatched();
                case "BkTraFollowCached": return new global::YamaEngine.Bricks.Transform.BkTraFollowCached();
                case "BkTraFollowStreamed": return new global::YamaEngine.Bricks.Transform.BkTraFollowStreamed();
                case "BkTraFollowShared": return new global::YamaEngine.Bricks.Transform.BkTraFollowShared();
                case "BkTraFollowDeterministic": return new global::YamaEngine.Bricks.Transform.BkTraFollowDeterministic();
                case "BkTraFollowIncremental": return new global::YamaEngine.Bricks.Transform.BkTraFollowIncremental();
                case "BkTraFollowVerified": return new global::YamaEngine.Bricks.Transform.BkTraFollowVerified();
                case "BkRenMeshCompact": return new global::YamaEngine.Bricks.Rendering.BkRenMeshCompact();
                case "BkRenMeshFast": return new global::YamaEngine.Bricks.Rendering.BkRenMeshFast();
                case "BkRenMeshPooled": return new global::YamaEngine.Bricks.Rendering.BkRenMeshPooled();
                case "BkRenMeshBatched": return new global::YamaEngine.Bricks.Rendering.BkRenMeshBatched();
                case "BkRenMeshCached": return new global::YamaEngine.Bricks.Rendering.BkRenMeshCached();
                case "BkRenMeshStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenMeshStreamed();
                case "BkRenMeshShared": return new global::YamaEngine.Bricks.Rendering.BkRenMeshShared();
                case "BkRenMeshDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenMeshDeterministic();
                case "BkRenMeshIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenMeshIncremental();
                case "BkRenMeshVerified": return new global::YamaEngine.Bricks.Rendering.BkRenMeshVerified();
                case "BkRenMaterialCompact": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialCompact();
                case "BkRenMaterialFast": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialFast();
                case "BkRenMaterialPooled": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialPooled();
                case "BkRenMaterialBatched": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialBatched();
                case "BkRenMaterialCached": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialCached();
                case "BkRenMaterialStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialStreamed();
                case "BkRenMaterialShared": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialShared();
                case "BkRenMaterialDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic();
                case "BkRenMaterialIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialIncremental();
                case "BkRenMaterialVerified": return new global::YamaEngine.Bricks.Rendering.BkRenMaterialVerified();
                case "BkRenShaderCompact": return new global::YamaEngine.Bricks.Rendering.BkRenShaderCompact();
                case "BkRenShaderFast": return new global::YamaEngine.Bricks.Rendering.BkRenShaderFast();
                case "BkRenShaderPooled": return new global::YamaEngine.Bricks.Rendering.BkRenShaderPooled();
                case "BkRenShaderBatched": return new global::YamaEngine.Bricks.Rendering.BkRenShaderBatched();
                case "BkRenShaderCached": return new global::YamaEngine.Bricks.Rendering.BkRenShaderCached();
                case "BkRenShaderStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenShaderStreamed();
                case "BkRenShaderShared": return new global::YamaEngine.Bricks.Rendering.BkRenShaderShared();
                case "BkRenShaderDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenShaderDeterministic();
                case "BkRenShaderIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenShaderIncremental();
                case "BkRenShaderVerified": return new global::YamaEngine.Bricks.Rendering.BkRenShaderVerified();
                case "BkRenTextureCompact": return new global::YamaEngine.Bricks.Rendering.BkRenTextureCompact();
                case "BkRenTextureFast": return new global::YamaEngine.Bricks.Rendering.BkRenTextureFast();
                case "BkRenTexturePooled": return new global::YamaEngine.Bricks.Rendering.BkRenTexturePooled();
                case "BkRenTextureBatched": return new global::YamaEngine.Bricks.Rendering.BkRenTextureBatched();
                case "BkRenTextureCached": return new global::YamaEngine.Bricks.Rendering.BkRenTextureCached();
                case "BkRenTextureStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenTextureStreamed();
                case "BkRenTextureShared": return new global::YamaEngine.Bricks.Rendering.BkRenTextureShared();
                case "BkRenTextureDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenTextureDeterministic();
                case "BkRenTextureIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenTextureIncremental();
                case "BkRenTextureVerified": return new global::YamaEngine.Bricks.Rendering.BkRenTextureVerified();
                case "BkRenCullingCompact": return new global::YamaEngine.Bricks.Rendering.BkRenCullingCompact();
                case "BkRenCullingFast": return new global::YamaEngine.Bricks.Rendering.BkRenCullingFast();
                case "BkRenCullingPooled": return new global::YamaEngine.Bricks.Rendering.BkRenCullingPooled();
                case "BkRenCullingBatched": return new global::YamaEngine.Bricks.Rendering.BkRenCullingBatched();
                case "BkRenCullingCached": return new global::YamaEngine.Bricks.Rendering.BkRenCullingCached();
                case "BkRenCullingStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenCullingStreamed();
                case "BkRenCullingShared": return new global::YamaEngine.Bricks.Rendering.BkRenCullingShared();
                case "BkRenCullingDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenCullingDeterministic();
                case "BkRenCullingIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenCullingIncremental();
                case "BkRenCullingVerified": return new global::YamaEngine.Bricks.Rendering.BkRenCullingVerified();
                case "BkRenLightmapCompact": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapCompact();
                case "BkRenLightmapFast": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapFast();
                case "BkRenLightmapPooled": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapPooled();
                case "BkRenLightmapBatched": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapBatched();
                case "BkRenLightmapCached": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapCached();
                case "BkRenLightmapStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapStreamed();
                case "BkRenLightmapShared": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapShared();
                case "BkRenLightmapDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic();
                case "BkRenLightmapIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapIncremental();
                case "BkRenLightmapVerified": return new global::YamaEngine.Bricks.Rendering.BkRenLightmapVerified();
                case "BkRenShadowCompact": return new global::YamaEngine.Bricks.Rendering.BkRenShadowCompact();
                case "BkRenShadowFast": return new global::YamaEngine.Bricks.Rendering.BkRenShadowFast();
                case "BkRenShadowPooled": return new global::YamaEngine.Bricks.Rendering.BkRenShadowPooled();
                case "BkRenShadowBatched": return new global::YamaEngine.Bricks.Rendering.BkRenShadowBatched();
                case "BkRenShadowCached": return new global::YamaEngine.Bricks.Rendering.BkRenShadowCached();
                case "BkRenShadowStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenShadowStreamed();
                case "BkRenShadowShared": return new global::YamaEngine.Bricks.Rendering.BkRenShadowShared();
                case "BkRenShadowDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenShadowDeterministic();
                case "BkRenShadowIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenShadowIncremental();
                case "BkRenShadowVerified": return new global::YamaEngine.Bricks.Rendering.BkRenShadowVerified();
                case "BkRenReflectionCompact": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionCompact();
                case "BkRenReflectionFast": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionFast();
                case "BkRenReflectionPooled": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionPooled();
                case "BkRenReflectionBatched": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionBatched();
                case "BkRenReflectionCached": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionCached();
                case "BkRenReflectionStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionStreamed();
                case "BkRenReflectionShared": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionShared();
                case "BkRenReflectionDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic();
                case "BkRenReflectionIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionIncremental();
                case "BkRenReflectionVerified": return new global::YamaEngine.Bricks.Rendering.BkRenReflectionVerified();
                case "BkRenFogVolumeCompact": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact();
                case "BkRenFogVolumeFast": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeFast();
                case "BkRenFogVolumePooled": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumePooled();
                case "BkRenFogVolumeBatched": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched();
                case "BkRenFogVolumeCached": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeCached();
                case "BkRenFogVolumeStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed();
                case "BkRenFogVolumeShared": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeShared();
                case "BkRenFogVolumeDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic();
                case "BkRenFogVolumeIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental();
                case "BkRenFogVolumeVerified": return new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified();
                case "BkRenDecalCompact": return new global::YamaEngine.Bricks.Rendering.BkRenDecalCompact();
                case "BkRenDecalFast": return new global::YamaEngine.Bricks.Rendering.BkRenDecalFast();
                case "BkRenDecalPooled": return new global::YamaEngine.Bricks.Rendering.BkRenDecalPooled();
                case "BkRenDecalBatched": return new global::YamaEngine.Bricks.Rendering.BkRenDecalBatched();
                case "BkRenDecalCached": return new global::YamaEngine.Bricks.Rendering.BkRenDecalCached();
                case "BkRenDecalStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenDecalStreamed();
                case "BkRenDecalShared": return new global::YamaEngine.Bricks.Rendering.BkRenDecalShared();
                case "BkRenDecalDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenDecalDeterministic();
                case "BkRenDecalIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenDecalIncremental();
                case "BkRenDecalVerified": return new global::YamaEngine.Bricks.Rendering.BkRenDecalVerified();
                case "BkRenSpriteCompact": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteCompact();
                case "BkRenSpriteFast": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteFast();
                case "BkRenSpritePooled": return new global::YamaEngine.Bricks.Rendering.BkRenSpritePooled();
                case "BkRenSpriteBatched": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteBatched();
                case "BkRenSpriteCached": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteCached();
                case "BkRenSpriteStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteStreamed();
                case "BkRenSpriteShared": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteShared();
                case "BkRenSpriteDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic();
                case "BkRenSpriteIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteIncremental();
                case "BkRenSpriteVerified": return new global::YamaEngine.Bricks.Rendering.BkRenSpriteVerified();
                case "BkRenSplatCompact": return new global::YamaEngine.Bricks.Rendering.BkRenSplatCompact();
                case "BkRenSplatFast": return new global::YamaEngine.Bricks.Rendering.BkRenSplatFast();
                case "BkRenSplatPooled": return new global::YamaEngine.Bricks.Rendering.BkRenSplatPooled();
                case "BkRenSplatBatched": return new global::YamaEngine.Bricks.Rendering.BkRenSplatBatched();
                case "BkRenSplatCached": return new global::YamaEngine.Bricks.Rendering.BkRenSplatCached();
                case "BkRenSplatStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenSplatStreamed();
                case "BkRenSplatShared": return new global::YamaEngine.Bricks.Rendering.BkRenSplatShared();
                case "BkRenSplatDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenSplatDeterministic();
                case "BkRenSplatIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenSplatIncremental();
                case "BkRenSplatVerified": return new global::YamaEngine.Bricks.Rendering.BkRenSplatVerified();
                case "BkRenLodCompact": return new global::YamaEngine.Bricks.Rendering.BkRenLodCompact();
                case "BkRenLodFast": return new global::YamaEngine.Bricks.Rendering.BkRenLodFast();
                case "BkRenLodPooled": return new global::YamaEngine.Bricks.Rendering.BkRenLodPooled();
                case "BkRenLodBatched": return new global::YamaEngine.Bricks.Rendering.BkRenLodBatched();
                case "BkRenLodCached": return new global::YamaEngine.Bricks.Rendering.BkRenLodCached();
                case "BkRenLodStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenLodStreamed();
                case "BkRenLodShared": return new global::YamaEngine.Bricks.Rendering.BkRenLodShared();
                case "BkRenLodDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenLodDeterministic();
                case "BkRenLodIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenLodIncremental();
                case "BkRenLodVerified": return new global::YamaEngine.Bricks.Rendering.BkRenLodVerified();
                case "BkRenOcclusionCompact": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionCompact();
                case "BkRenOcclusionFast": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionFast();
                case "BkRenOcclusionPooled": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionPooled();
                case "BkRenOcclusionBatched": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionBatched();
                case "BkRenOcclusionCached": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionCached();
                case "BkRenOcclusionStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed();
                case "BkRenOcclusionShared": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionShared();
                case "BkRenOcclusionDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic();
                case "BkRenOcclusionIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental();
                case "BkRenOcclusionVerified": return new global::YamaEngine.Bricks.Rendering.BkRenOcclusionVerified();
                case "BkRenTessellationCompact": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationCompact();
                case "BkRenTessellationFast": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationFast();
                case "BkRenTessellationPooled": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationPooled();
                case "BkRenTessellationBatched": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationBatched();
                case "BkRenTessellationCached": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationCached();
                case "BkRenTessellationStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationStreamed();
                case "BkRenTessellationShared": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationShared();
                case "BkRenTessellationDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic();
                case "BkRenTessellationIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationIncremental();
                case "BkRenTessellationVerified": return new global::YamaEngine.Bricks.Rendering.BkRenTessellationVerified();
                case "BkRenBillboardCompact": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardCompact();
                case "BkRenBillboardFast": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardFast();
                case "BkRenBillboardPooled": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardPooled();
                case "BkRenBillboardBatched": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardBatched();
                case "BkRenBillboardCached": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardCached();
                case "BkRenBillboardStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardStreamed();
                case "BkRenBillboardShared": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardShared();
                case "BkRenBillboardDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic();
                case "BkRenBillboardIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardIncremental();
                case "BkRenBillboardVerified": return new global::YamaEngine.Bricks.Rendering.BkRenBillboardVerified();
                case "BkRenTrailCompact": return new global::YamaEngine.Bricks.Rendering.BkRenTrailCompact();
                case "BkRenTrailFast": return new global::YamaEngine.Bricks.Rendering.BkRenTrailFast();
                case "BkRenTrailPooled": return new global::YamaEngine.Bricks.Rendering.BkRenTrailPooled();
                case "BkRenTrailBatched": return new global::YamaEngine.Bricks.Rendering.BkRenTrailBatched();
                case "BkRenTrailCached": return new global::YamaEngine.Bricks.Rendering.BkRenTrailCached();
                case "BkRenTrailStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenTrailStreamed();
                case "BkRenTrailShared": return new global::YamaEngine.Bricks.Rendering.BkRenTrailShared();
                case "BkRenTrailDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenTrailDeterministic();
                case "BkRenTrailIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenTrailIncremental();
                case "BkRenTrailVerified": return new global::YamaEngine.Bricks.Rendering.BkRenTrailVerified();
                case "BkRenOutlineCompact": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineCompact();
                case "BkRenOutlineFast": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineFast();
                case "BkRenOutlinePooled": return new global::YamaEngine.Bricks.Rendering.BkRenOutlinePooled();
                case "BkRenOutlineBatched": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineBatched();
                case "BkRenOutlineCached": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineCached();
                case "BkRenOutlineStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineStreamed();
                case "BkRenOutlineShared": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineShared();
                case "BkRenOutlineDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic();
                case "BkRenOutlineIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineIncremental();
                case "BkRenOutlineVerified": return new global::YamaEngine.Bricks.Rendering.BkRenOutlineVerified();
                case "BkRenTransparencyCompact": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyCompact();
                case "BkRenTransparencyFast": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyFast();
                case "BkRenTransparencyPooled": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyPooled();
                case "BkRenTransparencyBatched": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyBatched();
                case "BkRenTransparencyCached": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyCached();
                case "BkRenTransparencyStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed();
                case "BkRenTransparencyShared": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyShared();
                case "BkRenTransparencyDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic();
                case "BkRenTransparencyIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental();
                case "BkRenTransparencyVerified": return new global::YamaEngine.Bricks.Rendering.BkRenTransparencyVerified();
                case "BkRenTonemapCompact": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapCompact();
                case "BkRenTonemapFast": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapFast();
                case "BkRenTonemapPooled": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapPooled();
                case "BkRenTonemapBatched": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapBatched();
                case "BkRenTonemapCached": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapCached();
                case "BkRenTonemapStreamed": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapStreamed();
                case "BkRenTonemapShared": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapShared();
                case "BkRenTonemapDeterministic": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic();
                case "BkRenTonemapIncremental": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapIncremental();
                case "BkRenTonemapVerified": return new global::YamaEngine.Bricks.Rendering.BkRenTonemapVerified();
                case "BkPhyRigidBodyCompact": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact();
                case "BkPhyRigidBodyFast": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyFast();
                case "BkPhyRigidBodyPooled": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled();
                case "BkPhyRigidBodyBatched": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched();
                case "BkPhyRigidBodyCached": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyCached();
                case "BkPhyRigidBodyStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed();
                case "BkPhyRigidBodyShared": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyShared();
                case "BkPhyRigidBodyDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic();
                case "BkPhyRigidBodyIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental();
                case "BkPhyRigidBodyVerified": return new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified();
                case "BkPhyColliderCompact": return new global::YamaEngine.Bricks.Physics.BkPhyColliderCompact();
                case "BkPhyColliderFast": return new global::YamaEngine.Bricks.Physics.BkPhyColliderFast();
                case "BkPhyColliderPooled": return new global::YamaEngine.Bricks.Physics.BkPhyColliderPooled();
                case "BkPhyColliderBatched": return new global::YamaEngine.Bricks.Physics.BkPhyColliderBatched();
                case "BkPhyColliderCached": return new global::YamaEngine.Bricks.Physics.BkPhyColliderCached();
                case "BkPhyColliderStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyColliderStreamed();
                case "BkPhyColliderShared": return new global::YamaEngine.Bricks.Physics.BkPhyColliderShared();
                case "BkPhyColliderDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyColliderDeterministic();
                case "BkPhyColliderIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyColliderIncremental();
                case "BkPhyColliderVerified": return new global::YamaEngine.Bricks.Physics.BkPhyColliderVerified();
                case "BkPhyJointCompact": return new global::YamaEngine.Bricks.Physics.BkPhyJointCompact();
                case "BkPhyJointFast": return new global::YamaEngine.Bricks.Physics.BkPhyJointFast();
                case "BkPhyJointPooled": return new global::YamaEngine.Bricks.Physics.BkPhyJointPooled();
                case "BkPhyJointBatched": return new global::YamaEngine.Bricks.Physics.BkPhyJointBatched();
                case "BkPhyJointCached": return new global::YamaEngine.Bricks.Physics.BkPhyJointCached();
                case "BkPhyJointStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyJointStreamed();
                case "BkPhyJointShared": return new global::YamaEngine.Bricks.Physics.BkPhyJointShared();
                case "BkPhyJointDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyJointDeterministic();
                case "BkPhyJointIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyJointIncremental();
                case "BkPhyJointVerified": return new global::YamaEngine.Bricks.Physics.BkPhyJointVerified();
                case "BkPhySpringCompact": return new global::YamaEngine.Bricks.Physics.BkPhySpringCompact();
                case "BkPhySpringFast": return new global::YamaEngine.Bricks.Physics.BkPhySpringFast();
                case "BkPhySpringPooled": return new global::YamaEngine.Bricks.Physics.BkPhySpringPooled();
                case "BkPhySpringBatched": return new global::YamaEngine.Bricks.Physics.BkPhySpringBatched();
                case "BkPhySpringCached": return new global::YamaEngine.Bricks.Physics.BkPhySpringCached();
                case "BkPhySpringStreamed": return new global::YamaEngine.Bricks.Physics.BkPhySpringStreamed();
                case "BkPhySpringShared": return new global::YamaEngine.Bricks.Physics.BkPhySpringShared();
                case "BkPhySpringDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhySpringDeterministic();
                case "BkPhySpringIncremental": return new global::YamaEngine.Bricks.Physics.BkPhySpringIncremental();
                case "BkPhySpringVerified": return new global::YamaEngine.Bricks.Physics.BkPhySpringVerified();
                case "BkPhyDamperCompact": return new global::YamaEngine.Bricks.Physics.BkPhyDamperCompact();
                case "BkPhyDamperFast": return new global::YamaEngine.Bricks.Physics.BkPhyDamperFast();
                case "BkPhyDamperPooled": return new global::YamaEngine.Bricks.Physics.BkPhyDamperPooled();
                case "BkPhyDamperBatched": return new global::YamaEngine.Bricks.Physics.BkPhyDamperBatched();
                case "BkPhyDamperCached": return new global::YamaEngine.Bricks.Physics.BkPhyDamperCached();
                case "BkPhyDamperStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyDamperStreamed();
                case "BkPhyDamperShared": return new global::YamaEngine.Bricks.Physics.BkPhyDamperShared();
                case "BkPhyDamperDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyDamperDeterministic();
                case "BkPhyDamperIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyDamperIncremental();
                case "BkPhyDamperVerified": return new global::YamaEngine.Bricks.Physics.BkPhyDamperVerified();
                case "BkPhyFrictionCompact": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionCompact();
                case "BkPhyFrictionFast": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionFast();
                case "BkPhyFrictionPooled": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionPooled();
                case "BkPhyFrictionBatched": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionBatched();
                case "BkPhyFrictionCached": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionCached();
                case "BkPhyFrictionStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionStreamed();
                case "BkPhyFrictionShared": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionShared();
                case "BkPhyFrictionDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic();
                case "BkPhyFrictionIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionIncremental();
                case "BkPhyFrictionVerified": return new global::YamaEngine.Bricks.Physics.BkPhyFrictionVerified();
                case "BkPhyRestitutionCompact": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionCompact();
                case "BkPhyRestitutionFast": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionFast();
                case "BkPhyRestitutionPooled": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionPooled();
                case "BkPhyRestitutionBatched": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionBatched();
                case "BkPhyRestitutionCached": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionCached();
                case "BkPhyRestitutionStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed();
                case "BkPhyRestitutionShared": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionShared();
                case "BkPhyRestitutionDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic();
                case "BkPhyRestitutionIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental();
                case "BkPhyRestitutionVerified": return new global::YamaEngine.Bricks.Physics.BkPhyRestitutionVerified();
                case "BkPhyMassCompact": return new global::YamaEngine.Bricks.Physics.BkPhyMassCompact();
                case "BkPhyMassFast": return new global::YamaEngine.Bricks.Physics.BkPhyMassFast();
                case "BkPhyMassPooled": return new global::YamaEngine.Bricks.Physics.BkPhyMassPooled();
                case "BkPhyMassBatched": return new global::YamaEngine.Bricks.Physics.BkPhyMassBatched();
                case "BkPhyMassCached": return new global::YamaEngine.Bricks.Physics.BkPhyMassCached();
                case "BkPhyMassStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyMassStreamed();
                case "BkPhyMassShared": return new global::YamaEngine.Bricks.Physics.BkPhyMassShared();
                case "BkPhyMassDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyMassDeterministic();
                case "BkPhyMassIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyMassIncremental();
                case "BkPhyMassVerified": return new global::YamaEngine.Bricks.Physics.BkPhyMassVerified();
                case "BkPhyInertiaCompact": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaCompact();
                case "BkPhyInertiaFast": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaFast();
                case "BkPhyInertiaPooled": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaPooled();
                case "BkPhyInertiaBatched": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaBatched();
                case "BkPhyInertiaCached": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaCached();
                case "BkPhyInertiaStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaStreamed();
                case "BkPhyInertiaShared": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaShared();
                case "BkPhyInertiaDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic();
                case "BkPhyInertiaIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaIncremental();
                case "BkPhyInertiaVerified": return new global::YamaEngine.Bricks.Physics.BkPhyInertiaVerified();
                case "BkPhyConstraintCompact": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintCompact();
                case "BkPhyConstraintFast": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintFast();
                case "BkPhyConstraintPooled": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintPooled();
                case "BkPhyConstraintBatched": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintBatched();
                case "BkPhyConstraintCached": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintCached();
                case "BkPhyConstraintStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintStreamed();
                case "BkPhyConstraintShared": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintShared();
                case "BkPhyConstraintDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic();
                case "BkPhyConstraintIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintIncremental();
                case "BkPhyConstraintVerified": return new global::YamaEngine.Bricks.Physics.BkPhyConstraintVerified();
                case "BkPhyTriggerCompact": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerCompact();
                case "BkPhyTriggerFast": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerFast();
                case "BkPhyTriggerPooled": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerPooled();
                case "BkPhyTriggerBatched": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerBatched();
                case "BkPhyTriggerCached": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerCached();
                case "BkPhyTriggerStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerStreamed();
                case "BkPhyTriggerShared": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerShared();
                case "BkPhyTriggerDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic();
                case "BkPhyTriggerIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerIncremental();
                case "BkPhyTriggerVerified": return new global::YamaEngine.Bricks.Physics.BkPhyTriggerVerified();
                case "BkPhyRaycastCompact": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastCompact();
                case "BkPhyRaycastFast": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastFast();
                case "BkPhyRaycastPooled": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastPooled();
                case "BkPhyRaycastBatched": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastBatched();
                case "BkPhyRaycastCached": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastCached();
                case "BkPhyRaycastStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastStreamed();
                case "BkPhyRaycastShared": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastShared();
                case "BkPhyRaycastDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic();
                case "BkPhyRaycastIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastIncremental();
                case "BkPhyRaycastVerified": return new global::YamaEngine.Bricks.Physics.BkPhyRaycastVerified();
                case "BkPhyBuoyancyCompact": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact();
                case "BkPhyBuoyancyFast": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyFast();
                case "BkPhyBuoyancyPooled": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled();
                case "BkPhyBuoyancyBatched": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched();
                case "BkPhyBuoyancyCached": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyCached();
                case "BkPhyBuoyancyStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed();
                case "BkPhyBuoyancyShared": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyShared();
                case "BkPhyBuoyancyDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic();
                case "BkPhyBuoyancyIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental();
                case "BkPhyBuoyancyVerified": return new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified();
                case "BkPhySoftBodyCompact": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyCompact();
                case "BkPhySoftBodyFast": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyFast();
                case "BkPhySoftBodyPooled": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyPooled();
                case "BkPhySoftBodyBatched": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyBatched();
                case "BkPhySoftBodyCached": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyCached();
                case "BkPhySoftBodyStreamed": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed();
                case "BkPhySoftBodyShared": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyShared();
                case "BkPhySoftBodyDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic();
                case "BkPhySoftBodyIncremental": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental();
                case "BkPhySoftBodyVerified": return new global::YamaEngine.Bricks.Physics.BkPhySoftBodyVerified();
                case "BkPhyClothCompact": return new global::YamaEngine.Bricks.Physics.BkPhyClothCompact();
                case "BkPhyClothFast": return new global::YamaEngine.Bricks.Physics.BkPhyClothFast();
                case "BkPhyClothPooled": return new global::YamaEngine.Bricks.Physics.BkPhyClothPooled();
                case "BkPhyClothBatched": return new global::YamaEngine.Bricks.Physics.BkPhyClothBatched();
                case "BkPhyClothCached": return new global::YamaEngine.Bricks.Physics.BkPhyClothCached();
                case "BkPhyClothStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyClothStreamed();
                case "BkPhyClothShared": return new global::YamaEngine.Bricks.Physics.BkPhyClothShared();
                case "BkPhyClothDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyClothDeterministic();
                case "BkPhyClothIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyClothIncremental();
                case "BkPhyClothVerified": return new global::YamaEngine.Bricks.Physics.BkPhyClothVerified();
                case "BkPhyFluidCompact": return new global::YamaEngine.Bricks.Physics.BkPhyFluidCompact();
                case "BkPhyFluidFast": return new global::YamaEngine.Bricks.Physics.BkPhyFluidFast();
                case "BkPhyFluidPooled": return new global::YamaEngine.Bricks.Physics.BkPhyFluidPooled();
                case "BkPhyFluidBatched": return new global::YamaEngine.Bricks.Physics.BkPhyFluidBatched();
                case "BkPhyFluidCached": return new global::YamaEngine.Bricks.Physics.BkPhyFluidCached();
                case "BkPhyFluidStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyFluidStreamed();
                case "BkPhyFluidShared": return new global::YamaEngine.Bricks.Physics.BkPhyFluidShared();
                case "BkPhyFluidDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyFluidDeterministic();
                case "BkPhyFluidIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyFluidIncremental();
                case "BkPhyFluidVerified": return new global::YamaEngine.Bricks.Physics.BkPhyFluidVerified();
                case "BkPhyContactCompact": return new global::YamaEngine.Bricks.Physics.BkPhyContactCompact();
                case "BkPhyContactFast": return new global::YamaEngine.Bricks.Physics.BkPhyContactFast();
                case "BkPhyContactPooled": return new global::YamaEngine.Bricks.Physics.BkPhyContactPooled();
                case "BkPhyContactBatched": return new global::YamaEngine.Bricks.Physics.BkPhyContactBatched();
                case "BkPhyContactCached": return new global::YamaEngine.Bricks.Physics.BkPhyContactCached();
                case "BkPhyContactStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyContactStreamed();
                case "BkPhyContactShared": return new global::YamaEngine.Bricks.Physics.BkPhyContactShared();
                case "BkPhyContactDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyContactDeterministic();
                case "BkPhyContactIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyContactIncremental();
                case "BkPhyContactVerified": return new global::YamaEngine.Bricks.Physics.BkPhyContactVerified();
                case "BkPhySolverCompact": return new global::YamaEngine.Bricks.Physics.BkPhySolverCompact();
                case "BkPhySolverFast": return new global::YamaEngine.Bricks.Physics.BkPhySolverFast();
                case "BkPhySolverPooled": return new global::YamaEngine.Bricks.Physics.BkPhySolverPooled();
                case "BkPhySolverBatched": return new global::YamaEngine.Bricks.Physics.BkPhySolverBatched();
                case "BkPhySolverCached": return new global::YamaEngine.Bricks.Physics.BkPhySolverCached();
                case "BkPhySolverStreamed": return new global::YamaEngine.Bricks.Physics.BkPhySolverStreamed();
                case "BkPhySolverShared": return new global::YamaEngine.Bricks.Physics.BkPhySolverShared();
                case "BkPhySolverDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhySolverDeterministic();
                case "BkPhySolverIncremental": return new global::YamaEngine.Bricks.Physics.BkPhySolverIncremental();
                case "BkPhySolverVerified": return new global::YamaEngine.Bricks.Physics.BkPhySolverVerified();
                case "BkPhyBroadphaseCompact": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact();
                case "BkPhyBroadphaseFast": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseFast();
                case "BkPhyBroadphasePooled": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphasePooled();
                case "BkPhyBroadphaseBatched": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched();
                case "BkPhyBroadphaseCached": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseCached();
                case "BkPhyBroadphaseStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed();
                case "BkPhyBroadphaseShared": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseShared();
                case "BkPhyBroadphaseDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic();
                case "BkPhyBroadphaseIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental();
                case "BkPhyBroadphaseVerified": return new global::YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified();
                case "BkPhyMotorCompact": return new global::YamaEngine.Bricks.Physics.BkPhyMotorCompact();
                case "BkPhyMotorFast": return new global::YamaEngine.Bricks.Physics.BkPhyMotorFast();
                case "BkPhyMotorPooled": return new global::YamaEngine.Bricks.Physics.BkPhyMotorPooled();
                case "BkPhyMotorBatched": return new global::YamaEngine.Bricks.Physics.BkPhyMotorBatched();
                case "BkPhyMotorCached": return new global::YamaEngine.Bricks.Physics.BkPhyMotorCached();
                case "BkPhyMotorStreamed": return new global::YamaEngine.Bricks.Physics.BkPhyMotorStreamed();
                case "BkPhyMotorShared": return new global::YamaEngine.Bricks.Physics.BkPhyMotorShared();
                case "BkPhyMotorDeterministic": return new global::YamaEngine.Bricks.Physics.BkPhyMotorDeterministic();
                case "BkPhyMotorIncremental": return new global::YamaEngine.Bricks.Physics.BkPhyMotorIncremental();
                case "BkPhyMotorVerified": return new global::YamaEngine.Bricks.Physics.BkPhyMotorVerified();
                case "BkAudSourceCompact": return new global::YamaEngine.Bricks.Audio.BkAudSourceCompact();
                case "BkAudSourceFast": return new global::YamaEngine.Bricks.Audio.BkAudSourceFast();
                case "BkAudSourcePooled": return new global::YamaEngine.Bricks.Audio.BkAudSourcePooled();
                case "BkAudSourceBatched": return new global::YamaEngine.Bricks.Audio.BkAudSourceBatched();
                case "BkAudSourceCached": return new global::YamaEngine.Bricks.Audio.BkAudSourceCached();
                case "BkAudSourceStreamed": return new global::YamaEngine.Bricks.Audio.BkAudSourceStreamed();
                case "BkAudSourceShared": return new global::YamaEngine.Bricks.Audio.BkAudSourceShared();
                case "BkAudSourceDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudSourceDeterministic();
                case "BkAudSourceIncremental": return new global::YamaEngine.Bricks.Audio.BkAudSourceIncremental();
                case "BkAudSourceVerified": return new global::YamaEngine.Bricks.Audio.BkAudSourceVerified();
                case "BkAudListenerCompact": return new global::YamaEngine.Bricks.Audio.BkAudListenerCompact();
                case "BkAudListenerFast": return new global::YamaEngine.Bricks.Audio.BkAudListenerFast();
                case "BkAudListenerPooled": return new global::YamaEngine.Bricks.Audio.BkAudListenerPooled();
                case "BkAudListenerBatched": return new global::YamaEngine.Bricks.Audio.BkAudListenerBatched();
                case "BkAudListenerCached": return new global::YamaEngine.Bricks.Audio.BkAudListenerCached();
                case "BkAudListenerStreamed": return new global::YamaEngine.Bricks.Audio.BkAudListenerStreamed();
                case "BkAudListenerShared": return new global::YamaEngine.Bricks.Audio.BkAudListenerShared();
                case "BkAudListenerDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudListenerDeterministic();
                case "BkAudListenerIncremental": return new global::YamaEngine.Bricks.Audio.BkAudListenerIncremental();
                case "BkAudListenerVerified": return new global::YamaEngine.Bricks.Audio.BkAudListenerVerified();
                case "BkAudMixerCompact": return new global::YamaEngine.Bricks.Audio.BkAudMixerCompact();
                case "BkAudMixerFast": return new global::YamaEngine.Bricks.Audio.BkAudMixerFast();
                case "BkAudMixerPooled": return new global::YamaEngine.Bricks.Audio.BkAudMixerPooled();
                case "BkAudMixerBatched": return new global::YamaEngine.Bricks.Audio.BkAudMixerBatched();
                case "BkAudMixerCached": return new global::YamaEngine.Bricks.Audio.BkAudMixerCached();
                case "BkAudMixerStreamed": return new global::YamaEngine.Bricks.Audio.BkAudMixerStreamed();
                case "BkAudMixerShared": return new global::YamaEngine.Bricks.Audio.BkAudMixerShared();
                case "BkAudMixerDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudMixerDeterministic();
                case "BkAudMixerIncremental": return new global::YamaEngine.Bricks.Audio.BkAudMixerIncremental();
                case "BkAudMixerVerified": return new global::YamaEngine.Bricks.Audio.BkAudMixerVerified();
                case "BkAudBusCompact": return new global::YamaEngine.Bricks.Audio.BkAudBusCompact();
                case "BkAudBusFast": return new global::YamaEngine.Bricks.Audio.BkAudBusFast();
                case "BkAudBusPooled": return new global::YamaEngine.Bricks.Audio.BkAudBusPooled();
                case "BkAudBusBatched": return new global::YamaEngine.Bricks.Audio.BkAudBusBatched();
                case "BkAudBusCached": return new global::YamaEngine.Bricks.Audio.BkAudBusCached();
                case "BkAudBusStreamed": return new global::YamaEngine.Bricks.Audio.BkAudBusStreamed();
                case "BkAudBusShared": return new global::YamaEngine.Bricks.Audio.BkAudBusShared();
                case "BkAudBusDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudBusDeterministic();
                case "BkAudBusIncremental": return new global::YamaEngine.Bricks.Audio.BkAudBusIncremental();
                case "BkAudBusVerified": return new global::YamaEngine.Bricks.Audio.BkAudBusVerified();
                case "BkAudFilterCompact": return new global::YamaEngine.Bricks.Audio.BkAudFilterCompact();
                case "BkAudFilterFast": return new global::YamaEngine.Bricks.Audio.BkAudFilterFast();
                case "BkAudFilterPooled": return new global::YamaEngine.Bricks.Audio.BkAudFilterPooled();
                case "BkAudFilterBatched": return new global::YamaEngine.Bricks.Audio.BkAudFilterBatched();
                case "BkAudFilterCached": return new global::YamaEngine.Bricks.Audio.BkAudFilterCached();
                case "BkAudFilterStreamed": return new global::YamaEngine.Bricks.Audio.BkAudFilterStreamed();
                case "BkAudFilterShared": return new global::YamaEngine.Bricks.Audio.BkAudFilterShared();
                case "BkAudFilterDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudFilterDeterministic();
                case "BkAudFilterIncremental": return new global::YamaEngine.Bricks.Audio.BkAudFilterIncremental();
                case "BkAudFilterVerified": return new global::YamaEngine.Bricks.Audio.BkAudFilterVerified();
                case "BkAudReverbCompact": return new global::YamaEngine.Bricks.Audio.BkAudReverbCompact();
                case "BkAudReverbFast": return new global::YamaEngine.Bricks.Audio.BkAudReverbFast();
                case "BkAudReverbPooled": return new global::YamaEngine.Bricks.Audio.BkAudReverbPooled();
                case "BkAudReverbBatched": return new global::YamaEngine.Bricks.Audio.BkAudReverbBatched();
                case "BkAudReverbCached": return new global::YamaEngine.Bricks.Audio.BkAudReverbCached();
                case "BkAudReverbStreamed": return new global::YamaEngine.Bricks.Audio.BkAudReverbStreamed();
                case "BkAudReverbShared": return new global::YamaEngine.Bricks.Audio.BkAudReverbShared();
                case "BkAudReverbDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudReverbDeterministic();
                case "BkAudReverbIncremental": return new global::YamaEngine.Bricks.Audio.BkAudReverbIncremental();
                case "BkAudReverbVerified": return new global::YamaEngine.Bricks.Audio.BkAudReverbVerified();
                case "BkAudEchoCompact": return new global::YamaEngine.Bricks.Audio.BkAudEchoCompact();
                case "BkAudEchoFast": return new global::YamaEngine.Bricks.Audio.BkAudEchoFast();
                case "BkAudEchoPooled": return new global::YamaEngine.Bricks.Audio.BkAudEchoPooled();
                case "BkAudEchoBatched": return new global::YamaEngine.Bricks.Audio.BkAudEchoBatched();
                case "BkAudEchoCached": return new global::YamaEngine.Bricks.Audio.BkAudEchoCached();
                case "BkAudEchoStreamed": return new global::YamaEngine.Bricks.Audio.BkAudEchoStreamed();
                case "BkAudEchoShared": return new global::YamaEngine.Bricks.Audio.BkAudEchoShared();
                case "BkAudEchoDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudEchoDeterministic();
                case "BkAudEchoIncremental": return new global::YamaEngine.Bricks.Audio.BkAudEchoIncremental();
                case "BkAudEchoVerified": return new global::YamaEngine.Bricks.Audio.BkAudEchoVerified();
                case "BkAudCompressorCompact": return new global::YamaEngine.Bricks.Audio.BkAudCompressorCompact();
                case "BkAudCompressorFast": return new global::YamaEngine.Bricks.Audio.BkAudCompressorFast();
                case "BkAudCompressorPooled": return new global::YamaEngine.Bricks.Audio.BkAudCompressorPooled();
                case "BkAudCompressorBatched": return new global::YamaEngine.Bricks.Audio.BkAudCompressorBatched();
                case "BkAudCompressorCached": return new global::YamaEngine.Bricks.Audio.BkAudCompressorCached();
                case "BkAudCompressorStreamed": return new global::YamaEngine.Bricks.Audio.BkAudCompressorStreamed();
                case "BkAudCompressorShared": return new global::YamaEngine.Bricks.Audio.BkAudCompressorShared();
                case "BkAudCompressorDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudCompressorDeterministic();
                case "BkAudCompressorIncremental": return new global::YamaEngine.Bricks.Audio.BkAudCompressorIncremental();
                case "BkAudCompressorVerified": return new global::YamaEngine.Bricks.Audio.BkAudCompressorVerified();
                case "BkAudLimiterCompact": return new global::YamaEngine.Bricks.Audio.BkAudLimiterCompact();
                case "BkAudLimiterFast": return new global::YamaEngine.Bricks.Audio.BkAudLimiterFast();
                case "BkAudLimiterPooled": return new global::YamaEngine.Bricks.Audio.BkAudLimiterPooled();
                case "BkAudLimiterBatched": return new global::YamaEngine.Bricks.Audio.BkAudLimiterBatched();
                case "BkAudLimiterCached": return new global::YamaEngine.Bricks.Audio.BkAudLimiterCached();
                case "BkAudLimiterStreamed": return new global::YamaEngine.Bricks.Audio.BkAudLimiterStreamed();
                case "BkAudLimiterShared": return new global::YamaEngine.Bricks.Audio.BkAudLimiterShared();
                case "BkAudLimiterDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudLimiterDeterministic();
                case "BkAudLimiterIncremental": return new global::YamaEngine.Bricks.Audio.BkAudLimiterIncremental();
                case "BkAudLimiterVerified": return new global::YamaEngine.Bricks.Audio.BkAudLimiterVerified();
                case "BkAudSpatialCompact": return new global::YamaEngine.Bricks.Audio.BkAudSpatialCompact();
                case "BkAudSpatialFast": return new global::YamaEngine.Bricks.Audio.BkAudSpatialFast();
                case "BkAudSpatialPooled": return new global::YamaEngine.Bricks.Audio.BkAudSpatialPooled();
                case "BkAudSpatialBatched": return new global::YamaEngine.Bricks.Audio.BkAudSpatialBatched();
                case "BkAudSpatialCached": return new global::YamaEngine.Bricks.Audio.BkAudSpatialCached();
                case "BkAudSpatialStreamed": return new global::YamaEngine.Bricks.Audio.BkAudSpatialStreamed();
                case "BkAudSpatialShared": return new global::YamaEngine.Bricks.Audio.BkAudSpatialShared();
                case "BkAudSpatialDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudSpatialDeterministic();
                case "BkAudSpatialIncremental": return new global::YamaEngine.Bricks.Audio.BkAudSpatialIncremental();
                case "BkAudSpatialVerified": return new global::YamaEngine.Bricks.Audio.BkAudSpatialVerified();
                case "BkAudOcclusionCompact": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionCompact();
                case "BkAudOcclusionFast": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionFast();
                case "BkAudOcclusionPooled": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionPooled();
                case "BkAudOcclusionBatched": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionBatched();
                case "BkAudOcclusionCached": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionCached();
                case "BkAudOcclusionStreamed": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionStreamed();
                case "BkAudOcclusionShared": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionShared();
                case "BkAudOcclusionDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionDeterministic();
                case "BkAudOcclusionIncremental": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionIncremental();
                case "BkAudOcclusionVerified": return new global::YamaEngine.Bricks.Audio.BkAudOcclusionVerified();
                case "BkAudDopplerCompact": return new global::YamaEngine.Bricks.Audio.BkAudDopplerCompact();
                case "BkAudDopplerFast": return new global::YamaEngine.Bricks.Audio.BkAudDopplerFast();
                case "BkAudDopplerPooled": return new global::YamaEngine.Bricks.Audio.BkAudDopplerPooled();
                case "BkAudDopplerBatched": return new global::YamaEngine.Bricks.Audio.BkAudDopplerBatched();
                case "BkAudDopplerCached": return new global::YamaEngine.Bricks.Audio.BkAudDopplerCached();
                case "BkAudDopplerStreamed": return new global::YamaEngine.Bricks.Audio.BkAudDopplerStreamed();
                case "BkAudDopplerShared": return new global::YamaEngine.Bricks.Audio.BkAudDopplerShared();
                case "BkAudDopplerDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudDopplerDeterministic();
                case "BkAudDopplerIncremental": return new global::YamaEngine.Bricks.Audio.BkAudDopplerIncremental();
                case "BkAudDopplerVerified": return new global::YamaEngine.Bricks.Audio.BkAudDopplerVerified();
                case "BkAudAttenuationCompact": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationCompact();
                case "BkAudAttenuationFast": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationFast();
                case "BkAudAttenuationPooled": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationPooled();
                case "BkAudAttenuationBatched": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationBatched();
                case "BkAudAttenuationCached": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationCached();
                case "BkAudAttenuationStreamed": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationStreamed();
                case "BkAudAttenuationShared": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationShared();
                case "BkAudAttenuationDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationDeterministic();
                case "BkAudAttenuationIncremental": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationIncremental();
                case "BkAudAttenuationVerified": return new global::YamaEngine.Bricks.Audio.BkAudAttenuationVerified();
                case "BkAudStreamCompact": return new global::YamaEngine.Bricks.Audio.BkAudStreamCompact();
                case "BkAudStreamFast": return new global::YamaEngine.Bricks.Audio.BkAudStreamFast();
                case "BkAudStreamPooled": return new global::YamaEngine.Bricks.Audio.BkAudStreamPooled();
                case "BkAudStreamBatched": return new global::YamaEngine.Bricks.Audio.BkAudStreamBatched();
                case "BkAudStreamCached": return new global::YamaEngine.Bricks.Audio.BkAudStreamCached();
                case "BkAudStreamStreamed": return new global::YamaEngine.Bricks.Audio.BkAudStreamStreamed();
                case "BkAudStreamShared": return new global::YamaEngine.Bricks.Audio.BkAudStreamShared();
                case "BkAudStreamDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudStreamDeterministic();
                case "BkAudStreamIncremental": return new global::YamaEngine.Bricks.Audio.BkAudStreamIncremental();
                case "BkAudStreamVerified": return new global::YamaEngine.Bricks.Audio.BkAudStreamVerified();
                case "BkAudClipCompact": return new global::YamaEngine.Bricks.Audio.BkAudClipCompact();
                case "BkAudClipFast": return new global::YamaEngine.Bricks.Audio.BkAudClipFast();
                case "BkAudClipPooled": return new global::YamaEngine.Bricks.Audio.BkAudClipPooled();
                case "BkAudClipBatched": return new global::YamaEngine.Bricks.Audio.BkAudClipBatched();
                case "BkAudClipCached": return new global::YamaEngine.Bricks.Audio.BkAudClipCached();
                case "BkAudClipStreamed": return new global::YamaEngine.Bricks.Audio.BkAudClipStreamed();
                case "BkAudClipShared": return new global::YamaEngine.Bricks.Audio.BkAudClipShared();
                case "BkAudClipDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudClipDeterministic();
                case "BkAudClipIncremental": return new global::YamaEngine.Bricks.Audio.BkAudClipIncremental();
                case "BkAudClipVerified": return new global::YamaEngine.Bricks.Audio.BkAudClipVerified();
                case "BkAudVoiceCompact": return new global::YamaEngine.Bricks.Audio.BkAudVoiceCompact();
                case "BkAudVoiceFast": return new global::YamaEngine.Bricks.Audio.BkAudVoiceFast();
                case "BkAudVoicePooled": return new global::YamaEngine.Bricks.Audio.BkAudVoicePooled();
                case "BkAudVoiceBatched": return new global::YamaEngine.Bricks.Audio.BkAudVoiceBatched();
                case "BkAudVoiceCached": return new global::YamaEngine.Bricks.Audio.BkAudVoiceCached();
                case "BkAudVoiceStreamed": return new global::YamaEngine.Bricks.Audio.BkAudVoiceStreamed();
                case "BkAudVoiceShared": return new global::YamaEngine.Bricks.Audio.BkAudVoiceShared();
                case "BkAudVoiceDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudVoiceDeterministic();
                case "BkAudVoiceIncremental": return new global::YamaEngine.Bricks.Audio.BkAudVoiceIncremental();
                case "BkAudVoiceVerified": return new global::YamaEngine.Bricks.Audio.BkAudVoiceVerified();
                case "BkAudGroupCompact": return new global::YamaEngine.Bricks.Audio.BkAudGroupCompact();
                case "BkAudGroupFast": return new global::YamaEngine.Bricks.Audio.BkAudGroupFast();
                case "BkAudGroupPooled": return new global::YamaEngine.Bricks.Audio.BkAudGroupPooled();
                case "BkAudGroupBatched": return new global::YamaEngine.Bricks.Audio.BkAudGroupBatched();
                case "BkAudGroupCached": return new global::YamaEngine.Bricks.Audio.BkAudGroupCached();
                case "BkAudGroupStreamed": return new global::YamaEngine.Bricks.Audio.BkAudGroupStreamed();
                case "BkAudGroupShared": return new global::YamaEngine.Bricks.Audio.BkAudGroupShared();
                case "BkAudGroupDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudGroupDeterministic();
                case "BkAudGroupIncremental": return new global::YamaEngine.Bricks.Audio.BkAudGroupIncremental();
                case "BkAudGroupVerified": return new global::YamaEngine.Bricks.Audio.BkAudGroupVerified();
                case "BkAudSnapshotCompact": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotCompact();
                case "BkAudSnapshotFast": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotFast();
                case "BkAudSnapshotPooled": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotPooled();
                case "BkAudSnapshotBatched": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotBatched();
                case "BkAudSnapshotCached": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotCached();
                case "BkAudSnapshotStreamed": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotStreamed();
                case "BkAudSnapshotShared": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotShared();
                case "BkAudSnapshotDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotDeterministic();
                case "BkAudSnapshotIncremental": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotIncremental();
                case "BkAudSnapshotVerified": return new global::YamaEngine.Bricks.Audio.BkAudSnapshotVerified();
                case "BkAudPanningCompact": return new global::YamaEngine.Bricks.Audio.BkAudPanningCompact();
                case "BkAudPanningFast": return new global::YamaEngine.Bricks.Audio.BkAudPanningFast();
                case "BkAudPanningPooled": return new global::YamaEngine.Bricks.Audio.BkAudPanningPooled();
                case "BkAudPanningBatched": return new global::YamaEngine.Bricks.Audio.BkAudPanningBatched();
                case "BkAudPanningCached": return new global::YamaEngine.Bricks.Audio.BkAudPanningCached();
                case "BkAudPanningStreamed": return new global::YamaEngine.Bricks.Audio.BkAudPanningStreamed();
                case "BkAudPanningShared": return new global::YamaEngine.Bricks.Audio.BkAudPanningShared();
                case "BkAudPanningDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudPanningDeterministic();
                case "BkAudPanningIncremental": return new global::YamaEngine.Bricks.Audio.BkAudPanningIncremental();
                case "BkAudPanningVerified": return new global::YamaEngine.Bricks.Audio.BkAudPanningVerified();
                case "BkAudGainCompact": return new global::YamaEngine.Bricks.Audio.BkAudGainCompact();
                case "BkAudGainFast": return new global::YamaEngine.Bricks.Audio.BkAudGainFast();
                case "BkAudGainPooled": return new global::YamaEngine.Bricks.Audio.BkAudGainPooled();
                case "BkAudGainBatched": return new global::YamaEngine.Bricks.Audio.BkAudGainBatched();
                case "BkAudGainCached": return new global::YamaEngine.Bricks.Audio.BkAudGainCached();
                case "BkAudGainStreamed": return new global::YamaEngine.Bricks.Audio.BkAudGainStreamed();
                case "BkAudGainShared": return new global::YamaEngine.Bricks.Audio.BkAudGainShared();
                case "BkAudGainDeterministic": return new global::YamaEngine.Bricks.Audio.BkAudGainDeterministic();
                case "BkAudGainIncremental": return new global::YamaEngine.Bricks.Audio.BkAudGainIncremental();
                case "BkAudGainVerified": return new global::YamaEngine.Bricks.Audio.BkAudGainVerified();
                case "BkAIxBehaviorCompact": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorCompact();
                case "BkAIxBehaviorFast": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorFast();
                case "BkAIxBehaviorPooled": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorPooled();
                case "BkAIxBehaviorBatched": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorBatched();
                case "BkAIxBehaviorCached": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorCached();
                case "BkAIxBehaviorStreamed": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorStreamed();
                case "BkAIxBehaviorShared": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorShared();
                case "BkAIxBehaviorDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorDeterministic();
                case "BkAIxBehaviorIncremental": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorIncremental();
                case "BkAIxBehaviorVerified": return new global::YamaEngine.Bricks.AI.BkAIxBehaviorVerified();
                case "BkAIxNavigatorCompact": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorCompact();
                case "BkAIxNavigatorFast": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorFast();
                case "BkAIxNavigatorPooled": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorPooled();
                case "BkAIxNavigatorBatched": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorBatched();
                case "BkAIxNavigatorCached": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorCached();
                case "BkAIxNavigatorStreamed": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorStreamed();
                case "BkAIxNavigatorShared": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorShared();
                case "BkAIxNavigatorDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorDeterministic();
                case "BkAIxNavigatorIncremental": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorIncremental();
                case "BkAIxNavigatorVerified": return new global::YamaEngine.Bricks.AI.BkAIxNavigatorVerified();
                case "BkAIxPerceptionCompact": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionCompact();
                case "BkAIxPerceptionFast": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionFast();
                case "BkAIxPerceptionPooled": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionPooled();
                case "BkAIxPerceptionBatched": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionBatched();
                case "BkAIxPerceptionCached": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionCached();
                case "BkAIxPerceptionStreamed": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionStreamed();
                case "BkAIxPerceptionShared": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionShared();
                case "BkAIxPerceptionDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionDeterministic();
                case "BkAIxPerceptionIncremental": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionIncremental();
                case "BkAIxPerceptionVerified": return new global::YamaEngine.Bricks.AI.BkAIxPerceptionVerified();
                case "BkAIxMemoryCompact": return new global::YamaEngine.Bricks.AI.BkAIxMemoryCompact();
                case "BkAIxMemoryFast": return new global::YamaEngine.Bricks.AI.BkAIxMemoryFast();
                case "BkAIxMemoryPooled": return new global::YamaEngine.Bricks.AI.BkAIxMemoryPooled();
                case "BkAIxMemoryBatched": return new global::YamaEngine.Bricks.AI.BkAIxMemoryBatched();
                case "BkAIxMemoryCached": return new global::YamaEngine.Bricks.AI.BkAIxMemoryCached();
                case "BkAIxMemoryStreamed": return new global::YamaEngine.Bricks.AI.BkAIxMemoryStreamed();
                case "BkAIxMemoryShared": return new global::YamaEngine.Bricks.AI.BkAIxMemoryShared();
                case "BkAIxMemoryDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxMemoryDeterministic();
                case "BkAIxMemoryIncremental": return new global::YamaEngine.Bricks.AI.BkAIxMemoryIncremental();
                case "BkAIxMemoryVerified": return new global::YamaEngine.Bricks.AI.BkAIxMemoryVerified();
                case "BkAIxGoalCompact": return new global::YamaEngine.Bricks.AI.BkAIxGoalCompact();
                case "BkAIxGoalFast": return new global::YamaEngine.Bricks.AI.BkAIxGoalFast();
                case "BkAIxGoalPooled": return new global::YamaEngine.Bricks.AI.BkAIxGoalPooled();
                case "BkAIxGoalBatched": return new global::YamaEngine.Bricks.AI.BkAIxGoalBatched();
                case "BkAIxGoalCached": return new global::YamaEngine.Bricks.AI.BkAIxGoalCached();
                case "BkAIxGoalStreamed": return new global::YamaEngine.Bricks.AI.BkAIxGoalStreamed();
                case "BkAIxGoalShared": return new global::YamaEngine.Bricks.AI.BkAIxGoalShared();
                case "BkAIxGoalDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxGoalDeterministic();
                case "BkAIxGoalIncremental": return new global::YamaEngine.Bricks.AI.BkAIxGoalIncremental();
                case "BkAIxGoalVerified": return new global::YamaEngine.Bricks.AI.BkAIxGoalVerified();
                case "BkAIxPlannerCompact": return new global::YamaEngine.Bricks.AI.BkAIxPlannerCompact();
                case "BkAIxPlannerFast": return new global::YamaEngine.Bricks.AI.BkAIxPlannerFast();
                case "BkAIxPlannerPooled": return new global::YamaEngine.Bricks.AI.BkAIxPlannerPooled();
                case "BkAIxPlannerBatched": return new global::YamaEngine.Bricks.AI.BkAIxPlannerBatched();
                case "BkAIxPlannerCached": return new global::YamaEngine.Bricks.AI.BkAIxPlannerCached();
                case "BkAIxPlannerStreamed": return new global::YamaEngine.Bricks.AI.BkAIxPlannerStreamed();
                case "BkAIxPlannerShared": return new global::YamaEngine.Bricks.AI.BkAIxPlannerShared();
                case "BkAIxPlannerDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxPlannerDeterministic();
                case "BkAIxPlannerIncremental": return new global::YamaEngine.Bricks.AI.BkAIxPlannerIncremental();
                case "BkAIxPlannerVerified": return new global::YamaEngine.Bricks.AI.BkAIxPlannerVerified();
                case "BkAIxBlackboardCompact": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardCompact();
                case "BkAIxBlackboardFast": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardFast();
                case "BkAIxBlackboardPooled": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardPooled();
                case "BkAIxBlackboardBatched": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardBatched();
                case "BkAIxBlackboardCached": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardCached();
                case "BkAIxBlackboardStreamed": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardStreamed();
                case "BkAIxBlackboardShared": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardShared();
                case "BkAIxBlackboardDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardDeterministic();
                case "BkAIxBlackboardIncremental": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardIncremental();
                case "BkAIxBlackboardVerified": return new global::YamaEngine.Bricks.AI.BkAIxBlackboardVerified();
                case "BkAIxSelectorCompact": return new global::YamaEngine.Bricks.AI.BkAIxSelectorCompact();
                case "BkAIxSelectorFast": return new global::YamaEngine.Bricks.AI.BkAIxSelectorFast();
                case "BkAIxSelectorPooled": return new global::YamaEngine.Bricks.AI.BkAIxSelectorPooled();
                case "BkAIxSelectorBatched": return new global::YamaEngine.Bricks.AI.BkAIxSelectorBatched();
                case "BkAIxSelectorCached": return new global::YamaEngine.Bricks.AI.BkAIxSelectorCached();
                case "BkAIxSelectorStreamed": return new global::YamaEngine.Bricks.AI.BkAIxSelectorStreamed();
                case "BkAIxSelectorShared": return new global::YamaEngine.Bricks.AI.BkAIxSelectorShared();
                case "BkAIxSelectorDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxSelectorDeterministic();
                case "BkAIxSelectorIncremental": return new global::YamaEngine.Bricks.AI.BkAIxSelectorIncremental();
                case "BkAIxSelectorVerified": return new global::YamaEngine.Bricks.AI.BkAIxSelectorVerified();
                case "BkAIxSequenceCompact": return new global::YamaEngine.Bricks.AI.BkAIxSequenceCompact();
                case "BkAIxSequenceFast": return new global::YamaEngine.Bricks.AI.BkAIxSequenceFast();
                case "BkAIxSequencePooled": return new global::YamaEngine.Bricks.AI.BkAIxSequencePooled();
                case "BkAIxSequenceBatched": return new global::YamaEngine.Bricks.AI.BkAIxSequenceBatched();
                case "BkAIxSequenceCached": return new global::YamaEngine.Bricks.AI.BkAIxSequenceCached();
                case "BkAIxSequenceStreamed": return new global::YamaEngine.Bricks.AI.BkAIxSequenceStreamed();
                case "BkAIxSequenceShared": return new global::YamaEngine.Bricks.AI.BkAIxSequenceShared();
                case "BkAIxSequenceDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxSequenceDeterministic();
                case "BkAIxSequenceIncremental": return new global::YamaEngine.Bricks.AI.BkAIxSequenceIncremental();
                case "BkAIxSequenceVerified": return new global::YamaEngine.Bricks.AI.BkAIxSequenceVerified();
                case "BkAIxDecisionCompact": return new global::YamaEngine.Bricks.AI.BkAIxDecisionCompact();
                case "BkAIxDecisionFast": return new global::YamaEngine.Bricks.AI.BkAIxDecisionFast();
                case "BkAIxDecisionPooled": return new global::YamaEngine.Bricks.AI.BkAIxDecisionPooled();
                case "BkAIxDecisionBatched": return new global::YamaEngine.Bricks.AI.BkAIxDecisionBatched();
                case "BkAIxDecisionCached": return new global::YamaEngine.Bricks.AI.BkAIxDecisionCached();
                case "BkAIxDecisionStreamed": return new global::YamaEngine.Bricks.AI.BkAIxDecisionStreamed();
                case "BkAIxDecisionShared": return new global::YamaEngine.Bricks.AI.BkAIxDecisionShared();
                case "BkAIxDecisionDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxDecisionDeterministic();
                case "BkAIxDecisionIncremental": return new global::YamaEngine.Bricks.AI.BkAIxDecisionIncremental();
                case "BkAIxDecisionVerified": return new global::YamaEngine.Bricks.AI.BkAIxDecisionVerified();
                case "BkAIxPatrolCompact": return new global::YamaEngine.Bricks.AI.BkAIxPatrolCompact();
                case "BkAIxPatrolFast": return new global::YamaEngine.Bricks.AI.BkAIxPatrolFast();
                case "BkAIxPatrolPooled": return new global::YamaEngine.Bricks.AI.BkAIxPatrolPooled();
                case "BkAIxPatrolBatched": return new global::YamaEngine.Bricks.AI.BkAIxPatrolBatched();
                case "BkAIxPatrolCached": return new global::YamaEngine.Bricks.AI.BkAIxPatrolCached();
                case "BkAIxPatrolStreamed": return new global::YamaEngine.Bricks.AI.BkAIxPatrolStreamed();
                case "BkAIxPatrolShared": return new global::YamaEngine.Bricks.AI.BkAIxPatrolShared();
                case "BkAIxPatrolDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxPatrolDeterministic();
                case "BkAIxPatrolIncremental": return new global::YamaEngine.Bricks.AI.BkAIxPatrolIncremental();
                case "BkAIxPatrolVerified": return new global::YamaEngine.Bricks.AI.BkAIxPatrolVerified();
                case "BkAIxSquadCompact": return new global::YamaEngine.Bricks.AI.BkAIxSquadCompact();
                case "BkAIxSquadFast": return new global::YamaEngine.Bricks.AI.BkAIxSquadFast();
                case "BkAIxSquadPooled": return new global::YamaEngine.Bricks.AI.BkAIxSquadPooled();
                case "BkAIxSquadBatched": return new global::YamaEngine.Bricks.AI.BkAIxSquadBatched();
                case "BkAIxSquadCached": return new global::YamaEngine.Bricks.AI.BkAIxSquadCached();
                case "BkAIxSquadStreamed": return new global::YamaEngine.Bricks.AI.BkAIxSquadStreamed();
                case "BkAIxSquadShared": return new global::YamaEngine.Bricks.AI.BkAIxSquadShared();
                case "BkAIxSquadDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxSquadDeterministic();
                case "BkAIxSquadIncremental": return new global::YamaEngine.Bricks.AI.BkAIxSquadIncremental();
                case "BkAIxSquadVerified": return new global::YamaEngine.Bricks.AI.BkAIxSquadVerified();
                case "BkAIxThreatCompact": return new global::YamaEngine.Bricks.AI.BkAIxThreatCompact();
                case "BkAIxThreatFast": return new global::YamaEngine.Bricks.AI.BkAIxThreatFast();
                case "BkAIxThreatPooled": return new global::YamaEngine.Bricks.AI.BkAIxThreatPooled();
                case "BkAIxThreatBatched": return new global::YamaEngine.Bricks.AI.BkAIxThreatBatched();
                case "BkAIxThreatCached": return new global::YamaEngine.Bricks.AI.BkAIxThreatCached();
                case "BkAIxThreatStreamed": return new global::YamaEngine.Bricks.AI.BkAIxThreatStreamed();
                case "BkAIxThreatShared": return new global::YamaEngine.Bricks.AI.BkAIxThreatShared();
                case "BkAIxThreatDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxThreatDeterministic();
                case "BkAIxThreatIncremental": return new global::YamaEngine.Bricks.AI.BkAIxThreatIncremental();
                case "BkAIxThreatVerified": return new global::YamaEngine.Bricks.AI.BkAIxThreatVerified();
                case "BkAIxUtilityCompact": return new global::YamaEngine.Bricks.AI.BkAIxUtilityCompact();
                case "BkAIxUtilityFast": return new global::YamaEngine.Bricks.AI.BkAIxUtilityFast();
                case "BkAIxUtilityPooled": return new global::YamaEngine.Bricks.AI.BkAIxUtilityPooled();
                case "BkAIxUtilityBatched": return new global::YamaEngine.Bricks.AI.BkAIxUtilityBatched();
                case "BkAIxUtilityCached": return new global::YamaEngine.Bricks.AI.BkAIxUtilityCached();
                case "BkAIxUtilityStreamed": return new global::YamaEngine.Bricks.AI.BkAIxUtilityStreamed();
                case "BkAIxUtilityShared": return new global::YamaEngine.Bricks.AI.BkAIxUtilityShared();
                case "BkAIxUtilityDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxUtilityDeterministic();
                case "BkAIxUtilityIncremental": return new global::YamaEngine.Bricks.AI.BkAIxUtilityIncremental();
                case "BkAIxUtilityVerified": return new global::YamaEngine.Bricks.AI.BkAIxUtilityVerified();
                case "BkAIxLearningCompact": return new global::YamaEngine.Bricks.AI.BkAIxLearningCompact();
                case "BkAIxLearningFast": return new global::YamaEngine.Bricks.AI.BkAIxLearningFast();
                case "BkAIxLearningPooled": return new global::YamaEngine.Bricks.AI.BkAIxLearningPooled();
                case "BkAIxLearningBatched": return new global::YamaEngine.Bricks.AI.BkAIxLearningBatched();
                case "BkAIxLearningCached": return new global::YamaEngine.Bricks.AI.BkAIxLearningCached();
                case "BkAIxLearningStreamed": return new global::YamaEngine.Bricks.AI.BkAIxLearningStreamed();
                case "BkAIxLearningShared": return new global::YamaEngine.Bricks.AI.BkAIxLearningShared();
                case "BkAIxLearningDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxLearningDeterministic();
                case "BkAIxLearningIncremental": return new global::YamaEngine.Bricks.AI.BkAIxLearningIncremental();
                case "BkAIxLearningVerified": return new global::YamaEngine.Bricks.AI.BkAIxLearningVerified();
                case "BkAIxDialogueCompact": return new global::YamaEngine.Bricks.AI.BkAIxDialogueCompact();
                case "BkAIxDialogueFast": return new global::YamaEngine.Bricks.AI.BkAIxDialogueFast();
                case "BkAIxDialoguePooled": return new global::YamaEngine.Bricks.AI.BkAIxDialoguePooled();
                case "BkAIxDialogueBatched": return new global::YamaEngine.Bricks.AI.BkAIxDialogueBatched();
                case "BkAIxDialogueCached": return new global::YamaEngine.Bricks.AI.BkAIxDialogueCached();
                case "BkAIxDialogueStreamed": return new global::YamaEngine.Bricks.AI.BkAIxDialogueStreamed();
                case "BkAIxDialogueShared": return new global::YamaEngine.Bricks.AI.BkAIxDialogueShared();
                case "BkAIxDialogueDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxDialogueDeterministic();
                case "BkAIxDialogueIncremental": return new global::YamaEngine.Bricks.AI.BkAIxDialogueIncremental();
                case "BkAIxDialogueVerified": return new global::YamaEngine.Bricks.AI.BkAIxDialogueVerified();
                case "BkAIxScheduleCompact": return new global::YamaEngine.Bricks.AI.BkAIxScheduleCompact();
                case "BkAIxScheduleFast": return new global::YamaEngine.Bricks.AI.BkAIxScheduleFast();
                case "BkAIxSchedulePooled": return new global::YamaEngine.Bricks.AI.BkAIxSchedulePooled();
                case "BkAIxScheduleBatched": return new global::YamaEngine.Bricks.AI.BkAIxScheduleBatched();
                case "BkAIxScheduleCached": return new global::YamaEngine.Bricks.AI.BkAIxScheduleCached();
                case "BkAIxScheduleStreamed": return new global::YamaEngine.Bricks.AI.BkAIxScheduleStreamed();
                case "BkAIxScheduleShared": return new global::YamaEngine.Bricks.AI.BkAIxScheduleShared();
                case "BkAIxScheduleDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxScheduleDeterministic();
                case "BkAIxScheduleIncremental": return new global::YamaEngine.Bricks.AI.BkAIxScheduleIncremental();
                case "BkAIxScheduleVerified": return new global::YamaEngine.Bricks.AI.BkAIxScheduleVerified();
                case "BkAIxTerritoryCompact": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryCompact();
                case "BkAIxTerritoryFast": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryFast();
                case "BkAIxTerritoryPooled": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryPooled();
                case "BkAIxTerritoryBatched": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryBatched();
                case "BkAIxTerritoryCached": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryCached();
                case "BkAIxTerritoryStreamed": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryStreamed();
                case "BkAIxTerritoryShared": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryShared();
                case "BkAIxTerritoryDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryDeterministic();
                case "BkAIxTerritoryIncremental": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryIncremental();
                case "BkAIxTerritoryVerified": return new global::YamaEngine.Bricks.AI.BkAIxTerritoryVerified();
                case "BkAIxAttentionCompact": return new global::YamaEngine.Bricks.AI.BkAIxAttentionCompact();
                case "BkAIxAttentionFast": return new global::YamaEngine.Bricks.AI.BkAIxAttentionFast();
                case "BkAIxAttentionPooled": return new global::YamaEngine.Bricks.AI.BkAIxAttentionPooled();
                case "BkAIxAttentionBatched": return new global::YamaEngine.Bricks.AI.BkAIxAttentionBatched();
                case "BkAIxAttentionCached": return new global::YamaEngine.Bricks.AI.BkAIxAttentionCached();
                case "BkAIxAttentionStreamed": return new global::YamaEngine.Bricks.AI.BkAIxAttentionStreamed();
                case "BkAIxAttentionShared": return new global::YamaEngine.Bricks.AI.BkAIxAttentionShared();
                case "BkAIxAttentionDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxAttentionDeterministic();
                case "BkAIxAttentionIncremental": return new global::YamaEngine.Bricks.AI.BkAIxAttentionIncremental();
                case "BkAIxAttentionVerified": return new global::YamaEngine.Bricks.AI.BkAIxAttentionVerified();
                case "BkAIxIntentCompact": return new global::YamaEngine.Bricks.AI.BkAIxIntentCompact();
                case "BkAIxIntentFast": return new global::YamaEngine.Bricks.AI.BkAIxIntentFast();
                case "BkAIxIntentPooled": return new global::YamaEngine.Bricks.AI.BkAIxIntentPooled();
                case "BkAIxIntentBatched": return new global::YamaEngine.Bricks.AI.BkAIxIntentBatched();
                case "BkAIxIntentCached": return new global::YamaEngine.Bricks.AI.BkAIxIntentCached();
                case "BkAIxIntentStreamed": return new global::YamaEngine.Bricks.AI.BkAIxIntentStreamed();
                case "BkAIxIntentShared": return new global::YamaEngine.Bricks.AI.BkAIxIntentShared();
                case "BkAIxIntentDeterministic": return new global::YamaEngine.Bricks.AI.BkAIxIntentDeterministic();
                case "BkAIxIntentIncremental": return new global::YamaEngine.Bricks.AI.BkAIxIntentIncremental();
                case "BkAIxIntentVerified": return new global::YamaEngine.Bricks.AI.BkAIxIntentVerified();
                case "BkUIxPanelCompact": return new global::YamaEngine.Bricks.UI.BkUIxPanelCompact();
                case "BkUIxPanelFast": return new global::YamaEngine.Bricks.UI.BkUIxPanelFast();
                case "BkUIxPanelPooled": return new global::YamaEngine.Bricks.UI.BkUIxPanelPooled();
                case "BkUIxPanelBatched": return new global::YamaEngine.Bricks.UI.BkUIxPanelBatched();
                case "BkUIxPanelCached": return new global::YamaEngine.Bricks.UI.BkUIxPanelCached();
                case "BkUIxPanelStreamed": return new global::YamaEngine.Bricks.UI.BkUIxPanelStreamed();
                case "BkUIxPanelShared": return new global::YamaEngine.Bricks.UI.BkUIxPanelShared();
                case "BkUIxPanelDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxPanelDeterministic();
                case "BkUIxPanelIncremental": return new global::YamaEngine.Bricks.UI.BkUIxPanelIncremental();
                case "BkUIxPanelVerified": return new global::YamaEngine.Bricks.UI.BkUIxPanelVerified();
                case "BkUIxLabelCompact": return new global::YamaEngine.Bricks.UI.BkUIxLabelCompact();
                case "BkUIxLabelFast": return new global::YamaEngine.Bricks.UI.BkUIxLabelFast();
                case "BkUIxLabelPooled": return new global::YamaEngine.Bricks.UI.BkUIxLabelPooled();
                case "BkUIxLabelBatched": return new global::YamaEngine.Bricks.UI.BkUIxLabelBatched();
                case "BkUIxLabelCached": return new global::YamaEngine.Bricks.UI.BkUIxLabelCached();
                case "BkUIxLabelStreamed": return new global::YamaEngine.Bricks.UI.BkUIxLabelStreamed();
                case "BkUIxLabelShared": return new global::YamaEngine.Bricks.UI.BkUIxLabelShared();
                case "BkUIxLabelDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxLabelDeterministic();
                case "BkUIxLabelIncremental": return new global::YamaEngine.Bricks.UI.BkUIxLabelIncremental();
                case "BkUIxLabelVerified": return new global::YamaEngine.Bricks.UI.BkUIxLabelVerified();
                case "BkUIxButtonCompact": return new global::YamaEngine.Bricks.UI.BkUIxButtonCompact();
                case "BkUIxButtonFast": return new global::YamaEngine.Bricks.UI.BkUIxButtonFast();
                case "BkUIxButtonPooled": return new global::YamaEngine.Bricks.UI.BkUIxButtonPooled();
                case "BkUIxButtonBatched": return new global::YamaEngine.Bricks.UI.BkUIxButtonBatched();
                case "BkUIxButtonCached": return new global::YamaEngine.Bricks.UI.BkUIxButtonCached();
                case "BkUIxButtonStreamed": return new global::YamaEngine.Bricks.UI.BkUIxButtonStreamed();
                case "BkUIxButtonShared": return new global::YamaEngine.Bricks.UI.BkUIxButtonShared();
                case "BkUIxButtonDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxButtonDeterministic();
                case "BkUIxButtonIncremental": return new global::YamaEngine.Bricks.UI.BkUIxButtonIncremental();
                case "BkUIxButtonVerified": return new global::YamaEngine.Bricks.UI.BkUIxButtonVerified();
                case "BkUIxSliderCompact": return new global::YamaEngine.Bricks.UI.BkUIxSliderCompact();
                case "BkUIxSliderFast": return new global::YamaEngine.Bricks.UI.BkUIxSliderFast();
                case "BkUIxSliderPooled": return new global::YamaEngine.Bricks.UI.BkUIxSliderPooled();
                case "BkUIxSliderBatched": return new global::YamaEngine.Bricks.UI.BkUIxSliderBatched();
                case "BkUIxSliderCached": return new global::YamaEngine.Bricks.UI.BkUIxSliderCached();
                case "BkUIxSliderStreamed": return new global::YamaEngine.Bricks.UI.BkUIxSliderStreamed();
                case "BkUIxSliderShared": return new global::YamaEngine.Bricks.UI.BkUIxSliderShared();
                case "BkUIxSliderDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxSliderDeterministic();
                case "BkUIxSliderIncremental": return new global::YamaEngine.Bricks.UI.BkUIxSliderIncremental();
                case "BkUIxSliderVerified": return new global::YamaEngine.Bricks.UI.BkUIxSliderVerified();
                case "BkUIxCanvasCompact": return new global::YamaEngine.Bricks.UI.BkUIxCanvasCompact();
                case "BkUIxCanvasFast": return new global::YamaEngine.Bricks.UI.BkUIxCanvasFast();
                case "BkUIxCanvasPooled": return new global::YamaEngine.Bricks.UI.BkUIxCanvasPooled();
                case "BkUIxCanvasBatched": return new global::YamaEngine.Bricks.UI.BkUIxCanvasBatched();
                case "BkUIxCanvasCached": return new global::YamaEngine.Bricks.UI.BkUIxCanvasCached();
                case "BkUIxCanvasStreamed": return new global::YamaEngine.Bricks.UI.BkUIxCanvasStreamed();
                case "BkUIxCanvasShared": return new global::YamaEngine.Bricks.UI.BkUIxCanvasShared();
                case "BkUIxCanvasDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxCanvasDeterministic();
                case "BkUIxCanvasIncremental": return new global::YamaEngine.Bricks.UI.BkUIxCanvasIncremental();
                case "BkUIxCanvasVerified": return new global::YamaEngine.Bricks.UI.BkUIxCanvasVerified();
                case "BkUIxLayoutCompact": return new global::YamaEngine.Bricks.UI.BkUIxLayoutCompact();
                case "BkUIxLayoutFast": return new global::YamaEngine.Bricks.UI.BkUIxLayoutFast();
                case "BkUIxLayoutPooled": return new global::YamaEngine.Bricks.UI.BkUIxLayoutPooled();
                case "BkUIxLayoutBatched": return new global::YamaEngine.Bricks.UI.BkUIxLayoutBatched();
                case "BkUIxLayoutCached": return new global::YamaEngine.Bricks.UI.BkUIxLayoutCached();
                case "BkUIxLayoutStreamed": return new global::YamaEngine.Bricks.UI.BkUIxLayoutStreamed();
                case "BkUIxLayoutShared": return new global::YamaEngine.Bricks.UI.BkUIxLayoutShared();
                case "BkUIxLayoutDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxLayoutDeterministic();
                case "BkUIxLayoutIncremental": return new global::YamaEngine.Bricks.UI.BkUIxLayoutIncremental();
                case "BkUIxLayoutVerified": return new global::YamaEngine.Bricks.UI.BkUIxLayoutVerified();
                case "BkUIxAnchorCompact": return new global::YamaEngine.Bricks.UI.BkUIxAnchorCompact();
                case "BkUIxAnchorFast": return new global::YamaEngine.Bricks.UI.BkUIxAnchorFast();
                case "BkUIxAnchorPooled": return new global::YamaEngine.Bricks.UI.BkUIxAnchorPooled();
                case "BkUIxAnchorBatched": return new global::YamaEngine.Bricks.UI.BkUIxAnchorBatched();
                case "BkUIxAnchorCached": return new global::YamaEngine.Bricks.UI.BkUIxAnchorCached();
                case "BkUIxAnchorStreamed": return new global::YamaEngine.Bricks.UI.BkUIxAnchorStreamed();
                case "BkUIxAnchorShared": return new global::YamaEngine.Bricks.UI.BkUIxAnchorShared();
                case "BkUIxAnchorDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxAnchorDeterministic();
                case "BkUIxAnchorIncremental": return new global::YamaEngine.Bricks.UI.BkUIxAnchorIncremental();
                case "BkUIxAnchorVerified": return new global::YamaEngine.Bricks.UI.BkUIxAnchorVerified();
                case "BkUIxPaddingCompact": return new global::YamaEngine.Bricks.UI.BkUIxPaddingCompact();
                case "BkUIxPaddingFast": return new global::YamaEngine.Bricks.UI.BkUIxPaddingFast();
                case "BkUIxPaddingPooled": return new global::YamaEngine.Bricks.UI.BkUIxPaddingPooled();
                case "BkUIxPaddingBatched": return new global::YamaEngine.Bricks.UI.BkUIxPaddingBatched();
                case "BkUIxPaddingCached": return new global::YamaEngine.Bricks.UI.BkUIxPaddingCached();
                case "BkUIxPaddingStreamed": return new global::YamaEngine.Bricks.UI.BkUIxPaddingStreamed();
                case "BkUIxPaddingShared": return new global::YamaEngine.Bricks.UI.BkUIxPaddingShared();
                case "BkUIxPaddingDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxPaddingDeterministic();
                case "BkUIxPaddingIncremental": return new global::YamaEngine.Bricks.UI.BkUIxPaddingIncremental();
                case "BkUIxPaddingVerified": return new global::YamaEngine.Bricks.UI.BkUIxPaddingVerified();
                case "BkUIxScrollCompact": return new global::YamaEngine.Bricks.UI.BkUIxScrollCompact();
                case "BkUIxScrollFast": return new global::YamaEngine.Bricks.UI.BkUIxScrollFast();
                case "BkUIxScrollPooled": return new global::YamaEngine.Bricks.UI.BkUIxScrollPooled();
                case "BkUIxScrollBatched": return new global::YamaEngine.Bricks.UI.BkUIxScrollBatched();
                case "BkUIxScrollCached": return new global::YamaEngine.Bricks.UI.BkUIxScrollCached();
                case "BkUIxScrollStreamed": return new global::YamaEngine.Bricks.UI.BkUIxScrollStreamed();
                case "BkUIxScrollShared": return new global::YamaEngine.Bricks.UI.BkUIxScrollShared();
                case "BkUIxScrollDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxScrollDeterministic();
                case "BkUIxScrollIncremental": return new global::YamaEngine.Bricks.UI.BkUIxScrollIncremental();
                case "BkUIxScrollVerified": return new global::YamaEngine.Bricks.UI.BkUIxScrollVerified();
                case "BkUIxTooltipCompact": return new global::YamaEngine.Bricks.UI.BkUIxTooltipCompact();
                case "BkUIxTooltipFast": return new global::YamaEngine.Bricks.UI.BkUIxTooltipFast();
                case "BkUIxTooltipPooled": return new global::YamaEngine.Bricks.UI.BkUIxTooltipPooled();
                case "BkUIxTooltipBatched": return new global::YamaEngine.Bricks.UI.BkUIxTooltipBatched();
                case "BkUIxTooltipCached": return new global::YamaEngine.Bricks.UI.BkUIxTooltipCached();
                case "BkUIxTooltipStreamed": return new global::YamaEngine.Bricks.UI.BkUIxTooltipStreamed();
                case "BkUIxTooltipShared": return new global::YamaEngine.Bricks.UI.BkUIxTooltipShared();
                case "BkUIxTooltipDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxTooltipDeterministic();
                case "BkUIxTooltipIncremental": return new global::YamaEngine.Bricks.UI.BkUIxTooltipIncremental();
                case "BkUIxTooltipVerified": return new global::YamaEngine.Bricks.UI.BkUIxTooltipVerified();
                case "BkUIxInputFieldCompact": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldCompact();
                case "BkUIxInputFieldFast": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldFast();
                case "BkUIxInputFieldPooled": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldPooled();
                case "BkUIxInputFieldBatched": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldBatched();
                case "BkUIxInputFieldCached": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldCached();
                case "BkUIxInputFieldStreamed": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldStreamed();
                case "BkUIxInputFieldShared": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldShared();
                case "BkUIxInputFieldDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldDeterministic();
                case "BkUIxInputFieldIncremental": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldIncremental();
                case "BkUIxInputFieldVerified": return new global::YamaEngine.Bricks.UI.BkUIxInputFieldVerified();
                case "BkUIxImageCompact": return new global::YamaEngine.Bricks.UI.BkUIxImageCompact();
                case "BkUIxImageFast": return new global::YamaEngine.Bricks.UI.BkUIxImageFast();
                case "BkUIxImagePooled": return new global::YamaEngine.Bricks.UI.BkUIxImagePooled();
                case "BkUIxImageBatched": return new global::YamaEngine.Bricks.UI.BkUIxImageBatched();
                case "BkUIxImageCached": return new global::YamaEngine.Bricks.UI.BkUIxImageCached();
                case "BkUIxImageStreamed": return new global::YamaEngine.Bricks.UI.BkUIxImageStreamed();
                case "BkUIxImageShared": return new global::YamaEngine.Bricks.UI.BkUIxImageShared();
                case "BkUIxImageDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxImageDeterministic();
                case "BkUIxImageIncremental": return new global::YamaEngine.Bricks.UI.BkUIxImageIncremental();
                case "BkUIxImageVerified": return new global::YamaEngine.Bricks.UI.BkUIxImageVerified();
                case "BkUIxToggleCompact": return new global::YamaEngine.Bricks.UI.BkUIxToggleCompact();
                case "BkUIxToggleFast": return new global::YamaEngine.Bricks.UI.BkUIxToggleFast();
                case "BkUIxTogglePooled": return new global::YamaEngine.Bricks.UI.BkUIxTogglePooled();
                case "BkUIxToggleBatched": return new global::YamaEngine.Bricks.UI.BkUIxToggleBatched();
                case "BkUIxToggleCached": return new global::YamaEngine.Bricks.UI.BkUIxToggleCached();
                case "BkUIxToggleStreamed": return new global::YamaEngine.Bricks.UI.BkUIxToggleStreamed();
                case "BkUIxToggleShared": return new global::YamaEngine.Bricks.UI.BkUIxToggleShared();
                case "BkUIxToggleDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxToggleDeterministic();
                case "BkUIxToggleIncremental": return new global::YamaEngine.Bricks.UI.BkUIxToggleIncremental();
                case "BkUIxToggleVerified": return new global::YamaEngine.Bricks.UI.BkUIxToggleVerified();
                case "BkUIxDropdownCompact": return new global::YamaEngine.Bricks.UI.BkUIxDropdownCompact();
                case "BkUIxDropdownFast": return new global::YamaEngine.Bricks.UI.BkUIxDropdownFast();
                case "BkUIxDropdownPooled": return new global::YamaEngine.Bricks.UI.BkUIxDropdownPooled();
                case "BkUIxDropdownBatched": return new global::YamaEngine.Bricks.UI.BkUIxDropdownBatched();
                case "BkUIxDropdownCached": return new global::YamaEngine.Bricks.UI.BkUIxDropdownCached();
                case "BkUIxDropdownStreamed": return new global::YamaEngine.Bricks.UI.BkUIxDropdownStreamed();
                case "BkUIxDropdownShared": return new global::YamaEngine.Bricks.UI.BkUIxDropdownShared();
                case "BkUIxDropdownDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxDropdownDeterministic();
                case "BkUIxDropdownIncremental": return new global::YamaEngine.Bricks.UI.BkUIxDropdownIncremental();
                case "BkUIxDropdownVerified": return new global::YamaEngine.Bricks.UI.BkUIxDropdownVerified();
                case "BkUIxCursorCompact": return new global::YamaEngine.Bricks.UI.BkUIxCursorCompact();
                case "BkUIxCursorFast": return new global::YamaEngine.Bricks.UI.BkUIxCursorFast();
                case "BkUIxCursorPooled": return new global::YamaEngine.Bricks.UI.BkUIxCursorPooled();
                case "BkUIxCursorBatched": return new global::YamaEngine.Bricks.UI.BkUIxCursorBatched();
                case "BkUIxCursorCached": return new global::YamaEngine.Bricks.UI.BkUIxCursorCached();
                case "BkUIxCursorStreamed": return new global::YamaEngine.Bricks.UI.BkUIxCursorStreamed();
                case "BkUIxCursorShared": return new global::YamaEngine.Bricks.UI.BkUIxCursorShared();
                case "BkUIxCursorDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxCursorDeterministic();
                case "BkUIxCursorIncremental": return new global::YamaEngine.Bricks.UI.BkUIxCursorIncremental();
                case "BkUIxCursorVerified": return new global::YamaEngine.Bricks.UI.BkUIxCursorVerified();
                case "BkUIxThemeCompact": return new global::YamaEngine.Bricks.UI.BkUIxThemeCompact();
                case "BkUIxThemeFast": return new global::YamaEngine.Bricks.UI.BkUIxThemeFast();
                case "BkUIxThemePooled": return new global::YamaEngine.Bricks.UI.BkUIxThemePooled();
                case "BkUIxThemeBatched": return new global::YamaEngine.Bricks.UI.BkUIxThemeBatched();
                case "BkUIxThemeCached": return new global::YamaEngine.Bricks.UI.BkUIxThemeCached();
                case "BkUIxThemeStreamed": return new global::YamaEngine.Bricks.UI.BkUIxThemeStreamed();
                case "BkUIxThemeShared": return new global::YamaEngine.Bricks.UI.BkUIxThemeShared();
                case "BkUIxThemeDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxThemeDeterministic();
                case "BkUIxThemeIncremental": return new global::YamaEngine.Bricks.UI.BkUIxThemeIncremental();
                case "BkUIxThemeVerified": return new global::YamaEngine.Bricks.UI.BkUIxThemeVerified();
                case "BkUIxTransitionCompact": return new global::YamaEngine.Bricks.UI.BkUIxTransitionCompact();
                case "BkUIxTransitionFast": return new global::YamaEngine.Bricks.UI.BkUIxTransitionFast();
                case "BkUIxTransitionPooled": return new global::YamaEngine.Bricks.UI.BkUIxTransitionPooled();
                case "BkUIxTransitionBatched": return new global::YamaEngine.Bricks.UI.BkUIxTransitionBatched();
                case "BkUIxTransitionCached": return new global::YamaEngine.Bricks.UI.BkUIxTransitionCached();
                case "BkUIxTransitionStreamed": return new global::YamaEngine.Bricks.UI.BkUIxTransitionStreamed();
                case "BkUIxTransitionShared": return new global::YamaEngine.Bricks.UI.BkUIxTransitionShared();
                case "BkUIxTransitionDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxTransitionDeterministic();
                case "BkUIxTransitionIncremental": return new global::YamaEngine.Bricks.UI.BkUIxTransitionIncremental();
                case "BkUIxTransitionVerified": return new global::YamaEngine.Bricks.UI.BkUIxTransitionVerified();
                case "BkUIxModalCompact": return new global::YamaEngine.Bricks.UI.BkUIxModalCompact();
                case "BkUIxModalFast": return new global::YamaEngine.Bricks.UI.BkUIxModalFast();
                case "BkUIxModalPooled": return new global::YamaEngine.Bricks.UI.BkUIxModalPooled();
                case "BkUIxModalBatched": return new global::YamaEngine.Bricks.UI.BkUIxModalBatched();
                case "BkUIxModalCached": return new global::YamaEngine.Bricks.UI.BkUIxModalCached();
                case "BkUIxModalStreamed": return new global::YamaEngine.Bricks.UI.BkUIxModalStreamed();
                case "BkUIxModalShared": return new global::YamaEngine.Bricks.UI.BkUIxModalShared();
                case "BkUIxModalDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxModalDeterministic();
                case "BkUIxModalIncremental": return new global::YamaEngine.Bricks.UI.BkUIxModalIncremental();
                case "BkUIxModalVerified": return new global::YamaEngine.Bricks.UI.BkUIxModalVerified();
                case "BkUIxBindingCompact": return new global::YamaEngine.Bricks.UI.BkUIxBindingCompact();
                case "BkUIxBindingFast": return new global::YamaEngine.Bricks.UI.BkUIxBindingFast();
                case "BkUIxBindingPooled": return new global::YamaEngine.Bricks.UI.BkUIxBindingPooled();
                case "BkUIxBindingBatched": return new global::YamaEngine.Bricks.UI.BkUIxBindingBatched();
                case "BkUIxBindingCached": return new global::YamaEngine.Bricks.UI.BkUIxBindingCached();
                case "BkUIxBindingStreamed": return new global::YamaEngine.Bricks.UI.BkUIxBindingStreamed();
                case "BkUIxBindingShared": return new global::YamaEngine.Bricks.UI.BkUIxBindingShared();
                case "BkUIxBindingDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxBindingDeterministic();
                case "BkUIxBindingIncremental": return new global::YamaEngine.Bricks.UI.BkUIxBindingIncremental();
                case "BkUIxBindingVerified": return new global::YamaEngine.Bricks.UI.BkUIxBindingVerified();
                case "BkUIxFocusCompact": return new global::YamaEngine.Bricks.UI.BkUIxFocusCompact();
                case "BkUIxFocusFast": return new global::YamaEngine.Bricks.UI.BkUIxFocusFast();
                case "BkUIxFocusPooled": return new global::YamaEngine.Bricks.UI.BkUIxFocusPooled();
                case "BkUIxFocusBatched": return new global::YamaEngine.Bricks.UI.BkUIxFocusBatched();
                case "BkUIxFocusCached": return new global::YamaEngine.Bricks.UI.BkUIxFocusCached();
                case "BkUIxFocusStreamed": return new global::YamaEngine.Bricks.UI.BkUIxFocusStreamed();
                case "BkUIxFocusShared": return new global::YamaEngine.Bricks.UI.BkUIxFocusShared();
                case "BkUIxFocusDeterministic": return new global::YamaEngine.Bricks.UI.BkUIxFocusDeterministic();
                case "BkUIxFocusIncremental": return new global::YamaEngine.Bricks.UI.BkUIxFocusIncremental();
                case "BkUIxFocusVerified": return new global::YamaEngine.Bricks.UI.BkUIxFocusVerified();
                case "BkGamHealthCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthCompact();
                case "BkGamHealthFast": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthFast();
                case "BkGamHealthPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthPooled();
                case "BkGamHealthBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthBatched();
                case "BkGamHealthCached": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthCached();
                case "BkGamHealthStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthStreamed();
                case "BkGamHealthShared": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthShared();
                case "BkGamHealthDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthDeterministic();
                case "BkGamHealthIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthIncremental();
                case "BkGamHealthVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamHealthVerified();
                case "BkGamStaminaCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaCompact();
                case "BkGamStaminaFast": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaFast();
                case "BkGamStaminaPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaPooled();
                case "BkGamStaminaBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaBatched();
                case "BkGamStaminaCached": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaCached();
                case "BkGamStaminaStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaStreamed();
                case "BkGamStaminaShared": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaShared();
                case "BkGamStaminaDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaDeterministic();
                case "BkGamStaminaIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaIncremental();
                case "BkGamStaminaVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamStaminaVerified();
                case "BkGamInventoryCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryCompact();
                case "BkGamInventoryFast": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryFast();
                case "BkGamInventoryPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryPooled();
                case "BkGamInventoryBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryBatched();
                case "BkGamInventoryCached": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryCached();
                case "BkGamInventoryStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryStreamed();
                case "BkGamInventoryShared": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryShared();
                case "BkGamInventoryDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryDeterministic();
                case "BkGamInventoryIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryIncremental();
                case "BkGamInventoryVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamInventoryVerified();
                case "BkGamQuestCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestCompact();
                case "BkGamQuestFast": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestFast();
                case "BkGamQuestPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestPooled();
                case "BkGamQuestBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestBatched();
                case "BkGamQuestCached": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestCached();
                case "BkGamQuestStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestStreamed();
                case "BkGamQuestShared": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestShared();
                case "BkGamQuestDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestDeterministic();
                case "BkGamQuestIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestIncremental();
                case "BkGamQuestVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamQuestVerified();
                case "BkGamScoreCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreCompact();
                case "BkGamScoreFast": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreFast();
                case "BkGamScorePooled": return new global::YamaEngine.Bricks.Gameplay.BkGamScorePooled();
                case "BkGamScoreBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreBatched();
                case "BkGamScoreCached": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreCached();
                case "BkGamScoreStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreStreamed();
                case "BkGamScoreShared": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreShared();
                case "BkGamScoreDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreDeterministic();
                case "BkGamScoreIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreIncremental();
                case "BkGamScoreVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamScoreVerified();
                case "BkGamSpawnCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnCompact();
                case "BkGamSpawnFast": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnFast();
                case "BkGamSpawnPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnPooled();
                case "BkGamSpawnBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnBatched();
                case "BkGamSpawnCached": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnCached();
                case "BkGamSpawnStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnStreamed();
                case "BkGamSpawnShared": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnShared();
                case "BkGamSpawnDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnDeterministic();
                case "BkGamSpawnIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnIncremental();
                case "BkGamSpawnVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamSpawnVerified();
                case "BkGamCheckpointCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointCompact();
                case "BkGamCheckpointFast": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointFast();
                case "BkGamCheckpointPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointPooled();
                case "BkGamCheckpointBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointBatched();
                case "BkGamCheckpointCached": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointCached();
                case "BkGamCheckpointStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointStreamed();
                case "BkGamCheckpointShared": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointShared();
                case "BkGamCheckpointDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointDeterministic();
                case "BkGamCheckpointIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointIncremental();
                case "BkGamCheckpointVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamCheckpointVerified();
                case "BkGamTimerCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerCompact();
                case "BkGamTimerFast": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerFast();
                case "BkGamTimerPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerPooled();
                case "BkGamTimerBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerBatched();
                case "BkGamTimerCached": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerCached();
                case "BkGamTimerStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerStreamed();
                case "BkGamTimerShared": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerShared();
                case "BkGamTimerDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerDeterministic();
                case "BkGamTimerIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerIncremental();
                case "BkGamTimerVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamTimerVerified();
                case "BkGamTriggerCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerCompact();
                case "BkGamTriggerFast": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerFast();
                case "BkGamTriggerPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerPooled();
                case "BkGamTriggerBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerBatched();
                case "BkGamTriggerCached": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerCached();
                case "BkGamTriggerStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerStreamed();
                case "BkGamTriggerShared": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerShared();
                case "BkGamTriggerDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerDeterministic();
                case "BkGamTriggerIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerIncremental();
                case "BkGamTriggerVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamTriggerVerified();
                case "BkGamRewardCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardCompact();
                case "BkGamRewardFast": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardFast();
                case "BkGamRewardPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardPooled();
                case "BkGamRewardBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardBatched();
                case "BkGamRewardCached": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardCached();
                case "BkGamRewardStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardStreamed();
                case "BkGamRewardShared": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardShared();
                case "BkGamRewardDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardDeterministic();
                case "BkGamRewardIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardIncremental();
                case "BkGamRewardVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamRewardVerified();
                case "BkGamCurrencyCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyCompact();
                case "BkGamCurrencyFast": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyFast();
                case "BkGamCurrencyPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyPooled();
                case "BkGamCurrencyBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyBatched();
                case "BkGamCurrencyCached": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyCached();
                case "BkGamCurrencyStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyStreamed();
                case "BkGamCurrencyShared": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyShared();
                case "BkGamCurrencyDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyDeterministic();
                case "BkGamCurrencyIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyIncremental();
                case "BkGamCurrencyVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamCurrencyVerified();
                case "BkGamAbilityCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityCompact();
                case "BkGamAbilityFast": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityFast();
                case "BkGamAbilityPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityPooled();
                case "BkGamAbilityBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityBatched();
                case "BkGamAbilityCached": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityCached();
                case "BkGamAbilityStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityStreamed();
                case "BkGamAbilityShared": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityShared();
                case "BkGamAbilityDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityDeterministic();
                case "BkGamAbilityIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityIncremental();
                case "BkGamAbilityVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamAbilityVerified();
                case "BkGamCooldownCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownCompact();
                case "BkGamCooldownFast": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownFast();
                case "BkGamCooldownPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownPooled();
                case "BkGamCooldownBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownBatched();
                case "BkGamCooldownCached": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownCached();
                case "BkGamCooldownStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownStreamed();
                case "BkGamCooldownShared": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownShared();
                case "BkGamCooldownDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownDeterministic();
                case "BkGamCooldownIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownIncremental();
                case "BkGamCooldownVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamCooldownVerified();
                case "BkGamBuffCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffCompact();
                case "BkGamBuffFast": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffFast();
                case "BkGamBuffPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffPooled();
                case "BkGamBuffBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffBatched();
                case "BkGamBuffCached": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffCached();
                case "BkGamBuffStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffStreamed();
                case "BkGamBuffShared": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffShared();
                case "BkGamBuffDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic();
                case "BkGamBuffIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffIncremental();
                case "BkGamBuffVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamBuffVerified();
                case "BkGamLootCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamLootCompact();
                case "BkGamLootFast": return new global::YamaEngine.Bricks.Gameplay.BkGamLootFast();
                case "BkGamLootPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamLootPooled();
                case "BkGamLootBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamLootBatched();
                case "BkGamLootCached": return new global::YamaEngine.Bricks.Gameplay.BkGamLootCached();
                case "BkGamLootStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamLootStreamed();
                case "BkGamLootShared": return new global::YamaEngine.Bricks.Gameplay.BkGamLootShared();
                case "BkGamLootDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamLootDeterministic();
                case "BkGamLootIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamLootIncremental();
                case "BkGamLootVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamLootVerified();
                case "BkGamDialogueCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueCompact();
                case "BkGamDialogueFast": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueFast();
                case "BkGamDialoguePooled": return new global::YamaEngine.Bricks.Gameplay.BkGamDialoguePooled();
                case "BkGamDialogueBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueBatched();
                case "BkGamDialogueCached": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueCached();
                case "BkGamDialogueStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueStreamed();
                case "BkGamDialogueShared": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueShared();
                case "BkGamDialogueDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueDeterministic();
                case "BkGamDialogueIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueIncremental();
                case "BkGamDialogueVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamDialogueVerified();
                case "BkGamCameraCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraCompact();
                case "BkGamCameraFast": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraFast();
                case "BkGamCameraPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraPooled();
                case "BkGamCameraBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraBatched();
                case "BkGamCameraCached": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraCached();
                case "BkGamCameraStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraStreamed();
                case "BkGamCameraShared": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraShared();
                case "BkGamCameraDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraDeterministic();
                case "BkGamCameraIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraIncremental();
                case "BkGamCameraVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamCameraVerified();
                case "BkGamRuleCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleCompact();
                case "BkGamRuleFast": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleFast();
                case "BkGamRulePooled": return new global::YamaEngine.Bricks.Gameplay.BkGamRulePooled();
                case "BkGamRuleBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleBatched();
                case "BkGamRuleCached": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleCached();
                case "BkGamRuleStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleStreamed();
                case "BkGamRuleShared": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleShared();
                case "BkGamRuleDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleDeterministic();
                case "BkGamRuleIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleIncremental();
                case "BkGamRuleVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamRuleVerified();
                case "BkGamStateCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamStateCompact();
                case "BkGamStateFast": return new global::YamaEngine.Bricks.Gameplay.BkGamStateFast();
                case "BkGamStatePooled": return new global::YamaEngine.Bricks.Gameplay.BkGamStatePooled();
                case "BkGamStateBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamStateBatched();
                case "BkGamStateCached": return new global::YamaEngine.Bricks.Gameplay.BkGamStateCached();
                case "BkGamStateStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamStateStreamed();
                case "BkGamStateShared": return new global::YamaEngine.Bricks.Gameplay.BkGamStateShared();
                case "BkGamStateDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamStateDeterministic();
                case "BkGamStateIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamStateIncremental();
                case "BkGamStateVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamStateVerified();
                case "BkGamEventCompact": return new global::YamaEngine.Bricks.Gameplay.BkGamEventCompact();
                case "BkGamEventFast": return new global::YamaEngine.Bricks.Gameplay.BkGamEventFast();
                case "BkGamEventPooled": return new global::YamaEngine.Bricks.Gameplay.BkGamEventPooled();
                case "BkGamEventBatched": return new global::YamaEngine.Bricks.Gameplay.BkGamEventBatched();
                case "BkGamEventCached": return new global::YamaEngine.Bricks.Gameplay.BkGamEventCached();
                case "BkGamEventStreamed": return new global::YamaEngine.Bricks.Gameplay.BkGamEventStreamed();
                case "BkGamEventShared": return new global::YamaEngine.Bricks.Gameplay.BkGamEventShared();
                case "BkGamEventDeterministic": return new global::YamaEngine.Bricks.Gameplay.BkGamEventDeterministic();
                case "BkGamEventIncremental": return new global::YamaEngine.Bricks.Gameplay.BkGamEventIncremental();
                case "BkGamEventVerified": return new global::YamaEngine.Bricks.Gameplay.BkGamEventVerified();
                case "BkNetReplicateCompact": return new global::YamaEngine.Bricks.Network.BkNetReplicateCompact();
                case "BkNetReplicateFast": return new global::YamaEngine.Bricks.Network.BkNetReplicateFast();
                case "BkNetReplicatePooled": return new global::YamaEngine.Bricks.Network.BkNetReplicatePooled();
                case "BkNetReplicateBatched": return new global::YamaEngine.Bricks.Network.BkNetReplicateBatched();
                case "BkNetReplicateCached": return new global::YamaEngine.Bricks.Network.BkNetReplicateCached();
                case "BkNetReplicateStreamed": return new global::YamaEngine.Bricks.Network.BkNetReplicateStreamed();
                case "BkNetReplicateShared": return new global::YamaEngine.Bricks.Network.BkNetReplicateShared();
                case "BkNetReplicateDeterministic": return new global::YamaEngine.Bricks.Network.BkNetReplicateDeterministic();
                case "BkNetReplicateIncremental": return new global::YamaEngine.Bricks.Network.BkNetReplicateIncremental();
                case "BkNetReplicateVerified": return new global::YamaEngine.Bricks.Network.BkNetReplicateVerified();
                case "BkNetPredictionCompact": return new global::YamaEngine.Bricks.Network.BkNetPredictionCompact();
                case "BkNetPredictionFast": return new global::YamaEngine.Bricks.Network.BkNetPredictionFast();
                case "BkNetPredictionPooled": return new global::YamaEngine.Bricks.Network.BkNetPredictionPooled();
                case "BkNetPredictionBatched": return new global::YamaEngine.Bricks.Network.BkNetPredictionBatched();
                case "BkNetPredictionCached": return new global::YamaEngine.Bricks.Network.BkNetPredictionCached();
                case "BkNetPredictionStreamed": return new global::YamaEngine.Bricks.Network.BkNetPredictionStreamed();
                case "BkNetPredictionShared": return new global::YamaEngine.Bricks.Network.BkNetPredictionShared();
                case "BkNetPredictionDeterministic": return new global::YamaEngine.Bricks.Network.BkNetPredictionDeterministic();
                case "BkNetPredictionIncremental": return new global::YamaEngine.Bricks.Network.BkNetPredictionIncremental();
                case "BkNetPredictionVerified": return new global::YamaEngine.Bricks.Network.BkNetPredictionVerified();
                case "BkNetLagCompCompact": return new global::YamaEngine.Bricks.Network.BkNetLagCompCompact();
                case "BkNetLagCompFast": return new global::YamaEngine.Bricks.Network.BkNetLagCompFast();
                case "BkNetLagCompPooled": return new global::YamaEngine.Bricks.Network.BkNetLagCompPooled();
                case "BkNetLagCompBatched": return new global::YamaEngine.Bricks.Network.BkNetLagCompBatched();
                case "BkNetLagCompCached": return new global::YamaEngine.Bricks.Network.BkNetLagCompCached();
                case "BkNetLagCompStreamed": return new global::YamaEngine.Bricks.Network.BkNetLagCompStreamed();
                case "BkNetLagCompShared": return new global::YamaEngine.Bricks.Network.BkNetLagCompShared();
                case "BkNetLagCompDeterministic": return new global::YamaEngine.Bricks.Network.BkNetLagCompDeterministic();
                case "BkNetLagCompIncremental": return new global::YamaEngine.Bricks.Network.BkNetLagCompIncremental();
                case "BkNetLagCompVerified": return new global::YamaEngine.Bricks.Network.BkNetLagCompVerified();
                case "BkNetSnapshotCompact": return new global::YamaEngine.Bricks.Network.BkNetSnapshotCompact();
                case "BkNetSnapshotFast": return new global::YamaEngine.Bricks.Network.BkNetSnapshotFast();
                case "BkNetSnapshotPooled": return new global::YamaEngine.Bricks.Network.BkNetSnapshotPooled();
                case "BkNetSnapshotBatched": return new global::YamaEngine.Bricks.Network.BkNetSnapshotBatched();
                case "BkNetSnapshotCached": return new global::YamaEngine.Bricks.Network.BkNetSnapshotCached();
                case "BkNetSnapshotStreamed": return new global::YamaEngine.Bricks.Network.BkNetSnapshotStreamed();
                case "BkNetSnapshotShared": return new global::YamaEngine.Bricks.Network.BkNetSnapshotShared();
                case "BkNetSnapshotDeterministic": return new global::YamaEngine.Bricks.Network.BkNetSnapshotDeterministic();
                case "BkNetSnapshotIncremental": return new global::YamaEngine.Bricks.Network.BkNetSnapshotIncremental();
                case "BkNetSnapshotVerified": return new global::YamaEngine.Bricks.Network.BkNetSnapshotVerified();
                case "BkNetInterpolationCompact": return new global::YamaEngine.Bricks.Network.BkNetInterpolationCompact();
                case "BkNetInterpolationFast": return new global::YamaEngine.Bricks.Network.BkNetInterpolationFast();
                case "BkNetInterpolationPooled": return new global::YamaEngine.Bricks.Network.BkNetInterpolationPooled();
                case "BkNetInterpolationBatched": return new global::YamaEngine.Bricks.Network.BkNetInterpolationBatched();
                case "BkNetInterpolationCached": return new global::YamaEngine.Bricks.Network.BkNetInterpolationCached();
                case "BkNetInterpolationStreamed": return new global::YamaEngine.Bricks.Network.BkNetInterpolationStreamed();
                case "BkNetInterpolationShared": return new global::YamaEngine.Bricks.Network.BkNetInterpolationShared();
                case "BkNetInterpolationDeterministic": return new global::YamaEngine.Bricks.Network.BkNetInterpolationDeterministic();
                case "BkNetInterpolationIncremental": return new global::YamaEngine.Bricks.Network.BkNetInterpolationIncremental();
                case "BkNetInterpolationVerified": return new global::YamaEngine.Bricks.Network.BkNetInterpolationVerified();
                case "BkNetAuthorityCompact": return new global::YamaEngine.Bricks.Network.BkNetAuthorityCompact();
                case "BkNetAuthorityFast": return new global::YamaEngine.Bricks.Network.BkNetAuthorityFast();
                case "BkNetAuthorityPooled": return new global::YamaEngine.Bricks.Network.BkNetAuthorityPooled();
                case "BkNetAuthorityBatched": return new global::YamaEngine.Bricks.Network.BkNetAuthorityBatched();
                case "BkNetAuthorityCached": return new global::YamaEngine.Bricks.Network.BkNetAuthorityCached();
                case "BkNetAuthorityStreamed": return new global::YamaEngine.Bricks.Network.BkNetAuthorityStreamed();
                case "BkNetAuthorityShared": return new global::YamaEngine.Bricks.Network.BkNetAuthorityShared();
                case "BkNetAuthorityDeterministic": return new global::YamaEngine.Bricks.Network.BkNetAuthorityDeterministic();
                case "BkNetAuthorityIncremental": return new global::YamaEngine.Bricks.Network.BkNetAuthorityIncremental();
                case "BkNetAuthorityVerified": return new global::YamaEngine.Bricks.Network.BkNetAuthorityVerified();
                case "BkNetSessionCompact": return new global::YamaEngine.Bricks.Network.BkNetSessionCompact();
                case "BkNetSessionFast": return new global::YamaEngine.Bricks.Network.BkNetSessionFast();
                case "BkNetSessionPooled": return new global::YamaEngine.Bricks.Network.BkNetSessionPooled();
                case "BkNetSessionBatched": return new global::YamaEngine.Bricks.Network.BkNetSessionBatched();
                case "BkNetSessionCached": return new global::YamaEngine.Bricks.Network.BkNetSessionCached();
                case "BkNetSessionStreamed": return new global::YamaEngine.Bricks.Network.BkNetSessionStreamed();
                case "BkNetSessionShared": return new global::YamaEngine.Bricks.Network.BkNetSessionShared();
                case "BkNetSessionDeterministic": return new global::YamaEngine.Bricks.Network.BkNetSessionDeterministic();
                case "BkNetSessionIncremental": return new global::YamaEngine.Bricks.Network.BkNetSessionIncremental();
                case "BkNetSessionVerified": return new global::YamaEngine.Bricks.Network.BkNetSessionVerified();
                case "BkNetChannelCompact": return new global::YamaEngine.Bricks.Network.BkNetChannelCompact();
                case "BkNetChannelFast": return new global::YamaEngine.Bricks.Network.BkNetChannelFast();
                case "BkNetChannelPooled": return new global::YamaEngine.Bricks.Network.BkNetChannelPooled();
                case "BkNetChannelBatched": return new global::YamaEngine.Bricks.Network.BkNetChannelBatched();
                case "BkNetChannelCached": return new global::YamaEngine.Bricks.Network.BkNetChannelCached();
                case "BkNetChannelStreamed": return new global::YamaEngine.Bricks.Network.BkNetChannelStreamed();
                case "BkNetChannelShared": return new global::YamaEngine.Bricks.Network.BkNetChannelShared();
                case "BkNetChannelDeterministic": return new global::YamaEngine.Bricks.Network.BkNetChannelDeterministic();
                case "BkNetChannelIncremental": return new global::YamaEngine.Bricks.Network.BkNetChannelIncremental();
                case "BkNetChannelVerified": return new global::YamaEngine.Bricks.Network.BkNetChannelVerified();
                case "BkNetBandwidthCompact": return new global::YamaEngine.Bricks.Network.BkNetBandwidthCompact();
                case "BkNetBandwidthFast": return new global::YamaEngine.Bricks.Network.BkNetBandwidthFast();
                case "BkNetBandwidthPooled": return new global::YamaEngine.Bricks.Network.BkNetBandwidthPooled();
                case "BkNetBandwidthBatched": return new global::YamaEngine.Bricks.Network.BkNetBandwidthBatched();
                case "BkNetBandwidthCached": return new global::YamaEngine.Bricks.Network.BkNetBandwidthCached();
                case "BkNetBandwidthStreamed": return new global::YamaEngine.Bricks.Network.BkNetBandwidthStreamed();
                case "BkNetBandwidthShared": return new global::YamaEngine.Bricks.Network.BkNetBandwidthShared();
                case "BkNetBandwidthDeterministic": return new global::YamaEngine.Bricks.Network.BkNetBandwidthDeterministic();
                case "BkNetBandwidthIncremental": return new global::YamaEngine.Bricks.Network.BkNetBandwidthIncremental();
                case "BkNetBandwidthVerified": return new global::YamaEngine.Bricks.Network.BkNetBandwidthVerified();
                case "BkNetLatencyCompact": return new global::YamaEngine.Bricks.Network.BkNetLatencyCompact();
                case "BkNetLatencyFast": return new global::YamaEngine.Bricks.Network.BkNetLatencyFast();
                case "BkNetLatencyPooled": return new global::YamaEngine.Bricks.Network.BkNetLatencyPooled();
                case "BkNetLatencyBatched": return new global::YamaEngine.Bricks.Network.BkNetLatencyBatched();
                case "BkNetLatencyCached": return new global::YamaEngine.Bricks.Network.BkNetLatencyCached();
                case "BkNetLatencyStreamed": return new global::YamaEngine.Bricks.Network.BkNetLatencyStreamed();
                case "BkNetLatencyShared": return new global::YamaEngine.Bricks.Network.BkNetLatencyShared();
                case "BkNetLatencyDeterministic": return new global::YamaEngine.Bricks.Network.BkNetLatencyDeterministic();
                case "BkNetLatencyIncremental": return new global::YamaEngine.Bricks.Network.BkNetLatencyIncremental();
                case "BkNetLatencyVerified": return new global::YamaEngine.Bricks.Network.BkNetLatencyVerified();
                case "BkNetRollbackCompact": return new global::YamaEngine.Bricks.Network.BkNetRollbackCompact();
                case "BkNetRollbackFast": return new global::YamaEngine.Bricks.Network.BkNetRollbackFast();
                case "BkNetRollbackPooled": return new global::YamaEngine.Bricks.Network.BkNetRollbackPooled();
                case "BkNetRollbackBatched": return new global::YamaEngine.Bricks.Network.BkNetRollbackBatched();
                case "BkNetRollbackCached": return new global::YamaEngine.Bricks.Network.BkNetRollbackCached();
                case "BkNetRollbackStreamed": return new global::YamaEngine.Bricks.Network.BkNetRollbackStreamed();
                case "BkNetRollbackShared": return new global::YamaEngine.Bricks.Network.BkNetRollbackShared();
                case "BkNetRollbackDeterministic": return new global::YamaEngine.Bricks.Network.BkNetRollbackDeterministic();
                case "BkNetRollbackIncremental": return new global::YamaEngine.Bricks.Network.BkNetRollbackIncremental();
                case "BkNetRollbackVerified": return new global::YamaEngine.Bricks.Network.BkNetRollbackVerified();
                case "BkNetDeltaCompact": return new global::YamaEngine.Bricks.Network.BkNetDeltaCompact();
                case "BkNetDeltaFast": return new global::YamaEngine.Bricks.Network.BkNetDeltaFast();
                case "BkNetDeltaPooled": return new global::YamaEngine.Bricks.Network.BkNetDeltaPooled();
                case "BkNetDeltaBatched": return new global::YamaEngine.Bricks.Network.BkNetDeltaBatched();
                case "BkNetDeltaCached": return new global::YamaEngine.Bricks.Network.BkNetDeltaCached();
                case "BkNetDeltaStreamed": return new global::YamaEngine.Bricks.Network.BkNetDeltaStreamed();
                case "BkNetDeltaShared": return new global::YamaEngine.Bricks.Network.BkNetDeltaShared();
                case "BkNetDeltaDeterministic": return new global::YamaEngine.Bricks.Network.BkNetDeltaDeterministic();
                case "BkNetDeltaIncremental": return new global::YamaEngine.Bricks.Network.BkNetDeltaIncremental();
                case "BkNetDeltaVerified": return new global::YamaEngine.Bricks.Network.BkNetDeltaVerified();
                case "BkNetHeartbeatCompact": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatCompact();
                case "BkNetHeartbeatFast": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatFast();
                case "BkNetHeartbeatPooled": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatPooled();
                case "BkNetHeartbeatBatched": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatBatched();
                case "BkNetHeartbeatCached": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatCached();
                case "BkNetHeartbeatStreamed": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatStreamed();
                case "BkNetHeartbeatShared": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatShared();
                case "BkNetHeartbeatDeterministic": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatDeterministic();
                case "BkNetHeartbeatIncremental": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatIncremental();
                case "BkNetHeartbeatVerified": return new global::YamaEngine.Bricks.Network.BkNetHeartbeatVerified();
                case "BkNetHandshakeCompact": return new global::YamaEngine.Bricks.Network.BkNetHandshakeCompact();
                case "BkNetHandshakeFast": return new global::YamaEngine.Bricks.Network.BkNetHandshakeFast();
                case "BkNetHandshakePooled": return new global::YamaEngine.Bricks.Network.BkNetHandshakePooled();
                case "BkNetHandshakeBatched": return new global::YamaEngine.Bricks.Network.BkNetHandshakeBatched();
                case "BkNetHandshakeCached": return new global::YamaEngine.Bricks.Network.BkNetHandshakeCached();
                case "BkNetHandshakeStreamed": return new global::YamaEngine.Bricks.Network.BkNetHandshakeStreamed();
                case "BkNetHandshakeShared": return new global::YamaEngine.Bricks.Network.BkNetHandshakeShared();
                case "BkNetHandshakeDeterministic": return new global::YamaEngine.Bricks.Network.BkNetHandshakeDeterministic();
                case "BkNetHandshakeIncremental": return new global::YamaEngine.Bricks.Network.BkNetHandshakeIncremental();
                case "BkNetHandshakeVerified": return new global::YamaEngine.Bricks.Network.BkNetHandshakeVerified();
                case "BkNetMatchCompact": return new global::YamaEngine.Bricks.Network.BkNetMatchCompact();
                case "BkNetMatchFast": return new global::YamaEngine.Bricks.Network.BkNetMatchFast();
                case "BkNetMatchPooled": return new global::YamaEngine.Bricks.Network.BkNetMatchPooled();
                case "BkNetMatchBatched": return new global::YamaEngine.Bricks.Network.BkNetMatchBatched();
                case "BkNetMatchCached": return new global::YamaEngine.Bricks.Network.BkNetMatchCached();
                case "BkNetMatchStreamed": return new global::YamaEngine.Bricks.Network.BkNetMatchStreamed();
                case "BkNetMatchShared": return new global::YamaEngine.Bricks.Network.BkNetMatchShared();
                case "BkNetMatchDeterministic": return new global::YamaEngine.Bricks.Network.BkNetMatchDeterministic();
                case "BkNetMatchIncremental": return new global::YamaEngine.Bricks.Network.BkNetMatchIncremental();
                case "BkNetMatchVerified": return new global::YamaEngine.Bricks.Network.BkNetMatchVerified();
                case "BkNetTransportCompact": return new global::YamaEngine.Bricks.Network.BkNetTransportCompact();
                case "BkNetTransportFast": return new global::YamaEngine.Bricks.Network.BkNetTransportFast();
                case "BkNetTransportPooled": return new global::YamaEngine.Bricks.Network.BkNetTransportPooled();
                case "BkNetTransportBatched": return new global::YamaEngine.Bricks.Network.BkNetTransportBatched();
                case "BkNetTransportCached": return new global::YamaEngine.Bricks.Network.BkNetTransportCached();
                case "BkNetTransportStreamed": return new global::YamaEngine.Bricks.Network.BkNetTransportStreamed();
                case "BkNetTransportShared": return new global::YamaEngine.Bricks.Network.BkNetTransportShared();
                case "BkNetTransportDeterministic": return new global::YamaEngine.Bricks.Network.BkNetTransportDeterministic();
                case "BkNetTransportIncremental": return new global::YamaEngine.Bricks.Network.BkNetTransportIncremental();
                case "BkNetTransportVerified": return new global::YamaEngine.Bricks.Network.BkNetTransportVerified();
                case "BkNetSerializerCompact": return new global::YamaEngine.Bricks.Network.BkNetSerializerCompact();
                case "BkNetSerializerFast": return new global::YamaEngine.Bricks.Network.BkNetSerializerFast();
                case "BkNetSerializerPooled": return new global::YamaEngine.Bricks.Network.BkNetSerializerPooled();
                case "BkNetSerializerBatched": return new global::YamaEngine.Bricks.Network.BkNetSerializerBatched();
                case "BkNetSerializerCached": return new global::YamaEngine.Bricks.Network.BkNetSerializerCached();
                case "BkNetSerializerStreamed": return new global::YamaEngine.Bricks.Network.BkNetSerializerStreamed();
                case "BkNetSerializerShared": return new global::YamaEngine.Bricks.Network.BkNetSerializerShared();
                case "BkNetSerializerDeterministic": return new global::YamaEngine.Bricks.Network.BkNetSerializerDeterministic();
                case "BkNetSerializerIncremental": return new global::YamaEngine.Bricks.Network.BkNetSerializerIncremental();
                case "BkNetSerializerVerified": return new global::YamaEngine.Bricks.Network.BkNetSerializerVerified();
                case "BkNetPriorityCompact": return new global::YamaEngine.Bricks.Network.BkNetPriorityCompact();
                case "BkNetPriorityFast": return new global::YamaEngine.Bricks.Network.BkNetPriorityFast();
                case "BkNetPriorityPooled": return new global::YamaEngine.Bricks.Network.BkNetPriorityPooled();
                case "BkNetPriorityBatched": return new global::YamaEngine.Bricks.Network.BkNetPriorityBatched();
                case "BkNetPriorityCached": return new global::YamaEngine.Bricks.Network.BkNetPriorityCached();
                case "BkNetPriorityStreamed": return new global::YamaEngine.Bricks.Network.BkNetPriorityStreamed();
                case "BkNetPriorityShared": return new global::YamaEngine.Bricks.Network.BkNetPriorityShared();
                case "BkNetPriorityDeterministic": return new global::YamaEngine.Bricks.Network.BkNetPriorityDeterministic();
                case "BkNetPriorityIncremental": return new global::YamaEngine.Bricks.Network.BkNetPriorityIncremental();
                case "BkNetPriorityVerified": return new global::YamaEngine.Bricks.Network.BkNetPriorityVerified();
                case "BkNetReliabilityCompact": return new global::YamaEngine.Bricks.Network.BkNetReliabilityCompact();
                case "BkNetReliabilityFast": return new global::YamaEngine.Bricks.Network.BkNetReliabilityFast();
                case "BkNetReliabilityPooled": return new global::YamaEngine.Bricks.Network.BkNetReliabilityPooled();
                case "BkNetReliabilityBatched": return new global::YamaEngine.Bricks.Network.BkNetReliabilityBatched();
                case "BkNetReliabilityCached": return new global::YamaEngine.Bricks.Network.BkNetReliabilityCached();
                case "BkNetReliabilityStreamed": return new global::YamaEngine.Bricks.Network.BkNetReliabilityStreamed();
                case "BkNetReliabilityShared": return new global::YamaEngine.Bricks.Network.BkNetReliabilityShared();
                case "BkNetReliabilityDeterministic": return new global::YamaEngine.Bricks.Network.BkNetReliabilityDeterministic();
                case "BkNetReliabilityIncremental": return new global::YamaEngine.Bricks.Network.BkNetReliabilityIncremental();
                case "BkNetReliabilityVerified": return new global::YamaEngine.Bricks.Network.BkNetReliabilityVerified();
                case "BkNetClockCompact": return new global::YamaEngine.Bricks.Network.BkNetClockCompact();
                case "BkNetClockFast": return new global::YamaEngine.Bricks.Network.BkNetClockFast();
                case "BkNetClockPooled": return new global::YamaEngine.Bricks.Network.BkNetClockPooled();
                case "BkNetClockBatched": return new global::YamaEngine.Bricks.Network.BkNetClockBatched();
                case "BkNetClockCached": return new global::YamaEngine.Bricks.Network.BkNetClockCached();
                case "BkNetClockStreamed": return new global::YamaEngine.Bricks.Network.BkNetClockStreamed();
                case "BkNetClockShared": return new global::YamaEngine.Bricks.Network.BkNetClockShared();
                case "BkNetClockDeterministic": return new global::YamaEngine.Bricks.Network.BkNetClockDeterministic();
                case "BkNetClockIncremental": return new global::YamaEngine.Bricks.Network.BkNetClockIncremental();
                case "BkNetClockVerified": return new global::YamaEngine.Bricks.Network.BkNetClockVerified();
                case "BkAniClipCompact": return new global::YamaEngine.Bricks.Animation.BkAniClipCompact();
                case "BkAniClipFast": return new global::YamaEngine.Bricks.Animation.BkAniClipFast();
                case "BkAniClipPooled": return new global::YamaEngine.Bricks.Animation.BkAniClipPooled();
                case "BkAniClipBatched": return new global::YamaEngine.Bricks.Animation.BkAniClipBatched();
                case "BkAniClipCached": return new global::YamaEngine.Bricks.Animation.BkAniClipCached();
                case "BkAniClipStreamed": return new global::YamaEngine.Bricks.Animation.BkAniClipStreamed();
                case "BkAniClipShared": return new global::YamaEngine.Bricks.Animation.BkAniClipShared();
                case "BkAniClipDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniClipDeterministic();
                case "BkAniClipIncremental": return new global::YamaEngine.Bricks.Animation.BkAniClipIncremental();
                case "BkAniClipVerified": return new global::YamaEngine.Bricks.Animation.BkAniClipVerified();
                case "BkAniStateCompact": return new global::YamaEngine.Bricks.Animation.BkAniStateCompact();
                case "BkAniStateFast": return new global::YamaEngine.Bricks.Animation.BkAniStateFast();
                case "BkAniStatePooled": return new global::YamaEngine.Bricks.Animation.BkAniStatePooled();
                case "BkAniStateBatched": return new global::YamaEngine.Bricks.Animation.BkAniStateBatched();
                case "BkAniStateCached": return new global::YamaEngine.Bricks.Animation.BkAniStateCached();
                case "BkAniStateStreamed": return new global::YamaEngine.Bricks.Animation.BkAniStateStreamed();
                case "BkAniStateShared": return new global::YamaEngine.Bricks.Animation.BkAniStateShared();
                case "BkAniStateDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniStateDeterministic();
                case "BkAniStateIncremental": return new global::YamaEngine.Bricks.Animation.BkAniStateIncremental();
                case "BkAniStateVerified": return new global::YamaEngine.Bricks.Animation.BkAniStateVerified();
                case "BkAniTransitionCompact": return new global::YamaEngine.Bricks.Animation.BkAniTransitionCompact();
                case "BkAniTransitionFast": return new global::YamaEngine.Bricks.Animation.BkAniTransitionFast();
                case "BkAniTransitionPooled": return new global::YamaEngine.Bricks.Animation.BkAniTransitionPooled();
                case "BkAniTransitionBatched": return new global::YamaEngine.Bricks.Animation.BkAniTransitionBatched();
                case "BkAniTransitionCached": return new global::YamaEngine.Bricks.Animation.BkAniTransitionCached();
                case "BkAniTransitionStreamed": return new global::YamaEngine.Bricks.Animation.BkAniTransitionStreamed();
                case "BkAniTransitionShared": return new global::YamaEngine.Bricks.Animation.BkAniTransitionShared();
                case "BkAniTransitionDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniTransitionDeterministic();
                case "BkAniTransitionIncremental": return new global::YamaEngine.Bricks.Animation.BkAniTransitionIncremental();
                case "BkAniTransitionVerified": return new global::YamaEngine.Bricks.Animation.BkAniTransitionVerified();
                case "BkAniBlendCompact": return new global::YamaEngine.Bricks.Animation.BkAniBlendCompact();
                case "BkAniBlendFast": return new global::YamaEngine.Bricks.Animation.BkAniBlendFast();
                case "BkAniBlendPooled": return new global::YamaEngine.Bricks.Animation.BkAniBlendPooled();
                case "BkAniBlendBatched": return new global::YamaEngine.Bricks.Animation.BkAniBlendBatched();
                case "BkAniBlendCached": return new global::YamaEngine.Bricks.Animation.BkAniBlendCached();
                case "BkAniBlendStreamed": return new global::YamaEngine.Bricks.Animation.BkAniBlendStreamed();
                case "BkAniBlendShared": return new global::YamaEngine.Bricks.Animation.BkAniBlendShared();
                case "BkAniBlendDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniBlendDeterministic();
                case "BkAniBlendIncremental": return new global::YamaEngine.Bricks.Animation.BkAniBlendIncremental();
                case "BkAniBlendVerified": return new global::YamaEngine.Bricks.Animation.BkAniBlendVerified();
                case "BkAniLayerCompact": return new global::YamaEngine.Bricks.Animation.BkAniLayerCompact();
                case "BkAniLayerFast": return new global::YamaEngine.Bricks.Animation.BkAniLayerFast();
                case "BkAniLayerPooled": return new global::YamaEngine.Bricks.Animation.BkAniLayerPooled();
                case "BkAniLayerBatched": return new global::YamaEngine.Bricks.Animation.BkAniLayerBatched();
                case "BkAniLayerCached": return new global::YamaEngine.Bricks.Animation.BkAniLayerCached();
                case "BkAniLayerStreamed": return new global::YamaEngine.Bricks.Animation.BkAniLayerStreamed();
                case "BkAniLayerShared": return new global::YamaEngine.Bricks.Animation.BkAniLayerShared();
                case "BkAniLayerDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniLayerDeterministic();
                case "BkAniLayerIncremental": return new global::YamaEngine.Bricks.Animation.BkAniLayerIncremental();
                case "BkAniLayerVerified": return new global::YamaEngine.Bricks.Animation.BkAniLayerVerified();
                case "BkAniMaskCompact": return new global::YamaEngine.Bricks.Animation.BkAniMaskCompact();
                case "BkAniMaskFast": return new global::YamaEngine.Bricks.Animation.BkAniMaskFast();
                case "BkAniMaskPooled": return new global::YamaEngine.Bricks.Animation.BkAniMaskPooled();
                case "BkAniMaskBatched": return new global::YamaEngine.Bricks.Animation.BkAniMaskBatched();
                case "BkAniMaskCached": return new global::YamaEngine.Bricks.Animation.BkAniMaskCached();
                case "BkAniMaskStreamed": return new global::YamaEngine.Bricks.Animation.BkAniMaskStreamed();
                case "BkAniMaskShared": return new global::YamaEngine.Bricks.Animation.BkAniMaskShared();
                case "BkAniMaskDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniMaskDeterministic();
                case "BkAniMaskIncremental": return new global::YamaEngine.Bricks.Animation.BkAniMaskIncremental();
                case "BkAniMaskVerified": return new global::YamaEngine.Bricks.Animation.BkAniMaskVerified();
                case "BkAniIkCompact": return new global::YamaEngine.Bricks.Animation.BkAniIkCompact();
                case "BkAniIkFast": return new global::YamaEngine.Bricks.Animation.BkAniIkFast();
                case "BkAniIkPooled": return new global::YamaEngine.Bricks.Animation.BkAniIkPooled();
                case "BkAniIkBatched": return new global::YamaEngine.Bricks.Animation.BkAniIkBatched();
                case "BkAniIkCached": return new global::YamaEngine.Bricks.Animation.BkAniIkCached();
                case "BkAniIkStreamed": return new global::YamaEngine.Bricks.Animation.BkAniIkStreamed();
                case "BkAniIkShared": return new global::YamaEngine.Bricks.Animation.BkAniIkShared();
                case "BkAniIkDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniIkDeterministic();
                case "BkAniIkIncremental": return new global::YamaEngine.Bricks.Animation.BkAniIkIncremental();
                case "BkAniIkVerified": return new global::YamaEngine.Bricks.Animation.BkAniIkVerified();
                case "BkAniBoneCompact": return new global::YamaEngine.Bricks.Animation.BkAniBoneCompact();
                case "BkAniBoneFast": return new global::YamaEngine.Bricks.Animation.BkAniBoneFast();
                case "BkAniBonePooled": return new global::YamaEngine.Bricks.Animation.BkAniBonePooled();
                case "BkAniBoneBatched": return new global::YamaEngine.Bricks.Animation.BkAniBoneBatched();
                case "BkAniBoneCached": return new global::YamaEngine.Bricks.Animation.BkAniBoneCached();
                case "BkAniBoneStreamed": return new global::YamaEngine.Bricks.Animation.BkAniBoneStreamed();
                case "BkAniBoneShared": return new global::YamaEngine.Bricks.Animation.BkAniBoneShared();
                case "BkAniBoneDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniBoneDeterministic();
                case "BkAniBoneIncremental": return new global::YamaEngine.Bricks.Animation.BkAniBoneIncremental();
                case "BkAniBoneVerified": return new global::YamaEngine.Bricks.Animation.BkAniBoneVerified();
                case "BkAniCurveCompact": return new global::YamaEngine.Bricks.Animation.BkAniCurveCompact();
                case "BkAniCurveFast": return new global::YamaEngine.Bricks.Animation.BkAniCurveFast();
                case "BkAniCurvePooled": return new global::YamaEngine.Bricks.Animation.BkAniCurvePooled();
                case "BkAniCurveBatched": return new global::YamaEngine.Bricks.Animation.BkAniCurveBatched();
                case "BkAniCurveCached": return new global::YamaEngine.Bricks.Animation.BkAniCurveCached();
                case "BkAniCurveStreamed": return new global::YamaEngine.Bricks.Animation.BkAniCurveStreamed();
                case "BkAniCurveShared": return new global::YamaEngine.Bricks.Animation.BkAniCurveShared();
                case "BkAniCurveDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniCurveDeterministic();
                case "BkAniCurveIncremental": return new global::YamaEngine.Bricks.Animation.BkAniCurveIncremental();
                case "BkAniCurveVerified": return new global::YamaEngine.Bricks.Animation.BkAniCurveVerified();
                case "BkAniEventCompact": return new global::YamaEngine.Bricks.Animation.BkAniEventCompact();
                case "BkAniEventFast": return new global::YamaEngine.Bricks.Animation.BkAniEventFast();
                case "BkAniEventPooled": return new global::YamaEngine.Bricks.Animation.BkAniEventPooled();
                case "BkAniEventBatched": return new global::YamaEngine.Bricks.Animation.BkAniEventBatched();
                case "BkAniEventCached": return new global::YamaEngine.Bricks.Animation.BkAniEventCached();
                case "BkAniEventStreamed": return new global::YamaEngine.Bricks.Animation.BkAniEventStreamed();
                case "BkAniEventShared": return new global::YamaEngine.Bricks.Animation.BkAniEventShared();
                case "BkAniEventDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniEventDeterministic();
                case "BkAniEventIncremental": return new global::YamaEngine.Bricks.Animation.BkAniEventIncremental();
                case "BkAniEventVerified": return new global::YamaEngine.Bricks.Animation.BkAniEventVerified();
                case "BkAniRetargetCompact": return new global::YamaEngine.Bricks.Animation.BkAniRetargetCompact();
                case "BkAniRetargetFast": return new global::YamaEngine.Bricks.Animation.BkAniRetargetFast();
                case "BkAniRetargetPooled": return new global::YamaEngine.Bricks.Animation.BkAniRetargetPooled();
                case "BkAniRetargetBatched": return new global::YamaEngine.Bricks.Animation.BkAniRetargetBatched();
                case "BkAniRetargetCached": return new global::YamaEngine.Bricks.Animation.BkAniRetargetCached();
                case "BkAniRetargetStreamed": return new global::YamaEngine.Bricks.Animation.BkAniRetargetStreamed();
                case "BkAniRetargetShared": return new global::YamaEngine.Bricks.Animation.BkAniRetargetShared();
                case "BkAniRetargetDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniRetargetDeterministic();
                case "BkAniRetargetIncremental": return new global::YamaEngine.Bricks.Animation.BkAniRetargetIncremental();
                case "BkAniRetargetVerified": return new global::YamaEngine.Bricks.Animation.BkAniRetargetVerified();
                case "BkAniPoseCompact": return new global::YamaEngine.Bricks.Animation.BkAniPoseCompact();
                case "BkAniPoseFast": return new global::YamaEngine.Bricks.Animation.BkAniPoseFast();
                case "BkAniPosePooled": return new global::YamaEngine.Bricks.Animation.BkAniPosePooled();
                case "BkAniPoseBatched": return new global::YamaEngine.Bricks.Animation.BkAniPoseBatched();
                case "BkAniPoseCached": return new global::YamaEngine.Bricks.Animation.BkAniPoseCached();
                case "BkAniPoseStreamed": return new global::YamaEngine.Bricks.Animation.BkAniPoseStreamed();
                case "BkAniPoseShared": return new global::YamaEngine.Bricks.Animation.BkAniPoseShared();
                case "BkAniPoseDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniPoseDeterministic();
                case "BkAniPoseIncremental": return new global::YamaEngine.Bricks.Animation.BkAniPoseIncremental();
                case "BkAniPoseVerified": return new global::YamaEngine.Bricks.Animation.BkAniPoseVerified();
                case "BkAniRootMotionCompact": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionCompact();
                case "BkAniRootMotionFast": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionFast();
                case "BkAniRootMotionPooled": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionPooled();
                case "BkAniRootMotionBatched": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionBatched();
                case "BkAniRootMotionCached": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionCached();
                case "BkAniRootMotionStreamed": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionStreamed();
                case "BkAniRootMotionShared": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionShared();
                case "BkAniRootMotionDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionDeterministic();
                case "BkAniRootMotionIncremental": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionIncremental();
                case "BkAniRootMotionVerified": return new global::YamaEngine.Bricks.Animation.BkAniRootMotionVerified();
                case "BkAniSyncCompact": return new global::YamaEngine.Bricks.Animation.BkAniSyncCompact();
                case "BkAniSyncFast": return new global::YamaEngine.Bricks.Animation.BkAniSyncFast();
                case "BkAniSyncPooled": return new global::YamaEngine.Bricks.Animation.BkAniSyncPooled();
                case "BkAniSyncBatched": return new global::YamaEngine.Bricks.Animation.BkAniSyncBatched();
                case "BkAniSyncCached": return new global::YamaEngine.Bricks.Animation.BkAniSyncCached();
                case "BkAniSyncStreamed": return new global::YamaEngine.Bricks.Animation.BkAniSyncStreamed();
                case "BkAniSyncShared": return new global::YamaEngine.Bricks.Animation.BkAniSyncShared();
                case "BkAniSyncDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniSyncDeterministic();
                case "BkAniSyncIncremental": return new global::YamaEngine.Bricks.Animation.BkAniSyncIncremental();
                case "BkAniSyncVerified": return new global::YamaEngine.Bricks.Animation.BkAniSyncVerified();
                case "BkAniTimelineCompact": return new global::YamaEngine.Bricks.Animation.BkAniTimelineCompact();
                case "BkAniTimelineFast": return new global::YamaEngine.Bricks.Animation.BkAniTimelineFast();
                case "BkAniTimelinePooled": return new global::YamaEngine.Bricks.Animation.BkAniTimelinePooled();
                case "BkAniTimelineBatched": return new global::YamaEngine.Bricks.Animation.BkAniTimelineBatched();
                case "BkAniTimelineCached": return new global::YamaEngine.Bricks.Animation.BkAniTimelineCached();
                case "BkAniTimelineStreamed": return new global::YamaEngine.Bricks.Animation.BkAniTimelineStreamed();
                case "BkAniTimelineShared": return new global::YamaEngine.Bricks.Animation.BkAniTimelineShared();
                case "BkAniTimelineDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniTimelineDeterministic();
                case "BkAniTimelineIncremental": return new global::YamaEngine.Bricks.Animation.BkAniTimelineIncremental();
                case "BkAniTimelineVerified": return new global::YamaEngine.Bricks.Animation.BkAniTimelineVerified();
                case "BkAniParameterCompact": return new global::YamaEngine.Bricks.Animation.BkAniParameterCompact();
                case "BkAniParameterFast": return new global::YamaEngine.Bricks.Animation.BkAniParameterFast();
                case "BkAniParameterPooled": return new global::YamaEngine.Bricks.Animation.BkAniParameterPooled();
                case "BkAniParameterBatched": return new global::YamaEngine.Bricks.Animation.BkAniParameterBatched();
                case "BkAniParameterCached": return new global::YamaEngine.Bricks.Animation.BkAniParameterCached();
                case "BkAniParameterStreamed": return new global::YamaEngine.Bricks.Animation.BkAniParameterStreamed();
                case "BkAniParameterShared": return new global::YamaEngine.Bricks.Animation.BkAniParameterShared();
                case "BkAniParameterDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniParameterDeterministic();
                case "BkAniParameterIncremental": return new global::YamaEngine.Bricks.Animation.BkAniParameterIncremental();
                case "BkAniParameterVerified": return new global::YamaEngine.Bricks.Animation.BkAniParameterVerified();
                case "BkAniWeightCompact": return new global::YamaEngine.Bricks.Animation.BkAniWeightCompact();
                case "BkAniWeightFast": return new global::YamaEngine.Bricks.Animation.BkAniWeightFast();
                case "BkAniWeightPooled": return new global::YamaEngine.Bricks.Animation.BkAniWeightPooled();
                case "BkAniWeightBatched": return new global::YamaEngine.Bricks.Animation.BkAniWeightBatched();
                case "BkAniWeightCached": return new global::YamaEngine.Bricks.Animation.BkAniWeightCached();
                case "BkAniWeightStreamed": return new global::YamaEngine.Bricks.Animation.BkAniWeightStreamed();
                case "BkAniWeightShared": return new global::YamaEngine.Bricks.Animation.BkAniWeightShared();
                case "BkAniWeightDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniWeightDeterministic();
                case "BkAniWeightIncremental": return new global::YamaEngine.Bricks.Animation.BkAniWeightIncremental();
                case "BkAniWeightVerified": return new global::YamaEngine.Bricks.Animation.BkAniWeightVerified();
                case "BkAniFadeCompact": return new global::YamaEngine.Bricks.Animation.BkAniFadeCompact();
                case "BkAniFadeFast": return new global::YamaEngine.Bricks.Animation.BkAniFadeFast();
                case "BkAniFadePooled": return new global::YamaEngine.Bricks.Animation.BkAniFadePooled();
                case "BkAniFadeBatched": return new global::YamaEngine.Bricks.Animation.BkAniFadeBatched();
                case "BkAniFadeCached": return new global::YamaEngine.Bricks.Animation.BkAniFadeCached();
                case "BkAniFadeStreamed": return new global::YamaEngine.Bricks.Animation.BkAniFadeStreamed();
                case "BkAniFadeShared": return new global::YamaEngine.Bricks.Animation.BkAniFadeShared();
                case "BkAniFadeDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniFadeDeterministic();
                case "BkAniFadeIncremental": return new global::YamaEngine.Bricks.Animation.BkAniFadeIncremental();
                case "BkAniFadeVerified": return new global::YamaEngine.Bricks.Animation.BkAniFadeVerified();
                case "BkAniMirrorCompact": return new global::YamaEngine.Bricks.Animation.BkAniMirrorCompact();
                case "BkAniMirrorFast": return new global::YamaEngine.Bricks.Animation.BkAniMirrorFast();
                case "BkAniMirrorPooled": return new global::YamaEngine.Bricks.Animation.BkAniMirrorPooled();
                case "BkAniMirrorBatched": return new global::YamaEngine.Bricks.Animation.BkAniMirrorBatched();
                case "BkAniMirrorCached": return new global::YamaEngine.Bricks.Animation.BkAniMirrorCached();
                case "BkAniMirrorStreamed": return new global::YamaEngine.Bricks.Animation.BkAniMirrorStreamed();
                case "BkAniMirrorShared": return new global::YamaEngine.Bricks.Animation.BkAniMirrorShared();
                case "BkAniMirrorDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniMirrorDeterministic();
                case "BkAniMirrorIncremental": return new global::YamaEngine.Bricks.Animation.BkAniMirrorIncremental();
                case "BkAniMirrorVerified": return new global::YamaEngine.Bricks.Animation.BkAniMirrorVerified();
                case "BkAniRigCompact": return new global::YamaEngine.Bricks.Animation.BkAniRigCompact();
                case "BkAniRigFast": return new global::YamaEngine.Bricks.Animation.BkAniRigFast();
                case "BkAniRigPooled": return new global::YamaEngine.Bricks.Animation.BkAniRigPooled();
                case "BkAniRigBatched": return new global::YamaEngine.Bricks.Animation.BkAniRigBatched();
                case "BkAniRigCached": return new global::YamaEngine.Bricks.Animation.BkAniRigCached();
                case "BkAniRigStreamed": return new global::YamaEngine.Bricks.Animation.BkAniRigStreamed();
                case "BkAniRigShared": return new global::YamaEngine.Bricks.Animation.BkAniRigShared();
                case "BkAniRigDeterministic": return new global::YamaEngine.Bricks.Animation.BkAniRigDeterministic();
                case "BkAniRigIncremental": return new global::YamaEngine.Bricks.Animation.BkAniRigIncremental();
                case "BkAniRigVerified": return new global::YamaEngine.Bricks.Animation.BkAniRigVerified();
                case "BkVfxEmitterCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterCompact();
                case "BkVfxEmitterFast": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterFast();
                case "BkVfxEmitterPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterPooled();
                case "BkVfxEmitterBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterBatched();
                case "BkVfxEmitterCached": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterCached();
                case "BkVfxEmitterStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed();
                case "BkVfxEmitterShared": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterShared();
                case "BkVfxEmitterDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic();
                case "BkVfxEmitterIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental();
                case "BkVfxEmitterVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxEmitterVerified();
                case "BkVfxParticleCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleCompact();
                case "BkVfxParticleFast": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleFast();
                case "BkVfxParticlePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxParticlePooled();
                case "BkVfxParticleBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleBatched();
                case "BkVfxParticleCached": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleCached();
                case "BkVfxParticleStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleStreamed();
                case "BkVfxParticleShared": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleShared();
                case "BkVfxParticleDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic();
                case "BkVfxParticleIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleIncremental();
                case "BkVfxParticleVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxParticleVerified();
                case "BkVfxBurstCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstCompact();
                case "BkVfxBurstFast": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstFast();
                case "BkVfxBurstPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstPooled();
                case "BkVfxBurstBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstBatched();
                case "BkVfxBurstCached": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstCached();
                case "BkVfxBurstStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstStreamed();
                case "BkVfxBurstShared": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstShared();
                case "BkVfxBurstDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic();
                case "BkVfxBurstIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstIncremental();
                case "BkVfxBurstVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxBurstVerified();
                case "BkVfxAttractorCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorCompact();
                case "BkVfxAttractorFast": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorFast();
                case "BkVfxAttractorPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorPooled();
                case "BkVfxAttractorBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorBatched();
                case "BkVfxAttractorCached": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorCached();
                case "BkVfxAttractorStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed();
                case "BkVfxAttractorShared": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorShared();
                case "BkVfxAttractorDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic();
                case "BkVfxAttractorIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental();
                case "BkVfxAttractorVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxAttractorVerified();
                case "BkVfxNoiseCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseCompact();
                case "BkVfxNoiseFast": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseFast();
                case "BkVfxNoisePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxNoisePooled();
                case "BkVfxNoiseBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseBatched();
                case "BkVfxNoiseCached": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseCached();
                case "BkVfxNoiseStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed();
                case "BkVfxNoiseShared": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseShared();
                case "BkVfxNoiseDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic();
                case "BkVfxNoiseIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental();
                case "BkVfxNoiseVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxNoiseVerified();
                case "BkVfxForceCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxForceCompact();
                case "BkVfxForceFast": return new global::YamaEngine.Bricks.Vfx.BkVfxForceFast();
                case "BkVfxForcePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxForcePooled();
                case "BkVfxForceBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxForceBatched();
                case "BkVfxForceCached": return new global::YamaEngine.Bricks.Vfx.BkVfxForceCached();
                case "BkVfxForceStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxForceStreamed();
                case "BkVfxForceShared": return new global::YamaEngine.Bricks.Vfx.BkVfxForceShared();
                case "BkVfxForceDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxForceDeterministic();
                case "BkVfxForceIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxForceIncremental();
                case "BkVfxForceVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxForceVerified();
                case "BkVfxribbonCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonCompact();
                case "BkVfxribbonFast": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonFast();
                case "BkVfxribbonPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonPooled();
                case "BkVfxribbonBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonBatched();
                case "BkVfxribbonCached": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonCached();
                case "BkVfxribbonStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonStreamed();
                case "BkVfxribbonShared": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonShared();
                case "BkVfxribbonDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic();
                case "BkVfxribbonIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonIncremental();
                case "BkVfxribbonVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxribbonVerified();
                case "BkVfxRibbonCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonCompact();
                case "BkVfxRibbonFast": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonFast();
                case "BkVfxRibbonPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonPooled();
                case "BkVfxRibbonBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonBatched();
                case "BkVfxRibbonCached": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonCached();
                case "BkVfxRibbonStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed();
                case "BkVfxRibbonShared": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonShared();
                case "BkVfxRibbonDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic();
                case "BkVfxRibbonIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental();
                case "BkVfxRibbonVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxRibbonVerified();
                case "BkVfxTrailCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailCompact();
                case "BkVfxTrailFast": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailFast();
                case "BkVfxTrailPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailPooled();
                case "BkVfxTrailBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailBatched();
                case "BkVfxTrailCached": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailCached();
                case "BkVfxTrailStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailStreamed();
                case "BkVfxTrailShared": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailShared();
                case "BkVfxTrailDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic();
                case "BkVfxTrailIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailIncremental();
                case "BkVfxTrailVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxTrailVerified();
                case "BkVfxGlowCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowCompact();
                case "BkVfxGlowFast": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowFast();
                case "BkVfxGlowPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowPooled();
                case "BkVfxGlowBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowBatched();
                case "BkVfxGlowCached": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowCached();
                case "BkVfxGlowStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowStreamed();
                case "BkVfxGlowShared": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowShared();
                case "BkVfxGlowDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic();
                case "BkVfxGlowIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowIncremental();
                case "BkVfxGlowVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxGlowVerified();
                case "BkVfxShockwaveCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact();
                case "BkVfxShockwaveFast": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveFast();
                case "BkVfxShockwavePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwavePooled();
                case "BkVfxShockwaveBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched();
                case "BkVfxShockwaveCached": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveCached();
                case "BkVfxShockwaveStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed();
                case "BkVfxShockwaveShared": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveShared();
                case "BkVfxShockwaveDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic();
                case "BkVfxShockwaveIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental();
                case "BkVfxShockwaveVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified();
                case "BkVfxDebrisCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisCompact();
                case "BkVfxDebrisFast": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisFast();
                case "BkVfxDebrisPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisPooled();
                case "BkVfxDebrisBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisBatched();
                case "BkVfxDebrisCached": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisCached();
                case "BkVfxDebrisStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed();
                case "BkVfxDebrisShared": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisShared();
                case "BkVfxDebrisDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic();
                case "BkVfxDebrisIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental();
                case "BkVfxDebrisVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxDebrisVerified();
                case "BkVfxSplashCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashCompact();
                case "BkVfxSplashFast": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashFast();
                case "BkVfxSplashPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashPooled();
                case "BkVfxSplashBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashBatched();
                case "BkVfxSplashCached": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashCached();
                case "BkVfxSplashStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashStreamed();
                case "BkVfxSplashShared": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashShared();
                case "BkVfxSplashDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic();
                case "BkVfxSplashIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashIncremental();
                case "BkVfxSplashVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxSplashVerified();
                case "BkVfxSmokeCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeCompact();
                case "BkVfxSmokeFast": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeFast();
                case "BkVfxSmokePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokePooled();
                case "BkVfxSmokeBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeBatched();
                case "BkVfxSmokeCached": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeCached();
                case "BkVfxSmokeStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed();
                case "BkVfxSmokeShared": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeShared();
                case "BkVfxSmokeDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic();
                case "BkVfxSmokeIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental();
                case "BkVfxSmokeVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxSmokeVerified();
                case "BkVfxSparkCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkCompact();
                case "BkVfxSparkFast": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkFast();
                case "BkVfxSparkPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkPooled();
                case "BkVfxSparkBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkBatched();
                case "BkVfxSparkCached": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkCached();
                case "BkVfxSparkStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkStreamed();
                case "BkVfxSparkShared": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkShared();
                case "BkVfxSparkDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic();
                case "BkVfxSparkIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkIncremental();
                case "BkVfxSparkVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxSparkVerified();
                case "BkVfxDissolveCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveCompact();
                case "BkVfxDissolveFast": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveFast();
                case "BkVfxDissolvePooled": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolvePooled();
                case "BkVfxDissolveBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveBatched();
                case "BkVfxDissolveCached": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveCached();
                case "BkVfxDissolveStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed();
                case "BkVfxDissolveShared": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveShared();
                case "BkVfxDissolveDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic();
                case "BkVfxDissolveIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental();
                case "BkVfxDissolveVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxDissolveVerified();
                case "BkVfxDistortionCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionCompact();
                case "BkVfxDistortionFast": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionFast();
                case "BkVfxDistortionPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionPooled();
                case "BkVfxDistortionBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionBatched();
                case "BkVfxDistortionCached": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionCached();
                case "BkVfxDistortionStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed();
                case "BkVfxDistortionShared": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionShared();
                case "BkVfxDistortionDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic();
                case "BkVfxDistortionIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental();
                case "BkVfxDistortionVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxDistortionVerified();
                case "BkVfxLightCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxLightCompact();
                case "BkVfxLightFast": return new global::YamaEngine.Bricks.Vfx.BkVfxLightFast();
                case "BkVfxLightPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxLightPooled();
                case "BkVfxLightBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxLightBatched();
                case "BkVfxLightCached": return new global::YamaEngine.Bricks.Vfx.BkVfxLightCached();
                case "BkVfxLightStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxLightStreamed();
                case "BkVfxLightShared": return new global::YamaEngine.Bricks.Vfx.BkVfxLightShared();
                case "BkVfxLightDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxLightDeterministic();
                case "BkVfxLightIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxLightIncremental();
                case "BkVfxLightVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxLightVerified();
                case "BkVfxDecalCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalCompact();
                case "BkVfxDecalFast": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalFast();
                case "BkVfxDecalPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalPooled();
                case "BkVfxDecalBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalBatched();
                case "BkVfxDecalCached": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalCached();
                case "BkVfxDecalStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalStreamed();
                case "BkVfxDecalShared": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalShared();
                case "BkVfxDecalDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic();
                case "BkVfxDecalIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalIncremental();
                case "BkVfxDecalVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxDecalVerified();
                case "BkVfxFieldCompact": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldCompact();
                case "BkVfxFieldFast": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldFast();
                case "BkVfxFieldPooled": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldPooled();
                case "BkVfxFieldBatched": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldBatched();
                case "BkVfxFieldCached": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldCached();
                case "BkVfxFieldStreamed": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldStreamed();
                case "BkVfxFieldShared": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldShared();
                case "BkVfxFieldDeterministic": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic();
                case "BkVfxFieldIncremental": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldIncremental();
                case "BkVfxFieldVerified": return new global::YamaEngine.Bricks.Vfx.BkVfxFieldVerified();
                case "BkWorChunkCompact": return new global::YamaEngine.Bricks.World.BkWorChunkCompact();
                case "BkWorChunkFast": return new global::YamaEngine.Bricks.World.BkWorChunkFast();
                case "BkWorChunkPooled": return new global::YamaEngine.Bricks.World.BkWorChunkPooled();
                case "BkWorChunkBatched": return new global::YamaEngine.Bricks.World.BkWorChunkBatched();
                case "BkWorChunkCached": return new global::YamaEngine.Bricks.World.BkWorChunkCached();
                case "BkWorChunkStreamed": return new global::YamaEngine.Bricks.World.BkWorChunkStreamed();
                case "BkWorChunkShared": return new global::YamaEngine.Bricks.World.BkWorChunkShared();
                case "BkWorChunkDeterministic": return new global::YamaEngine.Bricks.World.BkWorChunkDeterministic();
                case "BkWorChunkIncremental": return new global::YamaEngine.Bricks.World.BkWorChunkIncremental();
                case "BkWorChunkVerified": return new global::YamaEngine.Bricks.World.BkWorChunkVerified();
                case "BkWorTileCompact": return new global::YamaEngine.Bricks.World.BkWorTileCompact();
                case "BkWorTileFast": return new global::YamaEngine.Bricks.World.BkWorTileFast();
                case "BkWorTilePooled": return new global::YamaEngine.Bricks.World.BkWorTilePooled();
                case "BkWorTileBatched": return new global::YamaEngine.Bricks.World.BkWorTileBatched();
                case "BkWorTileCached": return new global::YamaEngine.Bricks.World.BkWorTileCached();
                case "BkWorTileStreamed": return new global::YamaEngine.Bricks.World.BkWorTileStreamed();
                case "BkWorTileShared": return new global::YamaEngine.Bricks.World.BkWorTileShared();
                case "BkWorTileDeterministic": return new global::YamaEngine.Bricks.World.BkWorTileDeterministic();
                case "BkWorTileIncremental": return new global::YamaEngine.Bricks.World.BkWorTileIncremental();
                case "BkWorTileVerified": return new global::YamaEngine.Bricks.World.BkWorTileVerified();
                case "BkWorBiomeCompact": return new global::YamaEngine.Bricks.World.BkWorBiomeCompact();
                case "BkWorBiomeFast": return new global::YamaEngine.Bricks.World.BkWorBiomeFast();
                case "BkWorBiomePooled": return new global::YamaEngine.Bricks.World.BkWorBiomePooled();
                case "BkWorBiomeBatched": return new global::YamaEngine.Bricks.World.BkWorBiomeBatched();
                case "BkWorBiomeCached": return new global::YamaEngine.Bricks.World.BkWorBiomeCached();
                case "BkWorBiomeStreamed": return new global::YamaEngine.Bricks.World.BkWorBiomeStreamed();
                case "BkWorBiomeShared": return new global::YamaEngine.Bricks.World.BkWorBiomeShared();
                case "BkWorBiomeDeterministic": return new global::YamaEngine.Bricks.World.BkWorBiomeDeterministic();
                case "BkWorBiomeIncremental": return new global::YamaEngine.Bricks.World.BkWorBiomeIncremental();
                case "BkWorBiomeVerified": return new global::YamaEngine.Bricks.World.BkWorBiomeVerified();
                case "BkWorWeatherCompact": return new global::YamaEngine.Bricks.World.BkWorWeatherCompact();
                case "BkWorWeatherFast": return new global::YamaEngine.Bricks.World.BkWorWeatherFast();
                case "BkWorWeatherPooled": return new global::YamaEngine.Bricks.World.BkWorWeatherPooled();
                case "BkWorWeatherBatched": return new global::YamaEngine.Bricks.World.BkWorWeatherBatched();
                case "BkWorWeatherCached": return new global::YamaEngine.Bricks.World.BkWorWeatherCached();
                case "BkWorWeatherStreamed": return new global::YamaEngine.Bricks.World.BkWorWeatherStreamed();
                case "BkWorWeatherShared": return new global::YamaEngine.Bricks.World.BkWorWeatherShared();
                case "BkWorWeatherDeterministic": return new global::YamaEngine.Bricks.World.BkWorWeatherDeterministic();
                case "BkWorWeatherIncremental": return new global::YamaEngine.Bricks.World.BkWorWeatherIncremental();
                case "BkWorWeatherVerified": return new global::YamaEngine.Bricks.World.BkWorWeatherVerified();
                case "BkWorTimeOfDayCompact": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayCompact();
                case "BkWorTimeOfDayFast": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayFast();
                case "BkWorTimeOfDayPooled": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayPooled();
                case "BkWorTimeOfDayBatched": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayBatched();
                case "BkWorTimeOfDayCached": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayCached();
                case "BkWorTimeOfDayStreamed": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayStreamed();
                case "BkWorTimeOfDayShared": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayShared();
                case "BkWorTimeOfDayDeterministic": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic();
                case "BkWorTimeOfDayIncremental": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayIncremental();
                case "BkWorTimeOfDayVerified": return new global::YamaEngine.Bricks.World.BkWorTimeOfDayVerified();
                case "BkWorTerrainCompact": return new global::YamaEngine.Bricks.World.BkWorTerrainCompact();
                case "BkWorTerrainFast": return new global::YamaEngine.Bricks.World.BkWorTerrainFast();
                case "BkWorTerrainPooled": return new global::YamaEngine.Bricks.World.BkWorTerrainPooled();
                case "BkWorTerrainBatched": return new global::YamaEngine.Bricks.World.BkWorTerrainBatched();
                case "BkWorTerrainCached": return new global::YamaEngine.Bricks.World.BkWorTerrainCached();
                case "BkWorTerrainStreamed": return new global::YamaEngine.Bricks.World.BkWorTerrainStreamed();
                case "BkWorTerrainShared": return new global::YamaEngine.Bricks.World.BkWorTerrainShared();
                case "BkWorTerrainDeterministic": return new global::YamaEngine.Bricks.World.BkWorTerrainDeterministic();
                case "BkWorTerrainIncremental": return new global::YamaEngine.Bricks.World.BkWorTerrainIncremental();
                case "BkWorTerrainVerified": return new global::YamaEngine.Bricks.World.BkWorTerrainVerified();
                case "BkWorFoliageCompact": return new global::YamaEngine.Bricks.World.BkWorFoliageCompact();
                case "BkWorFoliageFast": return new global::YamaEngine.Bricks.World.BkWorFoliageFast();
                case "BkWorFoliagePooled": return new global::YamaEngine.Bricks.World.BkWorFoliagePooled();
                case "BkWorFoliageBatched": return new global::YamaEngine.Bricks.World.BkWorFoliageBatched();
                case "BkWorFoliageCached": return new global::YamaEngine.Bricks.World.BkWorFoliageCached();
                case "BkWorFoliageStreamed": return new global::YamaEngine.Bricks.World.BkWorFoliageStreamed();
                case "BkWorFoliageShared": return new global::YamaEngine.Bricks.World.BkWorFoliageShared();
                case "BkWorFoliageDeterministic": return new global::YamaEngine.Bricks.World.BkWorFoliageDeterministic();
                case "BkWorFoliageIncremental": return new global::YamaEngine.Bricks.World.BkWorFoliageIncremental();
                case "BkWorFoliageVerified": return new global::YamaEngine.Bricks.World.BkWorFoliageVerified();
                case "BkWorWaterCompact": return new global::YamaEngine.Bricks.World.BkWorWaterCompact();
                case "BkWorWaterFast": return new global::YamaEngine.Bricks.World.BkWorWaterFast();
                case "BkWorWaterPooled": return new global::YamaEngine.Bricks.World.BkWorWaterPooled();
                case "BkWorWaterBatched": return new global::YamaEngine.Bricks.World.BkWorWaterBatched();
                case "BkWorWaterCached": return new global::YamaEngine.Bricks.World.BkWorWaterCached();
                case "BkWorWaterStreamed": return new global::YamaEngine.Bricks.World.BkWorWaterStreamed();
                case "BkWorWaterShared": return new global::YamaEngine.Bricks.World.BkWorWaterShared();
                case "BkWorWaterDeterministic": return new global::YamaEngine.Bricks.World.BkWorWaterDeterministic();
                case "BkWorWaterIncremental": return new global::YamaEngine.Bricks.World.BkWorWaterIncremental();
                case "BkWorWaterVerified": return new global::YamaEngine.Bricks.World.BkWorWaterVerified();
                case "BkWorSkyCompact": return new global::YamaEngine.Bricks.World.BkWorSkyCompact();
                case "BkWorSkyFast": return new global::YamaEngine.Bricks.World.BkWorSkyFast();
                case "BkWorSkyPooled": return new global::YamaEngine.Bricks.World.BkWorSkyPooled();
                case "BkWorSkyBatched": return new global::YamaEngine.Bricks.World.BkWorSkyBatched();
                case "BkWorSkyCached": return new global::YamaEngine.Bricks.World.BkWorSkyCached();
                case "BkWorSkyStreamed": return new global::YamaEngine.Bricks.World.BkWorSkyStreamed();
                case "BkWorSkyShared": return new global::YamaEngine.Bricks.World.BkWorSkyShared();
                case "BkWorSkyDeterministic": return new global::YamaEngine.Bricks.World.BkWorSkyDeterministic();
                case "BkWorSkyIncremental": return new global::YamaEngine.Bricks.World.BkWorSkyIncremental();
                case "BkWorSkyVerified": return new global::YamaEngine.Bricks.World.BkWorSkyVerified();
                case "BkWorNavRegionCompact": return new global::YamaEngine.Bricks.World.BkWorNavRegionCompact();
                case "BkWorNavRegionFast": return new global::YamaEngine.Bricks.World.BkWorNavRegionFast();
                case "BkWorNavRegionPooled": return new global::YamaEngine.Bricks.World.BkWorNavRegionPooled();
                case "BkWorNavRegionBatched": return new global::YamaEngine.Bricks.World.BkWorNavRegionBatched();
                case "BkWorNavRegionCached": return new global::YamaEngine.Bricks.World.BkWorNavRegionCached();
                case "BkWorNavRegionStreamed": return new global::YamaEngine.Bricks.World.BkWorNavRegionStreamed();
                case "BkWorNavRegionShared": return new global::YamaEngine.Bricks.World.BkWorNavRegionShared();
                case "BkWorNavRegionDeterministic": return new global::YamaEngine.Bricks.World.BkWorNavRegionDeterministic();
                case "BkWorNavRegionIncremental": return new global::YamaEngine.Bricks.World.BkWorNavRegionIncremental();
                case "BkWorNavRegionVerified": return new global::YamaEngine.Bricks.World.BkWorNavRegionVerified();
                case "BkWorPortalCompact": return new global::YamaEngine.Bricks.World.BkWorPortalCompact();
                case "BkWorPortalFast": return new global::YamaEngine.Bricks.World.BkWorPortalFast();
                case "BkWorPortalPooled": return new global::YamaEngine.Bricks.World.BkWorPortalPooled();
                case "BkWorPortalBatched": return new global::YamaEngine.Bricks.World.BkWorPortalBatched();
                case "BkWorPortalCached": return new global::YamaEngine.Bricks.World.BkWorPortalCached();
                case "BkWorPortalStreamed": return new global::YamaEngine.Bricks.World.BkWorPortalStreamed();
                case "BkWorPortalShared": return new global::YamaEngine.Bricks.World.BkWorPortalShared();
                case "BkWorPortalDeterministic": return new global::YamaEngine.Bricks.World.BkWorPortalDeterministic();
                case "BkWorPortalIncremental": return new global::YamaEngine.Bricks.World.BkWorPortalIncremental();
                case "BkWorPortalVerified": return new global::YamaEngine.Bricks.World.BkWorPortalVerified();
                case "BkWorStreamingCompact": return new global::YamaEngine.Bricks.World.BkWorStreamingCompact();
                case "BkWorStreamingFast": return new global::YamaEngine.Bricks.World.BkWorStreamingFast();
                case "BkWorStreamingPooled": return new global::YamaEngine.Bricks.World.BkWorStreamingPooled();
                case "BkWorStreamingBatched": return new global::YamaEngine.Bricks.World.BkWorStreamingBatched();
                case "BkWorStreamingCached": return new global::YamaEngine.Bricks.World.BkWorStreamingCached();
                case "BkWorStreamingStreamed": return new global::YamaEngine.Bricks.World.BkWorStreamingStreamed();
                case "BkWorStreamingShared": return new global::YamaEngine.Bricks.World.BkWorStreamingShared();
                case "BkWorStreamingDeterministic": return new global::YamaEngine.Bricks.World.BkWorStreamingDeterministic();
                case "BkWorStreamingIncremental": return new global::YamaEngine.Bricks.World.BkWorStreamingIncremental();
                case "BkWorStreamingVerified": return new global::YamaEngine.Bricks.World.BkWorStreamingVerified();
                case "BkWorLightProbeCompact": return new global::YamaEngine.Bricks.World.BkWorLightProbeCompact();
                case "BkWorLightProbeFast": return new global::YamaEngine.Bricks.World.BkWorLightProbeFast();
                case "BkWorLightProbePooled": return new global::YamaEngine.Bricks.World.BkWorLightProbePooled();
                case "BkWorLightProbeBatched": return new global::YamaEngine.Bricks.World.BkWorLightProbeBatched();
                case "BkWorLightProbeCached": return new global::YamaEngine.Bricks.World.BkWorLightProbeCached();
                case "BkWorLightProbeStreamed": return new global::YamaEngine.Bricks.World.BkWorLightProbeStreamed();
                case "BkWorLightProbeShared": return new global::YamaEngine.Bricks.World.BkWorLightProbeShared();
                case "BkWorLightProbeDeterministic": return new global::YamaEngine.Bricks.World.BkWorLightProbeDeterministic();
                case "BkWorLightProbeIncremental": return new global::YamaEngine.Bricks.World.BkWorLightProbeIncremental();
                case "BkWorLightProbeVerified": return new global::YamaEngine.Bricks.World.BkWorLightProbeVerified();
                case "BkWorZoneCompact": return new global::YamaEngine.Bricks.World.BkWorZoneCompact();
                case "BkWorZoneFast": return new global::YamaEngine.Bricks.World.BkWorZoneFast();
                case "BkWorZonePooled": return new global::YamaEngine.Bricks.World.BkWorZonePooled();
                case "BkWorZoneBatched": return new global::YamaEngine.Bricks.World.BkWorZoneBatched();
                case "BkWorZoneCached": return new global::YamaEngine.Bricks.World.BkWorZoneCached();
                case "BkWorZoneStreamed": return new global::YamaEngine.Bricks.World.BkWorZoneStreamed();
                case "BkWorZoneShared": return new global::YamaEngine.Bricks.World.BkWorZoneShared();
                case "BkWorZoneDeterministic": return new global::YamaEngine.Bricks.World.BkWorZoneDeterministic();
                case "BkWorZoneIncremental": return new global::YamaEngine.Bricks.World.BkWorZoneIncremental();
                case "BkWorZoneVerified": return new global::YamaEngine.Bricks.World.BkWorZoneVerified();
                case "BkWorLandmarkCompact": return new global::YamaEngine.Bricks.World.BkWorLandmarkCompact();
                case "BkWorLandmarkFast": return new global::YamaEngine.Bricks.World.BkWorLandmarkFast();
                case "BkWorLandmarkPooled": return new global::YamaEngine.Bricks.World.BkWorLandmarkPooled();
                case "BkWorLandmarkBatched": return new global::YamaEngine.Bricks.World.BkWorLandmarkBatched();
                case "BkWorLandmarkCached": return new global::YamaEngine.Bricks.World.BkWorLandmarkCached();
                case "BkWorLandmarkStreamed": return new global::YamaEngine.Bricks.World.BkWorLandmarkStreamed();
                case "BkWorLandmarkShared": return new global::YamaEngine.Bricks.World.BkWorLandmarkShared();
                case "BkWorLandmarkDeterministic": return new global::YamaEngine.Bricks.World.BkWorLandmarkDeterministic();
                case "BkWorLandmarkIncremental": return new global::YamaEngine.Bricks.World.BkWorLandmarkIncremental();
                case "BkWorLandmarkVerified": return new global::YamaEngine.Bricks.World.BkWorLandmarkVerified();
                case "BkWorResourceCompact": return new global::YamaEngine.Bricks.World.BkWorResourceCompact();
                case "BkWorResourceFast": return new global::YamaEngine.Bricks.World.BkWorResourceFast();
                case "BkWorResourcePooled": return new global::YamaEngine.Bricks.World.BkWorResourcePooled();
                case "BkWorResourceBatched": return new global::YamaEngine.Bricks.World.BkWorResourceBatched();
                case "BkWorResourceCached": return new global::YamaEngine.Bricks.World.BkWorResourceCached();
                case "BkWorResourceStreamed": return new global::YamaEngine.Bricks.World.BkWorResourceStreamed();
                case "BkWorResourceShared": return new global::YamaEngine.Bricks.World.BkWorResourceShared();
                case "BkWorResourceDeterministic": return new global::YamaEngine.Bricks.World.BkWorResourceDeterministic();
                case "BkWorResourceIncremental": return new global::YamaEngine.Bricks.World.BkWorResourceIncremental();
                case "BkWorResourceVerified": return new global::YamaEngine.Bricks.World.BkWorResourceVerified();
                case "BkWorSettlementCompact": return new global::YamaEngine.Bricks.World.BkWorSettlementCompact();
                case "BkWorSettlementFast": return new global::YamaEngine.Bricks.World.BkWorSettlementFast();
                case "BkWorSettlementPooled": return new global::YamaEngine.Bricks.World.BkWorSettlementPooled();
                case "BkWorSettlementBatched": return new global::YamaEngine.Bricks.World.BkWorSettlementBatched();
                case "BkWorSettlementCached": return new global::YamaEngine.Bricks.World.BkWorSettlementCached();
                case "BkWorSettlementStreamed": return new global::YamaEngine.Bricks.World.BkWorSettlementStreamed();
                case "BkWorSettlementShared": return new global::YamaEngine.Bricks.World.BkWorSettlementShared();
                case "BkWorSettlementDeterministic": return new global::YamaEngine.Bricks.World.BkWorSettlementDeterministic();
                case "BkWorSettlementIncremental": return new global::YamaEngine.Bricks.World.BkWorSettlementIncremental();
                case "BkWorSettlementVerified": return new global::YamaEngine.Bricks.World.BkWorSettlementVerified();
                case "BkWorPathCompact": return new global::YamaEngine.Bricks.World.BkWorPathCompact();
                case "BkWorPathFast": return new global::YamaEngine.Bricks.World.BkWorPathFast();
                case "BkWorPathPooled": return new global::YamaEngine.Bricks.World.BkWorPathPooled();
                case "BkWorPathBatched": return new global::YamaEngine.Bricks.World.BkWorPathBatched();
                case "BkWorPathCached": return new global::YamaEngine.Bricks.World.BkWorPathCached();
                case "BkWorPathStreamed": return new global::YamaEngine.Bricks.World.BkWorPathStreamed();
                case "BkWorPathShared": return new global::YamaEngine.Bricks.World.BkWorPathShared();
                case "BkWorPathDeterministic": return new global::YamaEngine.Bricks.World.BkWorPathDeterministic();
                case "BkWorPathIncremental": return new global::YamaEngine.Bricks.World.BkWorPathIncremental();
                case "BkWorPathVerified": return new global::YamaEngine.Bricks.World.BkWorPathVerified();
                case "BkWorBoundaryCompact": return new global::YamaEngine.Bricks.World.BkWorBoundaryCompact();
                case "BkWorBoundaryFast": return new global::YamaEngine.Bricks.World.BkWorBoundaryFast();
                case "BkWorBoundaryPooled": return new global::YamaEngine.Bricks.World.BkWorBoundaryPooled();
                case "BkWorBoundaryBatched": return new global::YamaEngine.Bricks.World.BkWorBoundaryBatched();
                case "BkWorBoundaryCached": return new global::YamaEngine.Bricks.World.BkWorBoundaryCached();
                case "BkWorBoundaryStreamed": return new global::YamaEngine.Bricks.World.BkWorBoundaryStreamed();
                case "BkWorBoundaryShared": return new global::YamaEngine.Bricks.World.BkWorBoundaryShared();
                case "BkWorBoundaryDeterministic": return new global::YamaEngine.Bricks.World.BkWorBoundaryDeterministic();
                case "BkWorBoundaryIncremental": return new global::YamaEngine.Bricks.World.BkWorBoundaryIncremental();
                case "BkWorBoundaryVerified": return new global::YamaEngine.Bricks.World.BkWorBoundaryVerified();
                case "BkWorSeedCompact": return new global::YamaEngine.Bricks.World.BkWorSeedCompact();
                case "BkWorSeedFast": return new global::YamaEngine.Bricks.World.BkWorSeedFast();
                case "BkWorSeedPooled": return new global::YamaEngine.Bricks.World.BkWorSeedPooled();
                case "BkWorSeedBatched": return new global::YamaEngine.Bricks.World.BkWorSeedBatched();
                case "BkWorSeedCached": return new global::YamaEngine.Bricks.World.BkWorSeedCached();
                case "BkWorSeedStreamed": return new global::YamaEngine.Bricks.World.BkWorSeedStreamed();
                case "BkWorSeedShared": return new global::YamaEngine.Bricks.World.BkWorSeedShared();
                case "BkWorSeedDeterministic": return new global::YamaEngine.Bricks.World.BkWorSeedDeterministic();
                case "BkWorSeedIncremental": return new global::YamaEngine.Bricks.World.BkWorSeedIncremental();
                case "BkWorSeedVerified": return new global::YamaEngine.Bricks.World.BkWorSeedVerified();
                case "BkDiaCounterCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact();
                case "BkDiaCounterFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterFast();
                case "BkDiaCounterPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterPooled();
                case "BkDiaCounterBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterBatched();
                case "BkDiaCounterCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterCached();
                case "BkDiaCounterStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterStreamed();
                case "BkDiaCounterShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterShared();
                case "BkDiaCounterDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterDeterministic();
                case "BkDiaCounterIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterIncremental();
                case "BkDiaCounterVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterVerified();
                case "BkDiaTimerCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerCompact();
                case "BkDiaTimerFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerFast();
                case "BkDiaTimerPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerPooled();
                case "BkDiaTimerBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerBatched();
                case "BkDiaTimerCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerCached();
                case "BkDiaTimerStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerStreamed();
                case "BkDiaTimerShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerShared();
                case "BkDiaTimerDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerDeterministic();
                case "BkDiaTimerIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerIncremental();
                case "BkDiaTimerVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTimerVerified();
                case "BkDiaMarkerCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerCompact();
                case "BkDiaMarkerFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerFast();
                case "BkDiaMarkerPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerPooled();
                case "BkDiaMarkerBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerBatched();
                case "BkDiaMarkerCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerCached();
                case "BkDiaMarkerStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerStreamed();
                case "BkDiaMarkerShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerShared();
                case "BkDiaMarkerDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerDeterministic();
                case "BkDiaMarkerIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerIncremental();
                case "BkDiaMarkerVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaMarkerVerified();
                case "BkDiaBudgetCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetCompact();
                case "BkDiaBudgetFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetFast();
                case "BkDiaBudgetPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetPooled();
                case "BkDiaBudgetBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetBatched();
                case "BkDiaBudgetCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetCached();
                case "BkDiaBudgetStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetStreamed();
                case "BkDiaBudgetShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetShared();
                case "BkDiaBudgetDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetDeterministic();
                case "BkDiaBudgetIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetIncremental();
                case "BkDiaBudgetVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaBudgetVerified();
                case "BkDiaTraceCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact();
                case "BkDiaTraceFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceFast();
                case "BkDiaTracePooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTracePooled();
                case "BkDiaTraceBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceBatched();
                case "BkDiaTraceCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceCached();
                case "BkDiaTraceStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceStreamed();
                case "BkDiaTraceShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceShared();
                case "BkDiaTraceDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceDeterministic();
                case "BkDiaTraceIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceIncremental();
                case "BkDiaTraceVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceVerified();
                case "BkDiaProfileCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileCompact();
                case "BkDiaProfileFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileFast();
                case "BkDiaProfilePooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfilePooled();
                case "BkDiaProfileBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileBatched();
                case "BkDiaProfileCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileCached();
                case "BkDiaProfileStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileStreamed();
                case "BkDiaProfileShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileShared();
                case "BkDiaProfileDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileDeterministic();
                case "BkDiaProfileIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileIncremental();
                case "BkDiaProfileVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaProfileVerified();
                case "BkDiaAssertCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertCompact();
                case "BkDiaAssertFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertFast();
                case "BkDiaAssertPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertPooled();
                case "BkDiaAssertBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertBatched();
                case "BkDiaAssertCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertCached();
                case "BkDiaAssertStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertStreamed();
                case "BkDiaAssertShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertShared();
                case "BkDiaAssertDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertDeterministic();
                case "BkDiaAssertIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertIncremental();
                case "BkDiaAssertVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAssertVerified();
                case "BkDiaLogCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogCompact();
                case "BkDiaLogFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogFast();
                case "BkDiaLogPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogPooled();
                case "BkDiaLogBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogBatched();
                case "BkDiaLogCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogCached();
                case "BkDiaLogStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogStreamed();
                case "BkDiaLogShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogShared();
                case "BkDiaLogDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogDeterministic();
                case "BkDiaLogIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogIncremental();
                case "BkDiaLogVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLogVerified();
                case "BkDiaHeatmapCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact();
                case "BkDiaHeatmapFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapFast();
                case "BkDiaHeatmapPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapPooled();
                case "BkDiaHeatmapBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapBatched();
                case "BkDiaHeatmapCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCached();
                case "BkDiaHeatmapStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapStreamed();
                case "BkDiaHeatmapShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapShared();
                case "BkDiaHeatmapDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapDeterministic();
                case "BkDiaHeatmapIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapIncremental();
                case "BkDiaHeatmapVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapVerified();
                case "BkDiaGaugeCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeCompact();
                case "BkDiaGaugeFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeFast();
                case "BkDiaGaugePooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugePooled();
                case "BkDiaGaugeBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeBatched();
                case "BkDiaGaugeCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeCached();
                case "BkDiaGaugeStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeStreamed();
                case "BkDiaGaugeShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeShared();
                case "BkDiaGaugeDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeDeterministic();
                case "BkDiaGaugeIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeIncremental();
                case "BkDiaGaugeVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaGaugeVerified();
                case "BkDiaHistogramCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramCompact();
                case "BkDiaHistogramFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramFast();
                case "BkDiaHistogramPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramPooled();
                case "BkDiaHistogramBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramBatched();
                case "BkDiaHistogramCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramCached();
                case "BkDiaHistogramStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramStreamed();
                case "BkDiaHistogramShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramShared();
                case "BkDiaHistogramDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramDeterministic();
                case "BkDiaHistogramIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramIncremental();
                case "BkDiaHistogramVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaHistogramVerified();
                case "BkDiaSnapshotCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCompact();
                case "BkDiaSnapshotFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotFast();
                case "BkDiaSnapshotPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotPooled();
                case "BkDiaSnapshotBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotBatched();
                case "BkDiaSnapshotCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotCached();
                case "BkDiaSnapshotStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotStreamed();
                case "BkDiaSnapshotShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotShared();
                case "BkDiaSnapshotDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotDeterministic();
                case "BkDiaSnapshotIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotIncremental();
                case "BkDiaSnapshotVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSnapshotVerified();
                case "BkDiaWatchdogCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact();
                case "BkDiaWatchdogFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogFast();
                case "BkDiaWatchdogPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogPooled();
                case "BkDiaWatchdogBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogBatched();
                case "BkDiaWatchdogCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCached();
                case "BkDiaWatchdogStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogStreamed();
                case "BkDiaWatchdogShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogShared();
                case "BkDiaWatchdogDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogDeterministic();
                case "BkDiaWatchdogIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogIncremental();
                case "BkDiaWatchdogVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogVerified();
                case "BkDiaLeakCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakCompact();
                case "BkDiaLeakFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakFast();
                case "BkDiaLeakPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakPooled();
                case "BkDiaLeakBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakBatched();
                case "BkDiaLeakCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakCached();
                case "BkDiaLeakStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakStreamed();
                case "BkDiaLeakShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakShared();
                case "BkDiaLeakDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic();
                case "BkDiaLeakIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakIncremental();
                case "BkDiaLeakVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaLeakVerified();
                case "BkDiaAllocationCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationCompact();
                case "BkDiaAllocationFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationFast();
                case "BkDiaAllocationPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationPooled();
                case "BkDiaAllocationBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationBatched();
                case "BkDiaAllocationCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationCached();
                case "BkDiaAllocationStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationStreamed();
                case "BkDiaAllocationShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationShared();
                case "BkDiaAllocationDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationDeterministic();
                case "BkDiaAllocationIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationIncremental();
                case "BkDiaAllocationVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaAllocationVerified();
                case "BkDiaFrameCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameCompact();
                case "BkDiaFrameFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameFast();
                case "BkDiaFramePooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFramePooled();
                case "BkDiaFrameBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameBatched();
                case "BkDiaFrameCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameCached();
                case "BkDiaFrameStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameStreamed();
                case "BkDiaFrameShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameShared();
                case "BkDiaFrameDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameDeterministic();
                case "BkDiaFrameIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameIncremental();
                case "BkDiaFrameVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaFrameVerified();
                case "BkDiaStackCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackCompact();
                case "BkDiaStackFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackFast();
                case "BkDiaStackPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackPooled();
                case "BkDiaStackBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackBatched();
                case "BkDiaStackCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackCached();
                case "BkDiaStackStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackStreamed();
                case "BkDiaStackShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackShared();
                case "BkDiaStackDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackDeterministic();
                case "BkDiaStackIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackIncremental();
                case "BkDiaStackVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaStackVerified();
                case "BkDiaSampleCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleCompact();
                case "BkDiaSampleFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleFast();
                case "BkDiaSamplePooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSamplePooled();
                case "BkDiaSampleBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleBatched();
                case "BkDiaSampleCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleCached();
                case "BkDiaSampleStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleStreamed();
                case "BkDiaSampleShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleShared();
                case "BkDiaSampleDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleDeterministic();
                case "BkDiaSampleIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleIncremental();
                case "BkDiaSampleVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaSampleVerified();
                case "BkDiaReportCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportCompact();
                case "BkDiaReportFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportFast();
                case "BkDiaReportPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportPooled();
                case "BkDiaReportBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportBatched();
                case "BkDiaReportCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportCached();
                case "BkDiaReportStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportStreamed();
                case "BkDiaReportShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportShared();
                case "BkDiaReportDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportDeterministic();
                case "BkDiaReportIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportIncremental();
                case "BkDiaReportVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaReportVerified();
                case "BkDiaThresholdCompact": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdCompact();
                case "BkDiaThresholdFast": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdFast();
                case "BkDiaThresholdPooled": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdPooled();
                case "BkDiaThresholdBatched": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdBatched();
                case "BkDiaThresholdCached": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdCached();
                case "BkDiaThresholdStreamed": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdStreamed();
                case "BkDiaThresholdShared": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdShared();
                case "BkDiaThresholdDeterministic": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdDeterministic();
                case "BkDiaThresholdIncremental": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdIncremental();
                case "BkDiaThresholdVerified": return new global::YamaEngine.Bricks.Diagnostics.BkDiaThresholdVerified();
                default: return null;
            }
        }

        /// <summary>目录全量语义名，顺序与 CATALOG.json 一致。</summary>
        public static string[] AllKinds()
        {
            return new string[]
            {
                "BkTraPositionCompact",
                "BkTraPositionFast",
                "BkTraPositionPooled",
                "BkTraPositionBatched",
                "BkTraPositionCached",
                "BkTraPositionStreamed",
                "BkTraPositionShared",
                "BkTraPositionDeterministic",
                "BkTraPositionIncremental",
                "BkTraPositionVerified",
                "BkTraRotationCompact",
                "BkTraRotationFast",
                "BkTraRotationPooled",
                "BkTraRotationBatched",
                "BkTraRotationCached",
                "BkTraRotationStreamed",
                "BkTraRotationShared",
                "BkTraRotationDeterministic",
                "BkTraRotationIncremental",
                "BkTraRotationVerified",
                "BkTraScaleCompact",
                "BkTraScaleFast",
                "BkTraScalePooled",
                "BkTraScaleBatched",
                "BkTraScaleCached",
                "BkTraScaleStreamed",
                "BkTraScaleShared",
                "BkTraScaleDeterministic",
                "BkTraScaleIncremental",
                "BkTraScaleVerified",
                "BkTraPivotCompact",
                "BkTraPivotFast",
                "BkTraPivotPooled",
                "BkTraPivotBatched",
                "BkTraPivotCached",
                "BkTraPivotStreamed",
                "BkTraPivotShared",
                "BkTraPivotDeterministic",
                "BkTraPivotIncremental",
                "BkTraPivotVerified",
                "BkTraAnchorCompact",
                "BkTraAnchorFast",
                "BkTraAnchorPooled",
                "BkTraAnchorBatched",
                "BkTraAnchorCached",
                "BkTraAnchorStreamed",
                "BkTraAnchorShared",
                "BkTraAnchorDeterministic",
                "BkTraAnchorIncremental",
                "BkTraAnchorVerified",
                "BkTraOffsetCompact",
                "BkTraOffsetFast",
                "BkTraOffsetPooled",
                "BkTraOffsetBatched",
                "BkTraOffsetCached",
                "BkTraOffsetStreamed",
                "BkTraOffsetShared",
                "BkTraOffsetDeterministic",
                "BkTraOffsetIncremental",
                "BkTraOffsetVerified",
                "BkTraSkewCompact",
                "BkTraSkewFast",
                "BkTraSkewPooled",
                "BkTraSkewBatched",
                "BkTraSkewCached",
                "BkTraSkewStreamed",
                "BkTraSkewShared",
                "BkTraSkewDeterministic",
                "BkTraSkewIncremental",
                "BkTraSkewVerified",
                "BkTraShearCompact",
                "BkTraShearFast",
                "BkTraShearPooled",
                "BkTraShearBatched",
                "BkTraShearCached",
                "BkTraShearStreamed",
                "BkTraShearShared",
                "BkTraShearDeterministic",
                "BkTraShearIncremental",
                "BkTraShearVerified",
                "BkTraDepthCompact",
                "BkTraDepthFast",
                "BkTraDepthPooled",
                "BkTraDepthBatched",
                "BkTraDepthCached",
                "BkTraDepthStreamed",
                "BkTraDepthShared",
                "BkTraDepthDeterministic",
                "BkTraDepthIncremental",
                "BkTraDepthVerified",
                "BkTraLayerCompact",
                "BkTraLayerFast",
                "BkTraLayerPooled",
                "BkTraLayerBatched",
                "BkTraLayerCached",
                "BkTraLayerStreamed",
                "BkTraLayerShared",
                "BkTraLayerDeterministic",
                "BkTraLayerIncremental",
                "BkTraLayerVerified",
                "BkTraSnapCompact",
                "BkTraSnapFast",
                "BkTraSnapPooled",
                "BkTraSnapBatched",
                "BkTraSnapCached",
                "BkTraSnapStreamed",
                "BkTraSnapShared",
                "BkTraSnapDeterministic",
                "BkTraSnapIncremental",
                "BkTraSnapVerified",
                "BkTraGridCompact",
                "BkTraGridFast",
                "BkTraGridPooled",
                "BkTraGridBatched",
                "BkTraGridCached",
                "BkTraGridStreamed",
                "BkTraGridShared",
                "BkTraGridDeterministic",
                "BkTraGridIncremental",
                "BkTraGridVerified",
                "BkTraBoundsCompact",
                "BkTraBoundsFast",
                "BkTraBoundsPooled",
                "BkTraBoundsBatched",
                "BkTraBoundsCached",
                "BkTraBoundsStreamed",
                "BkTraBoundsShared",
                "BkTraBoundsDeterministic",
                "BkTraBoundsIncremental",
                "BkTraBoundsVerified",
                "BkTraExtentCompact",
                "BkTraExtentFast",
                "BkTraExtentPooled",
                "BkTraExtentBatched",
                "BkTraExtentCached",
                "BkTraExtentStreamed",
                "BkTraExtentShared",
                "BkTraExtentDeterministic",
                "BkTraExtentIncremental",
                "BkTraExtentVerified",
                "BkTraOriginCompact",
                "BkTraOriginFast",
                "BkTraOriginPooled",
                "BkTraOriginBatched",
                "BkTraOriginCached",
                "BkTraOriginStreamed",
                "BkTraOriginShared",
                "BkTraOriginDeterministic",
                "BkTraOriginIncremental",
                "BkTraOriginVerified",
                "BkTraTiltCompact",
                "BkTraTiltFast",
                "BkTraTiltPooled",
                "BkTraTiltBatched",
                "BkTraTiltCached",
                "BkTraTiltStreamed",
                "BkTraTiltShared",
                "BkTraTiltDeterministic",
                "BkTraTiltIncremental",
                "BkTraTiltVerified",
                "BkTraTwistCompact",
                "BkTraTwistFast",
                "BkTraTwistPooled",
                "BkTraTwistBatched",
                "BkTraTwistCached",
                "BkTraTwistStreamed",
                "BkTraTwistShared",
                "BkTraTwistDeterministic",
                "BkTraTwistIncremental",
                "BkTraTwistVerified",
                "BkTraBendCompact",
                "BkTraBendFast",
                "BkTraBendPooled",
                "BkTraBendBatched",
                "BkTraBendCached",
                "BkTraBendStreamed",
                "BkTraBendShared",
                "BkTraBendDeterministic",
                "BkTraBendIncremental",
                "BkTraBendVerified",
                "BkTraWarpCompact",
                "BkTraWarpFast",
                "BkTraWarpPooled",
                "BkTraWarpBatched",
                "BkTraWarpCached",
                "BkTraWarpStreamed",
                "BkTraWarpShared",
                "BkTraWarpDeterministic",
                "BkTraWarpIncremental",
                "BkTraWarpVerified",
                "BkTraFollowCompact",
                "BkTraFollowFast",
                "BkTraFollowPooled",
                "BkTraFollowBatched",
                "BkTraFollowCached",
                "BkTraFollowStreamed",
                "BkTraFollowShared",
                "BkTraFollowDeterministic",
                "BkTraFollowIncremental",
                "BkTraFollowVerified",
                "BkRenMeshCompact",
                "BkRenMeshFast",
                "BkRenMeshPooled",
                "BkRenMeshBatched",
                "BkRenMeshCached",
                "BkRenMeshStreamed",
                "BkRenMeshShared",
                "BkRenMeshDeterministic",
                "BkRenMeshIncremental",
                "BkRenMeshVerified",
                "BkRenMaterialCompact",
                "BkRenMaterialFast",
                "BkRenMaterialPooled",
                "BkRenMaterialBatched",
                "BkRenMaterialCached",
                "BkRenMaterialStreamed",
                "BkRenMaterialShared",
                "BkRenMaterialDeterministic",
                "BkRenMaterialIncremental",
                "BkRenMaterialVerified",
                "BkRenShaderCompact",
                "BkRenShaderFast",
                "BkRenShaderPooled",
                "BkRenShaderBatched",
                "BkRenShaderCached",
                "BkRenShaderStreamed",
                "BkRenShaderShared",
                "BkRenShaderDeterministic",
                "BkRenShaderIncremental",
                "BkRenShaderVerified",
                "BkRenTextureCompact",
                "BkRenTextureFast",
                "BkRenTexturePooled",
                "BkRenTextureBatched",
                "BkRenTextureCached",
                "BkRenTextureStreamed",
                "BkRenTextureShared",
                "BkRenTextureDeterministic",
                "BkRenTextureIncremental",
                "BkRenTextureVerified",
                "BkRenCullingCompact",
                "BkRenCullingFast",
                "BkRenCullingPooled",
                "BkRenCullingBatched",
                "BkRenCullingCached",
                "BkRenCullingStreamed",
                "BkRenCullingShared",
                "BkRenCullingDeterministic",
                "BkRenCullingIncremental",
                "BkRenCullingVerified",
                "BkRenLightmapCompact",
                "BkRenLightmapFast",
                "BkRenLightmapPooled",
                "BkRenLightmapBatched",
                "BkRenLightmapCached",
                "BkRenLightmapStreamed",
                "BkRenLightmapShared",
                "BkRenLightmapDeterministic",
                "BkRenLightmapIncremental",
                "BkRenLightmapVerified",
                "BkRenShadowCompact",
                "BkRenShadowFast",
                "BkRenShadowPooled",
                "BkRenShadowBatched",
                "BkRenShadowCached",
                "BkRenShadowStreamed",
                "BkRenShadowShared",
                "BkRenShadowDeterministic",
                "BkRenShadowIncremental",
                "BkRenShadowVerified",
                "BkRenReflectionCompact",
                "BkRenReflectionFast",
                "BkRenReflectionPooled",
                "BkRenReflectionBatched",
                "BkRenReflectionCached",
                "BkRenReflectionStreamed",
                "BkRenReflectionShared",
                "BkRenReflectionDeterministic",
                "BkRenReflectionIncremental",
                "BkRenReflectionVerified",
                "BkRenFogVolumeCompact",
                "BkRenFogVolumeFast",
                "BkRenFogVolumePooled",
                "BkRenFogVolumeBatched",
                "BkRenFogVolumeCached",
                "BkRenFogVolumeStreamed",
                "BkRenFogVolumeShared",
                "BkRenFogVolumeDeterministic",
                "BkRenFogVolumeIncremental",
                "BkRenFogVolumeVerified",
                "BkRenDecalCompact",
                "BkRenDecalFast",
                "BkRenDecalPooled",
                "BkRenDecalBatched",
                "BkRenDecalCached",
                "BkRenDecalStreamed",
                "BkRenDecalShared",
                "BkRenDecalDeterministic",
                "BkRenDecalIncremental",
                "BkRenDecalVerified",
                "BkRenSpriteCompact",
                "BkRenSpriteFast",
                "BkRenSpritePooled",
                "BkRenSpriteBatched",
                "BkRenSpriteCached",
                "BkRenSpriteStreamed",
                "BkRenSpriteShared",
                "BkRenSpriteDeterministic",
                "BkRenSpriteIncremental",
                "BkRenSpriteVerified",
                "BkRenSplatCompact",
                "BkRenSplatFast",
                "BkRenSplatPooled",
                "BkRenSplatBatched",
                "BkRenSplatCached",
                "BkRenSplatStreamed",
                "BkRenSplatShared",
                "BkRenSplatDeterministic",
                "BkRenSplatIncremental",
                "BkRenSplatVerified",
                "BkRenLodCompact",
                "BkRenLodFast",
                "BkRenLodPooled",
                "BkRenLodBatched",
                "BkRenLodCached",
                "BkRenLodStreamed",
                "BkRenLodShared",
                "BkRenLodDeterministic",
                "BkRenLodIncremental",
                "BkRenLodVerified",
                "BkRenOcclusionCompact",
                "BkRenOcclusionFast",
                "BkRenOcclusionPooled",
                "BkRenOcclusionBatched",
                "BkRenOcclusionCached",
                "BkRenOcclusionStreamed",
                "BkRenOcclusionShared",
                "BkRenOcclusionDeterministic",
                "BkRenOcclusionIncremental",
                "BkRenOcclusionVerified",
                "BkRenTessellationCompact",
                "BkRenTessellationFast",
                "BkRenTessellationPooled",
                "BkRenTessellationBatched",
                "BkRenTessellationCached",
                "BkRenTessellationStreamed",
                "BkRenTessellationShared",
                "BkRenTessellationDeterministic",
                "BkRenTessellationIncremental",
                "BkRenTessellationVerified",
                "BkRenBillboardCompact",
                "BkRenBillboardFast",
                "BkRenBillboardPooled",
                "BkRenBillboardBatched",
                "BkRenBillboardCached",
                "BkRenBillboardStreamed",
                "BkRenBillboardShared",
                "BkRenBillboardDeterministic",
                "BkRenBillboardIncremental",
                "BkRenBillboardVerified",
                "BkRenTrailCompact",
                "BkRenTrailFast",
                "BkRenTrailPooled",
                "BkRenTrailBatched",
                "BkRenTrailCached",
                "BkRenTrailStreamed",
                "BkRenTrailShared",
                "BkRenTrailDeterministic",
                "BkRenTrailIncremental",
                "BkRenTrailVerified",
                "BkRenOutlineCompact",
                "BkRenOutlineFast",
                "BkRenOutlinePooled",
                "BkRenOutlineBatched",
                "BkRenOutlineCached",
                "BkRenOutlineStreamed",
                "BkRenOutlineShared",
                "BkRenOutlineDeterministic",
                "BkRenOutlineIncremental",
                "BkRenOutlineVerified",
                "BkRenTransparencyCompact",
                "BkRenTransparencyFast",
                "BkRenTransparencyPooled",
                "BkRenTransparencyBatched",
                "BkRenTransparencyCached",
                "BkRenTransparencyStreamed",
                "BkRenTransparencyShared",
                "BkRenTransparencyDeterministic",
                "BkRenTransparencyIncremental",
                "BkRenTransparencyVerified",
                "BkRenTonemapCompact",
                "BkRenTonemapFast",
                "BkRenTonemapPooled",
                "BkRenTonemapBatched",
                "BkRenTonemapCached",
                "BkRenTonemapStreamed",
                "BkRenTonemapShared",
                "BkRenTonemapDeterministic",
                "BkRenTonemapIncremental",
                "BkRenTonemapVerified",
                "BkPhyRigidBodyCompact",
                "BkPhyRigidBodyFast",
                "BkPhyRigidBodyPooled",
                "BkPhyRigidBodyBatched",
                "BkPhyRigidBodyCached",
                "BkPhyRigidBodyStreamed",
                "BkPhyRigidBodyShared",
                "BkPhyRigidBodyDeterministic",
                "BkPhyRigidBodyIncremental",
                "BkPhyRigidBodyVerified",
                "BkPhyColliderCompact",
                "BkPhyColliderFast",
                "BkPhyColliderPooled",
                "BkPhyColliderBatched",
                "BkPhyColliderCached",
                "BkPhyColliderStreamed",
                "BkPhyColliderShared",
                "BkPhyColliderDeterministic",
                "BkPhyColliderIncremental",
                "BkPhyColliderVerified",
                "BkPhyJointCompact",
                "BkPhyJointFast",
                "BkPhyJointPooled",
                "BkPhyJointBatched",
                "BkPhyJointCached",
                "BkPhyJointStreamed",
                "BkPhyJointShared",
                "BkPhyJointDeterministic",
                "BkPhyJointIncremental",
                "BkPhyJointVerified",
                "BkPhySpringCompact",
                "BkPhySpringFast",
                "BkPhySpringPooled",
                "BkPhySpringBatched",
                "BkPhySpringCached",
                "BkPhySpringStreamed",
                "BkPhySpringShared",
                "BkPhySpringDeterministic",
                "BkPhySpringIncremental",
                "BkPhySpringVerified",
                "BkPhyDamperCompact",
                "BkPhyDamperFast",
                "BkPhyDamperPooled",
                "BkPhyDamperBatched",
                "BkPhyDamperCached",
                "BkPhyDamperStreamed",
                "BkPhyDamperShared",
                "BkPhyDamperDeterministic",
                "BkPhyDamperIncremental",
                "BkPhyDamperVerified",
                "BkPhyFrictionCompact",
                "BkPhyFrictionFast",
                "BkPhyFrictionPooled",
                "BkPhyFrictionBatched",
                "BkPhyFrictionCached",
                "BkPhyFrictionStreamed",
                "BkPhyFrictionShared",
                "BkPhyFrictionDeterministic",
                "BkPhyFrictionIncremental",
                "BkPhyFrictionVerified",
                "BkPhyRestitutionCompact",
                "BkPhyRestitutionFast",
                "BkPhyRestitutionPooled",
                "BkPhyRestitutionBatched",
                "BkPhyRestitutionCached",
                "BkPhyRestitutionStreamed",
                "BkPhyRestitutionShared",
                "BkPhyRestitutionDeterministic",
                "BkPhyRestitutionIncremental",
                "BkPhyRestitutionVerified",
                "BkPhyMassCompact",
                "BkPhyMassFast",
                "BkPhyMassPooled",
                "BkPhyMassBatched",
                "BkPhyMassCached",
                "BkPhyMassStreamed",
                "BkPhyMassShared",
                "BkPhyMassDeterministic",
                "BkPhyMassIncremental",
                "BkPhyMassVerified",
                "BkPhyInertiaCompact",
                "BkPhyInertiaFast",
                "BkPhyInertiaPooled",
                "BkPhyInertiaBatched",
                "BkPhyInertiaCached",
                "BkPhyInertiaStreamed",
                "BkPhyInertiaShared",
                "BkPhyInertiaDeterministic",
                "BkPhyInertiaIncremental",
                "BkPhyInertiaVerified",
                "BkPhyConstraintCompact",
                "BkPhyConstraintFast",
                "BkPhyConstraintPooled",
                "BkPhyConstraintBatched",
                "BkPhyConstraintCached",
                "BkPhyConstraintStreamed",
                "BkPhyConstraintShared",
                "BkPhyConstraintDeterministic",
                "BkPhyConstraintIncremental",
                "BkPhyConstraintVerified",
                "BkPhyTriggerCompact",
                "BkPhyTriggerFast",
                "BkPhyTriggerPooled",
                "BkPhyTriggerBatched",
                "BkPhyTriggerCached",
                "BkPhyTriggerStreamed",
                "BkPhyTriggerShared",
                "BkPhyTriggerDeterministic",
                "BkPhyTriggerIncremental",
                "BkPhyTriggerVerified",
                "BkPhyRaycastCompact",
                "BkPhyRaycastFast",
                "BkPhyRaycastPooled",
                "BkPhyRaycastBatched",
                "BkPhyRaycastCached",
                "BkPhyRaycastStreamed",
                "BkPhyRaycastShared",
                "BkPhyRaycastDeterministic",
                "BkPhyRaycastIncremental",
                "BkPhyRaycastVerified",
                "BkPhyBuoyancyCompact",
                "BkPhyBuoyancyFast",
                "BkPhyBuoyancyPooled",
                "BkPhyBuoyancyBatched",
                "BkPhyBuoyancyCached",
                "BkPhyBuoyancyStreamed",
                "BkPhyBuoyancyShared",
                "BkPhyBuoyancyDeterministic",
                "BkPhyBuoyancyIncremental",
                "BkPhyBuoyancyVerified",
                "BkPhySoftBodyCompact",
                "BkPhySoftBodyFast",
                "BkPhySoftBodyPooled",
                "BkPhySoftBodyBatched",
                "BkPhySoftBodyCached",
                "BkPhySoftBodyStreamed",
                "BkPhySoftBodyShared",
                "BkPhySoftBodyDeterministic",
                "BkPhySoftBodyIncremental",
                "BkPhySoftBodyVerified",
                "BkPhyClothCompact",
                "BkPhyClothFast",
                "BkPhyClothPooled",
                "BkPhyClothBatched",
                "BkPhyClothCached",
                "BkPhyClothStreamed",
                "BkPhyClothShared",
                "BkPhyClothDeterministic",
                "BkPhyClothIncremental",
                "BkPhyClothVerified",
                "BkPhyFluidCompact",
                "BkPhyFluidFast",
                "BkPhyFluidPooled",
                "BkPhyFluidBatched",
                "BkPhyFluidCached",
                "BkPhyFluidStreamed",
                "BkPhyFluidShared",
                "BkPhyFluidDeterministic",
                "BkPhyFluidIncremental",
                "BkPhyFluidVerified",
                "BkPhyContactCompact",
                "BkPhyContactFast",
                "BkPhyContactPooled",
                "BkPhyContactBatched",
                "BkPhyContactCached",
                "BkPhyContactStreamed",
                "BkPhyContactShared",
                "BkPhyContactDeterministic",
                "BkPhyContactIncremental",
                "BkPhyContactVerified",
                "BkPhySolverCompact",
                "BkPhySolverFast",
                "BkPhySolverPooled",
                "BkPhySolverBatched",
                "BkPhySolverCached",
                "BkPhySolverStreamed",
                "BkPhySolverShared",
                "BkPhySolverDeterministic",
                "BkPhySolverIncremental",
                "BkPhySolverVerified",
                "BkPhyBroadphaseCompact",
                "BkPhyBroadphaseFast",
                "BkPhyBroadphasePooled",
                "BkPhyBroadphaseBatched",
                "BkPhyBroadphaseCached",
                "BkPhyBroadphaseStreamed",
                "BkPhyBroadphaseShared",
                "BkPhyBroadphaseDeterministic",
                "BkPhyBroadphaseIncremental",
                "BkPhyBroadphaseVerified",
                "BkPhyMotorCompact",
                "BkPhyMotorFast",
                "BkPhyMotorPooled",
                "BkPhyMotorBatched",
                "BkPhyMotorCached",
                "BkPhyMotorStreamed",
                "BkPhyMotorShared",
                "BkPhyMotorDeterministic",
                "BkPhyMotorIncremental",
                "BkPhyMotorVerified",
                "BkAudSourceCompact",
                "BkAudSourceFast",
                "BkAudSourcePooled",
                "BkAudSourceBatched",
                "BkAudSourceCached",
                "BkAudSourceStreamed",
                "BkAudSourceShared",
                "BkAudSourceDeterministic",
                "BkAudSourceIncremental",
                "BkAudSourceVerified",
                "BkAudListenerCompact",
                "BkAudListenerFast",
                "BkAudListenerPooled",
                "BkAudListenerBatched",
                "BkAudListenerCached",
                "BkAudListenerStreamed",
                "BkAudListenerShared",
                "BkAudListenerDeterministic",
                "BkAudListenerIncremental",
                "BkAudListenerVerified",
                "BkAudMixerCompact",
                "BkAudMixerFast",
                "BkAudMixerPooled",
                "BkAudMixerBatched",
                "BkAudMixerCached",
                "BkAudMixerStreamed",
                "BkAudMixerShared",
                "BkAudMixerDeterministic",
                "BkAudMixerIncremental",
                "BkAudMixerVerified",
                "BkAudBusCompact",
                "BkAudBusFast",
                "BkAudBusPooled",
                "BkAudBusBatched",
                "BkAudBusCached",
                "BkAudBusStreamed",
                "BkAudBusShared",
                "BkAudBusDeterministic",
                "BkAudBusIncremental",
                "BkAudBusVerified",
                "BkAudFilterCompact",
                "BkAudFilterFast",
                "BkAudFilterPooled",
                "BkAudFilterBatched",
                "BkAudFilterCached",
                "BkAudFilterStreamed",
                "BkAudFilterShared",
                "BkAudFilterDeterministic",
                "BkAudFilterIncremental",
                "BkAudFilterVerified",
                "BkAudReverbCompact",
                "BkAudReverbFast",
                "BkAudReverbPooled",
                "BkAudReverbBatched",
                "BkAudReverbCached",
                "BkAudReverbStreamed",
                "BkAudReverbShared",
                "BkAudReverbDeterministic",
                "BkAudReverbIncremental",
                "BkAudReverbVerified",
                "BkAudEchoCompact",
                "BkAudEchoFast",
                "BkAudEchoPooled",
                "BkAudEchoBatched",
                "BkAudEchoCached",
                "BkAudEchoStreamed",
                "BkAudEchoShared",
                "BkAudEchoDeterministic",
                "BkAudEchoIncremental",
                "BkAudEchoVerified",
                "BkAudCompressorCompact",
                "BkAudCompressorFast",
                "BkAudCompressorPooled",
                "BkAudCompressorBatched",
                "BkAudCompressorCached",
                "BkAudCompressorStreamed",
                "BkAudCompressorShared",
                "BkAudCompressorDeterministic",
                "BkAudCompressorIncremental",
                "BkAudCompressorVerified",
                "BkAudLimiterCompact",
                "BkAudLimiterFast",
                "BkAudLimiterPooled",
                "BkAudLimiterBatched",
                "BkAudLimiterCached",
                "BkAudLimiterStreamed",
                "BkAudLimiterShared",
                "BkAudLimiterDeterministic",
                "BkAudLimiterIncremental",
                "BkAudLimiterVerified",
                "BkAudSpatialCompact",
                "BkAudSpatialFast",
                "BkAudSpatialPooled",
                "BkAudSpatialBatched",
                "BkAudSpatialCached",
                "BkAudSpatialStreamed",
                "BkAudSpatialShared",
                "BkAudSpatialDeterministic",
                "BkAudSpatialIncremental",
                "BkAudSpatialVerified",
                "BkAudOcclusionCompact",
                "BkAudOcclusionFast",
                "BkAudOcclusionPooled",
                "BkAudOcclusionBatched",
                "BkAudOcclusionCached",
                "BkAudOcclusionStreamed",
                "BkAudOcclusionShared",
                "BkAudOcclusionDeterministic",
                "BkAudOcclusionIncremental",
                "BkAudOcclusionVerified",
                "BkAudDopplerCompact",
                "BkAudDopplerFast",
                "BkAudDopplerPooled",
                "BkAudDopplerBatched",
                "BkAudDopplerCached",
                "BkAudDopplerStreamed",
                "BkAudDopplerShared",
                "BkAudDopplerDeterministic",
                "BkAudDopplerIncremental",
                "BkAudDopplerVerified",
                "BkAudAttenuationCompact",
                "BkAudAttenuationFast",
                "BkAudAttenuationPooled",
                "BkAudAttenuationBatched",
                "BkAudAttenuationCached",
                "BkAudAttenuationStreamed",
                "BkAudAttenuationShared",
                "BkAudAttenuationDeterministic",
                "BkAudAttenuationIncremental",
                "BkAudAttenuationVerified",
                "BkAudStreamCompact",
                "BkAudStreamFast",
                "BkAudStreamPooled",
                "BkAudStreamBatched",
                "BkAudStreamCached",
                "BkAudStreamStreamed",
                "BkAudStreamShared",
                "BkAudStreamDeterministic",
                "BkAudStreamIncremental",
                "BkAudStreamVerified",
                "BkAudClipCompact",
                "BkAudClipFast",
                "BkAudClipPooled",
                "BkAudClipBatched",
                "BkAudClipCached",
                "BkAudClipStreamed",
                "BkAudClipShared",
                "BkAudClipDeterministic",
                "BkAudClipIncremental",
                "BkAudClipVerified",
                "BkAudVoiceCompact",
                "BkAudVoiceFast",
                "BkAudVoicePooled",
                "BkAudVoiceBatched",
                "BkAudVoiceCached",
                "BkAudVoiceStreamed",
                "BkAudVoiceShared",
                "BkAudVoiceDeterministic",
                "BkAudVoiceIncremental",
                "BkAudVoiceVerified",
                "BkAudGroupCompact",
                "BkAudGroupFast",
                "BkAudGroupPooled",
                "BkAudGroupBatched",
                "BkAudGroupCached",
                "BkAudGroupStreamed",
                "BkAudGroupShared",
                "BkAudGroupDeterministic",
                "BkAudGroupIncremental",
                "BkAudGroupVerified",
                "BkAudSnapshotCompact",
                "BkAudSnapshotFast",
                "BkAudSnapshotPooled",
                "BkAudSnapshotBatched",
                "BkAudSnapshotCached",
                "BkAudSnapshotStreamed",
                "BkAudSnapshotShared",
                "BkAudSnapshotDeterministic",
                "BkAudSnapshotIncremental",
                "BkAudSnapshotVerified",
                "BkAudPanningCompact",
                "BkAudPanningFast",
                "BkAudPanningPooled",
                "BkAudPanningBatched",
                "BkAudPanningCached",
                "BkAudPanningStreamed",
                "BkAudPanningShared",
                "BkAudPanningDeterministic",
                "BkAudPanningIncremental",
                "BkAudPanningVerified",
                "BkAudGainCompact",
                "BkAudGainFast",
                "BkAudGainPooled",
                "BkAudGainBatched",
                "BkAudGainCached",
                "BkAudGainStreamed",
                "BkAudGainShared",
                "BkAudGainDeterministic",
                "BkAudGainIncremental",
                "BkAudGainVerified",
                "BkAIxBehaviorCompact",
                "BkAIxBehaviorFast",
                "BkAIxBehaviorPooled",
                "BkAIxBehaviorBatched",
                "BkAIxBehaviorCached",
                "BkAIxBehaviorStreamed",
                "BkAIxBehaviorShared",
                "BkAIxBehaviorDeterministic",
                "BkAIxBehaviorIncremental",
                "BkAIxBehaviorVerified",
                "BkAIxNavigatorCompact",
                "BkAIxNavigatorFast",
                "BkAIxNavigatorPooled",
                "BkAIxNavigatorBatched",
                "BkAIxNavigatorCached",
                "BkAIxNavigatorStreamed",
                "BkAIxNavigatorShared",
                "BkAIxNavigatorDeterministic",
                "BkAIxNavigatorIncremental",
                "BkAIxNavigatorVerified",
                "BkAIxPerceptionCompact",
                "BkAIxPerceptionFast",
                "BkAIxPerceptionPooled",
                "BkAIxPerceptionBatched",
                "BkAIxPerceptionCached",
                "BkAIxPerceptionStreamed",
                "BkAIxPerceptionShared",
                "BkAIxPerceptionDeterministic",
                "BkAIxPerceptionIncremental",
                "BkAIxPerceptionVerified",
                "BkAIxMemoryCompact",
                "BkAIxMemoryFast",
                "BkAIxMemoryPooled",
                "BkAIxMemoryBatched",
                "BkAIxMemoryCached",
                "BkAIxMemoryStreamed",
                "BkAIxMemoryShared",
                "BkAIxMemoryDeterministic",
                "BkAIxMemoryIncremental",
                "BkAIxMemoryVerified",
                "BkAIxGoalCompact",
                "BkAIxGoalFast",
                "BkAIxGoalPooled",
                "BkAIxGoalBatched",
                "BkAIxGoalCached",
                "BkAIxGoalStreamed",
                "BkAIxGoalShared",
                "BkAIxGoalDeterministic",
                "BkAIxGoalIncremental",
                "BkAIxGoalVerified",
                "BkAIxPlannerCompact",
                "BkAIxPlannerFast",
                "BkAIxPlannerPooled",
                "BkAIxPlannerBatched",
                "BkAIxPlannerCached",
                "BkAIxPlannerStreamed",
                "BkAIxPlannerShared",
                "BkAIxPlannerDeterministic",
                "BkAIxPlannerIncremental",
                "BkAIxPlannerVerified",
                "BkAIxBlackboardCompact",
                "BkAIxBlackboardFast",
                "BkAIxBlackboardPooled",
                "BkAIxBlackboardBatched",
                "BkAIxBlackboardCached",
                "BkAIxBlackboardStreamed",
                "BkAIxBlackboardShared",
                "BkAIxBlackboardDeterministic",
                "BkAIxBlackboardIncremental",
                "BkAIxBlackboardVerified",
                "BkAIxSelectorCompact",
                "BkAIxSelectorFast",
                "BkAIxSelectorPooled",
                "BkAIxSelectorBatched",
                "BkAIxSelectorCached",
                "BkAIxSelectorStreamed",
                "BkAIxSelectorShared",
                "BkAIxSelectorDeterministic",
                "BkAIxSelectorIncremental",
                "BkAIxSelectorVerified",
                "BkAIxSequenceCompact",
                "BkAIxSequenceFast",
                "BkAIxSequencePooled",
                "BkAIxSequenceBatched",
                "BkAIxSequenceCached",
                "BkAIxSequenceStreamed",
                "BkAIxSequenceShared",
                "BkAIxSequenceDeterministic",
                "BkAIxSequenceIncremental",
                "BkAIxSequenceVerified",
                "BkAIxDecisionCompact",
                "BkAIxDecisionFast",
                "BkAIxDecisionPooled",
                "BkAIxDecisionBatched",
                "BkAIxDecisionCached",
                "BkAIxDecisionStreamed",
                "BkAIxDecisionShared",
                "BkAIxDecisionDeterministic",
                "BkAIxDecisionIncremental",
                "BkAIxDecisionVerified",
                "BkAIxPatrolCompact",
                "BkAIxPatrolFast",
                "BkAIxPatrolPooled",
                "BkAIxPatrolBatched",
                "BkAIxPatrolCached",
                "BkAIxPatrolStreamed",
                "BkAIxPatrolShared",
                "BkAIxPatrolDeterministic",
                "BkAIxPatrolIncremental",
                "BkAIxPatrolVerified",
                "BkAIxSquadCompact",
                "BkAIxSquadFast",
                "BkAIxSquadPooled",
                "BkAIxSquadBatched",
                "BkAIxSquadCached",
                "BkAIxSquadStreamed",
                "BkAIxSquadShared",
                "BkAIxSquadDeterministic",
                "BkAIxSquadIncremental",
                "BkAIxSquadVerified",
                "BkAIxThreatCompact",
                "BkAIxThreatFast",
                "BkAIxThreatPooled",
                "BkAIxThreatBatched",
                "BkAIxThreatCached",
                "BkAIxThreatStreamed",
                "BkAIxThreatShared",
                "BkAIxThreatDeterministic",
                "BkAIxThreatIncremental",
                "BkAIxThreatVerified",
                "BkAIxUtilityCompact",
                "BkAIxUtilityFast",
                "BkAIxUtilityPooled",
                "BkAIxUtilityBatched",
                "BkAIxUtilityCached",
                "BkAIxUtilityStreamed",
                "BkAIxUtilityShared",
                "BkAIxUtilityDeterministic",
                "BkAIxUtilityIncremental",
                "BkAIxUtilityVerified",
                "BkAIxLearningCompact",
                "BkAIxLearningFast",
                "BkAIxLearningPooled",
                "BkAIxLearningBatched",
                "BkAIxLearningCached",
                "BkAIxLearningStreamed",
                "BkAIxLearningShared",
                "BkAIxLearningDeterministic",
                "BkAIxLearningIncremental",
                "BkAIxLearningVerified",
                "BkAIxDialogueCompact",
                "BkAIxDialogueFast",
                "BkAIxDialoguePooled",
                "BkAIxDialogueBatched",
                "BkAIxDialogueCached",
                "BkAIxDialogueStreamed",
                "BkAIxDialogueShared",
                "BkAIxDialogueDeterministic",
                "BkAIxDialogueIncremental",
                "BkAIxDialogueVerified",
                "BkAIxScheduleCompact",
                "BkAIxScheduleFast",
                "BkAIxSchedulePooled",
                "BkAIxScheduleBatched",
                "BkAIxScheduleCached",
                "BkAIxScheduleStreamed",
                "BkAIxScheduleShared",
                "BkAIxScheduleDeterministic",
                "BkAIxScheduleIncremental",
                "BkAIxScheduleVerified",
                "BkAIxTerritoryCompact",
                "BkAIxTerritoryFast",
                "BkAIxTerritoryPooled",
                "BkAIxTerritoryBatched",
                "BkAIxTerritoryCached",
                "BkAIxTerritoryStreamed",
                "BkAIxTerritoryShared",
                "BkAIxTerritoryDeterministic",
                "BkAIxTerritoryIncremental",
                "BkAIxTerritoryVerified",
                "BkAIxAttentionCompact",
                "BkAIxAttentionFast",
                "BkAIxAttentionPooled",
                "BkAIxAttentionBatched",
                "BkAIxAttentionCached",
                "BkAIxAttentionStreamed",
                "BkAIxAttentionShared",
                "BkAIxAttentionDeterministic",
                "BkAIxAttentionIncremental",
                "BkAIxAttentionVerified",
                "BkAIxIntentCompact",
                "BkAIxIntentFast",
                "BkAIxIntentPooled",
                "BkAIxIntentBatched",
                "BkAIxIntentCached",
                "BkAIxIntentStreamed",
                "BkAIxIntentShared",
                "BkAIxIntentDeterministic",
                "BkAIxIntentIncremental",
                "BkAIxIntentVerified",
                "BkUIxPanelCompact",
                "BkUIxPanelFast",
                "BkUIxPanelPooled",
                "BkUIxPanelBatched",
                "BkUIxPanelCached",
                "BkUIxPanelStreamed",
                "BkUIxPanelShared",
                "BkUIxPanelDeterministic",
                "BkUIxPanelIncremental",
                "BkUIxPanelVerified",
                "BkUIxLabelCompact",
                "BkUIxLabelFast",
                "BkUIxLabelPooled",
                "BkUIxLabelBatched",
                "BkUIxLabelCached",
                "BkUIxLabelStreamed",
                "BkUIxLabelShared",
                "BkUIxLabelDeterministic",
                "BkUIxLabelIncremental",
                "BkUIxLabelVerified",
                "BkUIxButtonCompact",
                "BkUIxButtonFast",
                "BkUIxButtonPooled",
                "BkUIxButtonBatched",
                "BkUIxButtonCached",
                "BkUIxButtonStreamed",
                "BkUIxButtonShared",
                "BkUIxButtonDeterministic",
                "BkUIxButtonIncremental",
                "BkUIxButtonVerified",
                "BkUIxSliderCompact",
                "BkUIxSliderFast",
                "BkUIxSliderPooled",
                "BkUIxSliderBatched",
                "BkUIxSliderCached",
                "BkUIxSliderStreamed",
                "BkUIxSliderShared",
                "BkUIxSliderDeterministic",
                "BkUIxSliderIncremental",
                "BkUIxSliderVerified",
                "BkUIxCanvasCompact",
                "BkUIxCanvasFast",
                "BkUIxCanvasPooled",
                "BkUIxCanvasBatched",
                "BkUIxCanvasCached",
                "BkUIxCanvasStreamed",
                "BkUIxCanvasShared",
                "BkUIxCanvasDeterministic",
                "BkUIxCanvasIncremental",
                "BkUIxCanvasVerified",
                "BkUIxLayoutCompact",
                "BkUIxLayoutFast",
                "BkUIxLayoutPooled",
                "BkUIxLayoutBatched",
                "BkUIxLayoutCached",
                "BkUIxLayoutStreamed",
                "BkUIxLayoutShared",
                "BkUIxLayoutDeterministic",
                "BkUIxLayoutIncremental",
                "BkUIxLayoutVerified",
                "BkUIxAnchorCompact",
                "BkUIxAnchorFast",
                "BkUIxAnchorPooled",
                "BkUIxAnchorBatched",
                "BkUIxAnchorCached",
                "BkUIxAnchorStreamed",
                "BkUIxAnchorShared",
                "BkUIxAnchorDeterministic",
                "BkUIxAnchorIncremental",
                "BkUIxAnchorVerified",
                "BkUIxPaddingCompact",
                "BkUIxPaddingFast",
                "BkUIxPaddingPooled",
                "BkUIxPaddingBatched",
                "BkUIxPaddingCached",
                "BkUIxPaddingStreamed",
                "BkUIxPaddingShared",
                "BkUIxPaddingDeterministic",
                "BkUIxPaddingIncremental",
                "BkUIxPaddingVerified",
                "BkUIxScrollCompact",
                "BkUIxScrollFast",
                "BkUIxScrollPooled",
                "BkUIxScrollBatched",
                "BkUIxScrollCached",
                "BkUIxScrollStreamed",
                "BkUIxScrollShared",
                "BkUIxScrollDeterministic",
                "BkUIxScrollIncremental",
                "BkUIxScrollVerified",
                "BkUIxTooltipCompact",
                "BkUIxTooltipFast",
                "BkUIxTooltipPooled",
                "BkUIxTooltipBatched",
                "BkUIxTooltipCached",
                "BkUIxTooltipStreamed",
                "BkUIxTooltipShared",
                "BkUIxTooltipDeterministic",
                "BkUIxTooltipIncremental",
                "BkUIxTooltipVerified",
                "BkUIxInputFieldCompact",
                "BkUIxInputFieldFast",
                "BkUIxInputFieldPooled",
                "BkUIxInputFieldBatched",
                "BkUIxInputFieldCached",
                "BkUIxInputFieldStreamed",
                "BkUIxInputFieldShared",
                "BkUIxInputFieldDeterministic",
                "BkUIxInputFieldIncremental",
                "BkUIxInputFieldVerified",
                "BkUIxImageCompact",
                "BkUIxImageFast",
                "BkUIxImagePooled",
                "BkUIxImageBatched",
                "BkUIxImageCached",
                "BkUIxImageStreamed",
                "BkUIxImageShared",
                "BkUIxImageDeterministic",
                "BkUIxImageIncremental",
                "BkUIxImageVerified",
                "BkUIxToggleCompact",
                "BkUIxToggleFast",
                "BkUIxTogglePooled",
                "BkUIxToggleBatched",
                "BkUIxToggleCached",
                "BkUIxToggleStreamed",
                "BkUIxToggleShared",
                "BkUIxToggleDeterministic",
                "BkUIxToggleIncremental",
                "BkUIxToggleVerified",
                "BkUIxDropdownCompact",
                "BkUIxDropdownFast",
                "BkUIxDropdownPooled",
                "BkUIxDropdownBatched",
                "BkUIxDropdownCached",
                "BkUIxDropdownStreamed",
                "BkUIxDropdownShared",
                "BkUIxDropdownDeterministic",
                "BkUIxDropdownIncremental",
                "BkUIxDropdownVerified",
                "BkUIxCursorCompact",
                "BkUIxCursorFast",
                "BkUIxCursorPooled",
                "BkUIxCursorBatched",
                "BkUIxCursorCached",
                "BkUIxCursorStreamed",
                "BkUIxCursorShared",
                "BkUIxCursorDeterministic",
                "BkUIxCursorIncremental",
                "BkUIxCursorVerified",
                "BkUIxThemeCompact",
                "BkUIxThemeFast",
                "BkUIxThemePooled",
                "BkUIxThemeBatched",
                "BkUIxThemeCached",
                "BkUIxThemeStreamed",
                "BkUIxThemeShared",
                "BkUIxThemeDeterministic",
                "BkUIxThemeIncremental",
                "BkUIxThemeVerified",
                "BkUIxTransitionCompact",
                "BkUIxTransitionFast",
                "BkUIxTransitionPooled",
                "BkUIxTransitionBatched",
                "BkUIxTransitionCached",
                "BkUIxTransitionStreamed",
                "BkUIxTransitionShared",
                "BkUIxTransitionDeterministic",
                "BkUIxTransitionIncremental",
                "BkUIxTransitionVerified",
                "BkUIxModalCompact",
                "BkUIxModalFast",
                "BkUIxModalPooled",
                "BkUIxModalBatched",
                "BkUIxModalCached",
                "BkUIxModalStreamed",
                "BkUIxModalShared",
                "BkUIxModalDeterministic",
                "BkUIxModalIncremental",
                "BkUIxModalVerified",
                "BkUIxBindingCompact",
                "BkUIxBindingFast",
                "BkUIxBindingPooled",
                "BkUIxBindingBatched",
                "BkUIxBindingCached",
                "BkUIxBindingStreamed",
                "BkUIxBindingShared",
                "BkUIxBindingDeterministic",
                "BkUIxBindingIncremental",
                "BkUIxBindingVerified",
                "BkUIxFocusCompact",
                "BkUIxFocusFast",
                "BkUIxFocusPooled",
                "BkUIxFocusBatched",
                "BkUIxFocusCached",
                "BkUIxFocusStreamed",
                "BkUIxFocusShared",
                "BkUIxFocusDeterministic",
                "BkUIxFocusIncremental",
                "BkUIxFocusVerified",
                "BkGamHealthCompact",
                "BkGamHealthFast",
                "BkGamHealthPooled",
                "BkGamHealthBatched",
                "BkGamHealthCached",
                "BkGamHealthStreamed",
                "BkGamHealthShared",
                "BkGamHealthDeterministic",
                "BkGamHealthIncremental",
                "BkGamHealthVerified",
                "BkGamStaminaCompact",
                "BkGamStaminaFast",
                "BkGamStaminaPooled",
                "BkGamStaminaBatched",
                "BkGamStaminaCached",
                "BkGamStaminaStreamed",
                "BkGamStaminaShared",
                "BkGamStaminaDeterministic",
                "BkGamStaminaIncremental",
                "BkGamStaminaVerified",
                "BkGamInventoryCompact",
                "BkGamInventoryFast",
                "BkGamInventoryPooled",
                "BkGamInventoryBatched",
                "BkGamInventoryCached",
                "BkGamInventoryStreamed",
                "BkGamInventoryShared",
                "BkGamInventoryDeterministic",
                "BkGamInventoryIncremental",
                "BkGamInventoryVerified",
                "BkGamQuestCompact",
                "BkGamQuestFast",
                "BkGamQuestPooled",
                "BkGamQuestBatched",
                "BkGamQuestCached",
                "BkGamQuestStreamed",
                "BkGamQuestShared",
                "BkGamQuestDeterministic",
                "BkGamQuestIncremental",
                "BkGamQuestVerified",
                "BkGamScoreCompact",
                "BkGamScoreFast",
                "BkGamScorePooled",
                "BkGamScoreBatched",
                "BkGamScoreCached",
                "BkGamScoreStreamed",
                "BkGamScoreShared",
                "BkGamScoreDeterministic",
                "BkGamScoreIncremental",
                "BkGamScoreVerified",
                "BkGamSpawnCompact",
                "BkGamSpawnFast",
                "BkGamSpawnPooled",
                "BkGamSpawnBatched",
                "BkGamSpawnCached",
                "BkGamSpawnStreamed",
                "BkGamSpawnShared",
                "BkGamSpawnDeterministic",
                "BkGamSpawnIncremental",
                "BkGamSpawnVerified",
                "BkGamCheckpointCompact",
                "BkGamCheckpointFast",
                "BkGamCheckpointPooled",
                "BkGamCheckpointBatched",
                "BkGamCheckpointCached",
                "BkGamCheckpointStreamed",
                "BkGamCheckpointShared",
                "BkGamCheckpointDeterministic",
                "BkGamCheckpointIncremental",
                "BkGamCheckpointVerified",
                "BkGamTimerCompact",
                "BkGamTimerFast",
                "BkGamTimerPooled",
                "BkGamTimerBatched",
                "BkGamTimerCached",
                "BkGamTimerStreamed",
                "BkGamTimerShared",
                "BkGamTimerDeterministic",
                "BkGamTimerIncremental",
                "BkGamTimerVerified",
                "BkGamTriggerCompact",
                "BkGamTriggerFast",
                "BkGamTriggerPooled",
                "BkGamTriggerBatched",
                "BkGamTriggerCached",
                "BkGamTriggerStreamed",
                "BkGamTriggerShared",
                "BkGamTriggerDeterministic",
                "BkGamTriggerIncremental",
                "BkGamTriggerVerified",
                "BkGamRewardCompact",
                "BkGamRewardFast",
                "BkGamRewardPooled",
                "BkGamRewardBatched",
                "BkGamRewardCached",
                "BkGamRewardStreamed",
                "BkGamRewardShared",
                "BkGamRewardDeterministic",
                "BkGamRewardIncremental",
                "BkGamRewardVerified",
                "BkGamCurrencyCompact",
                "BkGamCurrencyFast",
                "BkGamCurrencyPooled",
                "BkGamCurrencyBatched",
                "BkGamCurrencyCached",
                "BkGamCurrencyStreamed",
                "BkGamCurrencyShared",
                "BkGamCurrencyDeterministic",
                "BkGamCurrencyIncremental",
                "BkGamCurrencyVerified",
                "BkGamAbilityCompact",
                "BkGamAbilityFast",
                "BkGamAbilityPooled",
                "BkGamAbilityBatched",
                "BkGamAbilityCached",
                "BkGamAbilityStreamed",
                "BkGamAbilityShared",
                "BkGamAbilityDeterministic",
                "BkGamAbilityIncremental",
                "BkGamAbilityVerified",
                "BkGamCooldownCompact",
                "BkGamCooldownFast",
                "BkGamCooldownPooled",
                "BkGamCooldownBatched",
                "BkGamCooldownCached",
                "BkGamCooldownStreamed",
                "BkGamCooldownShared",
                "BkGamCooldownDeterministic",
                "BkGamCooldownIncremental",
                "BkGamCooldownVerified",
                "BkGamBuffCompact",
                "BkGamBuffFast",
                "BkGamBuffPooled",
                "BkGamBuffBatched",
                "BkGamBuffCached",
                "BkGamBuffStreamed",
                "BkGamBuffShared",
                "BkGamBuffDeterministic",
                "BkGamBuffIncremental",
                "BkGamBuffVerified",
                "BkGamLootCompact",
                "BkGamLootFast",
                "BkGamLootPooled",
                "BkGamLootBatched",
                "BkGamLootCached",
                "BkGamLootStreamed",
                "BkGamLootShared",
                "BkGamLootDeterministic",
                "BkGamLootIncremental",
                "BkGamLootVerified",
                "BkGamDialogueCompact",
                "BkGamDialogueFast",
                "BkGamDialoguePooled",
                "BkGamDialogueBatched",
                "BkGamDialogueCached",
                "BkGamDialogueStreamed",
                "BkGamDialogueShared",
                "BkGamDialogueDeterministic",
                "BkGamDialogueIncremental",
                "BkGamDialogueVerified",
                "BkGamCameraCompact",
                "BkGamCameraFast",
                "BkGamCameraPooled",
                "BkGamCameraBatched",
                "BkGamCameraCached",
                "BkGamCameraStreamed",
                "BkGamCameraShared",
                "BkGamCameraDeterministic",
                "BkGamCameraIncremental",
                "BkGamCameraVerified",
                "BkGamRuleCompact",
                "BkGamRuleFast",
                "BkGamRulePooled",
                "BkGamRuleBatched",
                "BkGamRuleCached",
                "BkGamRuleStreamed",
                "BkGamRuleShared",
                "BkGamRuleDeterministic",
                "BkGamRuleIncremental",
                "BkGamRuleVerified",
                "BkGamStateCompact",
                "BkGamStateFast",
                "BkGamStatePooled",
                "BkGamStateBatched",
                "BkGamStateCached",
                "BkGamStateStreamed",
                "BkGamStateShared",
                "BkGamStateDeterministic",
                "BkGamStateIncremental",
                "BkGamStateVerified",
                "BkGamEventCompact",
                "BkGamEventFast",
                "BkGamEventPooled",
                "BkGamEventBatched",
                "BkGamEventCached",
                "BkGamEventStreamed",
                "BkGamEventShared",
                "BkGamEventDeterministic",
                "BkGamEventIncremental",
                "BkGamEventVerified",
                "BkNetReplicateCompact",
                "BkNetReplicateFast",
                "BkNetReplicatePooled",
                "BkNetReplicateBatched",
                "BkNetReplicateCached",
                "BkNetReplicateStreamed",
                "BkNetReplicateShared",
                "BkNetReplicateDeterministic",
                "BkNetReplicateIncremental",
                "BkNetReplicateVerified",
                "BkNetPredictionCompact",
                "BkNetPredictionFast",
                "BkNetPredictionPooled",
                "BkNetPredictionBatched",
                "BkNetPredictionCached",
                "BkNetPredictionStreamed",
                "BkNetPredictionShared",
                "BkNetPredictionDeterministic",
                "BkNetPredictionIncremental",
                "BkNetPredictionVerified",
                "BkNetLagCompCompact",
                "BkNetLagCompFast",
                "BkNetLagCompPooled",
                "BkNetLagCompBatched",
                "BkNetLagCompCached",
                "BkNetLagCompStreamed",
                "BkNetLagCompShared",
                "BkNetLagCompDeterministic",
                "BkNetLagCompIncremental",
                "BkNetLagCompVerified",
                "BkNetSnapshotCompact",
                "BkNetSnapshotFast",
                "BkNetSnapshotPooled",
                "BkNetSnapshotBatched",
                "BkNetSnapshotCached",
                "BkNetSnapshotStreamed",
                "BkNetSnapshotShared",
                "BkNetSnapshotDeterministic",
                "BkNetSnapshotIncremental",
                "BkNetSnapshotVerified",
                "BkNetInterpolationCompact",
                "BkNetInterpolationFast",
                "BkNetInterpolationPooled",
                "BkNetInterpolationBatched",
                "BkNetInterpolationCached",
                "BkNetInterpolationStreamed",
                "BkNetInterpolationShared",
                "BkNetInterpolationDeterministic",
                "BkNetInterpolationIncremental",
                "BkNetInterpolationVerified",
                "BkNetAuthorityCompact",
                "BkNetAuthorityFast",
                "BkNetAuthorityPooled",
                "BkNetAuthorityBatched",
                "BkNetAuthorityCached",
                "BkNetAuthorityStreamed",
                "BkNetAuthorityShared",
                "BkNetAuthorityDeterministic",
                "BkNetAuthorityIncremental",
                "BkNetAuthorityVerified",
                "BkNetSessionCompact",
                "BkNetSessionFast",
                "BkNetSessionPooled",
                "BkNetSessionBatched",
                "BkNetSessionCached",
                "BkNetSessionStreamed",
                "BkNetSessionShared",
                "BkNetSessionDeterministic",
                "BkNetSessionIncremental",
                "BkNetSessionVerified",
                "BkNetChannelCompact",
                "BkNetChannelFast",
                "BkNetChannelPooled",
                "BkNetChannelBatched",
                "BkNetChannelCached",
                "BkNetChannelStreamed",
                "BkNetChannelShared",
                "BkNetChannelDeterministic",
                "BkNetChannelIncremental",
                "BkNetChannelVerified",
                "BkNetBandwidthCompact",
                "BkNetBandwidthFast",
                "BkNetBandwidthPooled",
                "BkNetBandwidthBatched",
                "BkNetBandwidthCached",
                "BkNetBandwidthStreamed",
                "BkNetBandwidthShared",
                "BkNetBandwidthDeterministic",
                "BkNetBandwidthIncremental",
                "BkNetBandwidthVerified",
                "BkNetLatencyCompact",
                "BkNetLatencyFast",
                "BkNetLatencyPooled",
                "BkNetLatencyBatched",
                "BkNetLatencyCached",
                "BkNetLatencyStreamed",
                "BkNetLatencyShared",
                "BkNetLatencyDeterministic",
                "BkNetLatencyIncremental",
                "BkNetLatencyVerified",
                "BkNetRollbackCompact",
                "BkNetRollbackFast",
                "BkNetRollbackPooled",
                "BkNetRollbackBatched",
                "BkNetRollbackCached",
                "BkNetRollbackStreamed",
                "BkNetRollbackShared",
                "BkNetRollbackDeterministic",
                "BkNetRollbackIncremental",
                "BkNetRollbackVerified",
                "BkNetDeltaCompact",
                "BkNetDeltaFast",
                "BkNetDeltaPooled",
                "BkNetDeltaBatched",
                "BkNetDeltaCached",
                "BkNetDeltaStreamed",
                "BkNetDeltaShared",
                "BkNetDeltaDeterministic",
                "BkNetDeltaIncremental",
                "BkNetDeltaVerified",
                "BkNetHeartbeatCompact",
                "BkNetHeartbeatFast",
                "BkNetHeartbeatPooled",
                "BkNetHeartbeatBatched",
                "BkNetHeartbeatCached",
                "BkNetHeartbeatStreamed",
                "BkNetHeartbeatShared",
                "BkNetHeartbeatDeterministic",
                "BkNetHeartbeatIncremental",
                "BkNetHeartbeatVerified",
                "BkNetHandshakeCompact",
                "BkNetHandshakeFast",
                "BkNetHandshakePooled",
                "BkNetHandshakeBatched",
                "BkNetHandshakeCached",
                "BkNetHandshakeStreamed",
                "BkNetHandshakeShared",
                "BkNetHandshakeDeterministic",
                "BkNetHandshakeIncremental",
                "BkNetHandshakeVerified",
                "BkNetMatchCompact",
                "BkNetMatchFast",
                "BkNetMatchPooled",
                "BkNetMatchBatched",
                "BkNetMatchCached",
                "BkNetMatchStreamed",
                "BkNetMatchShared",
                "BkNetMatchDeterministic",
                "BkNetMatchIncremental",
                "BkNetMatchVerified",
                "BkNetTransportCompact",
                "BkNetTransportFast",
                "BkNetTransportPooled",
                "BkNetTransportBatched",
                "BkNetTransportCached",
                "BkNetTransportStreamed",
                "BkNetTransportShared",
                "BkNetTransportDeterministic",
                "BkNetTransportIncremental",
                "BkNetTransportVerified",
                "BkNetSerializerCompact",
                "BkNetSerializerFast",
                "BkNetSerializerPooled",
                "BkNetSerializerBatched",
                "BkNetSerializerCached",
                "BkNetSerializerStreamed",
                "BkNetSerializerShared",
                "BkNetSerializerDeterministic",
                "BkNetSerializerIncremental",
                "BkNetSerializerVerified",
                "BkNetPriorityCompact",
                "BkNetPriorityFast",
                "BkNetPriorityPooled",
                "BkNetPriorityBatched",
                "BkNetPriorityCached",
                "BkNetPriorityStreamed",
                "BkNetPriorityShared",
                "BkNetPriorityDeterministic",
                "BkNetPriorityIncremental",
                "BkNetPriorityVerified",
                "BkNetReliabilityCompact",
                "BkNetReliabilityFast",
                "BkNetReliabilityPooled",
                "BkNetReliabilityBatched",
                "BkNetReliabilityCached",
                "BkNetReliabilityStreamed",
                "BkNetReliabilityShared",
                "BkNetReliabilityDeterministic",
                "BkNetReliabilityIncremental",
                "BkNetReliabilityVerified",
                "BkNetClockCompact",
                "BkNetClockFast",
                "BkNetClockPooled",
                "BkNetClockBatched",
                "BkNetClockCached",
                "BkNetClockStreamed",
                "BkNetClockShared",
                "BkNetClockDeterministic",
                "BkNetClockIncremental",
                "BkNetClockVerified",
                "BkAniClipCompact",
                "BkAniClipFast",
                "BkAniClipPooled",
                "BkAniClipBatched",
                "BkAniClipCached",
                "BkAniClipStreamed",
                "BkAniClipShared",
                "BkAniClipDeterministic",
                "BkAniClipIncremental",
                "BkAniClipVerified",
                "BkAniStateCompact",
                "BkAniStateFast",
                "BkAniStatePooled",
                "BkAniStateBatched",
                "BkAniStateCached",
                "BkAniStateStreamed",
                "BkAniStateShared",
                "BkAniStateDeterministic",
                "BkAniStateIncremental",
                "BkAniStateVerified",
                "BkAniTransitionCompact",
                "BkAniTransitionFast",
                "BkAniTransitionPooled",
                "BkAniTransitionBatched",
                "BkAniTransitionCached",
                "BkAniTransitionStreamed",
                "BkAniTransitionShared",
                "BkAniTransitionDeterministic",
                "BkAniTransitionIncremental",
                "BkAniTransitionVerified",
                "BkAniBlendCompact",
                "BkAniBlendFast",
                "BkAniBlendPooled",
                "BkAniBlendBatched",
                "BkAniBlendCached",
                "BkAniBlendStreamed",
                "BkAniBlendShared",
                "BkAniBlendDeterministic",
                "BkAniBlendIncremental",
                "BkAniBlendVerified",
                "BkAniLayerCompact",
                "BkAniLayerFast",
                "BkAniLayerPooled",
                "BkAniLayerBatched",
                "BkAniLayerCached",
                "BkAniLayerStreamed",
                "BkAniLayerShared",
                "BkAniLayerDeterministic",
                "BkAniLayerIncremental",
                "BkAniLayerVerified",
                "BkAniMaskCompact",
                "BkAniMaskFast",
                "BkAniMaskPooled",
                "BkAniMaskBatched",
                "BkAniMaskCached",
                "BkAniMaskStreamed",
                "BkAniMaskShared",
                "BkAniMaskDeterministic",
                "BkAniMaskIncremental",
                "BkAniMaskVerified",
                "BkAniIkCompact",
                "BkAniIkFast",
                "BkAniIkPooled",
                "BkAniIkBatched",
                "BkAniIkCached",
                "BkAniIkStreamed",
                "BkAniIkShared",
                "BkAniIkDeterministic",
                "BkAniIkIncremental",
                "BkAniIkVerified",
                "BkAniBoneCompact",
                "BkAniBoneFast",
                "BkAniBonePooled",
                "BkAniBoneBatched",
                "BkAniBoneCached",
                "BkAniBoneStreamed",
                "BkAniBoneShared",
                "BkAniBoneDeterministic",
                "BkAniBoneIncremental",
                "BkAniBoneVerified",
                "BkAniCurveCompact",
                "BkAniCurveFast",
                "BkAniCurvePooled",
                "BkAniCurveBatched",
                "BkAniCurveCached",
                "BkAniCurveStreamed",
                "BkAniCurveShared",
                "BkAniCurveDeterministic",
                "BkAniCurveIncremental",
                "BkAniCurveVerified",
                "BkAniEventCompact",
                "BkAniEventFast",
                "BkAniEventPooled",
                "BkAniEventBatched",
                "BkAniEventCached",
                "BkAniEventStreamed",
                "BkAniEventShared",
                "BkAniEventDeterministic",
                "BkAniEventIncremental",
                "BkAniEventVerified",
                "BkAniRetargetCompact",
                "BkAniRetargetFast",
                "BkAniRetargetPooled",
                "BkAniRetargetBatched",
                "BkAniRetargetCached",
                "BkAniRetargetStreamed",
                "BkAniRetargetShared",
                "BkAniRetargetDeterministic",
                "BkAniRetargetIncremental",
                "BkAniRetargetVerified",
                "BkAniPoseCompact",
                "BkAniPoseFast",
                "BkAniPosePooled",
                "BkAniPoseBatched",
                "BkAniPoseCached",
                "BkAniPoseStreamed",
                "BkAniPoseShared",
                "BkAniPoseDeterministic",
                "BkAniPoseIncremental",
                "BkAniPoseVerified",
                "BkAniRootMotionCompact",
                "BkAniRootMotionFast",
                "BkAniRootMotionPooled",
                "BkAniRootMotionBatched",
                "BkAniRootMotionCached",
                "BkAniRootMotionStreamed",
                "BkAniRootMotionShared",
                "BkAniRootMotionDeterministic",
                "BkAniRootMotionIncremental",
                "BkAniRootMotionVerified",
                "BkAniSyncCompact",
                "BkAniSyncFast",
                "BkAniSyncPooled",
                "BkAniSyncBatched",
                "BkAniSyncCached",
                "BkAniSyncStreamed",
                "BkAniSyncShared",
                "BkAniSyncDeterministic",
                "BkAniSyncIncremental",
                "BkAniSyncVerified",
                "BkAniTimelineCompact",
                "BkAniTimelineFast",
                "BkAniTimelinePooled",
                "BkAniTimelineBatched",
                "BkAniTimelineCached",
                "BkAniTimelineStreamed",
                "BkAniTimelineShared",
                "BkAniTimelineDeterministic",
                "BkAniTimelineIncremental",
                "BkAniTimelineVerified",
                "BkAniParameterCompact",
                "BkAniParameterFast",
                "BkAniParameterPooled",
                "BkAniParameterBatched",
                "BkAniParameterCached",
                "BkAniParameterStreamed",
                "BkAniParameterShared",
                "BkAniParameterDeterministic",
                "BkAniParameterIncremental",
                "BkAniParameterVerified",
                "BkAniWeightCompact",
                "BkAniWeightFast",
                "BkAniWeightPooled",
                "BkAniWeightBatched",
                "BkAniWeightCached",
                "BkAniWeightStreamed",
                "BkAniWeightShared",
                "BkAniWeightDeterministic",
                "BkAniWeightIncremental",
                "BkAniWeightVerified",
                "BkAniFadeCompact",
                "BkAniFadeFast",
                "BkAniFadePooled",
                "BkAniFadeBatched",
                "BkAniFadeCached",
                "BkAniFadeStreamed",
                "BkAniFadeShared",
                "BkAniFadeDeterministic",
                "BkAniFadeIncremental",
                "BkAniFadeVerified",
                "BkAniMirrorCompact",
                "BkAniMirrorFast",
                "BkAniMirrorPooled",
                "BkAniMirrorBatched",
                "BkAniMirrorCached",
                "BkAniMirrorStreamed",
                "BkAniMirrorShared",
                "BkAniMirrorDeterministic",
                "BkAniMirrorIncremental",
                "BkAniMirrorVerified",
                "BkAniRigCompact",
                "BkAniRigFast",
                "BkAniRigPooled",
                "BkAniRigBatched",
                "BkAniRigCached",
                "BkAniRigStreamed",
                "BkAniRigShared",
                "BkAniRigDeterministic",
                "BkAniRigIncremental",
                "BkAniRigVerified",
                "BkVfxEmitterCompact",
                "BkVfxEmitterFast",
                "BkVfxEmitterPooled",
                "BkVfxEmitterBatched",
                "BkVfxEmitterCached",
                "BkVfxEmitterStreamed",
                "BkVfxEmitterShared",
                "BkVfxEmitterDeterministic",
                "BkVfxEmitterIncremental",
                "BkVfxEmitterVerified",
                "BkVfxParticleCompact",
                "BkVfxParticleFast",
                "BkVfxParticlePooled",
                "BkVfxParticleBatched",
                "BkVfxParticleCached",
                "BkVfxParticleStreamed",
                "BkVfxParticleShared",
                "BkVfxParticleDeterministic",
                "BkVfxParticleIncremental",
                "BkVfxParticleVerified",
                "BkVfxBurstCompact",
                "BkVfxBurstFast",
                "BkVfxBurstPooled",
                "BkVfxBurstBatched",
                "BkVfxBurstCached",
                "BkVfxBurstStreamed",
                "BkVfxBurstShared",
                "BkVfxBurstDeterministic",
                "BkVfxBurstIncremental",
                "BkVfxBurstVerified",
                "BkVfxAttractorCompact",
                "BkVfxAttractorFast",
                "BkVfxAttractorPooled",
                "BkVfxAttractorBatched",
                "BkVfxAttractorCached",
                "BkVfxAttractorStreamed",
                "BkVfxAttractorShared",
                "BkVfxAttractorDeterministic",
                "BkVfxAttractorIncremental",
                "BkVfxAttractorVerified",
                "BkVfxNoiseCompact",
                "BkVfxNoiseFast",
                "BkVfxNoisePooled",
                "BkVfxNoiseBatched",
                "BkVfxNoiseCached",
                "BkVfxNoiseStreamed",
                "BkVfxNoiseShared",
                "BkVfxNoiseDeterministic",
                "BkVfxNoiseIncremental",
                "BkVfxNoiseVerified",
                "BkVfxForceCompact",
                "BkVfxForceFast",
                "BkVfxForcePooled",
                "BkVfxForceBatched",
                "BkVfxForceCached",
                "BkVfxForceStreamed",
                "BkVfxForceShared",
                "BkVfxForceDeterministic",
                "BkVfxForceIncremental",
                "BkVfxForceVerified",
                "BkVfxribbonCompact",
                "BkVfxribbonFast",
                "BkVfxribbonPooled",
                "BkVfxribbonBatched",
                "BkVfxribbonCached",
                "BkVfxribbonStreamed",
                "BkVfxribbonShared",
                "BkVfxribbonDeterministic",
                "BkVfxribbonIncremental",
                "BkVfxribbonVerified",
                "BkVfxRibbonCompact",
                "BkVfxRibbonFast",
                "BkVfxRibbonPooled",
                "BkVfxRibbonBatched",
                "BkVfxRibbonCached",
                "BkVfxRibbonStreamed",
                "BkVfxRibbonShared",
                "BkVfxRibbonDeterministic",
                "BkVfxRibbonIncremental",
                "BkVfxRibbonVerified",
                "BkVfxTrailCompact",
                "BkVfxTrailFast",
                "BkVfxTrailPooled",
                "BkVfxTrailBatched",
                "BkVfxTrailCached",
                "BkVfxTrailStreamed",
                "BkVfxTrailShared",
                "BkVfxTrailDeterministic",
                "BkVfxTrailIncremental",
                "BkVfxTrailVerified",
                "BkVfxGlowCompact",
                "BkVfxGlowFast",
                "BkVfxGlowPooled",
                "BkVfxGlowBatched",
                "BkVfxGlowCached",
                "BkVfxGlowStreamed",
                "BkVfxGlowShared",
                "BkVfxGlowDeterministic",
                "BkVfxGlowIncremental",
                "BkVfxGlowVerified",
                "BkVfxShockwaveCompact",
                "BkVfxShockwaveFast",
                "BkVfxShockwavePooled",
                "BkVfxShockwaveBatched",
                "BkVfxShockwaveCached",
                "BkVfxShockwaveStreamed",
                "BkVfxShockwaveShared",
                "BkVfxShockwaveDeterministic",
                "BkVfxShockwaveIncremental",
                "BkVfxShockwaveVerified",
                "BkVfxDebrisCompact",
                "BkVfxDebrisFast",
                "BkVfxDebrisPooled",
                "BkVfxDebrisBatched",
                "BkVfxDebrisCached",
                "BkVfxDebrisStreamed",
                "BkVfxDebrisShared",
                "BkVfxDebrisDeterministic",
                "BkVfxDebrisIncremental",
                "BkVfxDebrisVerified",
                "BkVfxSplashCompact",
                "BkVfxSplashFast",
                "BkVfxSplashPooled",
                "BkVfxSplashBatched",
                "BkVfxSplashCached",
                "BkVfxSplashStreamed",
                "BkVfxSplashShared",
                "BkVfxSplashDeterministic",
                "BkVfxSplashIncremental",
                "BkVfxSplashVerified",
                "BkVfxSmokeCompact",
                "BkVfxSmokeFast",
                "BkVfxSmokePooled",
                "BkVfxSmokeBatched",
                "BkVfxSmokeCached",
                "BkVfxSmokeStreamed",
                "BkVfxSmokeShared",
                "BkVfxSmokeDeterministic",
                "BkVfxSmokeIncremental",
                "BkVfxSmokeVerified",
                "BkVfxSparkCompact",
                "BkVfxSparkFast",
                "BkVfxSparkPooled",
                "BkVfxSparkBatched",
                "BkVfxSparkCached",
                "BkVfxSparkStreamed",
                "BkVfxSparkShared",
                "BkVfxSparkDeterministic",
                "BkVfxSparkIncremental",
                "BkVfxSparkVerified",
                "BkVfxDissolveCompact",
                "BkVfxDissolveFast",
                "BkVfxDissolvePooled",
                "BkVfxDissolveBatched",
                "BkVfxDissolveCached",
                "BkVfxDissolveStreamed",
                "BkVfxDissolveShared",
                "BkVfxDissolveDeterministic",
                "BkVfxDissolveIncremental",
                "BkVfxDissolveVerified",
                "BkVfxDistortionCompact",
                "BkVfxDistortionFast",
                "BkVfxDistortionPooled",
                "BkVfxDistortionBatched",
                "BkVfxDistortionCached",
                "BkVfxDistortionStreamed",
                "BkVfxDistortionShared",
                "BkVfxDistortionDeterministic",
                "BkVfxDistortionIncremental",
                "BkVfxDistortionVerified",
                "BkVfxLightCompact",
                "BkVfxLightFast",
                "BkVfxLightPooled",
                "BkVfxLightBatched",
                "BkVfxLightCached",
                "BkVfxLightStreamed",
                "BkVfxLightShared",
                "BkVfxLightDeterministic",
                "BkVfxLightIncremental",
                "BkVfxLightVerified",
                "BkVfxDecalCompact",
                "BkVfxDecalFast",
                "BkVfxDecalPooled",
                "BkVfxDecalBatched",
                "BkVfxDecalCached",
                "BkVfxDecalStreamed",
                "BkVfxDecalShared",
                "BkVfxDecalDeterministic",
                "BkVfxDecalIncremental",
                "BkVfxDecalVerified",
                "BkVfxFieldCompact",
                "BkVfxFieldFast",
                "BkVfxFieldPooled",
                "BkVfxFieldBatched",
                "BkVfxFieldCached",
                "BkVfxFieldStreamed",
                "BkVfxFieldShared",
                "BkVfxFieldDeterministic",
                "BkVfxFieldIncremental",
                "BkVfxFieldVerified",
                "BkWorChunkCompact",
                "BkWorChunkFast",
                "BkWorChunkPooled",
                "BkWorChunkBatched",
                "BkWorChunkCached",
                "BkWorChunkStreamed",
                "BkWorChunkShared",
                "BkWorChunkDeterministic",
                "BkWorChunkIncremental",
                "BkWorChunkVerified",
                "BkWorTileCompact",
                "BkWorTileFast",
                "BkWorTilePooled",
                "BkWorTileBatched",
                "BkWorTileCached",
                "BkWorTileStreamed",
                "BkWorTileShared",
                "BkWorTileDeterministic",
                "BkWorTileIncremental",
                "BkWorTileVerified",
                "BkWorBiomeCompact",
                "BkWorBiomeFast",
                "BkWorBiomePooled",
                "BkWorBiomeBatched",
                "BkWorBiomeCached",
                "BkWorBiomeStreamed",
                "BkWorBiomeShared",
                "BkWorBiomeDeterministic",
                "BkWorBiomeIncremental",
                "BkWorBiomeVerified",
                "BkWorWeatherCompact",
                "BkWorWeatherFast",
                "BkWorWeatherPooled",
                "BkWorWeatherBatched",
                "BkWorWeatherCached",
                "BkWorWeatherStreamed",
                "BkWorWeatherShared",
                "BkWorWeatherDeterministic",
                "BkWorWeatherIncremental",
                "BkWorWeatherVerified",
                "BkWorTimeOfDayCompact",
                "BkWorTimeOfDayFast",
                "BkWorTimeOfDayPooled",
                "BkWorTimeOfDayBatched",
                "BkWorTimeOfDayCached",
                "BkWorTimeOfDayStreamed",
                "BkWorTimeOfDayShared",
                "BkWorTimeOfDayDeterministic",
                "BkWorTimeOfDayIncremental",
                "BkWorTimeOfDayVerified",
                "BkWorTerrainCompact",
                "BkWorTerrainFast",
                "BkWorTerrainPooled",
                "BkWorTerrainBatched",
                "BkWorTerrainCached",
                "BkWorTerrainStreamed",
                "BkWorTerrainShared",
                "BkWorTerrainDeterministic",
                "BkWorTerrainIncremental",
                "BkWorTerrainVerified",
                "BkWorFoliageCompact",
                "BkWorFoliageFast",
                "BkWorFoliagePooled",
                "BkWorFoliageBatched",
                "BkWorFoliageCached",
                "BkWorFoliageStreamed",
                "BkWorFoliageShared",
                "BkWorFoliageDeterministic",
                "BkWorFoliageIncremental",
                "BkWorFoliageVerified",
                "BkWorWaterCompact",
                "BkWorWaterFast",
                "BkWorWaterPooled",
                "BkWorWaterBatched",
                "BkWorWaterCached",
                "BkWorWaterStreamed",
                "BkWorWaterShared",
                "BkWorWaterDeterministic",
                "BkWorWaterIncremental",
                "BkWorWaterVerified",
                "BkWorSkyCompact",
                "BkWorSkyFast",
                "BkWorSkyPooled",
                "BkWorSkyBatched",
                "BkWorSkyCached",
                "BkWorSkyStreamed",
                "BkWorSkyShared",
                "BkWorSkyDeterministic",
                "BkWorSkyIncremental",
                "BkWorSkyVerified",
                "BkWorNavRegionCompact",
                "BkWorNavRegionFast",
                "BkWorNavRegionPooled",
                "BkWorNavRegionBatched",
                "BkWorNavRegionCached",
                "BkWorNavRegionStreamed",
                "BkWorNavRegionShared",
                "BkWorNavRegionDeterministic",
                "BkWorNavRegionIncremental",
                "BkWorNavRegionVerified",
                "BkWorPortalCompact",
                "BkWorPortalFast",
                "BkWorPortalPooled",
                "BkWorPortalBatched",
                "BkWorPortalCached",
                "BkWorPortalStreamed",
                "BkWorPortalShared",
                "BkWorPortalDeterministic",
                "BkWorPortalIncremental",
                "BkWorPortalVerified",
                "BkWorStreamingCompact",
                "BkWorStreamingFast",
                "BkWorStreamingPooled",
                "BkWorStreamingBatched",
                "BkWorStreamingCached",
                "BkWorStreamingStreamed",
                "BkWorStreamingShared",
                "BkWorStreamingDeterministic",
                "BkWorStreamingIncremental",
                "BkWorStreamingVerified",
                "BkWorLightProbeCompact",
                "BkWorLightProbeFast",
                "BkWorLightProbePooled",
                "BkWorLightProbeBatched",
                "BkWorLightProbeCached",
                "BkWorLightProbeStreamed",
                "BkWorLightProbeShared",
                "BkWorLightProbeDeterministic",
                "BkWorLightProbeIncremental",
                "BkWorLightProbeVerified",
                "BkWorZoneCompact",
                "BkWorZoneFast",
                "BkWorZonePooled",
                "BkWorZoneBatched",
                "BkWorZoneCached",
                "BkWorZoneStreamed",
                "BkWorZoneShared",
                "BkWorZoneDeterministic",
                "BkWorZoneIncremental",
                "BkWorZoneVerified",
                "BkWorLandmarkCompact",
                "BkWorLandmarkFast",
                "BkWorLandmarkPooled",
                "BkWorLandmarkBatched",
                "BkWorLandmarkCached",
                "BkWorLandmarkStreamed",
                "BkWorLandmarkShared",
                "BkWorLandmarkDeterministic",
                "BkWorLandmarkIncremental",
                "BkWorLandmarkVerified",
                "BkWorResourceCompact",
                "BkWorResourceFast",
                "BkWorResourcePooled",
                "BkWorResourceBatched",
                "BkWorResourceCached",
                "BkWorResourceStreamed",
                "BkWorResourceShared",
                "BkWorResourceDeterministic",
                "BkWorResourceIncremental",
                "BkWorResourceVerified",
                "BkWorSettlementCompact",
                "BkWorSettlementFast",
                "BkWorSettlementPooled",
                "BkWorSettlementBatched",
                "BkWorSettlementCached",
                "BkWorSettlementStreamed",
                "BkWorSettlementShared",
                "BkWorSettlementDeterministic",
                "BkWorSettlementIncremental",
                "BkWorSettlementVerified",
                "BkWorPathCompact",
                "BkWorPathFast",
                "BkWorPathPooled",
                "BkWorPathBatched",
                "BkWorPathCached",
                "BkWorPathStreamed",
                "BkWorPathShared",
                "BkWorPathDeterministic",
                "BkWorPathIncremental",
                "BkWorPathVerified",
                "BkWorBoundaryCompact",
                "BkWorBoundaryFast",
                "BkWorBoundaryPooled",
                "BkWorBoundaryBatched",
                "BkWorBoundaryCached",
                "BkWorBoundaryStreamed",
                "BkWorBoundaryShared",
                "BkWorBoundaryDeterministic",
                "BkWorBoundaryIncremental",
                "BkWorBoundaryVerified",
                "BkWorSeedCompact",
                "BkWorSeedFast",
                "BkWorSeedPooled",
                "BkWorSeedBatched",
                "BkWorSeedCached",
                "BkWorSeedStreamed",
                "BkWorSeedShared",
                "BkWorSeedDeterministic",
                "BkWorSeedIncremental",
                "BkWorSeedVerified",
                "BkDiaCounterCompact",
                "BkDiaCounterFast",
                "BkDiaCounterPooled",
                "BkDiaCounterBatched",
                "BkDiaCounterCached",
                "BkDiaCounterStreamed",
                "BkDiaCounterShared",
                "BkDiaCounterDeterministic",
                "BkDiaCounterIncremental",
                "BkDiaCounterVerified",
                "BkDiaTimerCompact",
                "BkDiaTimerFast",
                "BkDiaTimerPooled",
                "BkDiaTimerBatched",
                "BkDiaTimerCached",
                "BkDiaTimerStreamed",
                "BkDiaTimerShared",
                "BkDiaTimerDeterministic",
                "BkDiaTimerIncremental",
                "BkDiaTimerVerified",
                "BkDiaMarkerCompact",
                "BkDiaMarkerFast",
                "BkDiaMarkerPooled",
                "BkDiaMarkerBatched",
                "BkDiaMarkerCached",
                "BkDiaMarkerStreamed",
                "BkDiaMarkerShared",
                "BkDiaMarkerDeterministic",
                "BkDiaMarkerIncremental",
                "BkDiaMarkerVerified",
                "BkDiaBudgetCompact",
                "BkDiaBudgetFast",
                "BkDiaBudgetPooled",
                "BkDiaBudgetBatched",
                "BkDiaBudgetCached",
                "BkDiaBudgetStreamed",
                "BkDiaBudgetShared",
                "BkDiaBudgetDeterministic",
                "BkDiaBudgetIncremental",
                "BkDiaBudgetVerified",
                "BkDiaTraceCompact",
                "BkDiaTraceFast",
                "BkDiaTracePooled",
                "BkDiaTraceBatched",
                "BkDiaTraceCached",
                "BkDiaTraceStreamed",
                "BkDiaTraceShared",
                "BkDiaTraceDeterministic",
                "BkDiaTraceIncremental",
                "BkDiaTraceVerified",
                "BkDiaProfileCompact",
                "BkDiaProfileFast",
                "BkDiaProfilePooled",
                "BkDiaProfileBatched",
                "BkDiaProfileCached",
                "BkDiaProfileStreamed",
                "BkDiaProfileShared",
                "BkDiaProfileDeterministic",
                "BkDiaProfileIncremental",
                "BkDiaProfileVerified",
                "BkDiaAssertCompact",
                "BkDiaAssertFast",
                "BkDiaAssertPooled",
                "BkDiaAssertBatched",
                "BkDiaAssertCached",
                "BkDiaAssertStreamed",
                "BkDiaAssertShared",
                "BkDiaAssertDeterministic",
                "BkDiaAssertIncremental",
                "BkDiaAssertVerified",
                "BkDiaLogCompact",
                "BkDiaLogFast",
                "BkDiaLogPooled",
                "BkDiaLogBatched",
                "BkDiaLogCached",
                "BkDiaLogStreamed",
                "BkDiaLogShared",
                "BkDiaLogDeterministic",
                "BkDiaLogIncremental",
                "BkDiaLogVerified",
                "BkDiaHeatmapCompact",
                "BkDiaHeatmapFast",
                "BkDiaHeatmapPooled",
                "BkDiaHeatmapBatched",
                "BkDiaHeatmapCached",
                "BkDiaHeatmapStreamed",
                "BkDiaHeatmapShared",
                "BkDiaHeatmapDeterministic",
                "BkDiaHeatmapIncremental",
                "BkDiaHeatmapVerified",
                "BkDiaGaugeCompact",
                "BkDiaGaugeFast",
                "BkDiaGaugePooled",
                "BkDiaGaugeBatched",
                "BkDiaGaugeCached",
                "BkDiaGaugeStreamed",
                "BkDiaGaugeShared",
                "BkDiaGaugeDeterministic",
                "BkDiaGaugeIncremental",
                "BkDiaGaugeVerified",
                "BkDiaHistogramCompact",
                "BkDiaHistogramFast",
                "BkDiaHistogramPooled",
                "BkDiaHistogramBatched",
                "BkDiaHistogramCached",
                "BkDiaHistogramStreamed",
                "BkDiaHistogramShared",
                "BkDiaHistogramDeterministic",
                "BkDiaHistogramIncremental",
                "BkDiaHistogramVerified",
                "BkDiaSnapshotCompact",
                "BkDiaSnapshotFast",
                "BkDiaSnapshotPooled",
                "BkDiaSnapshotBatched",
                "BkDiaSnapshotCached",
                "BkDiaSnapshotStreamed",
                "BkDiaSnapshotShared",
                "BkDiaSnapshotDeterministic",
                "BkDiaSnapshotIncremental",
                "BkDiaSnapshotVerified",
                "BkDiaWatchdogCompact",
                "BkDiaWatchdogFast",
                "BkDiaWatchdogPooled",
                "BkDiaWatchdogBatched",
                "BkDiaWatchdogCached",
                "BkDiaWatchdogStreamed",
                "BkDiaWatchdogShared",
                "BkDiaWatchdogDeterministic",
                "BkDiaWatchdogIncremental",
                "BkDiaWatchdogVerified",
                "BkDiaLeakCompact",
                "BkDiaLeakFast",
                "BkDiaLeakPooled",
                "BkDiaLeakBatched",
                "BkDiaLeakCached",
                "BkDiaLeakStreamed",
                "BkDiaLeakShared",
                "BkDiaLeakDeterministic",
                "BkDiaLeakIncremental",
                "BkDiaLeakVerified",
                "BkDiaAllocationCompact",
                "BkDiaAllocationFast",
                "BkDiaAllocationPooled",
                "BkDiaAllocationBatched",
                "BkDiaAllocationCached",
                "BkDiaAllocationStreamed",
                "BkDiaAllocationShared",
                "BkDiaAllocationDeterministic",
                "BkDiaAllocationIncremental",
                "BkDiaAllocationVerified",
                "BkDiaFrameCompact",
                "BkDiaFrameFast",
                "BkDiaFramePooled",
                "BkDiaFrameBatched",
                "BkDiaFrameCached",
                "BkDiaFrameStreamed",
                "BkDiaFrameShared",
                "BkDiaFrameDeterministic",
                "BkDiaFrameIncremental",
                "BkDiaFrameVerified",
                "BkDiaStackCompact",
                "BkDiaStackFast",
                "BkDiaStackPooled",
                "BkDiaStackBatched",
                "BkDiaStackCached",
                "BkDiaStackStreamed",
                "BkDiaStackShared",
                "BkDiaStackDeterministic",
                "BkDiaStackIncremental",
                "BkDiaStackVerified",
                "BkDiaSampleCompact",
                "BkDiaSampleFast",
                "BkDiaSamplePooled",
                "BkDiaSampleBatched",
                "BkDiaSampleCached",
                "BkDiaSampleStreamed",
                "BkDiaSampleShared",
                "BkDiaSampleDeterministic",
                "BkDiaSampleIncremental",
                "BkDiaSampleVerified",
                "BkDiaReportCompact",
                "BkDiaReportFast",
                "BkDiaReportPooled",
                "BkDiaReportBatched",
                "BkDiaReportCached",
                "BkDiaReportStreamed",
                "BkDiaReportShared",
                "BkDiaReportDeterministic",
                "BkDiaReportIncremental",
                "BkDiaReportVerified",
                "BkDiaThresholdCompact",
                "BkDiaThresholdFast",
                "BkDiaThresholdPooled",
                "BkDiaThresholdBatched",
                "BkDiaThresholdCached",
                "BkDiaThresholdStreamed",
                "BkDiaThresholdShared",
                "BkDiaThresholdDeterministic",
                "BkDiaThresholdIncremental",
                "BkDiaThresholdVerified",
            };
        }

        /// <summary>统计每个域的组件数，用于装配前的容量核对。</summary>
        public static Dictionary<string, int> DomainCounts()
        {
            var d = new Dictionary<string, int>();
            d["Transform"] = 200;
            d["Rendering"] = 200;
            d["Physics"] = 200;
            d["Audio"] = 200;
            d["AI"] = 200;
            d["UI"] = 200;
            d["Gameplay"] = 200;
            d["Network"] = 200;
            d["Animation"] = 200;
            d["Vfx"] = 200;
            d["World"] = 200;
            d["Diagnostics"] = 200;
            return d;
        }

        /// <summary>把一批语义名装配到实体；返回成功挂载数，跳过未知名。</summary>
        public static int AttachTo(BrickEntity entity, params string[] kinds)
        {
            if (entity == null || kinds == null) return 0;
            int n = 0;
            for (int i = 0; i < kinds.Length; i++)
            {
                var c = Create(kinds[i]);
                if (c == null) continue;
                entity.Add(c); n++;
            }
            return n;
        }

        /// <summary>目录登记预算合计（登记口径，非实测性能）。</summary>
        public static BrickCost RegisteredBudget()
        {
            return new BrickCost(200160, 197760, 34560);
        }

        /// <summary>装配器可核对诊断：数量、域数、登记预算。</summary>
        public static string Diagnostics()
        {
            var b = RegisteredBudget();
            return "components=" + ComponentCount.ToString() +
                   " domains=" + DomainCount.ToString() +
                   " ticks=" + b.CpuTicks.ToString() +
                   " managed=" + b.ManagedBytes.ToString() +
                   " alloc=" + b.AllocBytes.ToString() +
                   " registry=" + SubsystemRegistry.RegisteredCount.ToString() +
                   " probes=" + SubsystemCapabilityProbe.Count.ToString();
        }
    }
}

