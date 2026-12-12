namespace Flare.Abstractions.Tokens;

/// <summary>
/// A named, reusable set of colors with a light, dark, and optional high-contrast <see cref="ColorScheme"/>.
/// Palettes are decoupled from themes: they live in a registry, can be added by any
/// developer, and are structurally universal (the same role contract applies to every
/// theme). A theme references a default palette by id; the active palette is chosen
/// independently and may be switched at runtime.
/// </summary>
public sealed record Palette
{
    /// <summary>
    /// Reserved id for the Dynamic Color palette: a palette generated at runtime from the OS/browser
    /// accent color (Windows/macOS accent, Android dynamic color) via the active theme's generator.
    /// Select it like any palette; the actual colors are produced by <c>IThemeService.ApplyDynamicPaletteAsync</c>.
    /// </summary>
    public const string DynamicId = "dynamic";

    /// <summary>Stable unique id; also the CSS class suffix (<c>flare-palette-{Id}</c>).</summary>
    public required string Id { get; init; }
    /// <summary>Human-readable name for pickers.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// Origin/family this palette ships with, for grouping in pickers (e.g. the design system it was
    /// extracted from). Purely informational -- a palette is structurally universal and can be
    /// applied to any theme. Null/empty groups under a generic heading.
    /// </summary>
    public string? Source { get; init; }
    /// <summary>Colors used when the active mode is light.</summary>
    public required ColorScheme Light { get; init; }
    /// <summary>Colors used when the active mode is dark.</summary>
    public required ColorScheme Dark { get; init; }

    /// <summary>
    /// Optional high-contrast color scheme for WCAG AAA compliance. When null, the
    /// <see cref="ThemeMode.HighContrast"/> mode falls back to the dark scheme with
    /// enhanced contrast overrides applied at the CSS level.
    /// </summary>
    public ColorScheme? HighContrast { get; init; }

    /// <summary>
    /// Theme-private CSS variables this palette overrides in light mode. The names come from the
    /// theme's own token set (for example <c>FluentCssVars</c>); a theme that does not know a name
    /// ignores it. A theme's private color token defaults to a palette role, so a palette without an
    /// entry still follows the palette. Color roles themselves belong in <see cref="ColorScheme"/>.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Tokens { get; init; }

    /// <summary>
    /// Dark-mode overrides of <see cref="Tokens"/>. The high-contrast mode falls back to this map when
    /// <see cref="HighContrastTokens"/> is not set.
    /// </summary>
    public IReadOnlyDictionary<string, string>? DarkTokens { get; init; }

    /// <summary>
    /// High-contrast overrides of <see cref="Tokens"/>, used only when the palette also defines a
    /// <see cref="HighContrast"/> scheme; otherwise high contrast uses <see cref="DarkTokens"/>.
    /// </summary>
    public IReadOnlyDictionary<string, string>? HighContrastTokens { get; init; }

    /// <summary>
    /// Optional href of a static CSS asset shipping this palette (build-time delivery).
    /// Null for palettes generated/registered at runtime (delivered via injected style).
    /// </summary>
    public string? StyleAsset { get; init; }

    /// <summary>Returns the scheme for the given mode (Auto resolves to light here; the
    /// service resolves Auto against the OS before calling).</summary>
    public ColorScheme For(ThemeMode mode) => mode switch
    {
        ThemeMode.Dark => Dark,
        ThemeMode.HighContrast => HighContrast ?? Dark,
        _ => Light,
    };
}
