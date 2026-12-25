using Flare.Css;
using static Flare.Css.Tokens.Vars;
using Names = Flare.Css.Tokens.LikeC4;

namespace Flare.Components.LikeC4;

/// <summary>Optional LikeC4 viewer design overrides. Defaults follow the base theme; map with <c>CssVarMap.FlattenTokens</c>.</summary>
public sealed record LikeC4Tokens
{
    /// <summary>Design override for <c>--flare-likec4-surface</c>.</summary>
    [CssVar(Names.Vars.Surface)] public string Surface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-likec4-on-surface</c>.</summary>
    [CssVar(Names.Vars.OnSurface)] public string OnSurface { get; init; } = Var(Css.Tokens.Color.OnSurface);
    /// <summary>Design override for <c>--flare-likec4-border</c>.</summary>
    [CssVar(Names.Vars.Border)] public string Border { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-border-width</c>.</summary>
    [CssVar(Names.Vars.BorderWidth)] public string BorderWidth { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Design override for <c>--flare-likec4-radius</c>.</summary>
    [CssVar(Names.Vars.Radius)] public string Radius { get; init; } = Var(Css.Tokens.Shape.Medium);
    /// <summary>Design override for <c>--flare-likec4-radius-small</c>.</summary>
    [CssVar(Names.Vars.RadiusSmall)] public string RadiusSmall { get; init; } = Var(Css.Tokens.Shape.Small);
    /// <summary>Design override for <c>--flare-likec4-radius-extra-large</c>.</summary>
    [CssVar(Names.Vars.RadiusExtraLarge)] public string RadiusExtraLarge { get; init; } = Var(Css.Tokens.Shape.ExtraLarge);
    /// <summary>Design override for <c>--flare-likec4-radius-full</c>.</summary>
    [CssVar(Names.Vars.RadiusFull)] public string RadiusFull { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Design override for <c>--flare-likec4-accent-width</c>.</summary>
    [CssVar(Names.Vars.AccentWidth)] public string AccentWidth { get; init; } = $"calc({Var(Css.Tokens.Border.Width)} * 3)";
    /// <summary>Design override for <c>--flare-likec4-focus-width</c>.</summary>
    [CssVar(Names.Vars.FocusWidth)] public string FocusWidth { get; init; } = Var(Css.Tokens.Border.WidthEmphasis);
    /// <summary>Design override for <c>--flare-likec4-label-transform</c>.</summary>
    [CssVar(Names.Vars.LabelTransform)] public string LabelTransform { get; init; } = "uppercase";
    /// <summary>Design override for <c>--flare-likec4-viewport</c>.</summary>
    [CssVar(Names.Vars.Viewport)] public string Viewport { get; init; } = Var(Css.Tokens.Color.SurfaceContainerLow);
    /// <summary>Design override for <c>--flare-likec4-dot</c>.</summary>
    [CssVar(Names.Vars.Dot)] public string Dot { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-dot-radius</c>.</summary>
    [CssVar(Names.Vars.DotRadius)] public string DotRadius { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Design override for <c>--flare-likec4-grid-size</c>.</summary>
    [CssVar(Names.Vars.GridSize)] public string GridSize { get; init; } = Var(Css.Tokens.Spacing.S16);
    /// <summary>Design override for <c>--flare-likec4-node-surface</c>.</summary>
    [CssVar(Names.Vars.NodeSurface)] public string NodeSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-likec4-node-border</c>.</summary>
    [CssVar(Names.Vars.NodeBorder)] public string NodeBorder { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-node-header</c>.</summary>
    [CssVar(Names.Vars.NodeHeader)] public string NodeHeader { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHigh);
    /// <summary>Design override for <c>--flare-likec4-node-muted</c>.</summary>
    [CssVar(Names.Vars.NodeMuted)] public string NodeMuted { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Design override for <c>--flare-likec4-container-surface</c>.</summary>
    [CssVar(Names.Vars.ContainerSurface)] public string ContainerSurface { get; init; } = Var(Css.Tokens.Color.SurfaceContainerLow);
    /// <summary>Design override for <c>--flare-likec4-container-border</c>.</summary>
    [CssVar(Names.Vars.ContainerBorder)] public string ContainerBorder { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-container-header-min-height</c>.</summary>
    [CssVar(Names.Vars.ContainerHeaderMinHeight)] public string ContainerHeaderMinHeight { get; init; } = $"calc({Var(Css.Tokens.Spacing.S16)} + {Var(Css.Tokens.Spacing.S5)})";
    /// <summary>Design override for <c>--flare-likec4-container-header-padding-x</c>.</summary>
    [CssVar(Names.Vars.ContainerHeaderPaddingX)] public string ContainerHeaderPaddingX { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-hover</c>.</summary>
    [CssVar(Names.Vars.Hover)] public string Hover { get; init; } = Var(Css.Tokens.Color.SurfaceContainer);
    /// <summary>Design override for <c>--flare-likec4-selected</c>.</summary>
    [CssVar(Names.Vars.Selected)] public string Selected { get; init; } = Var(Css.Tokens.Vars.FocusRing);
    /// <summary>Design override for <c>--flare-likec4-related</c>.</summary>
    [CssVar(Names.Vars.Related)] public string Related { get; init; } = Var(Css.Tokens.Color.Info);
    /// <summary>Design override for <c>--flare-likec4-error</c>.</summary>
    [CssVar(Names.Vars.Error)] public string Error { get; init; } = Var(Css.Tokens.Color.Error);
    /// <summary>Design override for <c>--flare-likec4-link</c>.</summary>
    [CssVar(Names.Vars.Link)] public string Link { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Design override for <c>--flare-likec4-tone-primary</c>.</summary>
    [CssVar(Names.Vars.TonePrimary)] public string TonePrimary { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Design override for <c>--flare-likec4-tone-secondary</c>.</summary>
    [CssVar(Names.Vars.ToneSecondary)] public string ToneSecondary { get; init; } = Var(Css.Tokens.Color.Secondary);
    /// <summary>Design override for <c>--flare-likec4-tone-tertiary</c>.</summary>
    [CssVar(Names.Vars.ToneTertiary)] public string ToneTertiary { get; init; } = Var(Css.Tokens.Color.Tertiary);
    /// <summary>Design override for <c>--flare-likec4-tone-info</c>.</summary>
    [CssVar(Names.Vars.ToneInfo)] public string ToneInfo { get; init; } = Var(Css.Tokens.Color.Info);
    /// <summary>Design override for <c>--flare-likec4-tone-success</c>.</summary>
    [CssVar(Names.Vars.ToneSuccess)] public string ToneSuccess { get; init; } = Var(Css.Tokens.Color.Success);
    /// <summary>Design override for <c>--flare-likec4-tone-warning</c>.</summary>
    [CssVar(Names.Vars.ToneWarning)] public string ToneWarning { get; init; } = Var(Css.Tokens.Color.Warning);
    /// <summary>Design override for <c>--flare-likec4-tone-error</c>.</summary>
    [CssVar(Names.Vars.ToneError)] public string ToneError { get; init; } = Var(Css.Tokens.Color.Error);
    /// <summary>Design override for <c>--flare-likec4-tone-muted</c>.</summary>
    [CssVar(Names.Vars.ToneMuted)] public string ToneMuted { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Design override for <c>--flare-likec4-edge-width</c>.</summary>
    [CssVar(Names.Vars.EdgeWidth)] public string EdgeWidth { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Design override for <c>--flare-likec4-edge-active-width</c>.</summary>
    [CssVar(Names.Vars.EdgeActiveWidth)] public string EdgeActiveWidth { get; init; } = $"calc({Var(Css.Tokens.Border.Width)} * 2)";
    /// <summary>Design override for <c>--flare-likec4-edge-flow-width</c>.</summary>
    [CssVar(Names.Vars.EdgeFlowWidth)] public string EdgeFlowWidth { get; init; } = $"calc({Var(Css.Tokens.Border.Width)} * 2)";
    /// <summary>Design override for <c>--flare-likec4-edge-opacity</c>.</summary>
    [CssVar(Names.Vars.EdgeOpacity)] public string EdgeOpacity { get; init; } = "0.55";
    /// <summary>Design override for <c>--flare-likec4-edge-dimmed-opacity</c>.</summary>
    [CssVar(Names.Vars.EdgeDimmedOpacity)] public string EdgeDimmedOpacity { get; init; } = "0.18";
    /// <summary>Design override for <c>--flare-likec4-edge-label-surface</c>.</summary>
    [CssVar(Names.Vars.EdgeLabelSurface)] public string EdgeLabelSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-likec4-label-halo-width</c>.</summary>
    [CssVar(Names.Vars.LabelHaloWidth)] public string LabelHaloWidth { get; init; } = $"calc({Var(Css.Tokens.Border.Width)} * 3)";
    /// <summary>Design override for <c>--flare-likec4-dash-dashed</c>.</summary>
    [CssVar(Names.Vars.DashDashed)] public string DashDashed { get; init; } = $"{Var(Css.Tokens.Spacing.S4)} {Var(Css.Tokens.Spacing.S2)}";
    /// <summary>Design override for <c>--flare-likec4-dash-dotted</c>.</summary>
    [CssVar(Names.Vars.DashDotted)] public string DashDotted { get; init; } = $"{Var(Css.Tokens.Spacing.S1)} {Var(Css.Tokens.Spacing.S2)}";
    /// <summary>Design override for <c>--flare-likec4-flow-dash</c>.</summary>
    [CssVar(Names.Vars.FlowDash)] public string FlowDash { get; init; } = $"{Var(Css.Tokens.Spacing.S6)} {Var(Css.Tokens.Spacing.S3)}";
    /// <summary>Design override for <c>--flare-likec4-flow-offset</c>; a whole number of dash periods keeps the loop seamless.</summary>
    [CssVar(Names.Vars.FlowOffset)] public string FlowOffset { get; init; } = $"calc(({Var(Css.Tokens.Spacing.S6)} + {Var(Css.Tokens.Spacing.S3)}) * 2)";
    /// <summary>Design override for <c>--flare-likec4-motion-duration</c>.</summary>
    [CssVar(Names.Vars.MotionDuration)] public string MotionDuration { get; init; } = Var(Css.Tokens.Motion.DurationStateChange);
    /// <summary>Design override for <c>--flare-likec4-motion-easing</c>.</summary>
    [CssVar(Names.Vars.MotionEasing)] public string MotionEasing { get; init; } = Var(Css.Tokens.Motion.EasingStandard);
    /// <summary>Design override for <c>--flare-likec4-flow-duration</c>.</summary>
    [CssVar(Names.Vars.FlowDuration)] public string FlowDuration { get; init; } = Var(Css.Tokens.Motion.DurationCycle);
    /// <summary>Design override for <c>--flare-likec4-flow-easing</c>.</summary>
    [CssVar(Names.Vars.FlowEasing)] public string FlowEasing { get; init; } = Var(Css.Tokens.Motion.EasingLinear);
    /// <summary>Design override for <c>--flare-likec4-toolbar-surface</c>.</summary>
    [CssVar(Names.Vars.ToolbarSurface)] public string ToolbarSurface { get; init; } = Var(Css.Tokens.Color.SurfaceContainerLow);
    /// <summary>Design override for <c>--flare-likec4-toolbar-border</c>.</summary>
    [CssVar(Names.Vars.ToolbarBorder)] public string ToolbarBorder { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-toolbar-gap</c>.</summary>
    [CssVar(Names.Vars.ToolbarGap)] public string ToolbarGap { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-toolbar-padding-y</c>.</summary>
    [CssVar(Names.Vars.ToolbarPaddingY)] public string ToolbarPaddingY { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-toolbar-padding-x</c>.</summary>
    [CssVar(Names.Vars.ToolbarPaddingX)] public string ToolbarPaddingX { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-group-gap</c>.</summary>
    [CssVar(Names.Vars.GroupGap)] public string GroupGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-likec4-zoom-min-width</c>.</summary>
    [CssVar(Names.Vars.ZoomMinWidth)] public string ZoomMinWidth { get; init; } = $"calc({Var(Css.Tokens.Spacing.S16)} + {Var(Css.Tokens.Spacing.S4)})";
    /// <summary>Design override for <c>--flare-likec4-focus-title-padding</c>.</summary>
    [CssVar(Names.Vars.FocusTitlePadding)] public string FocusTitlePadding { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-empty-padding</c>.</summary>
    [CssVar(Names.Vars.EmptyPadding)] public string EmptyPadding { get; init; } = Var(Css.Tokens.Spacing.S16);
    /// <summary>Design override for <c>--flare-likec4-node-header-padding-y</c>.</summary>
    [CssVar(Names.Vars.NodeHeaderPaddingY)] public string NodeHeaderPaddingY { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-node-header-padding-bottom</c>.</summary>
    [CssVar(Names.Vars.NodeHeaderPaddingBottom)] public string NodeHeaderPaddingBottom { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-likec4-node-content-padding-x</c>.</summary>
    [CssVar(Names.Vars.NodeContentPaddingX)] public string NodeContentPaddingX { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-node-tags-padding-top</c>.</summary>
    [CssVar(Names.Vars.NodeTagsPaddingTop)] public string NodeTagsPaddingTop { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-likec4-node-tags-padding-bottom</c>.</summary>
    [CssVar(Names.Vars.NodeTagsPaddingBottom)] public string NodeTagsPaddingBottom { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-node-tags-gap</c>.</summary>
    [CssVar(Names.Vars.NodeTagsGap)] public string NodeTagsGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-likec4-tag-padding-x</c>.</summary>
    [CssVar(Names.Vars.TagPaddingX)] public string TagPaddingX { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-level-label-padding</c>.</summary>
    [CssVar(Names.Vars.LevelLabelPadding)] public string LevelLabelPadding { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-level-label-card-padding</c>.</summary>
    [CssVar(Names.Vars.LevelLabelCardPadding)] public string LevelLabelCardPadding { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-level-label-gap</c>.</summary>
    [CssVar(Names.Vars.LevelLabelGap)] public string LevelLabelGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-likec4-level-label-size</c>.</summary>
    [CssVar(Names.Vars.LevelLabelSize)] public string LevelLabelSize { get; init; } = $"clamp({Var(Css.Tokens.Typography.BodyMedium.Size)}, min(10cqw, 26cqh), {Var(Css.Tokens.Typography.HeadlineSmall.Size)})";
    /// <summary>Design override for <c>--flare-likec4-level-label-card-size</c>.</summary>
    [CssVar(Names.Vars.LevelLabelCardSize)] public string LevelLabelCardSize { get; init; } = $"clamp({Var(Css.Tokens.Typography.BodySmall.Size)}, min(10cqw, 34cqh), {Var(Css.Tokens.Typography.TitleMedium.Size)})";
    /// <summary>Design override for <c>--flare-likec4-legend-surface</c>.</summary>
    [CssVar(Names.Vars.LegendSurface)] public string LegendSurface { get; init; } = Var(Css.Tokens.Color.SurfaceContainerLow);
    /// <summary>Design override for <c>--flare-likec4-legend-border</c>.</summary>
    [CssVar(Names.Vars.LegendBorder)] public string LegendBorder { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-legend-offset</c>.</summary>
    [CssVar(Names.Vars.LegendOffset)] public string LegendOffset { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-legend-gap-y</c>.</summary>
    [CssVar(Names.Vars.LegendGapY)] public string LegendGapY { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-legend-gap-x</c>.</summary>
    [CssVar(Names.Vars.LegendGapX)] public string LegendGapX { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Design override for <c>--flare-likec4-legend-max-width</c>.</summary>
    [CssVar(Names.Vars.LegendMaxWidth)] public string LegendMaxWidth { get; init; } = $"calc(100% - {Var(Css.Tokens.Spacing.S6)})";
    /// <summary>Design override for <c>--flare-likec4-legend-padding-y</c>.</summary>
    [CssVar(Names.Vars.LegendPaddingY)] public string LegendPaddingY { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-legend-padding-x</c>.</summary>
    [CssVar(Names.Vars.LegendPaddingX)] public string LegendPaddingX { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-legend-sample-width</c>.</summary>
    [CssVar(Names.Vars.LegendSampleWidth)] public string LegendSampleWidth { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Design override for <c>--flare-likec4-legend-sample-height</c>.</summary>
    [CssVar(Names.Vars.LegendSampleHeight)] public string LegendSampleHeight { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Design override for <c>--flare-likec4-legend-sample-line-width</c>.</summary>
    [CssVar(Names.Vars.LegendSampleLineWidth)] public string LegendSampleLineWidth { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Design override for <c>--flare-likec4-panel-surface</c>.</summary>
    [CssVar(Names.Vars.PanelSurface)] public string PanelSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-likec4-panel-border</c>.</summary>
    [CssVar(Names.Vars.PanelBorder)] public string PanelBorder { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-likec4-panel-width</c>.</summary>
    [CssVar(Names.Vars.PanelWidth)] public string PanelWidth { get; init; } = $"calc({Var(Css.Tokens.Spacing.S32)} * 5)";
    /// <summary>Design override for <c>--flare-likec4-panel-max-width</c>.</summary>
    [CssVar(Names.Vars.PanelMaxWidth)] public string PanelMaxWidth { get; init; } = "45%";
    /// <summary>Design override for <c>--flare-likec4-panel-padding</c>.</summary>
    [CssVar(Names.Vars.PanelPadding)] public string PanelPadding { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-likec4-panel-gap</c>.</summary>
    [CssVar(Names.Vars.PanelGap)] public string PanelGap { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-panel-section-padding-top</c>.</summary>
    [CssVar(Names.Vars.PanelSectionPaddingTop)] public string PanelSectionPaddingTop { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-panel-head-padding-bottom</c>.</summary>
    [CssVar(Names.Vars.PanelHeadPaddingBottom)] public string PanelHeadPaddingBottom { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-likec4-flow-step-padding</c>.</summary>
    [CssVar(Names.Vars.FlowStepPadding)] public string FlowStepPadding { get; init; } = Var(Css.Tokens.Spacing.S2);
}
