using Flare.Css;
using static Flare.Css.Tokens.Vars;
using Names = Flare.Css.Tokens.Ide.Vars;

namespace Flare.Components.IDE;

/// <summary>Optional Ide design overrides. Defaults follow the base theme; map with CssVarMap.FlattenTokens.</summary>
public sealed record IdeTokens
{
    /// <summary>Design override for <c>--flare-ide-menubar-gap</c>.</summary>
    [CssVar(Css.Tokens.Ide.Layout.MenuBarGap)] public string MenuBarGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-ide-border-width</c>.</summary>
    [CssVar(Names.BorderWidth)] public string BorderWidth { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Design override for <c>--flare-ide-border-style</c>.</summary>
    [CssVar(Names.BorderStyle)] public string BorderStyle { get; init; } = Var(Css.Tokens.Border.Style);
    /// <summary>Design override for <c>--flare-ide-outline-variant</c>.</summary>
    [CssVar(Names.OutlineVariant)] public string OutlineVariant { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-ide-surface</c>.</summary>
    [CssVar(Names.Surface)] public string Surface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-ide-elevation-3</c>.</summary>
    [CssVar(Names.Elevation3)] public string Elevation3 { get; init; } = Var(Css.Tokens.Elevation.Level3);
    /// <summary>Design override for <c>--flare-ide-spacing-3</c>.</summary>
    [CssVar(Names.Spacing3)] public string Spacing3 { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Design override for <c>--flare-ide-motion-duration-state-change</c>.</summary>
    [CssVar(Names.MotionDurationStateChange)] public string MotionDurationStateChange { get; init; } = Var(Css.Tokens.Motion.DurationStateChange);
    /// <summary>Design override for <c>--flare-ide-motion-easing-standard</c>.</summary>
    [CssVar(Names.MotionEasingStandard)] public string MotionEasingStandard { get; init; } = Var(Css.Tokens.Motion.EasingStandard);
    /// <summary>Design override for <c>--flare-ide-spacing-4</c>.</summary>
    [CssVar(Names.Spacing4)] public string Spacing4 { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Design override for <c>--flare-ide-on-surface</c>.</summary>
    [CssVar(Names.OnSurface)] public string OnSurface { get; init; } = Var(Css.Tokens.Color.OnSurface);
    /// <summary>Design override for <c>--flare-ide-state-hover-opacity</c>.</summary>
    [CssVar(Names.StateHoverOpacity)] public string StateHoverOpacity { get; init; } = Var(Css.Tokens.State.HoverOpacity);
    /// <summary>Design override for <c>--flare-ide-typescale-body-small-size</c>.</summary>
    [CssVar(Names.TypescaleBodySmallSize)] public string TypescaleBodySmallSize { get; init; } = Var(Css.Tokens.Typography.BodySmall.Size);
    /// <summary>Design override for <c>--flare-ide-on-surface-variant</c>.</summary>
    [CssVar(Names.OnSurfaceVariant)] public string OnSurfaceVariant { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Design override for <c>--flare-ide-typescale-body-small-font</c>.</summary>
    [CssVar(Names.TypescaleBodySmallFont)] public string TypescaleBodySmallFont { get; init; } = Var(Css.Tokens.Typography.BodySmall.Font);
    /// <summary>Design override for <c>--flare-ide-typescale-body-small-weight</c>.</summary>
    [CssVar(Names.TypescaleBodySmallWeight)] public string TypescaleBodySmallWeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Weight);
    /// <summary>Design override for <c>--flare-ide-typescale-body-small-height</c>.</summary>
    [CssVar(Names.TypescaleBodySmallHeight)] public string TypescaleBodySmallHeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Height);
    /// <summary>Design override for <c>--flare-ide-typescale-body-small-spacing</c>.</summary>
    [CssVar(Names.TypescaleBodySmallSpacing)] public string TypescaleBodySmallSpacing { get; init; } = Var(Css.Tokens.Typography.BodySmall.Spacing);
    /// <summary>Design override for <c>--flare-ide-spacing-1</c>.</summary>
    [CssVar(Names.Spacing1)] public string Spacing1 { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-ide-spacing-2</c>.</summary>
    [CssVar(Names.Spacing2)] public string Spacing2 { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-ide-spacing-8</c>.</summary>
    [CssVar(Names.Spacing8)] public string Spacing8 { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Design override for <c>--flare-ide-typescale-body-medium-size</c>.</summary>
    [CssVar(Names.TypescaleBodyMediumSize)] public string TypescaleBodyMediumSize { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Size);
    /// <summary>Design override for <c>--flare-ide-shape-extra-small</c>.</summary>
    [CssVar(Names.ShapeExtraSmall)] public string ShapeExtraSmall { get; init; } = Var(Css.Tokens.Shape.ExtraSmall);
    /// <summary>Design override for <c>--flare-ide-typescale-body-medium-font</c>.</summary>
    [CssVar(Names.TypescaleBodyMediumFont)] public string TypescaleBodyMediumFont { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Font);
    /// <summary>Design override for <c>--flare-ide-typescale-body-medium-weight</c>.</summary>
    [CssVar(Names.TypescaleBodyMediumWeight)] public string TypescaleBodyMediumWeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Weight);
    /// <summary>Design override for <c>--flare-ide-typescale-body-medium-height</c>.</summary>
    [CssVar(Names.TypescaleBodyMediumHeight)] public string TypescaleBodyMediumHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);
    /// <summary>Design override for <c>--flare-ide-typescale-body-medium-spacing</c>.</summary>
    [CssVar(Names.TypescaleBodyMediumSpacing)] public string TypescaleBodyMediumSpacing { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Spacing);
    /// <summary>Design override for <c>--flare-ide-typescale-label-large-weight</c>.</summary>
    [CssVar(Names.TypescaleLabelLargeWeight)] public string TypescaleLabelLargeWeight { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);
    /// <summary>Design override for <c>--flare-ide-state-disabled-opacity</c>.</summary>
    [CssVar(Names.StateDisabledOpacity)] public string StateDisabledOpacity { get; init; } = Var(Css.Tokens.State.DisabledOpacity);
    /// <summary>Design override for <c>--flare-ide-typescale-label-small-size</c>.</summary>
    [CssVar(Names.TypescaleLabelSmallSize)] public string TypescaleLabelSmallSize { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Size);
    /// <summary>Design override for <c>--flare-ide-typescale-label-small-font</c>.</summary>
    [CssVar(Names.TypescaleLabelSmallFont)] public string TypescaleLabelSmallFont { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Font);
    /// <summary>Design override for <c>--flare-ide-typescale-label-small-weight</c>.</summary>
    [CssVar(Names.TypescaleLabelSmallWeight)] public string TypescaleLabelSmallWeight { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Weight);
    /// <summary>Design override for <c>--flare-ide-typescale-label-small-height</c>.</summary>
    [CssVar(Names.TypescaleLabelSmallHeight)] public string TypescaleLabelSmallHeight { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Height);
    /// <summary>Design override for <c>--flare-ide-typescale-label-small-spacing</c>.</summary>
    [CssVar(Names.TypescaleLabelSmallSpacing)] public string TypescaleLabelSmallSpacing { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Spacing);
    /// <summary>Design override for <c>--flare-ide-surface-variant</c>.</summary>
    [CssVar(Names.SurfaceVariant)] public string SurfaceVariant { get; init; } = Var(Css.Tokens.Color.SurfaceVariant);
    /// <summary>Design override for <c>--flare-ide-spacing-6</c>.</summary>
    [CssVar(Names.Spacing6)] public string Spacing6 { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Design override for <c>--flare-ide-primary</c>.</summary>
    [CssVar(Names.Primary)] public string Primary { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Design override for <c>--flare-ide-motion-duration-enter-small</c>.</summary>
    [CssVar(Names.MotionDurationEnterSmall)] public string MotionDurationEnterSmall { get; init; } = Var(Css.Tokens.Motion.DurationEnterSmall);
    /// <summary>Design override for <c>--flare-ide-state-pressed-opacity</c>.</summary>
    [CssVar(Names.StatePressedOpacity)] public string StatePressedOpacity { get; init; } = Var(Css.Tokens.State.PressedOpacity);
    /// <summary>Design override for <c>--flare-ide-touch-target-min</c>.</summary>
    [CssVar(Names.TouchTargetMin)] public string TouchTargetMin { get; init; } = Var(Css.Tokens.TouchField.TargetMin);
    /// <summary>Design override for <c>--flare-ide-shape-small</c>.</summary>
    [CssVar(Names.ShapeSmall)] public string ShapeSmall { get; init; } = Var(Css.Tokens.Shape.Small);
    /// <summary>Design override for <c>--flare-ide-elevation-2</c>.</summary>
    [CssVar(Names.Elevation2)] public string Elevation2 { get; init; } = Var(Css.Tokens.Elevation.Level2);
    /// <summary>Design override for <c>--flare-ide-on-primary</c>.</summary>
    [CssVar(Names.OnPrimary)] public string OnPrimary { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Design override for <c>--flare-ide-spacing-5</c>.</summary>
    [CssVar(Names.Spacing5)] public string Spacing5 { get; init; } = Var(Css.Tokens.Spacing.S5);
    /// <summary>Design override for <c>--flare-ide-spacing-12</c>.</summary>
    [CssVar(Names.Spacing12)] public string Spacing12 { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Design override for <c>--flare-ide-spacing-16</c>.</summary>
    [CssVar(Names.Spacing16)] public string Spacing16 { get; init; } = Var(Css.Tokens.Spacing.S16);
    /// <summary>Design override for <c>--flare-ide-toolbar-surface</c>.</summary>
    [CssVar(Names.ToolbarSurface)] public string ToolbarSurface { get; init; } = "transparent";
    /// <summary>Design override for <c>--flare-ide-toolbar-group-surface</c>.</summary>
    [CssVar(Names.ToolbarGroupSurface)] public string ToolbarGroupSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-ide-toolbar-group-gap</c>.</summary>
    [CssVar(Names.ToolbarGroupGap)] public string ToolbarGroupGap { get; init; } = $"var({Names.Spacing1}, {Var(Css.Tokens.Spacing.S1)})";
    /// <summary>Design override for <c>--flare-ide-toolbar-group-padding</c>.</summary>
    [CssVar(Names.ToolbarGroupPadding)] public string ToolbarGroupPadding { get; init; } = $"var({Names.BorderWidth}, {Var(Css.Tokens.Border.Width)}) var({Names.Spacing1}, {Var(Css.Tokens.Spacing.S1)})";
    /// <summary>Design override for <c>--flare-ide-toolbar-group-border-width</c>.</summary>
    [CssVar(Names.ToolbarGroupBorderWidth)] public string ToolbarGroupBorderWidth { get; init; } = $"var({Names.BorderWidth}, {Var(Css.Tokens.Border.Width)})";
    /// <summary>Design override for <c>--flare-ide-toolbar-icon-size</c>.</summary>
    [CssVar(Names.ToolbarIconSize)] public string ToolbarIconSize { get; init; } = Var(Css.Tokens.Button.IconOnlyIconSize.Xs);
    /// <summary>Design override for <c>--flare-ide-toolbar-icon-button-size</c>.</summary>
    [CssVar(Names.ToolbarIconButtonSize)] public string ToolbarIconButtonSize { get; init; } = Var(Css.Tokens.Button.IconOnlySize.Xs);
    /// <summary>Design override for <c>--flare-ide-toolbar-gap</c>.</summary>
    [CssVar(Names.ToolbarGap)] public string ToolbarGap { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-ide-toolbar-dense-gap</c>.</summary>
    [CssVar(Names.ToolbarDenseGap)] public string ToolbarDenseGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Design override for <c>--flare-ide-toolbar-margin-block</c>.</summary>
    [CssVar(Names.ToolbarMarginBlock)] public string ToolbarMarginBlock { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Design override for <c>--flare-ide-toolbar-edge-color</c>.</summary>
    [CssVar(Names.ToolbarEdgeColor)] public string ToolbarEdgeColor { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-ide-toolbar-well-surface</c>.</summary>
    [CssVar(Names.ToolbarWellSurface)] public string ToolbarWellSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-ide-toolbar-well-border-color</c>.</summary>
    [CssVar(Names.ToolbarWellBorderColor)] public string ToolbarWellBorderColor { get; init; } = Var(Css.Tokens.Color.Outline);
    /// <summary>Design override for <c>--flare-ide-toolbar-well-height</c>.</summary>
    [CssVar(Css.Tokens.Ide.Layout.ToolbarWellHeight)] public string ToolbarWellHeight { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Design override for <c>--flare-ide-statusbar-surface</c>.</summary>
    [CssVar(Names.StatusBarSurface)] public string StatusBarSurface { get; init; } = "transparent";
    /// <summary>Design override for <c>--flare-ide-statusbar-color</c>.</summary>
    [CssVar(Names.StatusBarColor)] public string StatusBarColor { get; init; } = "inherit";
    /// <summary>Design override for <c>--flare-ide-breadcrumb-surface</c>.</summary>
    [CssVar(Names.BreadcrumbSurface)] public string BreadcrumbSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-color</c>.</summary>
    [CssVar(Names.BreadcrumbColor)] public string BreadcrumbColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-edge-color</c>.</summary>
    [CssVar(Names.BreadcrumbEdgeColor)] public string BreadcrumbEdgeColor { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-separator-color</c>.</summary>
    [CssVar(Names.BreadcrumbSeparatorColor)] public string BreadcrumbSeparatorColor { get; init; } = Var(Css.Tokens.Color.OutlineVariant);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-active-surface</c>.</summary>
    [CssVar(Names.BreadcrumbActiveSurface)] public string BreadcrumbActiveSurface { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-active-color</c>.</summary>
    [CssVar(Names.BreadcrumbActiveColor)] public string BreadcrumbActiveColor { get; init; } = Var(Css.Tokens.Color.OnSurface);
    /// <summary>Design override for <c>--flare-ide-breadcrumb-actions-surface</c>.</summary>
    [CssVar(Names.BreadcrumbActionsSurface)] public string BreadcrumbActionsSurface { get; init; } = Var(Css.Tokens.Color.SurfaceVariant);
    /// <summary>Design override for <c>--flare-ide-ribbon-icon-size</c>.</summary>
    [CssVar(Names.RibbonIconSize)] public string RibbonIconSize { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Design override for <c>--flare-ide-ribbon-large-icon-size</c>.</summary>
    [CssVar(Names.RibbonLargeIconSize)] public string RibbonLargeIconSize { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Design override for <c>--flare-ide-ribbon-caret-size</c>.</summary>
    [CssVar(Names.RibbonCaretSize)] public string RibbonCaretSize { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Design override for <c>--flare-ide-toolpanel-title-tracking</c>.</summary>
    [CssVar(Names.ToolPanelTitleTracking)] public string ToolPanelTitleTracking { get; init; } = $"calc({Var(Css.Tokens.Typography.BodySmall.Size)} * 0.02)";
    /// <summary>Design override for <c>--flare-ide-spacing-0</c>.</summary>
    [CssVar(Names.Spacing0)] public string Spacing0 { get; init; } = Var(Css.Tokens.Spacing.S0);
    /// <summary>Design override for <c>--flare-ide-typescale-body-large-font</c>.</summary>
    [CssVar(Names.TypescaleBodyLargeFont)] public string TypescaleBodyLargeFont { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Font);
    /// <summary>Design override for <c>--flare-ide-typescale-body-large-weight</c>.</summary>
    [CssVar(Names.TypescaleBodyLargeWeight)] public string TypescaleBodyLargeWeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Weight);
    /// <summary>Design override for <c>--flare-ide-typescale-body-large-size</c>.</summary>
    [CssVar(Names.TypescaleBodyLargeSize)] public string TypescaleBodyLargeSize { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Size);
    /// <summary>Design override for <c>--flare-ide-typescale-body-large-height</c>.</summary>
    [CssVar(Names.TypescaleBodyLargeHeight)] public string TypescaleBodyLargeHeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Height);
    /// <summary>Design override for <c>--flare-ide-typescale-body-large-spacing</c>.</summary>
    [CssVar(Names.TypescaleBodyLargeSpacing)] public string TypescaleBodyLargeSpacing { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Spacing);
}
