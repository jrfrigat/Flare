using Flare.Css;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.IDE;

/// <summary>Optional dock overrides. Defaults follow the base theme; map with <c>CssVarMap.FlattenTokens</c>.</summary>
public sealed record DockTokens
{
    /// <summary>Design override for <c>--flare-dock-min-block-size</c>.</summary>
    [CssVar(DockTokenNames.MinBlockSize)] public string MinBlockSize { get; init; } = Var(Css.Tokens.Spacing.S32);

    /// <summary>Design override for <c>--flare-dock-actions-max-size</c>.</summary>
    [CssVar(DockTokenNames.ActionsMaxSize)] public string ActionsMaxSize { get; init; } = Var(Css.Tokens.Spacing.S32);

    /// <summary>Gap between split branches. Follows the shared splitter gutter unless the application overrides it;
    /// the geometry resolves it to pixels at runtime.</summary>
    [CssVar(DockTokenNames.Gutter)] public string Gutter { get; init; } = Var(Css.Tokens.Splitter.GutterSize);

    /// <summary>Minimum size of a group. The geometry resolves it to pixels at runtime.</summary>
    [CssVar(DockTokenNames.GroupMin)] public string GroupMin { get; init; } = Var(Css.Tokens.Spacing.S24);

    /// <summary>Background of a dock group's caption at rest. Defaults to the IDE surface variant with
    /// the base surface variant as its fallback.</summary>
    [CssVar(DockTokenNames.CaptionBg)]
    public string CaptionBg { get; init; } = $"var({Css.Tokens.Ide.Vars.SurfaceVariant}, {Var(Css.Tokens.Color.SurfaceVariant)})";

    /// <summary>Text color of a dock group's caption at rest. Defaults to the IDE on-surface variant
    /// with the base on-surface variant as its fallback.</summary>
    [CssVar(DockTokenNames.CaptionColor)]
    public string CaptionColor { get; init; } = $"var({Css.Tokens.Ide.Vars.OnSurfaceVariant}, {Var(Css.Tokens.Color.OnSurfaceVariant)})";

    /// <summary>Background of a dock group's caption while its group holds focus or is shown as an
    /// overlay. Defaults to <see cref="CaptionBg"/>.</summary>
    [CssVar(DockTokenNames.CaptionActiveBg)]
    public string CaptionActiveBg { get; init; } = Var(DockTokenNames.CaptionBg);

    /// <summary>Text color of a dock group's caption while its group holds focus or is shown as an
    /// overlay. Defaults to <see cref="CaptionColor"/>.</summary>
    [CssVar(DockTokenNames.CaptionActiveColor)]
    public string CaptionActiveColor { get; init; } = Var(DockTokenNames.CaptionColor);

    /// <summary>Background of a pane shown as an overlay. Defaults to the IDE surface with the base
    /// surface as its fallback.</summary>
    [CssVar(DockTokenNames.OverlayBg)]
    public string OverlayBg { get; init; } = $"var({Css.Tokens.Ide.Vars.Surface}, {Var(Css.Tokens.Color.Surface)})";

    /// <summary>Shadow of a pane shown as an overlay. Defaults to the base level-2 elevation.</summary>
    [CssVar(DockTokenNames.OverlayShadow)]
    public string OverlayShadow { get; init; } = Var(Css.Tokens.Elevation.Level2);

    /// <summary>Thickness of the per-tab accent stripe drawn for <see cref="DockItem.AccentColor"/>.
    /// Defaults to the theme's active tab indicator thickness.</summary>
    [CssVar(DockTokenNames.TabAccentSize)]
    public string TabAccentSize { get; init; } = Var(Css.Tokens.Tabs.IndicatorThickness);
}

// The package's token names, in the shape Flare.CssAudit reads: a constants class under Css/Tokens.
internal static class DockTokenNames
{
    internal const string MinBlockSize = "--flare-dock-min-block-size";
    internal const string ActionsMaxSize = "--flare-dock-actions-max-size";
    internal const string Gutter = "--flare-dock-gutter";
    internal const string GroupMin = "--flare-dock-group-min";
    internal const string CaptionBg = "--flare-dock-caption-bg";
    internal const string CaptionColor = "--flare-dock-caption-color";
    internal const string CaptionActiveBg = "--flare-dock-caption-active-bg";
    internal const string CaptionActiveColor = "--flare-dock-caption-active-color";
    internal const string OverlayBg = "--flare-dock-overlay-bg";
    internal const string OverlayShadow = "--flare-dock-overlay-shadow";
    internal const string TabAccentSize = "--flare-dock-tab-accent-size";
}
