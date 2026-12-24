using Flare.Css;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.IDE;

/// <summary>Optional settings-document overrides. Defaults follow the base theme; map with <c>CssVarMap.FlattenTokens</c>.</summary>
public sealed record SettingsTokens
{
    /// <summary>Background of the settings navigation panel. The default <c>transparent</c> leaves the
    /// surface behind showing through.</summary>
    [CssVar(SettingsTokenNames.NavigationBg)] public string NavigationBg { get; init; } = "transparent";

    /// <summary>Text color of the settings navigation panel. The default <c>inherit</c> follows the
    /// surrounding surface.</summary>
    [CssVar(SettingsTokenNames.NavigationColor)] public string NavigationColor { get; init; } = "inherit";

    /// <summary>Border along the inline end of the navigation panel, as a <c>border</c> shorthand. The
    /// default <c>none</c> leaves the panel borderless.</summary>
    [CssVar(SettingsTokenNames.NavigationBorder)] public string NavigationBorder { get; init; } = "none";
}

// The package's token names, in the shape Flare.CssAudit reads: a constants class under Css/Tokens.
internal static class SettingsTokenNames
{
    internal const string NavigationBg = "--flare-settings-navigation-bg";
    internal const string NavigationColor = "--flare-settings-navigation-color";
    internal const string NavigationBorder = "--flare-settings-navigation-border";
}
