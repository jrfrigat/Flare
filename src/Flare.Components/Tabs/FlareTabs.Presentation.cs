namespace Flare.Components;

/// <summary>CSS modifiers derived from the presentation parameters of the tab set.</summary>
public partial class FlareTabs
{
    private string? _variantClass => Variant switch
    {
        TabsVariant.Underline => Css.Classes.Tabs.Underline,
        TabsVariant.Primary => Css.Classes.Tabs.Primary,
        TabsVariant.Secondary => Css.Classes.Tabs.Secondary,
        TabsVariant.Text => Css.Classes.Tabs.Text,
        TabsVariant.TextIndicator => Css.Classes.Tabs.TextIndicator,
        TabsVariant.Tonal => Css.Classes.Tabs.Tonal,
        TabsVariant.Filled => Css.Classes.Tabs.Filled,
        TabsVariant.Outlined => Css.Classes.Tabs.Outlined,
        _ => null, // Default - theme's native underline styling
    };

    private bool _vertical => Placement is TabsPlacement.Left or TabsPlacement.Right;

    // Left/Right reuse the existing vertical bar styling; Bottom/Right add a flip modifier.
    private string? _verticalClass => _vertical ? Css.Classes.Tabs.Vertical : null;
    private string? _placementClass => Placement switch
    {
        TabsPlacement.Bottom => Css.Classes.Tabs.Bottom,
        TabsPlacement.Right => Css.Classes.Tabs.Right,
        _ => null,
    };

    private int _rotationDeg => LabelRotation switch
    {
        TabLabelRotation.Rotate90 => 90,
        TabLabelRotation.Rotate180 => 180,
        TabLabelRotation.Rotate270 => 270,
        _ => 0,
    };
    private string? _rotatedClass => _rotationDeg is 90 or 270 ? Css.Classes.Tabs.Rotated : null;
    private string? _fillClass => FillHeight ? $"{Css.Classes.Fill.Root} {Css.Classes.Tabs.Fill}" : null;
    private string? _overflowClass => Overflow switch
    {
        TabsOverflow.Fold => Css.Classes.Tabs.OverflowFold,
        TabsOverflow.Fit => Css.Classes.Tabs.Fit,
        _ => null,
    };
    private string? _barOnlyClass => BarOnly ? Css.Classes.Tabs.BarOnly : null;
    private string? _barTrailingClass => BarTrailing is not null ? Css.Classes.Tabs.BarTrailingModifier : null;

    // When Typo is set, repoint the tab-label font tokens at the chosen type scale.
    private string? _typoVars => Typo is { } t
        ? TypoVars(FlareTypography.Tokens(t))
        : null;

    // The tab-label tokens repointed at one type scale. The four scale names come from the registry
    // rather than from a slug, so Flare.CssAudit can see which step is being asked for.
    private static string TypoVars((string Font, string Weight, string Size, string Height) t) =>
        $"{Css.Tokens.Tabs.LabelFont}:var({t.Font});"
        + $"{Css.Tokens.Tabs.LabelSize}:var({t.Size});"
        + $"{Css.Tokens.Tabs.LabelWeight}:var({t.Weight})";

    // Cached in OnParametersSet - depends only on parameters (LabelRotation, Typo, Style), so it need
    // not be re-joined on every render (runtime state like overflow/active-tab does not affect it).
    private string _rootStyle = "";
    private string BuildRootStyle() =>
        string.Join(";", new[] { $"{Css.Tokens.LocalVars.TabLabelRotation}:{_rotationDeg}deg", _typoVars, Style }.Where(s => !string.IsNullOrEmpty(s)));
}
